using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

// Reads installed framework IL without loading Android or opening a GL device.
internal static class InspectIL
{
    private static MetadataReader reader;
    private static string Name(EntityHandle handle)
    {
        switch (handle.Kind)
        {
            case HandleKind.TypeDefinition:
                var type = reader.GetTypeDefinition((TypeDefinitionHandle)handle);
                return reader.GetString(type.Namespace) + "." + reader.GetString(type.Name);
            case HandleKind.TypeReference:
                var reference = reader.GetTypeReference((TypeReferenceHandle)handle);
                return reader.GetString(reference.Namespace) + "." + reader.GetString(reference.Name);
            case HandleKind.MethodDefinition:
                var method = reader.GetMethodDefinition((MethodDefinitionHandle)handle);
                return Name(method.GetDeclaringType()) + "::" + reader.GetString(method.Name);
            case HandleKind.FieldDefinition:
                var field = reader.GetFieldDefinition((FieldDefinitionHandle)handle);
                return Name(field.GetDeclaringType()) + "::" + reader.GetString(field.Name);
            case HandleKind.MemberReference:
                var member = reader.GetMemberReference((MemberReferenceHandle)handle);
                return Name(member.Parent) + "::" + reader.GetString(member.Name);
            case HandleKind.MethodSpecification:
                return Name(reader.GetMethodSpecification((MethodSpecificationHandle)handle).Method) + "<T>";
            default: return handle.Kind.ToString();
        }
    }

    public static void Main(string[] args)
    {
        using var stream = File.OpenRead(args[0]);
        using var pe = new PEReader(stream);
        reader = pe.GetMetadataReader();
        var codes = new Dictionary<short, OpCode>();
        foreach (var field in typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public))
            if (field.GetValue(null) is OpCode code) codes[code.Value] = code;
        foreach (var handle in reader.MethodDefinitions)
        {
            var method = reader.GetMethodDefinition(handle);
            string name = Name(handle);
            bool match = false;
            foreach (string filter in args.AsSpan(1)) if (name.Contains(filter)) match = true;
            if (!match || method.RelativeVirtualAddress == 0) continue;
            Console.WriteLine("\n" + name);
            var il = pe.GetMethodBody(method.RelativeVirtualAddress).GetILBytes();
            for (int i = 0; i < il.Length;)
            {
                int offset = i;
                short key = il[i++];
                if (key == 0xfe) key = (short)(0xfe00 | il[i++]);
                var code = codes[key];
                int count = code.OperandType switch {
                    OperandType.InlineNone => 0,
                    OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                    OperandType.InlineVar => 2,
                    OperandType.InlineI8 or OperandType.InlineR => 8,
                    OperandType.InlineSwitch => 4 + BitConverter.ToInt32(il, i) * 4,
                    _ => 4
                };
                string operand = count == 0 ? "" : Convert.ToHexString(il.AsSpan(i, count));
                if (code.OperandType is OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineTok)
                    operand = Name(MetadataTokens.EntityHandle(BitConverter.ToInt32(il, i)));
                if (code.OperandType == OperandType.InlineString)
                    operand = reader.GetUserString(MetadataTokens.UserStringHandle(BitConverter.ToInt32(il, i) & 0xffffff));
                Console.WriteLine($"  {offset:x4} {code.Name} {operand}".TrimEnd());
                i += count;
            }
        }
    }
}

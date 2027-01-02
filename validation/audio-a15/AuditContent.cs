using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using GameLibrary;
using Microsoft.Xna.Framework.Content;

// Real ContentManager, without graphics or playback.
class AuditContent : IServiceProvider
{
	public object GetService(Type type) => null;

	static void Main(string[] args)
	{
		using var content = new ContentManager(new AuditContent(), args[0]);
		var events = content.Load<SFXEventDef[]>("Data/audioevents");
		Console.WriteLine(JsonSerializer.Serialize(events.Select(e => new
		{
			e.ID, e.IntroList, e.Loop, e.ShuffeList,
			missing = e.IntroList.Concat(e.ShuffeList)
				.Concat(string.IsNullOrEmpty(e.Loop) ? Array.Empty<string>() : new[] { e.Loop })
				.Where(name => !File.Exists(Path.Combine(args[0], "Audio/SFX", name + ".wav"))).ToArray()
		}), new JsonSerializerOptions { WriteIndented = true }));
	}
}

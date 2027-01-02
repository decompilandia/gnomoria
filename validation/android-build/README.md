# Assets para o build Android

Na raiz do repositório, com GNU Make, .NET 8, workload Android, JDK e SDK
configurados:

```sh
make android CONTENT=/caminho/da/sua/copia/Content DOTNET=/caminho/dotnet
```

O padrão de CONTENT é `../gnomoria/game/Content`. O target exige os diretórios
Data, Audio, Sprites e UI antes de copiar. Prepara
`Gnomoria.Android/obj/make-content` com os arquivos originais e sobrepõe
`Gnomoria/Content-src/Fonts`, `UI` e `PartialTint.xnb` para o port. Recria somente
esse staging a cada execução, removendo arquivos obsoletos; não altera a cópia
original nem o Content desktop. `make android-content` prepara apenas os assets.

O caminho absoluto chega ao csproj por `GnomoriaContentDir`. Builds diretos do
csproj sem essa propriedade continuam usando o Content desktop Debug histórico.
O novo fluxo passa a funcionar a partir de um checkout sem esse build desktop.
O SDK precisa ainda ser executado em ambiente funcional para validar o
empacotamento. Em caso de sucesso, o Makefile copia o APK para
`dist/gnomoria-arm64.apk` (ou `DIST=/outro/diretorio`). Um build que falha
interrompe o Makefile antes da cópia; qualquer entrega anterior em DIST permanece.

O APK v0.7.3 entregue ao usuário permanece inalterado. Identidade em
[delivered-apk.json](results/delivered-apk.json); roteiro físico em
[freeze4](../freeze4/README.md).

## Verificação sem Android

```sh
python3 validation/android-build/verify.py
```

Requer a cópia padrão de Content para a verificação do staging real. O script
recria o staging ignorado em obj. Verifica caminhos com espaços, overlays,
remoção de arquivos obsoletos, Content inválido e recusa de publicar APK em falha
do build. As chamadas ao SDK são simuladas em diretório temporário, com arquivos
de conteúdo sintéticos; nenhum APK real é gerado. Também valida o XML do csproj,
prepara Content real e, se o APK entregue estiver no diretório pai, compara seus
assets por SHA-256. Timeouts de 30 s por chamada Make. Resultados em `results/`.

Rodada atual: 12 verificações passaram. Todos os 146 assets Content do APK
entregue coincidem com o staging; os dois extras são `.DS_Store` da cópia original.
Isso não executa avaliação de items pelo MSBuild, assinatura, render, OpenAL nem
o aparelho. Release/ADB não foram repetidos: bloqueios anteriores documentados
em `../freeze4/results/release-builds.json` continuam sem mudança ambiental.

## Preservação desta rodada

Commit principal bloqueado por `.git/index.lock: Read-only file system`.
O diff permanece aplicado no checkout. Patches de fontes e documentação/validação
ficam no diretório ignorado `artifacts/`, com hashes em `delivery.json`.
Não reaplicar no checkout atual. O script e os resultados pequenos fazem parte
da alteração proposta; os assets do jogo e o APK não são adicionados ao Git.

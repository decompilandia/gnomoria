# Gnomoria — port Android / modernização

Camada de port do Gnomoria: .NET 8 + MonoGame, Steam removido, UI mobile
portrait refeita do zero (páginas, sheets, dock, pinch/pan, long-press =
botão direito), otimizações de tick (pathfinding/alocação).

**Este repo não contém o jogo.** Nenhum código ou asset original do
Gnomoria vive aqui — só os patches e os arquivos novos do port. Você
precisa da sua própria cópia do jogo (Steam/GOG).

## Montar a árvore de build

Requer .NET SDK e [ILSpy](https://github.com/icsharpcode/ILSpy)
(`dotnet tool install -g ilspycmd`).

```
python3 tools/setup.py /caminho/para/pasta-do-gnomoria
```

Isso descompila os binários da sua cópia, aplica os patches, copia os
arquivos novos do port e o `Content/` da sua instalação para `build/`.

## Estrutura

- `patches/` — diffs sobre o código descompilado (60 arquivos alterados)
- `new-files/` — arquivos novos do port: app Android, UI mobile,
  camada de plataforma, shader
- `tools/setup.py` — monta tudo a partir da sua cópia

Gnomoria © Robotronic Games. Projeto de fã, sem afiliação.

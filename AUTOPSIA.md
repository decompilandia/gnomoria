# Autópsia — Gnomoria (build Mono/FNA)

Data: 2026-12-30. Fonte: `gnomoria.zip` (186.684.362 B) extraído em `game/` (239 arquivos).
Decompilação com ILSpyCmd 8.2.0.7535 (dotnet 8 instalado em `~/workspace/tools/dotnet`,
runtime 6 ao lado para o ilspycmd) em `decompiled/`. Jogo não executado.

## 1. Inventário

Launcher MonoKickstart (script `Gnomoria` + `Gnomoria.bin.x86/_64`), runtime Mono
embutido (mscorlib 2,87 MB, System 1,75 MB, System.Xml 1,27 MB, System.Core,
System.Data, System.Drawing, Mono.Posix/Security) e libs nativas SDL2/OpenAL/
mojoshader/libsteam_api em `lib/` e `lib64/`.

Assemblies do jogo:

| Assembly | Tamanho | Referências |
|---|---|---|
| Gnomoria.exe | 1.930.240 B | FNA, gnomorialib, Steamworks.NET, System.Core, System.Xml |
| gnomorialib.dll | 185.344 B | (base, sem refs de jogo) |
| FNA.dll | 830.976 B | — |
| Steamworks.NET.dll | 237.568 B | — |

Ambos AssemblyVersion 1.0.0.0, target net40, x86. Content: 168 MB, quase tudo
áudio solto (26 .ogg de música em Classic+Orchestral, 64 .wav de SFX); só
47 .xnb somando 0,47 MB (dados: material, sprites, jobsettings, help etc.),
1 .png, 1 .skin de UI. Pastas Mods/, Mod Files/, Steam Workshop/ presentes.

## 2. Decompilação

- 1.002 arquivos .cs, **140.204 linhas**, ~1.046 tipos, ~6.346 métodos (aprox.).
- Gnomoria.exe → 878 arquivos / ~128,7 mil linhas; gnomorialib → 124 / 11.528.
- Tempo: 18 s + 4 s. Sem erros relevantes.

## 3. Ofuscação: NENHUMA

Nomes 100% reais em tudo: `Character`, `Pathfinder`, `JobBoard`, campos `mMind`,
`mPathfinder`, métodos legíveis. **A DLL desofuscada do Gnoll não é necessária
para ler o código** — esta build já vem limpa. (Gnoll continua útil como
referência de API de mod, não como pré-requisito.)

## 4. Arquitetura

| Namespace | Arquivos | Linhas | Papel |
|---|---|---|---|
| Game | 280 | 69.725 | simulação + mundo |
| Game.Behaviors | 208 | 6.903 | nós de behavior tree dos gnomos |
| Game.BehaviorTree | 9 | 113 | framework da árvore |
| Game.GUI | 187 | 29.993 | telas/menus/HUD |
| Game.GUI.Controls | 137 | 16.744 | toolkit de UI próprio |
| Game.Common | 5 | 340 | SteamManager etc. |
| GameLibrary (gnomorialib) | 124 | 11.528 | enums/defs/tiles |
| LibNoise.Xna.* | 36 | — | ruído p/ geração de mundo |
| XnaInput, IrrKlang, Zip | 14 | — | suporte |

Simulação ≈ 88 mil linhas (Game+Behaviors+GameLibrary); apresentação ≈ 47 mil
(GUI+Controls). Classes centrais: Character 4.548 linhas, Body 2.747,
GameDefs 2.262, Faction 1.753, GameSettings 1.696, Map 1.609, StockManager
1.447, Stockpile 1.267, AIDirector 1.240, Job 1.137, Item 1.063,
**NavGraph 1.047 + Pathfinder 751** (pathfinding com grafo de navegação),
Workshop 1.018, GnomanEmpire 992 (classe Game do XNA, entrada em Program.Main).
Jobs: ~70 classes *Job/*JobData. IA: Mind (171) + behavior tree com 208 nós.

## 5. Dependências de plataforma

- XNA/FNA: 352 usos de Microsoft.Xna.Framework, 110 Graphics, 77 Content,
  35 Input, 2 Audio. SpriteBatch + Effect (PartialTint.xnb, shader próprio).
- Steam: isolado em 4 arquivos (SteamManager, SteamWorkshopItem, 2 menus de
  Workshop) — arrancável sem tocar na simulação.
- P/Invoke: só 4 — User32 em NativeMethods (GUI) e msvcrt em GnomanEmpire.
  Zero código unsafe.
- Save: serialização binária manual (BinaryReader/BinaryWriter por entidade,
  GameEntity.Serialize virtual) + settings.ini. Compatível e portável.
- Content XNB: 47 arquivos pequenos de dados; áudio e sprite principal soltos.
  MonoGame lê XNB de dados com leitores customizados ou conversão prévia.

## 6. Veredito do port MonoGame/Android

**Viável e é o alvo mais limpo da fila.** Código C# legível completo, sem
ofuscação, simulação separada da apresentação por namespace, Steam isolado,
save portável, assets quase todos soltos. MonoGame é API-compatível com o XNA
que o código já usa — a troca FNA→MonoGame é majoritariamente de projeto, não
de código. Riscos reais, em ordem:

1. **UI de menus aninhados** (47 mil linhas de GUI+Controls desenhadas p/ mouse):
   no Android exige redesenho de interação (toque, alvos grandes, retrato) —
   é o maior bloco de trabalho, não a simulação.
2. **Pathfinding/performance**: NavGraph+Pathfinder em colônia grande já
   engasgava no PC; no A15 precisa de medição cedo (oráculo mesma seed) e
   possivelmente otimização (cache de rotas, orçamento por tick).
3. Shader PartialTint e leitores XNB de dados: trabalho pequeno e conhecido.
4. IrrKlang/XnaInput: substituir por áudio/input do MonoGame.

Ordem sugerida: compilar decompilado contra MonoGame desktop → oráculo mesma
seed vs original → Android com UI repensada. Ingnomia só referência de
escala/pathfinding, como registrado.

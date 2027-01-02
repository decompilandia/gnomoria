# Gnomoria Android — rodada 3 (2027-01-02)

Base: `57214ec`, v0.7.1. Fonte preparada para v0.7.2 (versionCode 702). **Validação/entrega abertas: sem APK novo e sem confirmação de solução do freeze do Galaxy A15.** O relato do aparelho não foi reproduzido nesta VM. A continuação revisou o diff preservado após o reinício e ampliou a auditoria dos callbacks de reset.

## Causa e evidência

Há defeitos demonstráveis no caminho de tela preta, mas ainda não uma causa única confirmada para o congelamento original:

1. **Texturas próprias perdidas no reset GL.** `GameDefs.PackTextures()` cria um atlas de 2048×2048 via `SetData`, descarta as fontes e remapeia os retângulos dos sprites. O MonoGame instalado (Android 3.8.2.1105) invalida a textura em `Texture.PlatformGraphicsDeviceResetting()` e recarrega os recursos dos ContentManagers. O atlas próprio não pertence a um ContentManager. MobileCanvas e NotoFont também possuem texturas próprias. Não basta chamar PackTextures outra vez: as fontes foram descartadas e os retângulos já mudaram. Os render targets em cache dos controles também perdiam conteúdo e podiam ficar sem repintura, pois Control.PrepareTexture retorna quando invalidated=false.
2. **Callbacks de reset na thread errada.** O IL de `MonoGameAndroidGameView.ContextSetInternal()` inicia uma Thread que chama `ContentManager.ReloadGraphicsContent()` e depois `GraphicsDeviceManager.OnDeviceReset()`. Os handlers do jogo estavam inscritos diretamente nesse evento: GuiManager recriava RenderTarget; HUD, InGameHUD e menus alteravam a árvore de controles nessa thread. Isso viola a afinidade de UI/GL e permite concorrência com layout/acesso aos controles.
3. **Exceções transformadas em continuação inválida.** Os dois handlers Android faziam `Handled = true`. Draw capturava falha de BeginDraw, limpava a tela de preto e continuava; outra captura engolia falha no desenho do mundo. O diagnóstico antigo só acompanhava Update e não gravava a exceção completa antes do callback visual. A injeção comparativa contra a base reproduz as lacunas do watchdog (resultados finais abaixo).
4. **Limite da evidência de apresentação.** `Game.EndDraw()` chama Platform.Present; AndroidGamePlatform captura erros de swap e MonoGameAndroidGameView.SwapBuffers pode retornar sem apresentar. Portanto, o novo contador mede **retorno de EndDraw**, não sucesso de EGL nem pixels visíveis. Erros internos do swap continuam sendo uma hipótese aberta.

A inspeção foi feita lendo o assembly local com `validation/freeze3/inspect_framework.py`, sem baixar dependências/fontes. IL bruto em `validation/freeze3/artifacts/framework-il.log`.

## Frentes descartadas ou ainda abertas

- **UI/ANR/lifecycle:** o construtor do framework define `RenderOnUIThread = true`; o app mantém esse padrão. Update/Draw e snapshot síncrono de save podem ocupar a UI. Isso não prova deadlock entre UI e render. Não alterado o modelo de threads sem teste no Android. A pausa só suspende o watchdog depois que o callback base retorna, para registrar eventual bloqueio dentro dele.
- **mStateLock × Parallel.For:** inspecionados Map.DrawIsometric e RenderTask.Render/FindCells/CheckSideCell. Os workers consultam câmera/células e usam marcação atômica; não foi encontrado caminho de retorno a mStateLock nem chamada GL nesse trabalho. Não há prova dinâmica que exclua todo deadlock.
- **Áudio:** mAudioLock protege estado do bootstrap e pedidos de música; não foi encontrado ciclo com mStateLock. Playback/OpenAL pode bloquear em código nativo; não houve stress com áudio no aparelho e nenhuma correção especulativa foi feita nessa frente.
- **Surface:** adicionados registros de criação, alteração, destruição e validade da Surface, separados do heartbeat da UI. Ainda sem eventos reais de perda/recriação capturados no Android.

## Correção implementada

- Guarda comprimida dos pixels finais do atlas; restauração por SetData no mesmo objeto Texture2D após recarga, preservando referências e retângulos.
- Um evento GraphicsReset do jogo encaminha todos os antigos assinantes de GraphicsDeviceManager.DeviceReset para o próximo Update no Android. Recriação de RenderTarget, invalidação dos caches de todos os controles (inclusive ocultos), layout e recursos da UI móvel passam a acontecer na thread GL. Desktop mantém o despacho imediato.
- Mudanças de display pedidas pela Activity são aplicadas no Update, quando Initialize já terminou.
- Update, Draw e EndDraw persistem a exceção completa e a propagam; removidas as capturas que continuavam com batch inválido/preto e a marcação global Handled=true. Falha fatal agora pode encerrar o processo em vez de deixá-lo aparentemente vivo.
- Watchdog distingue silêncio de Update, retorno de EndDraw e UI, inclui contadores e lifecycle, e impede workers de sobrescrever o estágio da thread do jogo. Exceções são gravadas antes de tentar a UI, com espelho externo.
- Callbacks adicionados à Activity são removidos na destruição. Manifest e csproj alinhados em 0.7.2/702; isso ainda não representa APK entregue.

## Verificação nesta VM

- Prewarm: executado antes das tentativas de build pesado; 2048 MB alocados/liberados.
- Compilação C# otimizada de gnomorialib e Gnomoria para desktop e Android: passou com Roslyn e referências instaladas. Isso **não** executa os targets Release, geração de wrappers Java, linking, AOT, empacotamento ou assinatura.
- Regressão isolada: **passou, zero falhas**. Na base, seis verificações de diagnóstico falharam como esperado; após a alteração, passaram. Inclui ida e volta de pixels comprimidos até 2048×2048, exceção com inner exception/espelho, heartbeat saudável, falhas separadas de Update/EndDraw/UI e **180 segundos / 878 ciclos** sintéticos de suspensão/retomada. A cópia de pixels nova é exercitada nas duas variantes; a comparação antes/depois cobre watchdog e GameDiagnostics. Não é gameplay nem perda real de contexto GL.
- Builds desktop/Android Release: tentativas bloqueadas antes de compilar. `dotnet build` aborta em Process.GetStat()/StartTime; MSBuild direto, com TMPDIR gravável no repo, aborta em DebugUtils → ProcessName (processo considerado encerrado). Logs em artifacts/*release*.log. O TMPDIR solicitado em tools/tmp não é gravável no sandbox; usada pasta local na tentativa direta.
- Smoke com timeout: Xvfb falha ao abrir sockets; tentativa com SDL offscreen e DLL atual aborta em NoSuitableGraphicsDeviceException/GL.GetString. Não chegou ao primeiro frame.
- ADB com timeout: daemon não abre listener (`Operation not permitted`). Não foi possível instalar/instrumentar no Android.
- Save/load integrado, stress longo do jogo, retomadas reais/context loss e teste no Galaxy A15: **não verificados nesta rodada**. Logs antigos encontrados em bin/Release pertencem a rodadas anteriores e não contam como evidência atual.

## Entrega e continuação

Nenhum APK foi entregue: os APKs existentes em bin/Release são anteriores à alteração. Não renomear um deles como v0.7.2.

Comandos reproduzíveis (todos dentro do repo; scripts usam timeouts):

```sh
python3 validation/freeze3/inspect_framework.py
python3 validation/freeze3/compile.py
python3 validation/freeze3/regression.py
python3 validation/freeze3/build_release.py
```

Resultados pequenos e logs desta execução (sem espaços finais nas linhas) estão versionados em `validation/freeze3/results/`, incluindo exits dos builds, hashes das quatro DLLs compiladas, IL do framework, resultados antes/depois e falhas do smoke/ADB/Xvfb. Artefatos grandes e temporários ficam ignorados em artifacts/.

O último script faz prewarm, tenta CLI e MSBuild direto, retorna erro se algum build falhar e só copia APK após sucesso do build Android para `validation/gnomoria-v0.7.2-arm64.apk` (destino permitido pelo usuário). Ainda é necessário executar Release completo num ambiente funcional, smoke/save/load/stress com render e áudio, testar pausas/rotações/bloqueio de tela no A15 e recolher freeze.log + logcat/ANR no próximo incidente. Log externo esperado: `/storage/emulated/0/Android/data/com.robotronic.gnomoria/files/Gnomoria/freeze.log`.

## Commit da rodada

O `.git` do checkout principal está montado somente para leitura. `git add` falhou ao criar `.git/index.lock` (`Read-only file system`), portanto HEAD/índice/branch originais não foram alterados. Para cumprir a preservação por rodada, o commit foi preparado num repositório temporário gravável, com pai `57214ec`, branch `rodada3`, autor/committer Palhaço Cosquinha (identidade já configurada), mensagem `Corrige reset grafico e diagnostico de travamentos`, sem push.

Entrega Git local: `validation/freeze3/artifacts/gnomoria-rodada3.bundle`, também disponível como `gnomoria-rodada3.patch` no mesmo diretório. O bundle deve passar `git bundle verify` e conter exatamente um commit após a base. Em um checkout limpo da base, importar com `git fetch /caminho/gnomoria-rodada3.bundle rodada3` e `git cherry-pick FETCH_HEAD`. **No checkout atual o diff já está aplicado; não reaplicar o patch por cima dele.** O hash final do commit e a verificação do bundle ficam em `validation/freeze3/artifacts/delivery.json` e no relatório ao usuário. O arquivo de briefing local foi preservado fora do commit.

# Gnomoria Android — retomada após entrega v0.7.2 (2027-01-02)

## Estado operacional atual — prevalece sobre o histórico abaixo

v0.7.2 **entregue ao usuário**, conforme confirmação na retomada atual: APK `/home/hatch/workspace/gnomoria-v0.7.2-arm64.apk`, commit informado `182bd6d`. Arquivo presente (183.933.570 bytes), pacote `com.robotronic.gnomoria`, versão interna `0.7.2/702`, ABI apenas `arm64-v8a`, ZIP íntegro. SHA-256: `04ddb6b2979dccb9c492b109db9324b78c41b6ff57be6cb98ca029bfe59f1ef0`. **Aguardando teste no Galaxy A15 para freeze/tela preta.** Os trechos abaixo que dizem “nenhum APK entregue” descrevem as tentativas dentro do sandbox, não o estado atual da entrega. Não renomear nem substituir o APK existente.

Rodada 4 permanece aplicada como diff local e bundle `c33b2b4` sobre `182bd6d`; não reaplicar. Fontes do jogo sem novas mudanças. Próxima frente: conferir a identidade do APK entregue e alinhar o roteiro de coleta ao teste que falta; sem repetição de Release já bloqueado e sem correção especulativa antes de evidência do A15.

HEAD observado na conferência final: `7e79fa5` (`Makefile targets linux windows mac android`), filho de `182bd6d`. Esse commit apareceu externamente durante esta retomada; esta sessão não conseguiu gravar no `.git` principal. Makefile preservado. A base histórica dos bundles continua `182bd6d`; o APK entregue continua associado pelo usuário a `182bd6d`.

Retomada às 04:55 UTC: sem outro orquestrador ativo deste projeto (uma sessão atual; anterior `notLoaded`), sem marcador de coordenação. `crontab` não existe no sandbox; nenhuma tarefa cron criada. Progresso persistido por etapa; apenas verificações limitadas por timeout e documentação, sem build ou stress longo nesta retomada. Nenhum watchdog/processo persistente foi criado.

### Passo 1 da retomada — identidade da entrega e roteiro alinhados

Conferidos hash, todos os membros do ZIP e metadados com `aapt dump badging` (exit 0). Resultados persistidos em `validation/freeze4/results/delivered-apk/identity.json` e saídas adjacentes. Isso identifica o arquivo entregue; não comprova a origem do build no commit informado nem comportamento no Android. `apksigner verify` não pôde ser concluído: primeira tentativa sem `java` no PATH (127); com JDK 17 no PATH atingiu timeout de 30 s. Assinatura **não verificada nesta rodada**. Nenhum APK foi escrito/renomeado e nenhum aparelho foi acessado.

O README do coletor agora parte do APK já entregue; recompilar deixou de ser pré-requisito do teste no A15. `git diff --check` passou. `git add` foi tentado e novamente bloqueado por `.git/index.lock: Read-only file system`. A rodada 4 e seus 10 testes seguem evidência histórica; não foram repetidos builds nem testes do coletor para mudanças apenas documentais/relatório.

### Preservação e próxima ação

Diff mantido no checkout principal. A preservação Git desta retomada usa repositório temporário gravável, sem push, com pai `c33b2b4` (rodada 4). Hash, caminhos e resultado da verificação ficam em `validation/freeze4/artifacts/posentrega-delivery.json`; patch incremental `gnomoria-posentrega.patch` e bundle consolidado `gnomoria-posentrega.bundle` no mesmo diretório. O bundle consolidado inclui a rodada 4 e esta retomada sobre `182bd6d`; não aplicar no checkout atual, onde os arquivos já estão presentes.

**Situação: aguardando retorno do teste físico no Galaxy A15.** Usar `validation/freeze4/README.md` e, se travar, coletar antes de reiniciar o jogo. Não repetir automaticamente build/regressão sem mudança do ambiente ou nova evidência. A próxima investigação deve partir do relato e dos arquivos do aparelho; ainda não há confirmação de correção do freeze nem de recuperação real do contexto GL.

HEAD atual: `182bd6d` (rodada 3 incorporada, pai `57214ec`). Fonte preparada para v0.7.2 (versionCode 702). Rodada 4 acrescenta coleta ADB/roteiro A15 e rechecagem do ambiente; detalhes ao final. **Validação/entrega abertas: sem APK novo e sem confirmação de solução do freeze do Galaxy A15.** O relato do aparelho não foi reproduzido nesta VM. A continuação revisou o diff preservado após o reinício e ampliou a auditoria dos callbacks de reset.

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

## Retomada — rodada 4 (2027-01-02 04:41 UTC)

Checagem de exclusividade concluída antes das alterações: nenhum outro Codex/PTY do Gnomoria encontrado nos cmdlines legíveis; tarefa anterior consta como `notLoaded`; nenhum `.coordenacao*`; arquivos recentes limitados ao briefing/logs do watchdog que abriu esta sessão. `ps` falha nesta VM (`fatal library error, lookup self`), por isso usados `/proc/*/cmdline` e lista de tarefas. Nenhuma frente duplicada.

O HEAD atual é `182bd6db5a204887e6ea28b0b9ec77187418b73a`, commit da rodada 3 incorporado após a entrega temporária. Os fontes estavam limpos; apenas briefing/logs locais não rastreados. O bundle `d707361` é a preservação histórica, não deve ser reaplicado. Nesta retomada: repetir Release com prewarm para verificar o bloqueio atual; preparar coleta reproduzível no A15 se o ambiente continuar sem aparelho/GL. Nenhuma nova correção de gameplay presumida.

Andamento: verificações iniciadas; sem APK novo e sem validação no A15. Watchdog próprio local será mantido durante a rodada, sem iniciar outro agente.

### Passo 1 — rechecagem do Release (04:41 UTC)

Prewarm passou (2048 MB, 38 s). CLI desktop/Android e MSBuild direto novamente abortaram com exit -6 antes da compilação: Process.GetStat/StartTime e DebugUtils/ProcessName. Novos logs preservados em `validation/freeze4/results/`; resultados históricos da rodada 3 mantidos. Sem APK novo. Preparando coletor ADB somente de leitura e roteiro de reprodução para o A15; não haverá alteração especulativa no jogo sem evidência real.

### Passo 2 — coleta preparada (04:44 UTC)

Implementados `validation/freeze4/collect_device.py` e roteiro manual no README: seleção explícita do aparelho, coleta prioritária do freeze.log com fallback privado, logcat/ANR/exit-info, versão instalada, SurfaceFlinger e screenshot; timeout por comando, manifesto persistido após cada saída e recusa de sobrescrever incidentes anteriores. Não altera app/saves nem limpa logcat. Testes com ADB simulado em execução (não contam como Android real).

A tentativa ADB real desta rodada também falhou: daemon não consegue abrir listener (`Operation not permitted`); coletor retornou 2/unavailable e preservou stdout/stderr/manifesto em `results/adb/`. Nenhum dispositivo foi acessado. Próximo passo: concluir testes do coletor e preservar a rodada como commit/bundle local se `.git` continuar somente leitura.

### Passo 3 — verificação e entrega da rodada 4 (04:47 UTC)

Os 10 testes do coletor passaram (46 s, ADB simulado): streams binários preservados, erro de permissão e fallback, log ausente/vazio, timeout com saída parcial, ADB ausente/daemon negado, aparelho offline/não autorizado/ambíguo, serial explícito, screenshot inválido e recusa de sobrescrita. A primeira execução encontrou apenas uma asserção de teste com tipo de exceção incorreto; corrigida para ArgumentTypeError e suíte completa repetida com sucesso. Log final em `validation/freeze4/results/collector-tests.log`. Os fontes do jogo não mudaram; não foram repetidas compilação C# e regressão da rodada 3, cujos resultados continuam históricos.

`.git` principal segue somente leitura: `git add` falhou com EROFS; HEAD/índice originais preservados, sem push. Entrega consolidada em repositório temporário gravável, branch `rodada4`, pai `182bd6d`, autor configurado Palhaço Cosquinha. Artefatos locais: `validation/freeze4/artifacts/gnomoria-rodada4.bundle`, `.patch` e `delivery.json` com hash e verificação. Apenas ESTADO.md, coletor, roteiro, testes e resultados da rodada 4 fazem parte da entrega. A cópia versionada do stderr ADB remove espaços finais; a saída bruta permanece no diretório ignorado de coleta. Briefing/logs do watchdog anterior preservados fora do commit.

Watchdog próprio local encerrado; marcador de coordenação temporário removido ao concluir. Não há crontab disponível neste sandbox: o watchdog desta rodada monitorou ESTADO.md em processo local com alerta persistente e prazo de 1 h, sem criar tarefa/agente concorrente.

**Próximo passo operacional:** gerar o Release em ambiente funcional, confirmar 0.7.2/702 no APK instalado e executar `validation/freeze4/README.md` no A15. Usar o coletor durante a próxima falha, antes de reiniciar o jogo, e correlacionar freeze.log/logcat/ANR com imagem e horário. Se o teste não provocar reset real de contexto GL, mantê-lo como não exercitado. Não há evidência nova de correção do freeze, save/load, stress com render/áudio ou contexto perdido, e nenhum APK novo foi entregue. O bloqueio ambiental está reproduzido e documentado; repetir as mesmas tentativas nesta VM sem mudança de ambiente não valida o jogo.

**Não reaplicar a rodada 3 nem a rodada 4 por cima dos arquivos atuais.** O diff da rodada 4 já está neste checkout; seu bundle serve para incorporar o commit ao histórico em ambiente com Git gravável. Para outro checkout limpo de `182bd6d`, usar `git fetch /caminho/gnomoria-rodada4.bundle rodada4` e `git cherry-pick FETCH_HEAD`.

# Gameplay touch — 2027-01-02 — implementação pronta, validação gráfica pendente

**Novo relato confirmado pelo usuário: v0.7.3 não crasha nem trava; simulação e jogo funcionam bem.** A frente vigente agora é gameplay touch. Preservar pan/pinch, UI móvel e correções de freeze/áudio. Relatos antigos de teste físico pendente abaixo são históricos quanto ao crash/travamento geral; reset GL e detalhes de áudio não foram medidos separadamente.

## Resultado vigente — encerramento local

**33/33 regressões passaram; quatro assemblies gerenciados reais (biblioteca/jogo, desktop/Android) compilaram com exit 0.** Resultados em validation/touch/results/summary.json, regression.log e managed-compilation.json (hashes). A suíte compila todos os fontes Android de gameplay contra MonoGame desktop para executar lógica e usa definições XNB reais; as quatro compilações adicionais usam referências reais de cada plataforma. Não é teste com render/áudio nativo/aparelho nem empacotamento/assinatura.

Aplicado no checkout: drag inclusivo com retângulo isométrico e contagem, revisão/Confirm/Cancel; tap com prioridade de personagens visíveis e raio de 28 unidades lógicas, realce/nome imediato e ficha em 350 ms com ciclo rápido; seleção móvel de construção/materiais, fantasma de posicionamento, rotação/validação e criação real de Job. Auditados e cobertos: corte, mineração, plantar árvores, oficina, mobília, containers, mecanismo, stockpile, farms superficial/subterrânea, grove, pasto, demolição, remover designação e patrulha. Configurações de zonas/salas/áreas militares agora abrem páginas móveis. Corrigidos picker sobre página/índice de opção, preview de nível anterior e desreferências na borda inferior do mapa. Sem modificações nos fontes de áudio/simulação/freeze.

**Pendência de aceitação:** nenhuma screenshot nova foi gerada. Probe específico de render falhou antes de criar contexto com `Could not load EGL library`; evidência em validation/touch/results/render-probe.json. A matriz/roteiro e coletor estão em design/screenshots/touch/README.md e validation/touch/capture.py. Revisão visual de cada fluxo e teste físico do novo diff ainda precisam acontecer em ambiente com render/aparelho. Não considerar a confirmação de estabilidade da v0.7.3 como validação automática deste diff.

**Entrega:** nenhum APK novo/Release/assinatura; versão/manifesto mantidos. `.git` confirmado somente leitura em mountinfo, portanto sem commits/push nem repetição de git add bloqueado. Diff pronto no checkout e preservação em validation/touch/artifacts/01-gameplay-touch.patch (produção) e 02-validation-state.patch (regressões/roteiros/estado), com delivery.json/hashes. Patches finais são cópias do diff já aplicado; não reaplicar. Diffs documentais anteriores e .brief-sol.md preservados. Após Git/build externos: incorporar em commits pequenos, make android com Content do usuário, capturar os fluxos e executar roteiro físico antes de fechar aceitação.

Watchdog próprio em sessão local encerrado com exit 0; log registra início/alerta/stop em validation/touch/results/watchdog.log. Script, PID antigo e marcador de stop removidos de /tmp após o término. Nenhum cron ou processo/subagente desta tarefa ficou ativo. Git diff --check e sintaxe Python passaram. Os passos abaixo são histórico da implementação; este resultado prevalece.

## Passo 9 — revisão local encerrada; empacotamento/capturas externos

Git diff --check e sintaxe dos três scripts Python passaram. Matriz de 27 capturas/fluxos em design/screenshots/touch pronta, sem PNG novo. Roteiro explica controles e limitações e separa teste gerenciado de físico. Compilação final já confirmou desktop/gnomorialib, desktop/Gnomoria e Android/gnomorialib (exit 0); aguardando último assembly Android. Nenhum fonte alterado após a rodada 33/33. Sem crontab instalado; watchdog local continua em sessão da ferramenta até fechar a entrega. Preparar patches finais de produção e validação/estado, mantendo README Android e briefing anteriores fora da nova frente.

## Passo 8 — regressão final 33/33 passou; compilação final em andamento

Rodada completa sem --reuse: 33/33 passaram, incluindo plantar árvores via seletor real e poço/mecanismo no último nível inválidos sem exceção. Fixtures carregam definições XNB reais; oficinas e demais construções criam Jobs reais com componentes e orientação na fila. Não equivale a teste gráfico/nativo/Android físico. Produção revisada e sem alteração adicional prevista; compilação final das quatro variantes gerenciadas com referências desktop/Android reais em execução. Não repetir regressões sem nova alteração/falha.

Matriz de capturas em design/screenshots/touch/README.md e capture.py prontos; não há PNG novo, conforme bloqueio comprovado em render-probe.json. Nenhum APK/assinatura/Release/ADB executado. Próximos passos locais: registrar compilação, preservar patches finais e hashes, encerrar/remover watchdog e atualizar este estado com as pendências externas. Fontes antigos de áudio/freeze/simulação preservados.

## Passo 7 — gestos reais gerenciados passaram (30/30); bordas finais

30/30 passaram. Os seis novos casos alimentam TouchCollection ao método privado real do MouseHelper (somente GraphicsDevice/Preset de display não renderizado na fixture): pan de um dedo, drag da ferramenta sem pan, pan/pinch de dois dedos com ferramenta, supressão do dedo restante, bloqueio de chrome até soltar e jitter. Nenhum poll extra de TouchPanel introduzido. Roteiro e coletor PNG somente leitura preparados em design/screenshots/touch e validation/touch/capture.py.

Revisão encontrou desreferências de tile abaixo do limite do mapa no preview de escada e validação de poço/mecanismo; protegidas sem captura global de exceções. Acrescentar casos dessas bordas e plantar árvores, depois executar rodada final e compilar desktop/Android com referências reais. Waypoints de patrulha agora permanecem desenhados entre colocações. Watchdog em sessão própria está ativo com log. Pendências externas inalteradas: render/capturas, empacotamento/APK e teste físico do diff novo; Git ro.

## Passo 6 — regressão ampliada 24/24; revisão de gestos

24/24 passaram com fontes reais: acrescentados demolição, 12 containers em stockpile, mecanismo com materiais/rotação, cancelamento no seletor, troca de nível, remover designação, grove/pasture e conclusão de rota de patrulha. Todos são testes gerenciados; render/toques físicos ainda pendentes. Extraída apenas a aplicação do snapshot touch em método privado para testar pan/pinch reais do MouseHelper com TouchCollection, mantendo exatamente uma leitura TouchPanel por frame. Cobertura adicional de gestos em preparo. Probe render reproduzível gravou `Could not load EGL library` em validation/touch/results/render-probe.json.

Conferência do watchdog encontrou que o primeiro processo em background não sobreviveu à sessão da ferramenta e não criou log. Corrigido: watchdog agora executa como sessão longa própria da ferramenta, com script/prazo/stop locais; conferir log e encerrar/remover ao final. Estado persistiu em disco durante toda a rodada. Git continua ro; sem build Release/APK.

## Passo 5 — regressão inicial passou (16/16); revisão ampliada

Harness real passou 16/16 após completar fixtures de catálogo de oficinas/AudioManager (primeira rodada 13/16 falhou por fixture incompleta, não por fonte de produção). Cobre drag inclusivo, reversão/encolhimento, tile única, cancelamento por pinch, confirmação única, corte/mineração criando Jobs reais, oficina com materiais/rotação/footprint bloqueado/reposicionamento, mobília, stockpile com 12 tiles, farms superficial/subterrânea, bloqueio por página, pan sem tap e personagens com prioridade/ciclo. Resultado ainda intermediário: melhorar cobertura de demolição/containers/mecanismos e validar novas alterações pequenas de revisão. Refatorado callback PositionOnMap para o teste chamar exatamente a transição usada pelo botão móvel. Invalidar preview ao trocar nível, e impedir autoscroll/seguimento da câmera enquanto posiciona. Sem screenshot real por EGL ausente, sem APK/commit (Git ro).

## Passo 4 — compilação Android passou; regressão em preparo/execução

Gnomoria Android compilou com Roslyn (exit 0), com referências reais do MonoGame/SDK instaladas; não é empacotamento/APK. Página móvel de configurações de zonas aplicada (cultura, filtros de estoque, bosque, pasto e dados de salas). Novo harness compila todos os fontes Android de gameplay contra MonoGame desktop, com somente constantes de display/eventos Activity simulados, e exercita Map/TileSelectionManager/JobBoard/dados reais sem render. Primeira execução em andamento; ainda não considerar aceitação validada.

Capturas: tentativa nova e específica de render offscreen por SDL encontrou `Could not load EGL library` antes de criar contexto; libEGL Linux x64 ausente (NDK contém apenas stubs Android). Não gerar screenshots falsos nem apresentar imagens antigas como novas. Capturas reais dos fluxos alterados permanecem pendentes; preparar hooks/roteiro para execução externa se o bloqueio persistir. Nenhum build Release/ADB repetido. Próximo passo: corrigir eventuais falhas do harness e revisar fluxo completo.

## Passo 3 — auditoria de zonas e primeira compilação

Compilação desktop de gnomorialib/Gnomoria passou. Android gnomorialib passou; Gnomoria encontrou CS0136 (nome local count no dock), corrigido. Compilação será repetida após revisão atual. Identificado outro fluxo oculto: ShowUI de farm/stockpile/grove/pasture e salas. Redirecionamento Android e página de configurações de zona em implementação, com cultura, filtros e opções principais. Corrigidos também picker móvel que não era desenhado sobre páginas e captura incorreta do índice em callbacks. Patches intermediários preservados em validation/touch/artifacts (não reaplicar). Próximo passo: compilar fontes completos e executar regressão com classes reais, antes/depois, sem depender de render.

## Passo 2 — implementação inicial no checkout, ainda não validada

Confirmada causa de construção: ShowWindow Android chama HandleWindow (retorna true sem apresentar formulário), fecha/descarta BuildConstructionUI e dispara BuildUIClosing que cancela ferramenta. Interceptado CreateComponentSelector antes de criar janela desktop; nova ConstructionPickerPage móvel para construção e materiais, com transição para mapa. Touch TileSelectionManager agora separa drag/preview de confirmação; inclui zonas/demolição e contagem elegível; pan/pinch cancela gesto vivo e não cria ordens. Retângulo isométrico desenhado na MobileUI e fantasma existente reaproveitado. Tap busca personagens visíveis na tela com raio lógico e ciclo rápido entre sobrepostos. Primeira compilação/regressão ainda pendente. Git mount confirmado ro: deixar diff em etapas pequenas, sem repetir git add EROFS. Nenhum APK/captura novo.

## Passo 1 — leitura e diagnóstico inicial

Lidos ESTADO.md, ORQUESTRADOR.md e /home/hatch/AGENTS.md. Base `edc7cbf`; alterações documentais anteriores em ESTADO.md e validation/android-build/README.md e briefing local preservados. Seleção Android ainda entra em AddJobs no press de mouse; interface MobileUI oculta janelas desktop (inclusive seletor de construção). Investigação dos pontos de integração em curso. Objetivo: drag com área/contagem, prioridade de personagens, construção com preview/confirmar/cancelar e auditoria de zonas/demolição.

Watchdog próprio local desta tarefa: prazo de 2 h, alerta após 180 s sem atualização de ESTADO.md, log em validation/touch/results/watchdog.log; será encerrado e removido ao final. Sem cron disponível nas rodadas anteriores, usar processo local. Git .git previamente EROFS: conferir mount antes de tentar commit. Sem build/APK/screenshots novos ainda; não repetir bloqueios ambientais sem necessidade.

---

# Retomada do watchdog (2027-01-02, aviso das 02:53 -03) — estado vigente

Conferência curta concluída às 05:55 UTC (02:55 -03): **nenhum gatilho novo identificado**. Lidos ESTADO.md, ORQUESTRADOR.md e `/home/hatch/AGENTS.md`. HEAD permanece `edc7cbf`; já estavam modificados apenas ESTADO.md e `validation/android-build/README.md`, da retomada anterior. Nenhum relato/coleta novo no diretório de validação; o único arquivo posterior ao estado anterior era o patch documental `03-retomada-watchdog.patch`. Nenhuma evidência nova de ambiente de build funcional. O mount de `.git` continua `ro`, confirmado em `/proc/self/mountinfo`, sem repetir `git add`.

Esta rodada altera somente este registro. Não repetidos build, prewarm, ADB, smoke, testes concluídos ou entrega; nenhum fonte de produção/APK alterado. Conferência documental com `git diff --check` sem erros. Sem tarefa longa, watchdog próprio, cron ou subagente; sem commit por Git somente leitura e sem push. O patch 03 preserva a rodada anterior; esta nota adicional fica no checkout.

**Próxima ação permanece condicionada a relato/logs da v0.7.3 no A15, ambiente de build comprovadamente funcional ou Git gravável.** Teste físico de áudio/freeze/reset GL e validação real de MSBuild/empacotamento/assinatura continuam pendentes. Com Git gravável, incorporar o diff documental atual, incluindo esta nota; não reaplicar patches históricos nem refazer entregas.

---

# Retomada do watchdog (2027-01-02, após aviso das 02:43) — histórico

**Aguardando teste físico da v0.7.3 no Galaxy A15 ou mudança comprovada do ambiente de build.** A alteração de Content Android já foi incorporada em `edc7cbf0170930c883c350c1106521c153084e2b` (`make android prepara Content com overlays locais`), sucessor de `a1cdb2c`. O checkout estava limpo nesta retomada. Não reaplicar os patches históricos nem tentar incorporar novamente essa alteração.

Conferidos ESTADO.md, ORQUESTRADOR.md, `/home/hatch/AGENTS.md`, histórico Git, roteiro físico e resultados existentes. O briefing `.brief-sol.md` mencionado no histórico não está presente nesta retomada. Nenhum relato/coleta novo da v0.7.3 foi encontrado nos arquivos de validação. As verificações anteriores de staging (12/12) e áudio (31/31) continuam evidência histórica; não foram repetidas e não equivalem ao teste físico.

O mount atual de `.git` continua somente leitura, confirmado em `/proc/self/mountinfo`; não foi repetida a tentativa de `git add` já bloqueada. Não há evidência de resolução dos bloqueios de Release/ADB, portanto não foram repetidos build, prewarm, assinatura, smoke ou acesso ao aparelho. Nenhum fonte de produção ou APK foi alterado. Esta rodada curta atualiza somente o estado e a nota de incorporação em `validation/android-build/README.md`; `git diff --check` passou. Não iniciou tarefa longa, subagente, watchdog ou cron.

**Gatilhos para a próxima ação:**

- Relato/logs do A15 com a v0.7.3: investigar a evidência nova usando `validation/freeze4/README.md`; não presumir áudio/freeze/reset GL corrigidos. O teste físico é pendência do usuário e permanece aberto.
- Ambiente de build funcional: executar `make android CONTENT=/caminho/Content DOTNET=/caminho/dotnet` para validar avaliação MSBuild e empacotamento reais. A alteração de Makefile já está no Git; não há incorporação de produção pendente desta frente.
- Git gravável: incorporar apenas a atualização documental desta retomada. Diff preservado em `validation/android-build/artifacts/03-retomada-watchdog.patch`, já aplicado no checkout atual.

Um novo despertar do watchdog, por si só, não é evidência nova nem motivo para repetir a entrega, os testes concluídos ou os comandos ambientalmente bloqueados. Retomar por um dos gatilhos acima. As seções seguintes são histórico e suas pendências de incorporação foram superadas pelos commits atuais.

---

# Retomada v0.7.3 — entrega e build Android (2027-01-02) — histórico

**v0.7.3 entregue ao usuário**, conforme retomada: commit `a1cdb2c`, APK `/home/hatch/workspace/gnomoria-v0.7.3-arm64.apk`. HEAD confirmado em `a1cdb2c`; sem diff rastreado inicial. **Aguardando teste físico no Galaxy A15.** Os registros anteriores abaixo são históricos; não reaplicar patches de áudio nem substituir o APK entregue.

## Passo 1 — conferência e frente escolhida

Lidos ESTADO.md, ORQUESTRADOR.md e `/home/hatch/AGENTS.md`. Briefing `.brief-sol.md` preservado. Sem outro orquestrador Gnomoria identificado além do processo desta sessão. APK existente: 183.933.570 bytes; SHA-256 `fdda51f6de6d8cc35b8a2a66dcb8b4c26d504c97463301e3fb8a8a92eba7c2be`; ZIP íntegro, 146 assets Content. Hash/ZIP identificam o arquivo, sem comprovar compilação/origem ou funcionamento no A15; metadados e assinatura ainda não verificados nesta retomada.

Frente independente do aparelho: corrigir `make android`, que ignora CONTENT e empacota exclusivamente `Gnomoria/bin/Debug/net8.0/Content`. A cópia original tem 141 arquivos; o staging desktop tem 148, incluindo fontes/UI móveis e PartialTint.xnb diferente do original. Portanto é necessário manter os overlays locais, além dos dados do usuário. Sem correção especulativa de gameplay/áudio e sem repetir Release/ADB anteriormente bloqueados sem mudança ambiental. Próximo passo: preparar Content Android reproduzível, verificar sem SDK/render e atualizar roteiro para a versão entregue.

Tarefa com watchdog local limitado a uma hora, alerta após 180 s sem atualização deste arquivo; sem crontab instalado. Será encerrado e removido ao final. Commit pequeno será tentado após cada mudança concreta; se `.git` continuar EROFS, deixar diff e estado prontos conforme autorizado.

## Passo 2 — implementação aplicada

`make android` agora prepara staging próprio em `Gnomoria.Android/obj/make-content`: valida diretórios básicos da cópia original antes de limpar apenas esse staging, copia CONTENT e aplica Fonts/UI/PartialTint locais. Passa o caminho absoluto por `GnomoriaContentDir`; csproj conserva o caminho Debug histórico para builds diretos sem a propriedade. Nenhum arquivo de gameplay alterado. Próximo passo: verificar staging real, caminhos com espaços, substituição dos overlays, remoção de assets obsoletos e interrupção antes do build em Content inválido.

Tentativa de commit de progresso: `git add ESTADO.md` falhou com EROFS em `.git/index.lock`. HEAD/índice intactos; não repetir tentativas idênticas. Watchdog local ativo (sem cron).

## Passo 3 — staging conferido; validação do Makefile em andamento

`make android-content` passou com a cópia real. Comparação SHA-256: os 146 assets Content do APK v0.7.3 entregue coincidem byte a byte com o novo staging. Os únicos dois arquivos adicionais são `.DS_Store` e `Sprites/.DS_Store` da cópia original, normalmente excluídos pelo SDK. Não houve alteração do APK entregue. XML do csproj válido; avaliação efetiva de AndroidAsset pelo MSBuild e empacotamento ainda não executados.

A verificação isolada de orquestração com SDK simulado encontrou caminho do executável DOTNET sem aspas quando a pasta tem espaços. Corrigida a chamada Android; a rodada inicial falhou antes de simular o build. Será repetida a verificação, incluindo falha do SDK e Content inválido. Evidência não equivale a Release/Android real.

## Passo 4 — verificações concluídas; roteiro atualizado

`python3 validation/android-build/verify.py` passou: **12/12** verificações, incluindo staging real, overlays, caminhos com espaços, remoção de arquivos obsoletos, interrupção antes do SDK em Content inválido e preservação da entrega anterior se o SDK falhar. Chamadas SDK simuladas; nenhuma compilação/avaliação MSBuild/assinatura executada. Comparação real confirmou todos os 146 assets do APK entregues idênticos ao staging (dois extras `.DS_Store`). Script reproduzível e resultados em `validation/android-build/`.

`aapt dump badging` e ZIP conferidos: pacote `com.robotronic.gnomoria`, `0.7.3/703`, somente `arm64-v8a`; hash mantido. Assinatura não revalidada. Roteiros de áudio e freeze agora apontam para v0.7.3, com cenários de muitos trabalhos/SFX/pausa/troca e fim de música; coletor preservado. Não repetidos testes gerenciados/gameplay, Release ou ADB sem necessidade. Próximo passo: revisão final, patches separados e encerramento do watchdog; teste físico continua pendente.

## Passo 5 — encerramento e preservação

Revisão final: `git diff --check`, sintaxe Python e whitespace dos novos arquivos passaram. Nenhuma mudança adicional de produção após a rodada 12/12; não há motivo para repetir as verificações. Watchdog encerrou com exit 0; script e marcador removidos de /tmp, log preservado em `validation/android-build/results/watchdog.log`. Nenhum cron, subagente ou processo persistente desta tarefa ficou ativo.

Diff pronto no checkout, sem commit: `.git` somente leitura. Preservação dividida em `validation/android-build/artifacts/01-android-content.patch` (Makefile/csproj) e `02-estado-validacao.patch` (estado, roteiros, script, resultados e .gitignore). Base, hashes, lista de arquivos e resultado de `git apply --reverse --check` registrados em `delivery.json` no mesmo diretório. Não reaplicar no checkout atual. Briefing original preservado fora dos patches; nenhum APK foi alterado/gerado.

**Próxima ação:** em ambiente gravável incorporar a alteração em dois commits pequenos; executar Release com `make android CONTENT=/caminho/Content DOTNET=/caminho/dotnet` para confirmar avaliação/empacotamento pelo SDK. O usuário já pode testar o APK v0.7.3 entregue no A15 com `validation/freeze4/README.md`, incluindo trabalhos, SFX, fade final e pausa/retomada. Se falhar, coletar freeze.log/logcat antes de reiniciar. Correção física do áudio/freeze, assinatura e reset GL continuam sem confirmação nesta retomada.

---

# Retomada A15 — áudio (2027-01-02) — estado vigente

**Concluído no checkout: correções de áudio e validação prontas para commit/build externo.** Regressão final **31/31 passou**; base `4648ce6` teve 27 falhas/4 passes. Quatro compilações gerenciadas desktop/Android passaram após as últimas mudanças. Nenhum APK novo; teste físico no A15 pendente. Git bloqueado por EROFS; HEAD/índice não alterados. Detalhes e comandos em `validation/audio-a15/README.md` e resultados em `validation/audio-a15/results/summary.json`. As seções numeradas abaixo registram a evolução; esta abertura e o passo final prevalecem sobre resultados intermediários/histórico anterior.

## Passo 1 — evidência lida e investigação em andamento

Usuário testou v0.7.2 no Galaxy A15: primeiro crash após gerar mapa; segundo após jogar. Lidas integralmente as 369 linhas de `validation/freeze-a15-20270102.log`, ESTADO.md e ORQUESTRADOR.md. HEAD inicial `4648ce6`; checkout sem alterações rastreadas; briefing e log do aparelho não rastreados preservados.

O log contém dois crashes: às 01:57:56 `ArgumentOutOfRangeException` em `ISound.Volume <- AudioManager.UpdateSongs`; após novo processo às 01:58:01, às 02:00:39 `NullReferenceException` em `SFXEvent.Update <- Job.UpdateSFX`. Antes disso há saves síncronos de 3240/2500 ms que voltam a progredir. Sem evidência de que esses dois crashes sejam perda de contexto GL.

Confirmado no fonte: `Update` valida mSFX antes de `PlayNext`, que pode substituí-lo por null. `CreateSFX` retorna null com áudio indisponível, arquivo ausente ou erro capturado no backend. Falta verificar eventos reais, nomes de arquivos, extração e listas vazias. Fade final arma timer de 2,5 s sem atualizar mFadeTime, podendo extrapolar volume. Próximo passo: reproduções isoladas e correção de áudio, sem reintroduzir captura global de exceções.

Sem crontab instalado; watchdog próprio desta tarefa será processo local limitado a 1 hora, monitorando atualização deste arquivo e persistindo alerta após 180 s sem progresso. Será encerrado e removido ao final. Sem outro agente iniciado. Builds Release previamente bloqueados não serão repetidos sem evidência de mudança; compilações gerenciadas e regressão focada serão tentadas. Se Git continuar somente leitura, deixar diff/estado prontos para commit externo, conforme autorizado.

## Passo 2 — auditoria dos dados e do backend concluída

Leitura real do XNB com ContentManager/MonoGame, sem render/áudio: 56 eventos; todas as referências WAV existem, com capitalização correta, no conteúdo local. Nenhum Loop vazio; 52 Loops nulos. Muitos eventos são apenas Intro (incluindo oficinas), sem Loop/Shuffle: isso é válido e deve encerrar depois da Intro, não indexar Shuffle vazia. Eventos de mineração/agricultura/corte usam Shuffle não vazia. O log do aparelho não inclui nome do evento nem motivo do retorno null: não é possível afirmar se houve asset ausente na extração privada ou exceção do backend. Vamos registrar esses motivos no freeze.log, sem confundir ausência esperada com exceção fatal. Extração Android já publica arquivos por .part + rename e ocorre em background: arquivo temporariamente ausente é possível; pacote local não prova estado extraído no aparelho.

Auditoria de ISound: Dispose repetido desreferencia sfi nulo; PlayPosition sem duração usa módulo por zero; duração WAV usa Duration.Milliseconds em vez de TotalMilliseconds. No fade final, mFadeTime pode continuar zero (música sem fade inicial), tornando volume infinito; fim exato com timer zero também deixa música continuar. Correções focadas e regressão reproduzível serão preparadas. Tentativa de git add confirmou EROFS no index.lock; não serão repetidas tentativas idênticas de commit.

## Passo 3 — correções aplicadas, validação em preparo

Diff implementado: SFXEvent revalida mSFX depois da troca e encerra Intro sem continuação; Loop vazio é tratado como ausente. AudioManager corrige duração do fade final, encerra no limite exato, limpa fade antigo ao começar música e aceita fade-out imediato. ISound limita volume ao contrato MonoGame, torna Dispose idempotente e protege PlayPosition sem som/duração; engine usa TotalMilliseconds na duração WAV. Configuração de volume também normalizada.

Diagnóstico: CreateSFX registra no freeze.log estado indisponível ou caminho exato ausente (deduplicado); DisableAudio persiste exceção completa no fallback de backend já existente. LoadContent não engole mais falhas de leitura do catálogo. PlaySong, PlaySameSong e efeitos pontuais já revalidam retornos nulos; Job acessa SFXEvent, cujo Paused é protegido. Nenhuma captura global de Update/Draw foi adicionada. Pendente: regressão antes/depois com classes reais e backend simulado, compilação gerenciada desktop/Android e revisão final. Git continua bloqueado; sem APK novo.

## Passo 4 — regressão e compilação em execução

Preparadas verificações que compilam as quatro classes reais de áudio contra backend de reprodução simulado: comparação com `4648ce6`, retomada após null/cleanup, Intro/Shuffle/Loop, fades, configuração/limites de volume, Dispose e duração WAV. Catálogo é lido separadamente com MonoGame real. Iniciada `python3 validation/audio-a15/verify.py --compile` (timeouts por compilação/execução; sem render, OpenAL ou empacotamento).

Inspecionados cabeçalhos dos 64 WAVs locais: PCM 16 bits, 44,1/48 kHz, mono/estéreo; nenhum cabeçalho inválido. Isso não reproduz o decoder/backend no A15. Auditoria dos consumidores (Job, Body, Pump, Handcrank, Powersource, SteamEngine): mantêm referência ao SFXEvent, cuja existência independe do ISound interno; não há outra atribuição Play2D fora de AudioManager/ISoundEngine. Resultados finais ainda pendentes.

## Passo 5 — compilação passou; comparação antes/depois em conclusão

Compilação Roslyn otimizada de gnomorialib/Gnomoria desktop e Android: quatro saídas exit 0, logs sem erros; tamanhos/hashes em `validation/audio-a15/results/managed-compilation.json`. Sem Release/packaging/APK/ADB: bloqueios anteriores não foram repetidos.

A primeira execução da regressão na base reproduziu os dois stacks relevantes e falhas de sequência/fade/Dispose/duração; o driver parou antes da versão atual por contagem esperada errada (28 em vez de 27). Driver corrigido; comparação reiniciada sem recompilar os assemblies completos. Não houve erro de compilação ou falha nova nos fontes do jogo nessa etapa. Resultado atual e auditoria final ainda pendentes. Watchdog local segue ativo.

## Passo 6 — primeira regressão passou; ciclo de vida de vozes reaberto

Regressão inicial concluída: 27/27 passaram após correção; base teve 22 falhas/5 passes. Catálogo real: 56 eventos, 45 apenas Intro, nenhum vazio; referências WAV presentes localmente e no APK entregue. Auditoria final encontrou causa adicional demonstrável: construtores de trabalhos alocam SFX imediatamente, e Play2D(WAV, pause=true) chama Play antes de Pause. O log registra 161 trabalhos, apenas 2 em progresso. Cancel/Complete não liberam os handles de áudio (Cancel só pausa). Isso pode esgotar vozes OpenAL e acionar DisableAudio, mas o log antigo não contém a exceção nativa que confirmaria esse gatilho no aparelho.

Trabalho permanece aberto para corrigir reserva antecipada/liberação e validar novamente. Não considerar a suíte inicial como validação final. Inspeção IL do MonoGame instalado será usada para confirmar momento da reserva antes da mudança. Watchdog permanece ativo.

## Passo 7 — reserva antecipada confirmada no IL e corrigida

`results/audio-framework-il.log` confirma no MonoGame Android instalado: PlatformPlay chama ReserveSource; PlatformPause só pausa/retém; ReserveSource lança InstancePlayLimitException quando a coleção acaba; PlatformStop libera a fonte. Corrigido SFXEvent para iniciar apenas no primeiro Paused=false, liberar em pausa/Stop e recriar ao retomar. Update mantém estado desejado separado do handle, revalida null e não ressuscita evento parado. Job.Complete para o efeito; Body para sangramento antes de descartar referência. Buffer de decoder float[48000] agora só é alocado para streaming OGG, não para cada WAV de trabalho.

A expansão altera a premissa de testes que pressupunham criação no construtor: regressão ajustada para despausar explicitamente, sem remover os casos de null/fade. Acrescentados casos de 161 eventos enfileirados/2 ativos, pausa+cleanup+retomada, 400 ciclos e buffer WAV. Compilação gerenciada e regressão serão repetidas após esta mudança material. Não alterar a entrega/APK antigo. A correlação com esgotamento no A15 ainda depende do novo diagnóstico, mas o consumo antecipado e sua exceção são demonstráveis.

## Passo 8 — validação final ampliada em execução

Nova rodada `verify.py --compile` iniciada após corrigir ciclo de vozes, Job.Complete e Body. Suíte final tem 31 casos; inclui limite simulado de 32 vozes (não medição do A15), 161 eventos e 400 ciclos, mantendo testes anteriores. A passagem intermediária com criação tardia exigiu atualizar os testes para despausar antes de ler o handle; a suíte ajustada de 27 casos passou. Nenhuma falha de teste intermediária foi escondida: resultados correntes serão sobrescritos apenas pela execução final completa.

Comportamento intencional: Paused=true em SFXEvent libera o handle; Paused=false reinicia a sequência. O estado desejado de pausa é separado do handle para não recriar/retentar um evento parado. Eventos ativos podem tentar de novo após falta temporária de arquivo; diagnóstico é deduplicado. O adaptador ISound e Play2D mantêm seu contrato de reprodução anterior; mudança de ciclo fica no SFXEvent/consumidores. Risco funcional a conferir no A15: reinício audível da Intro depois de pausar/retomar, em vez de continuar do mesmo ponto.

## Passo 9 — resultado final

`python3 validation/audio-a15/verify.py --compile` terminou exit 0: assemblies otimizados de gnomorialib/Gnomoria desktop e Android compilados sem erros; hashes de fontes/saídas em managed-compilation.json. Suíte final **31 passes/zero falhas**; mesma suíte na base **27 falhas/4 passes**, incluindo NRE após troca de handle, erro de volume, listas vazias e esgotamento simulado. Limite de 32 vozes é do simulador; 400 ciclos não são gameplay/stress físico. Catálogo real contém 56 eventos (45 apenas Intro), zero eventos vazios e zero WAVs referenciados ausentes tanto no conteúdo local quanto no ZIP do APK entregue.

Arquivos de produção alterados: AudioManager, SFXEvent, Job, Body, ISound e ISoundEngine. Corrigidos null após PlayNext, fim de Intro sem Shuffle, reserva de vozes por trabalhos em espera, retenção ao pausar/concluir/fim de sangramento, fade final/duração antiga, limite de volume, Dispose repetido, duração WAV e buffer de decoder desnecessário em WAV. Fallback opcional de backend já existente agora registra exceção completa; Update/Draw continuam propagando falhas. O motivo preciso do null do A15 não pode ser recuperado retroativamente; estado/arquivo/exceção serão persistidos no próximo diagnóstico. O consumo antecipado de vozes e seu caminho até InstancePlayLimitException foram confirmados no IL instalado, sem comprovar que foram o gatilho exato daquele processo.

`git diff --check` passou. Não repetidos Release/ADB já bloqueados sem mudança ambiental. Sem assinatura, instalação, save/load integrado, OpenAL/render real ou confirmação de correção no A15. Nenhum APK existente foi modificado. Comportamento a conferir no aparelho: SFX reinicia a sequência ao retomar de pausa. Próxima ação externa: incorporar diff em commits pequenos, compilar/identificar APK novo e repetir geração de mapa, trabalhos e fim/troca de música; coletar freeze.log se falhar.

A tentativa única de git add nesta tarefa falhou com `.git/index.lock: Read-only file system`; não há commits desta tarefa. Serão deixados patches separados de fontes e documentação/testes no diretório ignorado `validation/audio-a15/artifacts/`, além do diff já aplicado. Não reaplicar no checkout atual. Log original do aparelho e `.brief-sol.md` permanecem como recebidos. Watchdog local encerrado (processo exit 0); script e marcador de parada removidos de /tmp. Registro preservado em results/watchdog.log. Nenhum cron/agente/processo desta tarefa ficou ativo.

## Passo 10 — preservação final concluída

Patches separados em `validation/audio-a15/artifacts/01-audio-fix.patch` (seis fontes de produção) e `02-validation.patch` (estado, validação e .gitignore), com hashes/metadados em `delivery.json`. Ambos passaram `git apply --reverse --check` no checkout atual, comprovando correspondência com o diff já aplicado; isso não é execução do jogo. Logs/dados originais do aparelho não foram reescritos. Verificação final de whitespace passou. Nenhuma outra execução/build/commit ou watchdog pendente nesta tarefa.

---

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

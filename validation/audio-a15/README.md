# Crashes de áudio do A15 — 2027-01-02

Evidência original: [freeze-a15-20270102.log](../freeze-a15-20270102.log), lido integralmente (369 linhas).

- 01:57:56: `ArgumentOutOfRangeException` em `SoundEffectInstance.Volume <- ISound.Volume <- AudioManager.UpdateSongs`.
- Novo processo às 01:58:01; 02:00:39: `NullReferenceException` em `SFXEvent.Update <- Job.UpdateSFX`.
- Saves de 3240/2500 ms provocam alertas de UI, mas o jogo volta a progredir depois deles. São uma questão de latência separada.

`SFXEvent.Update` verificava o handle antes de `PlayNext`, que podia substituí-lo por null. Agora verifica também depois. Eventos apenas com Intro terminam sem sortear uma Shuffle vazia. Não foi adicionada captura de exceção em Update/Draw.

O ciclo de vida dos efeitos também retinha vozes: cada trabalho enfileirado criava um som e chamava Play/Pause no construtor, mesmo sem estar em progresso. O log tem 161 trabalhos e dois em progresso. O IL do MonoGame Android instalado confirma que Play reserva fonte OpenAL, Pause a retém, Stop libera e ReserveSource lança InstancePlayLimitException quando acabam as fontes (`results/audio-framework-il.log`). Agora o efeito só cria som ao receber Paused=false; pausa/cancelamento libera a voz e retomar reinicia a sequência. Complete de Job e fim do sangramento param o efeito antes de descartá-lo. WAVs também deixam de alocar o buffer de streaming de 192 KB reservado a OGG. Esse mecanismo de esgotamento foi demonstrado; o log antigo não registra a exceção que provaria que foi o gatilho daquele null no aparelho.

O fade automático final armava 2,5 segundos sem inicializar a duração usada na divisão. Uma música iniciada sem fade deixava essa duração em zero, gerando volume infinito. A duração agora acompanha o timer; troca de música limpa o fade anterior, e o limite exato encerra a música. O adaptador ISound normaliza volume para o contrato finito [0, 1] do MonoGame. A auditoria também corrigiu Dispose repetido e duração WAV truncada a milissegundos dentro do segundo.

CreateSFX pode retornar null porque o backend está inicializando/desativado, o arquivo não existe, ou uma exceção aciona o fallback de áudio opcional já existente. O novo diagnóstico persiste estado/caminho ou exceção completa no freeze.log; avisos de estado/arquivo são deduplicados. Falhas de carregamento do catálogo passam a propagar.

Os WAVs referenciados existem no conteúdo local. O script também confere seus nomes no APK v0.7.2 entregue, quando disponível no diretório pai. Os eventos são carregados com ContentManager real, sem dispositivo gráfico. Eventos apenas com Intro são válidos. Cabeçalhos locais dos WAVs também foram inspecionados: PCM 16 bits, mono/estéreo, 44,1/48 kHz. Nada disso demonstra o estado dos arquivos extraídos no A15 nem identifica qual motivo causou aquele retorno null: o log antigo não contém essa informação. A extração Android ocorre em background e publica cada arquivo por rename de `.part`; um arquivo pode ainda não existir durante a extração.

## Reproduzir a validação

```sh
python3 validation/audio-a15/verify.py --compile
```

Usa apenas SDKs/pacotes já instalados. `--compile` compila os assemblies gerenciados completos desktop e Android via Roslyn, com otimização; não executa MSBuild, AOT, linking, assinatura ou empacotamento. Sem essa opção, executa a regressão e a auditoria do conteúdo.

A regressão compila AudioManager, SFXEvent, ISound e ISoundEngine reais contra substitutos de reprodução/decodificação, primeiro da base `4648ce6`, depois do checkout atual. Os arquivos de um byte usados nos testes só exercitam existência de arquivo; nenhum áudio é reproduzido. Os casos cobrem troca para null em câmera visível/oculta, backend indisponível, fim de Intro, Shuffle/Loop, limpeza do engine, propagação de erro de catálogo, diagnósticos e arquivo que aparece depois, fades com durações diferentes, volume, Dispose e duração WAV. O backend simulado limita 32 vozes e retém vozes pausadas, como o mecanismo observado no IL; casos adicionais criam 161 eventos com dois ativos e exercitam 400 ciclos de pausa/cleanup/retomada. O limite simulado não é uma medição do limite do A15.

Saídas pequenas em `results/`; assemblies/logs brutos de compilação em `artifacts/` ignorado. Timeouts: 180 s por compilação, 45 s por execução, 15 s por consulta à base Git. Resultado final: 31/31 casos passaram; a base falhou em 27/31. Compilações gerenciadas completas desktop/Android passaram. Detalhes em `results/summary.json` e `results/managed-compilation.json`; testes simulados não comprovam OpenAL/Android real.

## Continuação fora do sandbox

As correções já foram incorporadas em `a1cdb2c` e v0.7.3 foi entregue ao usuário
em `/home/hatch/workspace/gnomoria-v0.7.3-arm64.apk`, conforme retomada.
Identidade conferida: `com.robotronic.gnomoria`, `0.7.3/703`, somente arm64,
ZIP íntegro; SHA-256
`fdda51f6de6d8cc35b8a2a66dcb8b4c26d504c97463301e3fb8a8a92eba7c2be`.
Relatório em [delivered-apk.json](../android-build/results/delivered-apk.json).
Não reaplicar patches de rodadas anteriores. O teste físico no A15 continua
pendente; os resultados 31/31 acima pertencem à validação gerenciada anterior.

Usar o APK v0.7.3 entregue. No A15, repetir geração do mapa, trabalhos de mineração/agricultura/corte/oficinas e troca/fim de música; pausar/retomar durante trabalho e testar também volume zero. Observar que SFX reinicia a sequência ao retomar. Se falhar, preservar freeze.log antes de reiniciar e usar o coletor de [freeze4](../freeze4/README.md). As novas linhas `[audio]` devem identificar o arquivo/estado/exceção que antes faltavam. Uma validação física continua necessária.

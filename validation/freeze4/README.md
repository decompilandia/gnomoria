# Validação no Galaxy A15

v0.7.3 foi entregue ao usuário: `/home/hatch/workspace/gnomoria-v0.7.3-arm64.apk`,
commit informado `a1cdb2c`. O APK foi conferido nesta VM: pacote
`com.robotronic.gnomoria`, versão `0.7.3/703`, ABI `arm64-v8a` e arquivo ZIP
íntegro. Relatório atual em [delivered-apk.json](../android-build/results/delivered-apk.json);
`results/delivered-apk/` preserva a conferência histórica da v0.7.2.
Ainda falta executar os testes abaixo no Galaxy A15. Coletar dados de versões
anteriores ajuda a investigar o relato original, mas não valida a correção 0.7.3.
O roteiro é manual; o coletor apenas registra evidência, sem aprovar testes.

## Preparação

1. Usar o APK v0.7.3 já entregue. SHA-256:
   `fdda51f6de6d8cc35b8a2a66dcb8b4c26d504c97463301e3fb8a8a92eba7c2be`.
   Caso seja necessário recompilar, em ambiente funcional com .NET 8,
   workload Android, JDK 17 e dependências do projeto, executar
   `make android CONTENT=/caminho/Content DOTNET=/caminho/dotnet`.
   O target prepara assets próprios com os overlays móveis e só copia o APK
   após sucesso do build. Detalhes em [android-build](../android-build/README.md).
   Os bloqueios
   anteriores desta VM continuam documentados em `results/release-builds.json`.
2. Se ainda não instalado, preservar os saves e instalar o APK entregue
   com o fluxo habitual de atualização, mantendo os dados do app. Não usar
   os APKs antigos de `bin/Release` como entrega nova.
3. Com depuração USB autorizada, conferir o serial com `adb devices -l`.
   Executar a coleta abaixo uma vez com o jogo funcionando para obter referência.
   Conferir `versionName=0.7.3` e `versionCode=703` no `package.txt` coletado.

## Coleta no incidente

Executar na raiz do repositório, com Python 3 e Android platform-tools:

```sh
python3 validation/freeze4/collect_device.py \
  --serial SERIAL_DO_A15 \
  --out validation/freeze4/artifacts/a15-incidente-001
```

Se `adb` não estiver no PATH, definir `ANDROID_HOME` ou passar
`--adb /caminho/android-sdk/platform-tools/adb`. Cada execução exige um
diretório novo. `--timeout 15` limita cada comando individualmente.

Coletar durante o congelamento, antes de fechar/reabrir o jogo. O coletor
prioriza o espelho externo de `freeze.log`, tenta a cópia privada via `run-as`
se necessário, e depois captura logcat, informações do app/aparelho, último
ANR, histórico de encerramentos, memória, gráficos, SurfaceFlinger e screenshot.
Em APK Release, `run-as` normalmente é negado; o espelho externo é o caminho
principal. Restrições do Android também podem impedir dumps ou a leitura
externa; os erros ficam registrados. Nenhuma tentativa usa root ou altera
permissões do aparelho.

`report.json` é atualizado após cada comando com saídas, erros, exit e timeout.
Exit 0 significa coleta completa; exit 2 significa indisponível/parcial;
interrupção retorna 130 e preserva os arquivos já gravados. Nenhum desses
resultados comprova que a correção resolveu o freeze. Se o app já encerrou,
`pidof` pode falhar e o restante da coleta ainda é útil. Saídas binárias e
stderr ficam separados. Logs do aparelho permanecem em `artifacts/`, ignorado
pelo Git; podem conter dados de outros apps.

O coletor não limpa logcat, reinstala, reinicia ou encerra o app. Acrescentar
um `observacoes.md` no diretório do incidente com horário/fuso, versão
instalada, ação imediatamente anterior, tempo desde a abertura, estado do
áudio, se toques respondem e se o Android exibiu ANR. Se o aparelho se recuperar,
fazer outra coleta em diretório novo para capturar a operação lenta que retornou.

## Roteiro de teste manual

Registrar resultado e duração de cada item, com coleta antes/depois:

| Cenário | Evidência esperada |
| --- | --- |
| Abrir o app e carregar uma colônia existente | Mundo, HUD, textos e sprites visíveis; câmera e seleção respondem |
| Jogar por pelo menos 30 min com áudio | Evolução da simulação, comandos e música; coletar se surgir pausa prolongada |
| Gerar mapa e executar trabalhos de mineração/agricultura/corte/oficinas | SFX reproduz durante trabalho; observar muitos trabalhos enfileirados e poucos ativos |
| Pausar/retomar durante trabalho, testar volume zero e troca/fim de música | Sem encerramento por null/volume; SFX reinicia a sequência ao retomar |
| Salvar, sair pelo fluxo do jogo e recarregar | Mesma colônia recuperada; comparar construções e progresso com a referência |
| Alternar para outro app e voltar 20 vezes | UI e mundo voltam a desenhar; intercalar pausas curtas e de 30 s |
| Bloquear/desbloquear a tela 10 vezes | Retorno interativo, sem atlas/textos pretos; áudio coerente com pausa |
| Rotacionar o aparelho nas orientações aceitas | Layout e toques corretos; registrar se a orientação está bloqueada |
| Após uma recriação real da Surface/contexto | Correlacionar eventos de Surface e `graphics resetting/reset` com imagem e interação |

Pausa/retomada ou rotação não garantem perda de contexto GL. Se não aparecerem
eventos reais de reset, marcar a recuperação de contexto como **não exercitada**.
O heartbeat `endDraws` mede retorno de `EndDraw`, não pixels apresentados por EGL.
`STALL UI`, `STALL Update`, `STALL EndDraw`, exceções e transições de Surface
ajudam a localizar a falha; correlacionar sempre com imagem, logcat e horário.
Reprodução do defeito, correção confirmada e coleta completa são resultados distintos.

## Verificação local do coletor

```sh
python3 -m unittest discover -s validation/freeze4 -p 'test_*.py' -v
```

Os testes usam um ADB simulado para exercitar falhas e preservação de dados.
Eles não representam testes no Android.

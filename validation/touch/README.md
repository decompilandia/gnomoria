# Gameplay touch Android — 2027-01-02

Atualização incremental sobre v0.8.0: [pan + pinch simultâneos](../pan-pinch/README.md).
O usuário aprovou a v0.8.0; as ressalvas de teste abaixo descrevem a rodada original.

Base: `edc7cbf`. Novo relato do usuário: v0.7.3 está estável e simulação funciona;
esta rodada trata de interação touch. Os fontes estão alterados no checkout.
`.git` está montado somente leitura; nenhum APK foi gerado nesta rodada.

## Comportamento implementado

- Ferramenta de área: tocar/arrastar → soltar para revisar → **Confirm**.
  Uma tile também funciona. Retângulo isométrico persistente, dimensões e número
  de tiles elegíveis; reverter o arrasto encolhe corretamente a área.
- Construção: categoria → construção/materiais em página móvel → **Position on
  map** → arrastar fantasma → **Rotate**, se aplicável → **Confirm** ou **Cancel**.
  Local inválido desabilita Confirm; oficina exige footprint inteiro válido.
  Confirm usa os construtores de Job e JobBoard existentes.
- Tap de inspeção busca personagens visíveis em raio de 28 unidades lógicas,
  antes da tile. Nome/realce imediato e ficha após 350 ms; outro tap próximo
  nesse intervalo alterna personagens. Pan/pinch não abrem ficha.
- Stockpile/farm/grove/pasture/salas/áreas militares compartilham o fluxo de área;
  configurações principais abrem em página móvel. A tile permite reabrir
  **Zone settings**. Farm tem cultura, stockpile tem filtros por item, grove tem
  árvore/ações, pasto tem animal/alimento, militares têm esquadrão/turnos/loop.
- Pan com um dedo continua disponível sem ferramenta, com margem para jitter.
  Dois dedos aplicam pan/pinch contínuos e simultâneos com ferramenta. O gesto
  congela o drag vivo para revisão; nunca confirma implicitamente. Chrome/páginas não iniciam seleções no mapa.
  Trocar nível limpa a prévia e mantém a ferramenta.

## Causa corrigida

`CreateComponentSelector` criava `BuildConstructionUI`; `ShowWindow` Android
encaminhava para `HandleWindow` (sem apresentar conteúdo), fechava a janela e
`BuildUIClosing` cancelava a ferramenta. Agora o Android abre
`ConstructionPickerPage` antes de instanciar a janela desktop.

Também corrigidos o seletor móvel que não era desenhado sobre páginas e a
closure do índice de opção que capturava o contador final do loop.

## Verificação reproduzível

```sh
python3 validation/touch/verify.py
python3 validation/freeze3/compile.py
python3 validation/touch/render_probe.py
```

O primeiro compila **todos os fontes de gameplay Android** contra MonoGame
desktop, usando somente constantes de display/eventos de Activity simulados.
Cria fixtures em memória com catálogos XNB reais e executa
TileSelectionManager/Map/JobBoard/MouseHelper/estado de páginas reais. Não há
render, áudio nativo, aparelho, MSBuild, empacotamento ou APK. Os passos de
escolha chamam a mesma transição usada pelo botão Position on map; a composição
visual da página não é exercitada pelo harness. `--reuse` só serve para ajustar
fixtures sem recompilar o jogo; executar sem essa opção após mudar produção.

Última regressão: **55/55 passaram**, incluindo pan+pinch simultâneos. Resultados em
`results/summary.json` e `results/regression.log`. As compilações
Roslyn reais para desktop e Android usam `validation/freeze3/compile.py`; elas
validam C# e referências de plataforma, sem equivaler a um build Release.
Rodada pan+pinch: **4/4 assemblies passaram**; hashes atuais em
[`managed-compilation.json`](../pan-pinch/results/managed-compilation.json).
O arquivo local `results/managed-compilation.json` é histórico da rodada touch.

O probe de render falha nesta VM por falta de EGL Linux x64. Roteiro e lista de
capturas exigidas em [`design/screenshots/touch/README.md`](../../design/screenshots/touch/README.md).
**Revisão visual, toques físicos e estabilidade em gameplay do novo diff ainda
precisam ser validados.** A confirmação de estabilidade da v0.7.3 se refere ao
APK anterior, não automaticamente a estes fontes.

## Incorporação externa

O diff já está aplicado. Não reaplicar patches em cima deste checkout.
Preservar alterações documentais anteriores em `validation/android-build/README.md`
e o briefing local `.brief-sol.md`. Não renomear APK antigo como nova entrega.

Em ambiente com Git gravável, incorporar em commits pequenos:

1. Seleção/gestos/páginas móveis de construção e configurações de zona.
2. Regressão, roteiro/capturas e estado.

Depois executar o build Android com Content do usuário e overlays existentes:

```sh
make android CONTENT=/caminho/Content DOTNET=/caminho/dotnet
```

Concluir a matriz de capturas e o teste físico antes de considerar os critérios
de aceitação encerrados. Esta rodada não muda versão/manifesto nem os fontes de
áudio, simulação ou diagnóstico de freeze.

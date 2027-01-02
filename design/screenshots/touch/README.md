# Capturas dos fluxos touch — pendentes de renderização

**Ainda não existem capturas novas destes fontes.** As PNGs no diretório pai
pertencem à interface anterior. Não servem como evidência das alterações atuais.

O probe SDL offscreen desta rodada falhou antes de criar janela/contexto:
`Could not load EGL library`. Evidência em
[`render-probe.json`](../../../validation/touch/results/render-probe.json).
Não foram produzidas imagens simuladas nem reaproveitadas imagens antigas como
se fossem capturas novas. A revisão visual solicitada antes da instalação segue
pendente em ambiente com render funcional.

Em um aparelho/emulador de validação com o novo build, preparar manualmente cada
fluxo e capturar usando o script abaixo. Ele somente lê a tela, verifica o PNG e
salva a imagem e os metadados neste diretório; não instala/inicia o app nem altera
saves. Não sobrescreve capturas anteriores.

```sh
python3 validation/touch/capture.py --serial SERIAL \
  --name workshop-preview \
  --note 'Workshop escolhido, materiais definidos, fantasma visível e Confirm habilitado'
```

| Nome sugerido | Tela/fluxo que a imagem deve mostrar |
|---|---|
| fell-drag | Dedo arrastando corte de árvores; retângulo, dimensões e contagem |
| fell-review | Área solta, ainda sem ordens; Confirm e Cancel |
| mine-drag | Mineração com área/contagem |
| character-selected | Gnomo selecionado por toque próximo do sprite |
| character-overlap | Toques rápidos alternando gnomos próximos; nome/realce |
| workshop-picker | Lista móvel de oficinas |
| workshop-materials | Materiais por oficina e estoque disponível |
| material-picker | Seletor de material sobre a página, sem clique na página abaixo |
| workshop-preview | Fantasma acompanhando posicionamento; Rotate/Confirm/Cancel |
| workshop-blocked | Local inválido; contorno vermelho e Confirm desabilitado |
| workshop-created | Ordem criada no mapa após Confirm |
| furniture-preview | Mobília com fantasma/rotação |
| storage-preview | Containers selecionados sobre stockpile |
| mechanism-preview | Mecanismo com fantasma/rotação |
| build-wall-area | Construção por área com dimensões/contagem |
| stockpile-drag | Área de stockpile antes de confirmar |
| stockpile-settings | Filtros móveis e prioridade do stockpile criado |
| farm-drag | Área de farm antes de confirmar |
| farm-settings | Cultura/estoque/prioridade/suspensão da farm criada |
| underground-farm | Farm subterrânea com cultura compatível |
| grove-settings | Bosque: árvore, plantar, clippings, fruto, corte |
| pasture-settings | Pasto: animal, limites por sexo e alimento |
| room-settings | Sala/quarto: área e opções móveis |
| guard-settings | Área militar: atribuição por turno |
| patrol-settings | Rota: waypoints confirmados, turnos e loop |
| deconstruct-review | Demolição com retângulo antes da confirmação |
| remove-designation | Remoção de designação antes da confirmação |

Além das imagens, exercitar pan/pinch com e sem ferramenta, pinch no meio do
drag, troca de nível, retorno do background, salvar/carregar e 10 minutos de jogo.
O harness gerenciado valida lógica, sem substituir essa verificação física.

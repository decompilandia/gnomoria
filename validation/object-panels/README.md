# Oficinas e objetos prontos — 2027-01-02

Base `3a53825`, incremental sobre pan+pinch já presente no checkout. Não
reaplicar patches sobre os arquivos atuais. Sem APK/versão novos nesta tarefa.

Tocar uma oficina pronta abre produção; quando há objetos sobrepostos, a ação
“Production queue” vem primeiro no painel do tile. Se um gnomo recebe o toque,
a ficha dele também oferece produção da oficina onde está. Todas as partes do
footprint resolvem a mesma oficina. Paredes/pisos/axles embutidos e objetos
soltos são consultados e deduplicados.

“Add production order” aparece antes da fila e das configurações. Receita abre
formulário com componentes, materiais permitidos, estoque, lotes e saída total.
Somente “Add to production queue” cria as ordens, anexadas ao fim com uma lista
independente de materiais por lote. Não interrompe trabalho em andamento. Os
lotes respeitam `CraftableItem.Quantity`; 3 lotes de 2 itens = 6 itens. O limite
por inclusão é 100 lotes. Ingredientes ausentes podem esperar na fila; materiais
proibidos não entram no seletor e não são ocultados por wildcard “Any”.

A fila tem detalhes, repetição, geração de ingredientes, prioridade e remoção.
Mostra falta de material/acesso, espaço de saída, suspensão e requisito de
habilidade. “Run production” retorna ao mapa e despausa explicitamente;
“Return to map” e Voltar preservam a pausa anterior. Configurações incluem
trabalhador, prioridade, suspensão e aceitação de ordens automáticas.

Containers construídos/soltos e cochos mostram conteúdos navegáveis. Mecanismos
mostram potência/estado e controles existentes de alavanca/placa, manivela e
motor; sino oferece sinal/cancelamento. As ações criam os mesmos Jobs do desktop.
Construções comuns e armadilhas têm ficha móvel. Overrides de detalhes, inclusive
Prospector, encaminham antes de criar controles desktop suprimidos no Android.

Corrigido também o armazenamento de rolagem das páginas: criação, reset e
remoção agora usam a mesma chave `page:<id>` usada pelo desenho e pelos gestos.
Selecionar receita após rolar uma lista longa abre o topo do formulário.

## Verificação reproduzível

```sh
python3 validation/object-panels/verify.py
python3 validation/touch/verify.py
python3 validation/freeze3/compile.py
```

A suíte específica reutiliza a fixture de mapa/catálogo da suíte touch. Compila
fontes Android reais com MonoGame desktop e substitui **somente primitivas GPU**
do MobileCanvas por gravação de texto. Layout, dimensões, clipping, hit testing,
páginas, callbacks, seleção, StockManager, Workshop, JobBoard e CraftItemJob são
os de produção. A fixture inicializa Character/Body/skills, navegabilidade e
posiciona ingredientes na área de trabalho. Claim, progresso, consumo lógico,
produção e remoção da fila são reais. Isso não executa a IA autônoma nem o
caminho do gnomo pelo mapa; não prova pixels/render/Android físico.

Resultados desta tarefa em `results/summary.json`, `results/regression.log`,
`results/touch-summary.json`, `results/touch-regression.log` e
`results/managed-compilation.json`. O relatório do observador é somente auditoria
estática e não conta como teste. `artifacts/` contém temporários/assemblies/patches
locais, ignorados pelo Git. `--reuse` serve apenas quando **nenhum fonte de
produção mudou**; recompilar após qualquer mudança no jogo.

## Aceitação no A15 (ainda pendente)

Usar APK novo com este diff **e o pan+pinch preexistente**. Entregar o aparelho
sem explicar o fluxo e observar se a pessoa consegue, por conta própria, abrir
uma oficina pronta, escolher produto/material/quantidade, adicionar à fila e
iniciar produção. Confirmar visualmente o gnomo buscar ingredientes, trabalhar,
produzir o total e retirar ordens concluídas. Esta observação sem instrução é o
critério final de descoberta; os testes automáticos não a substituem.

Cobertura complementar para quem valida:

1. Oficina sem gnomo e com trabalhador sobre ela; tocar todas as partes, em
   diferentes rotações/zoom, com piso construído e itens sobrepostos.
2. Lista longa: rolar receitas, selecionar uma, trocar material, aumentar lotes,
   conferir saída/estoque, adicionar; voltar e reabrir sem rolagem residual.
3. Adicionar enquanto outro pedido está em execução; trabalho continua e a
   ordem nova fica no fim. Cancelar/repetir/priorizar pela ficha do pedido.
4. Sem material, sem acesso, sem habilidade, saída cheia e oficina suspensa:
   mensagem visível; resolver condição e confirmar execução. Testar jogo
   previamente pausado e “Run production”.
5. Abrir conteúdo de caixa/barril/cocho, item contido, alavanca/placa,
   manivela/motor/sino; confirmar Jobs e atualização após retorno ao mapa.
6. Repetir roteiro `validation/pan-pinch/README.md`: pan+pinch simultâneo,
   supressão residual, tap gnomo/ciclo, prévia de designação/construção,
   materiais/rotação e confirmação explícita. Gestos em páginas não afetam mapa.
7. Salvar/carregar fila com múltiplos lotes/materiais e retomar produção.

Release/APK/render/ADB permanecem externos devido aos bloqueios documentados
no ESTADO.md; sem novas tentativas idênticas nesta VM. Não há mudanças de áudio,
formato de save, simulação de produção, versão/manifesto, ou reaplicação de touch.

## Incorporação

Git principal está montado somente leitura. O diff no checkout é a entrega.
Unidades pequenas sugeridas (pan+pinch em commits próprios, já documentados):

1. Entrada mobile e fluxo de produção: MobileUI, MobilePages,
   WorkshopProductionPage, ObjectPage e rotas Android dos objetos.
2. Regressões, resultados, `.gitignore` e ESTADO.md.

Patches em `artifacts/` são cópias para revisão/incorporação externa; não aplicar
sobre este checkout. `delivery.json` registra base e hashes. O briefing local e
a coordenação temporária ficam fora da entrega. Usuário compila, commita e
entrega APK externamente com pan+pinch junto.

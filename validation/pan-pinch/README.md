# Pan + pinch simultâneos — 2027-01-02

Base: `3a53825` (v0.8.0 aprovada pelo usuário). Mudança incremental aplicada no
checkout; nenhum APK gerado. Versão/manifesto mantidos para entrega externa.

Dois dedos no mapa aplicam, no mesmo frame, translação do centro e razão das
distâncias. O ponto do mundo sob o centro anterior segue o centro atual, com
zoom contínuo entre 1 e 4. Distância constante mantém o zoom. Coordenadas e
deltas usam pixels fracionários do backbuffer; pan funciona nas quatro direções.
Troca do par de IDs estabelece nova referência; dedo restante não vira tap.

Entrar em navegação congela o último retângulo/posição da construção em
coordenadas do mundo, preservando ferramenta e materiais. Soltar não confirma
ordens. Depois, **Confirm** confirma a prévia; um novo arrasto a substitui.
O zoom fracionário permanece ao soltar e ao carregar save, sem mudar o formato.
Os limites de posição do mapa continuam valendo; na borda, têm precedência sobre
a âncora do gesto.

## Verificação

```sh
python3 validation/touch/verify.py
python3 validation/freeze3/compile.py
```

A suíte touch usa `TouchCollection`/`TouchLocation` reais e chama os métodos de
produção MouseHelper, Camera e TileSelectionManager. As únicas simulações de
plataforma são display/Activity e o GraphicsDevice sem render, conforme a rodada
touch anterior. Os testes verificam posições transformadas do mesmo ponto do
mundo, além do estado da seleção e Jobs reais. A transformação combinada é
verificada em 80 frames de aproximação/afastamento e ida/volta do centro.

Cobre pan positivo/negativo, pinch pequeno, pan+pinch, âncora fora do centro,
ângulo/ordem dos dedos, limites/reversão, subpixel/display, repouso/saída/save,
substituição/terceiro dedo, dedos coincidentes, toque novo imediatamente após
release simultâneo/sequencial ou desaparecimento do par, entrada a partir do pan de um
dedo, prévia viva/congelada, construção com materiais e tap gnomo após gesto.
Preserva a cobertura anterior de construção, áreas e designações.

Resultados desta rodada: [regressão](results/regression.log),
[resumo](results/summary.json),
[compilação gerenciada](results/managed-compilation.json).
A compilação usa referências reais desktop e Android e valida quatro assemblies;
não executa empacotamento, assinatura, renderização nem Android físico.

## Aceitação física e incorporação

No APK novo, repetir com e sem ferramenta selecionada:

1. Arrastar dois dedos juntos para direita/esquerda/cima/baixo: mapa acompanha,
   zoom constante. Fazer movimentos pequenos e lentos.
2. Afastar/aproximar mantendo o centro fora do centro da tela: tile sob os dedos
   fica ancorada. Não há degraus; testar também zoom mínimo/máximo e reversão.
3. Mover o centro enquanto afasta/aproxima, inclusive na diagonal e mudando o
   ângulo. Verificar fluidez no A15 e limite de posição do mapa.
4. Entrar com segundo dedo durante pan, designação e posicionamento de
   construção; levantar primeiro um e depois o outro, alternando a ordem.
   Nenhum salto/tap/ficha/ordem automática; prévia e materiais preservados.
5. Após soltar todos, confirmar/cancelar ou iniciar novo arrasto. Repetir pan
   de um dedo, drag de designação, tap gnomo e construção com rotação/materiais.
6. Salvar/carregar com zoom intermediário e testar chrome/páginas: não movem
   mapa nem iniciam gesto.

Teste no A15/render permanece pendente. Bloqueios de Release/render/Git já
comprovados no ESTADO.md; não repetidos sem mudança de ambiente. `.git` montado
somente leitura: diff pronto para commits externos pequenos:

1. MouseHelper + Camera + TileSelectionManager: navegação contínua e prévia.
2. Regressões, documentação, resultados e ESTADO.md.

Patches locais em `artifacts/` são cópias do diff já aplicado; não reaplicar no
checkout atual. Notas documentais anteriores e `.brief-sol.md` preservados.
O usuário compila/commita/entrega o APK em ambiente autorizado.

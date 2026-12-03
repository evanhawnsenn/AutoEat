# AutoEat â€” Quick Manual / Manual RÃ¡pido

## English

AutoEat automatically consumes compatible food from the engineer's personal inventory.

- **Automatic eating**: enables or disables automatic consumption.
- **Eat below**: hunger percentage at which AutoEat tries to eat.
- **Warn when no food**: enables the no-food warning.
- **Warn below**: hunger percentage used by the warning.
- **Food priority**: controls the order in which foods are selected.
- **UP / DOWN**: moves one food item in the priority order.
- **Mouse wheel**: scrolls the food list continuously.
- **Vertical indicator**: shows the current position in the food list.
- **Ctrl + Alt + U**: quick toggle for automatic eating.

The active implementation is the Pulsar plugin. Start Space Engineers through Pulsar and do not enable the retired offline `AutoEat` world mod at the same time.

## PortuguÃªs

O AutoEat consome automaticamente alimentos compatÃ­veis do inventÃ¡rio pessoal do engenheiro.

- **Consumo automÃ¡tico**: ativa ou desativa o consumo automÃ¡tico.
- **Comer abaixo de**: porcentagem de fome em que o AutoEat tenta comer.
- **Avisar sem comida**: ativa o aviso quando nÃ£o hÃ¡ comida.
- **Avisar abaixo de**: porcentagem usada para o aviso.
- **Prioridade de comida**: define a ordem de seleÃ§Ã£o dos alimentos.
- **SUBIR / DESCER**: move um alimento na ordem de prioridade.
- **Bolinha do mouse**: percorre continuamente a lista de comidas.
- **Indicador vertical**: mostra a posiÃ§Ã£o atual na lista.
- **Ctrl + Alt + U**: atalho para ativar ou desativar o consumo automÃ¡tico.

A implementaÃ§Ã£o ativa Ã© o plugin do Pulsar. Inicie o Space Engineers pelo Pulsar e nÃ£o ative simultaneamente o antigo mod offline `AutoEat`.

## Tested changes / AlteraÃ§Ãµes testadas

- Continuous food-list scrolling with the mouse wheel / rolagem contÃ­nua com a bolinha do mouse.
- Vertical position indicator kept inside the list area / indicador vertical limitado Ã  Ã¡rea da lista.
- Separate, compact control buttons / botÃµes compactos e separados.
- Priority ordering for all detected foods / ordenaÃ§Ã£o de todos os alimentos detectados.
- Automatic eating and configurable thresholds / consumo automÃ¡tico e limites configurÃ¡veis.

## Release notes / Notas da release

This release contains the tested Pulsar plugin source in `PulsarPlugin`. The offline prototype in `Data/Scripts` is retained for reference and must not be enabled together with the Pulsar plugin.


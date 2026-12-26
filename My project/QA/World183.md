# COLARES — 1977 · Beta 0.9.6 · World Polish

O ponto de partida foi `de74967` em `codex/world-narrative-reconstruction`. Esta rodada trabalha a cena `Assets/Scenes/Colares_RC149.unity` pelos componentes que já a montam em jogo. As diferenças aparecem em Play Mode. A numeração da cena e a versão distribuída foram mantidas. Os adereços são ficcionais e foram modelados no projeto, sem importar material de terceiros.

[Abrir galeria comparativa](World183.html) · [Consultar registros](World183-validacao.txt)

## Mudanças visuais e de percurso

- **Vila e bairro norte.** As 13 casas principais recebem conjuntos de parede ligados a pesca, costura, café e farinha. Chapéu de palha, linha com boias, avental de pregas e peneiras usam malhas e pigmentos compartilhados. Nas oito casas do norte, floreiras com ripas, mãos francesas e folhagens ocupam as laterais, fora do giro das portas.
- **Locais de investigação.** A moradia desocupada ganhou uma cabeceira, colcha dobrada, mosquiteiro recolhido, potes e uma prateleira. O oratório tem portas abertas, entalhe radial, colunas pintadas e toalha de altar. No posto, a luneta recebeu objetiva, ocular, braçadeiras e travamento do tripé. Um croqui fica ao lado dos apontamentos. As mesas e os documentos originais conservam seus pontos de interação.
- **Sobreposições.** Os renderizadores de travesseiro e coberta antigos, peças de bancos e cruz herdados de `RC1194 Interior` só são desligados quando as novas peças estão disponíveis. Nenhum identificador de evidência mudou. A montagem usa uma biblioteca com 16 malhas. O primeiro ensaio revelou que o Unity grava o nome do arquivo no objeto principal. A busca da primeira casa foi corrigida e o teste passou a contar os três conjuntos.
- **Cais e rio.** A inclinação da estiva agora chega à última tábua. Longarinas e apoios acompanham a rampa. A peixaria ganhou vigas, escoras e estacas sob o balanço do piso. O ajuste se limita aos vértices da ponta da passarela. A geometria principal da ilha e os parâmetros do personagem ficam intactos.
- **Leste.** A cabana recebe oitões, acabamento na cumeeira e uma veneziana fechada. Há três variações de tronco com sapopemas e epífitas. Os 308 troncos trocados conservam seus pivôs e colisores. Trinta grupos de mururé ocupam as margens, com descarte por distância e sem novos colisores.
- **Água e terreno.** O igarapé compartilha o material do rio e recebe reflexos estilizados de copa e sombra da ponte. A água do horizonte antes aflorava em partes da floresta. No carregamento, o relevo abaixo da cota da trilha é suavizado nos dois terrenos esculpidos. O desenho e a colisão usam a mesma malha corrigida. Troncos, copas, raízes, samambaias, pedras e troncos caídos do sistema original acompanham o deslocamento interpolado nos mesmos triângulos. As bordas da ponte, a cabana e o leito permanecem nas cotas originais.
- **Luz e tempo.** A vegetação recebe cores diferentes entre copa e sub-bosque, com brilho de chuva. A iluminação indireta fica mais quente sob as coberturas e a névoa responde à chuva na margem. As gotas seguem o espaço do mundo, com traços mais finos e transparência ao nascer e desaparecer. A consulta de abrigo reutiliza um buffer e só faz uma consulta adicional se ele estiver cheio. A ponte usa o contorno do telhado para suprimir as gotas sem sinalizar interior fechado.

## O que foi medido

O Unity 6000.6.11f1 com URP 17.6.0 executou a cena no projeto de QA isolado já existente, com perfil `ControlsQA159`. A validação compara os scripts e shaders de trabalho com os testados. Os arquivos da campanha pessoal não foram usados.

- O arquivo da cena, a malha original da estiva, as duas malhas originais de terreno, o manifesto de pacotes e a versão do Editor coincidem byte a byte entre a área de teste e o projeto. Também foram comparados os arquivos C# de `Assets/Colares`. No recurso novo de malhas, só foram removidos espaços finais do YAML após o teste.
- A auditoria da cena registrou 32.781 transformações, um jogador, 24 portas articuladas, nenhum script ausente e nenhum material inválido. Os shaders de rio, mata e pintura dos objetos passaram na verificação do Editor. Permanecem avisos de APIs antigas no projeto.
- O teste inicial gerou as imagens de referência e passou em 17 verificações. A execução final que combina percurso, câmeras e perfil passou em 48. Os testes de entrada verificaram foco, abertura com E e espaço para a cápsula em 11 portas, incluindo o comércio, o posto e a capela secundária. O inventário da cena é maior que a amostra de portas abertas.
- Os cinco trajetos principais somaram 1.549,58 m. O teste usa uma partida nova com o prólogo pulado, giro programado e entradas simuladas de caminhada e corrida a 30 passos de simulação por segundo. Registrou ida e volta pelos dois lados da capela e travessia do igarapé até a clareira. Não houve salto de posição nem acionamento da recuperação de quedas. Os oito moradores monitorados se deslocaram. O teste gravou e recuperou um checkpoint na varanda do arquivo com o controlador habilitado e apoiado.
- Na segunda partida o teste percorreu mais 695,88 m entre o cais, a margem, a moradia desocupada, o oratório e o posto de observação. Os oito trechos de ida e saída passaram sem recuperação automática de queda.
- Na malha de sondagem de 8.704 pontos das junções não houve falta de solo, duplicação ou falha de apoio para o morador. O maior desnível entre amostras espaçadas de 12,5 cm foi 2,95 cm. Nas duas margens da floresta, 27.151 de 61.404 vértices originais estavam abaixo do limite superior teórico da água, a −13,9 cm. Os mínimos verificados em jogo passaram a −11,28 cm e −11,36 cm. Essa comparação mede alturas. Ela não estima a área que ficava visivelmente alagada.
- Na estiva, o cálculo inicial com as tábuas e o plano inclinado da caixa de colisão indicava até 46,9 mm de separação. O teste final por raycast registrou 5,1 mm em 102 amostras de topo. A seleção das amostras fica na rampa, fora da junta com o patamar.
- As 13 residências tinham zero gotas nas duas versões. O teste adicional confirmou zero gotas no posto, na peixaria, na cabana e debaixo da ponte, que continuou classificada como exterior. Já na passarela descoberta havia 122 partículas. O contador é do emissor, sem análise de cada pixel nem comprovação de áudio. Ao entrar em um abrigo a chuva ao redor da câmera é interrompida. A chuva distante vista de dentro não foi recriada.

### Desempenho no ramal

Amostras no Unity Editor em Direct3D 11, RTX 3050, qualidade PC, saída de 1920 × 1080 e câmera PSX de 853 × 480. O teste percorre parte da rota do ramal com tempo real e movimento controlado. As medições são do Editor, sem extrapolação para toda a campanha ou uma build.

| Condição | Duração | Quadros | FPS médio | Mediana | P95 | Pior quadro | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Dia | 10,70 s | 1.367 | 127,82 | 7,62 ms | 9,15 ms | 17,18 ms | 1 |
| Chuva noturna | 10,72 s | 1.347 | 125,67 | 7,79 ms | 9,10 ms | 18,88 ms | 3 |

O contador de memória alocada do Unity registrou 1.155 MiB ao final de cada trecho. Isso inclui o Editor e não mede toda a RAM do processo. As duas amostras curtas tiveram quadros acima do orçamento de 60 FPS. Não foi feita uma medição equivalente antes da mudança.

[Extrato dos registros reais](World183-validacao.txt) · [Comparador de 30 pares](World183.html)

### Limites da revisão

Os testes de circulação usam o controlador do jogador. As fotos de inspeção usam reposicionamento para repetir o enquadramento. A galeria reúne 30 pares e o relatório inclui sete vistas adicionais, mais cinco capturas do percurso contínuo, totalizando 72 PNGs. Foram verificadas a sintaxe do JavaScript e as referências dos arquivos. A galeria não passou por um teste interativo em navegador. Os dois primeiros ângulos da vila e do cais vêm da rodada imediatamente anterior à correção de chuva da ponte, pois a rota longa deixava uma notificação da cabana nesses enquadramentos. As demais fotos finais vêm da rodada seguinte.

A cobertura abrange as principais regiões acessíveis e áreas secundárias selecionadas. Falta revisar livremente os limites fora das trilhas, testar salvamentos antigos em baixadas modificadas e medir o custo de preparação do terreno. Não foram rejogados os oito capítulos, todas as missões fotográficas ou o epílogo. Não houve nova build nem publicação.


## Galeria de Play Mode

As capturas de comparação usam a mesma posição e direção programadas, com o filtro do jogo. A simulação continua entre tomadas. Chuva, vegetação, posição dos moradores e mensagens contextuais podem mudar. As vistas gerais servem também como controle de regressão.

| Local | Beta 0.9.5 | Beta 0.9.6 |
|---|---|---|
| Casa desocupada, cama e cerâmica | [Antes](Screenshots/World183/Antes/35-trama.png) | [Depois](Screenshots/World183/Depois/35-trama.png) |
| Oratório, talha e bancos | [Antes](Screenshots/World183/Antes/36-nave.png) | [Depois](Screenshots/World183/Depois/36-nave.png) |
| Posto, instrumento óptico | [Antes](Screenshots/World183/Antes/37-luneta.png) | [Depois](Screenshots/World183/Depois/37-luneta.png) |
| Floreira lateral | [Antes](Screenshots/World183/Antes/09-casa.png) | [Depois](Screenshots/World183/Depois/09-casa.png) |
| Cabana da floresta | [Antes](Screenshots/World183/Antes/23-clareira.png) | [Depois](Screenshots/World183/Depois/23-clareira.png) |
| Oratório visto do caminho | [Antes](Screenshots/World183/Antes/25-oratorio.png) | [Depois](Screenshots/World183/Depois/25-oratorio.png) |
| Interior da casa 0 | [Antes](Screenshots/World183/Antes/casa-0.png) | [Depois](Screenshots/World183/Depois/casa-0.png) |
| Interior da casa 1 | [Antes](Screenshots/World183/Antes/casa-1.png) | [Depois](Screenshots/World183/Depois/casa-1.png) |
| Interior da casa 2 | [Antes](Screenshots/World183/Antes/casa-2.png) | [Depois](Screenshots/World183/Depois/casa-2.png) |
| Interior da casa 5 | [Antes](Screenshots/World183/Antes/casa-5.png) | [Depois](Screenshots/World183/Depois/casa-5.png) |
| Vila | [Antes](Screenshots/World183/Antes/01-vila.png) | [Depois](Screenshots/World183/Depois/01-vila.png) |
| Acesso à estiva | [Antes](Screenshots/World183/Antes/02-cais.png) | [Depois](Screenshots/World183/Depois/02-cais.png) |
| Estrutura da peixaria | [Antes](Screenshots/World183/Antes/19-rio.png) | [Depois](Screenshots/World183/Depois/19-rio.png) |
| Bairro norte | [Antes](Screenshots/World183/Antes/08-casas.png) | [Depois](Screenshots/World183/Depois/08-casas.png) |
| Quintal | [Antes](Screenshots/World183/Antes/10-quintal.png) | [Depois](Screenshots/World183/Depois/10-quintal.png) |
| Junção da trilha da capela | [Antes](Screenshots/World183/Antes/15-emenda.png) | [Depois](Screenshots/World183/Depois/15-emenda.png) |
| Caminho além da capela | [Antes](Screenshots/World183/Antes/16-norte.png) | [Depois](Screenshots/World183/Depois/16-norte.png) |
| Ramal da mata | [Antes](Screenshots/World183/Antes/18-ramal.png) | [Depois](Screenshots/World183/Depois/18-ramal.png) |
| Entrada leste | [Antes](Screenshots/World183/Antes/20-leste.png) | [Depois](Screenshots/World183/Depois/20-leste.png) |
| Floresta | [Antes](Screenshots/World183/Antes/21-mata.png) | [Depois](Screenshots/World183/Depois/21-mata.png) |
| Ponte a partir da margem | [Antes](Screenshots/World183/Antes/22-igarape.png) | [Depois](Screenshots/World183/Depois/22-igarape.png) |
| Água sob a ponte | [Antes](Screenshots/World183/Antes/41-igarape.png) | [Depois](Screenshots/World183/Depois/41-igarape.png) |
| Chuva na chegada | [Antes](Screenshots/World183/Antes/42-chuva.png) | [Depois](Screenshots/World183/Depois/42-chuva.png) |
| Cais à noite | [Antes](Screenshots/World183/Antes/43-noite.png) | [Depois](Screenshots/World183/Depois/43-noite.png) |
| Picada | [Antes](Screenshots/World183/Antes/44-mata.png) | [Depois](Screenshots/World183/Depois/44-mata.png) |
| Travessia | [Antes](Screenshots/World183/Antes/45-ponte.png) | [Depois](Screenshots/World183/Depois/45-ponte.png) |
| Rua à noite | [Antes](Screenshots/World183/Antes/30-rua-noite.png) | [Depois](Screenshots/World183/Depois/30-rua-noite.png) |
| Varanda à noite | [Antes](Screenshots/World183/Antes/39-esteio-noite.png) | [Depois](Screenshots/World183/Depois/39-esteio-noite.png) |
| Sino da capela esquecida | [Antes](Screenshots/World183/Antes/33-sino.png) | [Depois](Screenshots/World183/Depois/33-sino.png) |
| Posto visto de fora | [Antes](Screenshots/World183/Antes/34-estacao.png) | [Depois](Screenshots/World183/Depois/34-estacao.png) |

### Vistas complementares

[Quadro do posto](Screenshots/World183/Depois/47-caderno.png) · [Estiva](Screenshots/World183/Depois/48-estiva.png) · [Peixaria](Screenshots/World183/Depois/49-mercado.png) · [Baixada](Screenshots/World183/Depois/50-baixada.png) · [Cabana por dentro](Screenshots/World183/Depois/51-cabana.png) · [Dia em 1080p](Screenshots/World183/Depois/1080-dia.png) · [Chuva em 1080p](Screenshots/World183/Depois/1080-chuva.png)

### Pela rota de jogo, sem reposicionamento entre destinos

[Cais](Screenshots/World183/Percurso/caminho-cais.png) · [Margem](Screenshots/World183/Percurso/caminho-margem.png) · [Casa](Screenshots/World183/Percurso/caminho-moradia.png) · [Oratório](Screenshots/World183/Percurso/caminho-oratorio.png) · [Posto](Screenshots/World183/Percurso/caminho-vigia.png)

## Arquivos e manutenção

- `Assets/Colares/Editor/Oficios183.cs` e `Assets/Resources/Colares/Oficios183.asset`, ambos com seus arquivos de identificação do Unity.
- `Assets/Colares/District172.cs`, `Domestic159.cs` e `Parish171.Crossings172.cs` montam os conjuntos e corrigem os encaixes.
- `Assets/Colares/AtmosphericWeather26.cs`, `Creek1173.cs`, `River25.shader` e `Canopy171.shader` tratam clima, água e vegetação.
- `Assets/Colares/Editor/ControlsCheck159.cs`, `CrossingCheck172.cs` e `DayCheck159.cs` registram a validação. A criação das malhas usa apenas `-bake183` no perfil isolado com `-controls -world172`. As malhas já estão incluídas no projeto. Não é preciso executar geradores históricos.

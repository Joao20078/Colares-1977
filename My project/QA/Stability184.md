# Beta 0.9.7 — Performance & Stability · RC184

[Galeria e gráfico de quadros](Stability184.html) · [Medições por quadro](Stability184-portas.csv) · [Trechos dos registros do Editor](Stability184-validacao.txt)

Base local em `codex/world-narrative-reconstruction`, commit `6951905`. Play Mode no Unity 6000.6.11f1, Direct3D 11, Ryzen 5 4600G, GeForce RTX 3050 e 16 GB de RAM. Os testes usaram o perfil de QA existente `ControlsQA159` com dados separados. A cena `Assets/Scenes/Colares_RC149.unity` carregada no teste é idêntica em bytes à do projeto. Também coincidem os 267 scripts de `Assets/Colares`, seus GUIDs, a versão do Unity e os dois manifestos de pacotes. A cena e os dados de jogadores não foram editados.

## Abertura da primeira porta

A primeira chamada a `InteractionFeedback1203.Play` criava quatro clipes procedurais na mesma atualização que processava E. Cada toque criava ainda um objeto com AudioSource e agendava sua destruição. O perfil também mostrou alocações no registro dos objetos da vila, no JSON e na miniatura do checkpoint. O custo do teste de colisão foi pequeno nas amostras.

- `AmbientSound130` prepara os clipes durante a inicialização. `InteractionFeedback1203` reutiliza quatro fontes espaciais no barramento original. Se as quatro estiverem ocupadas, a próxima interação usa a seguinte na rotação.
- `HouseDoor91` testa o arco em passos de até 0,03 do giro e aplica uma única rotação por quadro até a última posição livre. `Interaction17` desenha a indicação da porta focada no passe de repintura. Antes havia um callback de interface em cada dobradiça.
- `Checkpoints163` reaproveita a lista de componentes até que uma porta, rádio ou objeto interativo entre ou saia de atividade. Os IDs e estados continuam sendo lidos durante cada captura. O registro enviado para o disco tem sua própria cópia. A miniatura de 288 × 162 reaproveita um buffer de 186.624 bytes após a compressão. Com leitura assíncrona da GPU disponível, o modo nativo também usa essa via.
- `Campaign163` escreve JSON compacto no mesmo esquema. A verificação, a troca atômica, a cópia de segurança e a leitura dos arquivos indentados foram preservadas. A primeira gravação automática de um slot novo também pode ocorrer em segundo plano. A importação inicial e a gravação manual continuam síncronas. `MenuOptions162` mantém a transição ativa até o término de uma escrita em andamento.
- `Atmosphere56` sintetiza as três batidas distantes somente nos trechos audíveis e evita criar uma lista de instantes em cada uma das 132.300 amostras. Não foram trocados os sons nem os filtros do jogo.

### Três rodadas comparáveis

Game View de 1920 × 1080, câmera PSX de 853 × 480. Cinco interações alternadas na mesma porta, com 80 quadros por ciclo. O teste usa passo de simulação de 1/30 s e cronômetro monotônico para o tempo real entre quadros. O ProfilerRecorder separa os marcadores de interação, arco, captura, gravação e miniatura. Os percentis da porta usam a amostra de ordem ⌈p × 400⌉. A rodada intermediária precede a centralização do aviso da porta e os ajustes finais de carregamento.

| Métrica | Referência | Intermediária | Final |
|---|---:|---:|---:|
| Primeiro acionamento, marcador Use | 4,145 ms | 0,490 ms | 0,462 ms |
| Mediana do acionamento | 0,143 ms | 0,059 ms | 0,061 ms |
| Mediana de Capture | 0,646 ms | 0,271 ms | 0,292 ms |
| Mediana de Store, incluindo Capture | 0,755 ms | 0,346 ms | 0,357 ms |
| Mediana do quadro completo | 12,316 ms | 11,433 ms | 10,864 ms |
| P95 do quadro | 16,031 ms | 14,791 ms | 13,301 ms |
| P99 do quadro | 17,437 ms | 16,557 ms | 15,366 ms |
| Máximo | 24,465 ms | 20,561 ms | 19,319 ms |
| Quadros acima de 16,67 ms | 8 | 4 | 1 |
| Alocações acumuladas nos 400 quadros | 19.561.166 B | 15.223.962 B | 11.218.096 B |
| Mediana das alocações no quadro com Store | 395.801 B | 198.954 B | 188.698 B |
| Coletas de geração 0 nos intervalos | 1 | 1 | 0 |
| Mediana do JSON com 105 objetos | 38.680 B | 14.677 B | 14.677 B |

A diferença de 42,7% mede bytes alocados ao longo do ensaio. O contador de memória total alocada do Unity ficou entre 1.147 e 1.148 MiB nas rodadas inicial e final. A memória Mono usada variou de 99 a 104 MiB e de 94 a 100 MiB, respectivamente. Esses valores não representam a RAM de um executável. O marcador Store termina ao encaminhar a tarefa assíncrona. A integridade no disco é verificada à parte.

Uma sondagem anterior com menos marcadores registrou um quadro isolado de 83,45 ms. Nesse quadro, o arco levou 0,022 ms e Store ainda não tinha ocorrido. Não foi possível atribuir esse pico a uma causa. Na referência instrumentada, o máximo de 24,465 ms coincidiu com 4,792 ms de GC. Na rodada final ainda houve um quadro de 19,319 ms. Não há evidência de eliminação total das travadas em outras portas ou após horas de uso.

## Menus, idiomas e configurações

- As dez String Tables corresponderam às 1.132 chaves do TSV em português brasileiro, inglês, espanhol, francês, alemão, italiano, russo, chinês simplificado, japonês e coreano. Não foram encontradas células vazias nem divergências nos parâmetros numéricos. A inspeção das seis categorias com texto a 140% não emitiu alertas de largura. Há termos iguais entre línguas. A validação estrutural não substitui a revisão por falantes nativos.
- Foram verificados 40 ajustes no rascunho, dez seleções de idioma, restauração de padrões, cancelamento, alteração pelo mouse, aplicação de campo visual e distância, página de teclas, pausa, caderno e retorno ao jogo. A checagem de atalhos recusou 300 pares conflitantes. O seletor de qualidade tem apenas o perfil PC. A aplicação persistente de todas as combinações não foi testada.
- O seletor percorreu 20 tamanhos, três modos de janela e 20 combinações de tamanho e frequência. O teste confirmou a reversão por relógio após 15 s. A interface foi renderizada em texturas de 1280 × 720, 1920 × 1080, 2560 × 1440, 3440 × 1440 e 3840 × 2160. O Editor não altera o modo físico do monitor. As capturas das opções e dos slots foram feitas a 1216 × 624.

## Campanha, checkpoints e estabilidade

A cena carregada apresentou 32.781 transforms, um jogador, 24 portas com dobradiça, zero scripts ausentes e zero materiais inválidos pelo verificador do projeto. A compilação e as rodadas de Play Mode do conjunto final passaram. Persistem avisos CS0618 de APIs obsoletas e CS0219 em geradores antigos. Nenhuma build, instalação ou publicação foi feita.

### O que os testes cobriram

1. A caminhada de teste foi do trapiche à venda com os controles simulados. Houve conversa, saída por Esc, manutenção do filtro PSX, interação com a porta, abertura do quarto e coleta da carta. Os cinco checkpoints de porta preservaram a intenção de abrir ou fechar. As fontes de áudio permaneceram as mesmas nos cinco ciclos.
2. O ensaio de slots leu um JSON indentado registrado antes das mudanças, importou dados antigos de PlayerPrefs e conferiu salvamento automático e manual. Verificou a ausência de gravação durante o carregamento e a introdução, o funcionamento da lanterna, a fotografia e a miniatura nativa com carimbo do arquivo correto. Os três slots foram preenchidos com campanhas independentes.
3. Um segundo processo do Editor reabriu o perfil com um arquivo truncado. O teste confirmou o aviso de recuperação e comparou nove instantâneos, da chegada ao final. Conferiu máscaras de evidências, objetivo, próxima cena, dados de entrevista, foto, anomalias, inventário, gaveta, rádio, tempo e posição. Também testou recuperação do subsolo e de dentro de uma colisão, conteúdo alterado, slot ilegível e proteção de versão futura. Os testes de corrupção usaram arquivos descartáveis em pastas exclusivas.
4. Na primeira tentativa, o teste antigo comparou a sugestão de pares incompletos com o objetivo persistido e parou em “Objetivo da próxima pista”. Após a dupla inicial, o diretor orienta o jogador à evidência 6 e a sugestão de pares indica 1. A regra existente de gravação usa `Destination()`. Atualizamos o teste para exigir que o destino ativo corresponda ao ID gravado e ainda esteja disponível, ou que a campanha concluída tenha `article.delivered`. Repetimos a gravação e a reabertura em processos separados com um novo perfil.
5. A recuperação da campanha principal usou uma cópia real da primeira passagem com 15/16 evidências. O arquivo principal desse perfil de teste foi truncado intencionalmente. O destino foi a pista 13, a última coleta registrada era a 14 e as oito respostas estavam presentes. E concluiu a investigação, Esc pulou o epílogo e o jogo devolveu o controle com o próximo filme em 9.

### Desempenho no percurso

Cada local teve 16 quadros de aquecimento e uma amostra de 96 quadros em tempo real, com o passo fixo do roteiro temporariamente desligado. Saída 1080p, filtro PSX, VSync desligado e sem limite de FPS. A primeira campanha já incluía o trabalho de áudio da porta e o JSON compacto. As diferenças entre passagens também refletem variação de carga no Editor.

| Local | FPS na primeira campanha | FPS na última | Mediana final em ms | P95 final em ms |
|---|---:|---:|---:|---:|
| Cais | 62,79 | 73,80 | 13,47 | 14,24 |
| Quarto | 101,62 | 106,91 | 9,31 | 10,24 |
| Noite | 72,24 | 74,10 | 13,37 | 15,12 |
| Lanterna | 60,09 | 69,38 | 14,01 | 16,31 |
| Ponte | 98,67 | 106,98 | 9,27 | 10,11 |

As médias da última rodada ficaram acima de 60 FPS. As amostras curtas do Editor não demonstram estabilidade permanente nesse patamar. Na primeira rodada, o P95 no cais e com a lanterna chegou a 22,67 e 19,27 ms, respectivamente.

A rota principal usou E para as 16 evidências, reabriu o arquivo no disco a cada uma das oito passagens e preservou as seis histórias opcionais dos moradores até a entrega do texto. A introdução e as transições devolveram o controle ao jogador. As cenas do teste tiveram tempo controlado e vários deslocamentos foram feitos por reposicionamento. O roteiro do ramal reenviou a tecla W sintética 60 vezes e chegou a z = 208,60. Esse ensaio não resolve a validação com teclado físico.

Ao abrir novamente o Editor, o save da segunda passagem mostrou 16/16 evidências, duas fotos, a máscara 255 das descobertas, edição 2 e nenhum destino restante. O teste abriu o caderno, caminhou na ponta do cais e recuperou Miguel de y = −5,61 até y = 0,35, sem disparar o epílogo de novo. A conversa com Seu Bento abriu por escrito.

## Execução e limites

O ponto de entrada foi `Colares.EditorTools.DayCheck159.Run` com `-force-d3d11 -controls -thresholds -stability184` no projeto isolado. As capturas vêm do Editor, sem composição de imagens externas. A [galeria](Stability184.html) inclui os arquivos originais de cada menu, os nove planos da campanha e a comparação da entrada da casa. Os gráficos usam as amostras do CSV.

| Registro | Opções adicionais |
|---|---|
| before, probe, after, final | `-campaign168 -first178 -walk178 -door179 -route178`, com `-base184` nas duas referências históricas |
| slots e round | `-slots163` |
| open e reopen | `-open163` após a gravação correspondente |
| options | `-ui176 -beta177` |
| story e campaign | `-campaign168 -director174 -horror173 -beta177 -route178 -quests179 -story181 -polish182 -final177` |
| backup | Mesmas opções da primeira campanha com `-backup168` |
| reload | Mesmas opções da campanha final com `-reload168` |

A coleta da porta usa o relógio real, e os eventos ainda usam o passo controlado de simulação. As séries têm 400 amostras e refletem a máquina e a carga dessas sessões. Só a porta da primeira residência recebeu o perfil detalhado. A auditoria das 24 visadas não mede o giro em todas as casas. Faltam o ensaio prolongado de memória, uma partida contínua sem reposicionamento, as demais escolhas de encerramento, os periféricos físicos e o teste de falha de energia durante a escrita. Não há medição de build.

### Arquivos

- Execução em `Assets/Colares` com `AmbientSound130.cs`, `Atmosphere56.cs`, `Campaign163.cs`, `Checkpoints163.cs`, `HouseDoor91.cs`, `Interaction17.cs`, `InteractionFeedback1203.cs`, `InteractiveProp17.cs`, `MenuOptions162.cs` e `RadioBroadcast29.cs`.
- Ferramentas em `Assets/Colares/Editor` com `CheckpointCheck163.cs`, `ControlsCheck159.cs`, `DoorProfile179.cs`, `GlobalCheck162.cs`, `InterfaceCheck176.cs` e `PassageCheck168.cs`.
- Evidências em `QA/Stability184*` e `QA/Screenshots/Stability184/`. Histórico e pendências nos cinco documentos de acompanhamento na raiz.

# Colares — 1977 | Dynamic Horror Director

Sombra Games · Base `2df25ac` · Unity 6000.6.11f1 · URP · Windows · Direct3D 11

[Galeria com 39 capturas de Play Mode](HorrorDirector.html) · [Extratos dos testes do Editor](HorrorDirector-testes.txt)

A investigação continua entre 20h10 e 04h15. No adro, os lampiões apagam um de cada vez. Miguel vê uma figura sair do adro e se aproximar, mas escuta passos atrás de si. A origem da presença fica em aberto. Os novos acontecimentos e os relatos dos moradores são ficcionais.

## Como funciona

O componente `AnomalyDirector` que já participa da cena via `Phenomena12` coordena os encontros opcionais, as luzes distantes e os efeitos de ambiente e de bairro. A curva usa o avanço da história, exposição do lugar, chuva, deslocamento e tempo desde a última ocorrência. A tensão sobe aos poucos e cai depois da manifestação. A transição de volta tem uma margem de 0,026 para evitar oscilações na entrada de uma casa.

| Faixa na subida | Tensão | O que o jogador pode perceber |
| --- | --- | --- |
| Calmaria | abaixo de 0,17 | Sons da vila e espaço para conversar ou observar. |
| Inquietação | de 0,17 a 0,37 | Ruídos, pegadas no trapiche e interferência de rádio quando cabem no capítulo. |
| Suspense | de 0,37 a 0,60 | A fauna pode se calar. Venezianas, sombras e reflexos passam a concorrer pela vez. |
| Ameaça | de 0,60 a 0,84 | A aproximação na mata, o adro e a aparição na água ficam disponíveis. |
| Clímax | a partir de 0,84 | Sobe a preferência por sustos entre candidatos compatíveis com o lugar. Os intervalos continuam valendo. |

A faixa por si só nunca obriga uma manifestação. As metas de cada capítulo continuam disponíveis sem esperar por essas cenas. Uma conversa comum não pede um susto. O diretor reserva entre 15 e 24 segundos de jogo após uma conversa ou coleta, antes de retomar a construção de tensão. As ações de história, como a fotografia do rio, têm prioridade. Uma luz já presente e fotografável pode continuar visível pelo visor.

Após um encontro reconhecido, a mesma família de eventos fica em espera por 85 segundos. Um susto reserva 119 segundos antes do próximo, ou 205 na intensidade reduzida. Uma passagem regional interrompida cedo pode voltar após uma pausa. Um acontecimento regional reconhecido fica marcado no slot. Gravam-se tempos restantes e identificadores, sem retomar uma figura a meio caminho da porta.

## O que foi montado na cena

| ID | A partir do capítulo | Duração original | Encenação |
| --- | --- | --- | --- |
| 56 | 5 | 16 s | Duas falhas sucessivas nos lampiões, contraluz no adro, presença e resposta sonora atrás do jogador. |
| 57 | 5 | 13 s | Um vulto some entre as árvores e reaparece mais perto, sem percorrer a distância à vista. |
| 58 | 4 | 11 s | Porta fechada com arco de abertura livre. A folha gira, a sombra se alonga nas tábuas e atravessa a passagem. |
| 59 | 5 | 14 s | Ondulação, figura junto ao trapiche e mergulho atrás de Miguel. A posição é escolhida fora da projeção dos moradores. |
| 60 | 6 | 15 s | A luz da clareira diminui no alto da mata. Outro brilho se acende mais baixo, em outra direção. |

O catálogo passou de 56 para 61 entradas. Os novos sinais ocupam os bits 24 a 28 da segunda página. O diário e os relatos escritos aproveitam os registros do slot. Os arquivos antigos sem as chaves de cadência começam com uma pausa. A cena, as referências e os identificadores anteriores foram mantidos.

Em **Configurações → Acessibilidade**, a intensidade pode ser original, reduzida ou sem sustos súbitos. Na opção reduzida, os sustos identificados avançam a 72% do ritmo original, com menor intensidade sonora e visual. A terceira opção retira do sorteio 12 sinais súbitos. A redução de clarões é independente. A história, os acontecimentos necessários e o terror ambiente permanecem. A opção não certifica segurança para pessoas fotossensíveis.

## Validação executada

Play Mode em perfil de QA separado, com a cena do projeto e arquivos de campanha descartáveis. GeForce RTX 3050, Ryzen 5 4600G, 16.252 MB de RAM reportados pelo Editor, imagens em 1920 × 1080. O Editor foi iniciado sem gerar executável.

- **Rota principal.** Abertura, oito capítulos, oito releituras de checkpoint e epílogo noturno. Conferência dos objetivos em dez idiomas. A amostragem de quadros registrou 3676 em cenas, 246 em conversa, 21 no caderno, 18 na coleta, 51 com a câmera e 299 nos dez segundos após fala. Houve 0 sobreposições observadas com o diretor opcional nesses pontos. As categorias podem coincidir.
- **Regiões.** 120 condições de capítulo conferidas, 15 de 15 acontecimentos executados e registrados. O ensaio posiciona Miguel e controla a tensão e os disparos. Abrir o caderno antes do sino abortou o evento sem registrá-lo. A abertura medida foi de 90° na casa. O retrato ficou a −26°. O evento de janela também moveu a veneziana. Foram amostrados sinais não nulos do grupo de fenômenos e do ouvinte nos 15 encontros. Os máximos amostrados no ouvinte ficaram entre 0,0382 e 0,3057 em amplitude linear. É uma verificação de sinal, sem avaliação auditiva humana.
- **Nova sessão do Editor.** Mesma máscara `1FFFC000`, uma foto do sinal 48 e último sinal 60. O intervalo do susto anterior, salvo com 102 s, ainda tinha 101,1 s ao ser consultado. Os quinze IDs foram recusados na nova seleção. As posições da porta e do retrato foram conferidas na releitura dentro da primeira sessão.
- **Seleção espontânea.** Em exploração livre com pontos de observação definidos e relógio acelerado, 5 escolhas em 944,70 segundos de jogo. Ordem dos IDs 49 → 54 → 46 → 48 → 13. O primeiro ocorreu após 70,80 segundos. Entre o fim e o início dos seguintes, os extremos medidos foram 142,50 e 228,60 segundos. Este ensaio deixa a seleção e os intervalos com o diretor. Os cinco novos IDs de 56 a 60 foram verificados apenas na rodada controlada. A exploração livre mantém o ciclo horário. A amostra das casas alcançou a luz do dia nesse modo. Os oito capítulos da campanha foram verificados à noite. Os intervalos são do catálogo principal, e os sons secundários ou as luzes distantes podem preencher parte deles. Não representa uma caminhada humana nem uma estimativa da duração da campanha.
- **Menu.** Verificações de teclado, valor padrão, cancelamento, aplicação, releitura da preferência, redução independente de clarões, bloqueio dos 12 sinais e restauração. As cinco faixas foram verificadas por entradas controladas. As dez tabelas passaram de 1.337 para 1.346 chaves, sem mudança nas anteriores. Capturas dos dez idiomas.
- **Integridade.** A auditoria da cena identificou 32.781 transformações, um jogador, 24 portas articuladas, nenhum script ausente e nenhum material inválido. O Editor compilou os scripts. Restam avisos de APIs obsoletas no projeto.

## Falhas encontradas e corrigidas na rodada

1. O teto do segundo capítulo impedia as pegadas do trapiche. O sinal 49 agora pode ocorrer na faixa de inquietação. A elegibilidade do rádio também foi conferida nessa faixa.
2. A primeira tentativa da clareira deu 14 de 15 sinais. A posição de câmera configurada no ensaio colocava os pés abaixo da superfície e acionava a recuperação de queda. O ensaio agora mede o chão com raycast e mantém a proteção de queda do jogo.
3. A figura no eixo do cais podia ficar escondida por Seu Bento. A seleção testa a visibilidade entre os dois lados da passarela. A sombra da casa passou a acompanhar o piso para se distinguir da figura em pé na janela.
4. A primeira reabertura trouxe os sinais e a foto, mas perdeu a pausa no roteiro de teste. O próprio roteiro zerava a espera entre sustos antes da clareira. A rodada final conservou o intervalo do trapiche e conferiu sua recuperação.

5. Após o retorno 0 da rota de campanha, o log de encerramento do Editor indicou que um processo de importação de assets excedeu o tempo de espera. No próximo início, o Unity pediu para manter o backup da cena. A cópia foi preservada em `Assets/_Recovery` somente no projeto isolado de QA. A causa do aviso de recuperação não foi confirmada.

## Limites e continuidade

A campanha foi exercitada por automação com entradas do Input System, reposicionamento entre locais e passos de tempo controlados. A rodada não percorreu a pé cada trajeto, todas as combinações de decisões, todos os saves históricos ou os 61 acontecimentos individualmente. Na captura em alemão, a aba de acessibilidade ocupa duas linhas. A revisão linguística nativa e a avaliação humana da frequência em partidas livres seguem pendentes. O tempo acelerado impede deduzir FPS ou duração da campanha. Nenhuma build foi gerada.

O código principal está em [AnomalyDirector.Horror.cs](../Assets/Colares/AnomalyDirector.Horror.cs), [AnomalyDirector.Regional14.cs](../Assets/Colares/AnomalyDirector.Regional14.cs) e [AnomalyDirector.cs](../Assets/Colares/AnomalyDirector.cs). Para a próxima sessão, repetir os mesmos pontos em tempo real e comparar a experiência nos três níveis de acessibilidade.

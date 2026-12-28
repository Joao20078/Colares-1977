# Problemas conhecidos

## O que ficou no filme · Fotografia investigativa

Houve um erro antigo de apresentação da imagem no Direct3D 12 com código 887a0001. Falta demonstrar se está relacionado à captura do Windows. A confirmação das fotos depende do disco. A cópia adicional exige espaço e só recupera arquivos ainda referenciados pelo save. [Medições e limites](My%20project/QA/Negativos.md).

## A segunda via · Colares — 1977

Os ensaios usam aproximação automatizada e tempo de captura controlado. Não medem a duração de uma partida humana nem o desempenho em 1080p. Restam revisão linguística e combinações editoriais fora das rotas testadas. A primeira tentativa de validar a fotografia não encontrou o registro no prazo fixo do teste. O ensaio passou a aguardar a gravação assíncrona. [Limites e evidências](My%20project/QA/Narrativa.md).

## Dynamic Horror Director · Colares — 1977

A distribuição dos encontros em percursos humanos completos e o conforto de pessoas fotossensíveis ainda precisam de avaliação. A medição anterior abaixo da meta de 60 FPS continua em aberto. As amostras de Play Mode com tempo acelerado não medem desempenho. [Cobertura, falhas de ensaio e limites](My%20project/QA/HorrorDirector.md).

## Closed Beta — Horror & Atmosphere Overhaul · Uma noite em Colares

O Editor a 1080p ficou abaixo de 60 FPS nas três vistas medidas. As amostras da chuva tiveram os maiores picos. A camada de vozes ambientais distantes não foi integrada. A frequência percebida dos sustos em uma partida humana, a circulação completa dos moradores e a revisão linguística nativa continuam pendentes. [Método e limitações](My%20project/QA/ClosedBeta.md).

## RC2.1 — Gameplay Simplification & Narrative Flow

A rota automatizada usa posições de aproximação entre regiões e relógio de simulação. Ainda faltam uma sessão contínua sem assistência com jogadores novos, revisão linguística por falantes nativos, todas as combinações de ajudas e escolhas, controle físico e uma verificação auditiva espacial com fones. A sessão não gerou executável nem retestou o Print Screen do Windows. Os avisos de APIs obsoletas permanecem.

## RC2 — Paranormal Edition

O registro antigo mostra falha de apresentação Direct3D 12. A RC2 abriu em Direct3D 11, mas o Windows estava bloqueado e o modo exclusivo recuou para sem bordas. Falta reproduzir Print Screen. Um quadro de 400 no teste final da porta levou 17,815 ms com coleta de lixo. Rever os avisos da compilação, os shaders de Terrain e as alocações temporárias ao interromper testes. [Evidências](My%20project/QA/RC2-testes.txt).

## RC1.8 — Cinematic, Audio & Final Quality Overhaul

O encerramento durante captura externa em Direct3D 12 continua sem reprodução. Houve um aviso de JobTempAlloc na tentativa interrompida com mudança de tamanho da janela. O p95 excedeu 16,67 ms no cais e na rua. Na porta, o pior quadro coincidiu com a coleta de lixo. A redução de alocações no checkpoint não basta para declarar o engasgo resolvido. [Amostras](My%20project/QA/RC18-portas.csv).

## RC1.7 — Choices, Consequences & Story Depth

O teste de campanha da RC1.7 usou movimentação assistida e relógio de teste. Faltam percurso manual contínuo, revisão linguística e avaliação do texto ampliado em resoluções menores. A seleção da informação autorizada foi verificada isoladamente em 5.103 combinações. [Escopo](My%20project/QA/RC17.md).

## RC1.6 — Living Amazon & Character Depth

A RC1.6 não recebeu um percurso integral dos oito capítulos. Faltam revisão linguística humana, teste prolongado de desvios sob chuva e verificação das novas reações tardias em campanha. O ensaio da campanha respeitou a luz do capítulo 1 mesmo quando o roteiro solicitou outros horários. [Condições](My%20project/QA/RC16.md).

## RC1.5 — Deep Investigation & Equipment

A leitura do recorte fotográfico ainda sincroniza com a GPU. Falta medir especificamente o disparo e reproduzir a falha relatada com captura externa. Fitas não são retroativas. A verificação visual dos novos textos cobriu 1080p na escala do ensaio. [Limites da RC1.5](My%20project/QA/RC15.md).

## RC1.4 — Dynamic Paranormal Horror

O perfil de teste das manifestações usa horários e posições escolhidos. A frequência média de uma campanha livre ainda precisa de observação. A divisória da Casa 1 permanece visível em parte do enquadramento do retrato. As questões anteriores de desempenho noturno e captura externa continuam em aberto. [Limites](My%20project/QA/RC14.md).

## RC1.3 — Engagement, Pacing & Gameplay Variety

A média com lanterna variou de 38,53 a 67,45 FPS entre amostras curtas de 96 quadros do Editor. A pista 13 ainda precisou de um segundo ângulo no ensaio. Persistem avisos de APIs obsoletas e variáveis sem uso. O problema relatado com captura externa segue aberto. [Análise da RC1.3](My%20project/QA/RC13.md).

## RC1.2 — Paranormal Narrative Overhaul

A causa do encerramento associado ao Print Screen segue aberta. A pista 13 precisou de duas tentativas no teste. O enquadramento de Celina ficou baixo no ponto automatizado. O P95 da amostra com lanterna chegou a 17,02 ms no Editor. [Limites dos testes](My%20project/QA/RC12.md).

## RC1.1 — Diálogos e recuperação

A RC1 teve falha fatal em Present no D3D12. Não foi reproduzida via PrintWindow. A causa do acionamento pelo atalho e a eficácia da mitigação ainda dependem de teste presencial. A evidência 13 ainda pode exigir mudança de ângulo.

## RC1 — Candidata para testes internos

Meta de 60 FPS ainda sem confirmação. A execução simultânea de Play Mode e player afeta as amostras. A pista 13 exigiu duas tentativas. O carregador PE mostra a versão da Unity. [Pendências da RC1](My%20project/QA/RC1.md).

## Beta 0.9.9 — Release Preparation · RC185

O verificador de distribuição encontrou seis WAV locais em Resources/Colares/Voices. Ainda faltam confirmações de procedência, validação da troca de perfil e preferências do Windows, desempenho prolongado e revisão linguística. A evidência 13 exigiu duas aproximações no percurso do Editor. [Detalhes](My%20project/QA/Release185.md).

## Beta 0.9.7 — Performance & Stability · RC184

Na primeira residência, o P95 passou de 16,031 para 13,301 ms em 400 quadros por rodada. Um pico inicial isolado de 83,45 ms não se repetiu nas séries instrumentadas e ficou sem causa comprovada. As amostras do Editor não comprovam 60 FPS sustentados. Resta validar os modos físicos de vídeo e outras rotas do final. O perfil PC é o único disponível. Permanecem avisos de APIs obsoletas.

## Beta 0.9.6 — World Polish · RC183

A medição do ramal foi feita no Editor com saída em 1080p e câmera PSX interna de 853 × 480. As rotas e as vistas fixas cobrem trechos definidos, sem garantir todo ponto fora da trilha. Ainda há avisos de APIs antigas. O teste da ponte verifica a supressão das partículas e o estado de exterior, sem medir a saída de áudio.

## Beta 0.9.5 — Gameplay Polish · RC182

As rotas de QA usam controle de tempo e reposicionamento. Faltam a revisão linguística em tela nos outros idiomas e o teste com acervos reais anteriores ao identificador do negativo do cais.

## Beta 0.9.4 — Cinematic Storytelling · RC181

Os testes utilizaram reposicionamento e entradas automatizadas. O ensaio com os seis relatos precedeu o ajuste de enquadramento de Raimundo e o acabamento visual da via em carbono. A revisão passou na rota alternativa. As outras cinco leituras pessoais do epílogo, traduções em tela e arquivos de jogadores antigos ainda precisam de teste.

## Beta 0.9.3 — Mystery & Horror Director · RC180

A execução dos seis encontros teve início e horário controlados. O sorteio espontâneo foi um toque de metal do catálogo anterior. A rota alternativa precedeu o ajuste final de interpretação das cenas. Na rota sugerida, as amostras do cais e da vila à noite ficaram abaixo de 60 FPS no Editor. Faltam percursos contínuos, revisão auditiva e linguística, testes dos outros cinco negativos e releitura de saves antigos de jogadores.

## RC179 — Narrative & Gameplay Director

O ensaio do quarto reduziu picos, mas a mediana e o percentil 95 subiram na primeira rodada final. Ainda faltam comparação em outras residências, salvamento manual, fallback sem leitura assíncrona, migração de arquivos reais, análise auditiva e revisão nativa das traduções. As duas campanhas tiveram reposicionamento e a mesma manchete.

## Beta 0.9.1 — RC178.0 r2

Na r2, conferir a seleção do espaço livre ao trocar o foco da janela. O teste parou na confirmação de substituição sem alterar a partida anterior. Uma miniatura antiga apareceu invertida. O Editor registrou 48,33 FPS com lanterna à noite em 1080p. Não há leitura confiável de FPS no executável. [Relatório e capturas](My%20project/QA/Beta091-RC178.md)

## RC178.0 — First Impression & Player Experience Overhaul

Os tempos de quadro no percentil 95 chegaram a 18,80 ms no trapiche e 20,77 ms à noite no Editor em 1080p. Os ensaios de 96 quadros por local não garantem 60 FPS sustentados. O percurso a pé cobre até a primeira carta. A verificação dos oito capítulos usa deslocamento guiado entre locais. Faltam observação de iniciantes, sessões longas e revisão linguística completa. [Medições](My%20project/QA/FirstImpression178.md)

## Beta 0.9.1 — Windows x64

Em resoluções de saída inferiores à do monitor escolhidas explicitamente, a ampliação do Windows ainda pode suavizar o texto. A validação no executável chegou ao menu. O teste dos slots, da campanha completa e da estabilidade dos quadros no player permanece pendente.

## RC177.0 — Cobertura e desempenho

Os trajetos curtos do Editor ficaram acima de 60 FPS em média com a câmera PSX. Houve quadros isolados de até 209,17 ms. Medir a curva a oeste e o cais à noite por mais tempo. O canal das copas apresentou sinal muito baixo no ramal. Permanecem avisos CS0618 e CS0219. A revisão não cobre todas as combinações de opções físicas, traduções ou uma partida contínua sem reposicionamento.

## RC176.0 — Limites de validação da interface

As cinco resoluções são renderizações do Canvas no Editor. A troca física do monitor exige validação em outra etapa. A consulta de capítulos é retrospectiva e só exibe capítulos alcançados. Slots antigos, recuperados ou sem imagem válida podem exibir apenas texto. Ver [RC1760](My%20project/QA/RC1760.md).

## RC175.0 — Limites de validação

O trecho de chuva noturna teve um quadro de 82,04 ms no Editor. Falta isolar a causa no Profiler. A campanha automatizada com posicionamento assistido cobriu uma rota de publicação. Restam as alternativas, o exame manual das demais famílias em todos os idiomas e a escuta em diferentes dispositivos. O relatório discrimina os testes de navegação, os estados simulados e os avisos de compilação.

## RC174.0 — Limites da validação de campanha

As duas rotas automatizadas usam posicionamento perto dos documentos. Ainda falta o percurso integral com jogadores sem roteiro. O teste na curva do posto usou saída 1920 × 1080 e câmera PSX 853 × 480. Um quadro na chuva noturna levou 108,29 ms. A amostra com lanterna na rota alternativa ficou abaixo de 60 FPS em 1216 × 624. Falta medir memória, carregamentos e outras regiões em sessões longas. O projeto ainda emite avisos de compilação, sobretudo CS0618.

As capturas foram feitas em português. As outras línguas passaram na conferência das tabelas e aguardam revisão linguística e visual. Falta avaliar a mixagem completa em fones e caixas. [Relatório, testes e comparações](My%20project/QA/RC1740.md)

## RC173.0 — Limites dos testes de campo

O teste da campanha posiciona o jogador perto das evidências e usa entradas virtuais. Os testes de travessia usam rotas separadas. Faltam uma exploração aberta com controle físico, revisão linguística e visual dos dez idiomas e uma sessão longa para medir travamentos e uso de memória. A comparação de imagens é feita pelo jogador. O caderno reconhece a abertura de um par de fotografias, sem classificar o conteúdo da imagem.

[Relatório e capturas de Play Mode](My%20project/QA/RC1730.md)

## RC172.0 — Alcance da validação

Os trajetos de QA cobrem os eixos principais e as ramificações, com trechos específicos de navegação e desempenho. Permanecem sem cobertura a exploração manual livre por toda a borda, um salvamento antigo do usuário e uma campanha completa de oito capítulos nesta revisão. Os tempos do Editor variam por região e por quadro. A meta de 60 FPS constantes não está comprovada para todo o mapa. [Medições por trecho](My%20project/QA/RC1720.md#desempenho).

## RC171.0 — Limites da validação regional

O teste percorreu o eixo do ramal e suas três derivações por roteiro. A grade de terreno não substitui um percurso manual pelas laterais das cercas e margens. Ainda falta reabrir um checkpoint da RC170 gravado dentro de cada construção. A saída do teste foi 1920 × 1080 com câmera PSX interna de 853 × 480. Cinco dos 2.473 quadros das travessias excederam 16,67 ms. Persistem avisos de compilação em scripts existentes. Não houve geração de executável.

## RC170.0 — Limites verificados

A rua marcou 59,10 FPS e a sala 103,56 FPS em amostras curtas no Editor a 1216 × 624. A meta em 1080p continua aberta. A classificação de terreno compartilhado usa também a posição e o clima. Falta conferir as transições de timbre em percurso contínuo. A auditoria de saves usou arquivos temporários e reabertura no mesmo processo. Há 391 avisos C# distintos na compilação principal, sem erros. [Detalhes](My%20project/QA/RC1700.md).

## RC169.0 — Limites do teste

O Editor mantém a tela física do Windows. A matriz de resoluções usa renderização do menu em superfícies do tamanho anunciado pelo monitor. Ainda falta conferir a mudança física de modo, frequências alternativas e cadência de quadros no player. O monitor de QA só anunciou 144 Hz. O teste de circulação começa em cada endereço e cobre a passagem frontal. Faltam retornos noturnos com o jogador parado na soleira e verificação prolongada dos trajetos. A RC169.0 não gerou executável.

## Beta 1 — Validação no Windows

- Confirmar F e Esc com teclado físico. A automação de janela não produziu resposta visível. Na dica de movimento em 720p o D ficou sozinho na segunda linha.
- Investigar o aviso de consulta da fila de diagnóstico do Direct3D 12 e revisar os 93 avisos da build. [Detalhes](My%20project/QA/Beta1.md).

## RC168.0 — Pendências da revisão de campanha

- Entre os endereços, a automação usa reposicionamento. Falta jogar a campanha inteira a pé, com entrevistas, percursos opcionais, retornos intermediários e exploração prolongada. Em partes da vila há folhas próximas às cercas e aos degraus. A primeira escada foi transposta em Play Mode.
- O ensaio de desempenho foi na Game View de 1216 × 624. A rua ficou abaixo de 60 FPS. Ponte e quarto variaram para baixo na comparação inicial. Repetir com perfil de CPU e GPU, 1080p e clima controlado.
- As respostas de luz são discretas e dependem da superfície e da posição da câmera. Confirmar legibilidade com a lanterna ligada e baixa exposição. Faltam escuta por fonte, revisão nativa e visual dos dez idiomas e limpeza dos avisos de APIs antigas. [Detalhes](My%20project/QA/RC1680.md).

## RC167.0 — Cobertura da primeira pessoa

- Uma execução chegou ao fim do percurso e o Unity registrou falha nativa em Baselib durante o encerramento. Ver o [registro das sessões](My%20project/QA/RC1670-checks.txt) para distinguir a saída do roteiro da saída do processo.
- As folgas foram medidas diante de uma folha de porta. Faltam quinas oblíquas, colisores finos em movimento e ensaio manual com controles físicos e diferentes campos de visão.
- A partida de 15 minutos usou tempo de simulação acelerado e reposicionamento em pontos de observação. Falta a primeira visita contínua em tempo real e medição de desempenho no PC alvo. Continuam válidas as pendências de licenças da RC166.0.

## RC166.0 — Conferências pendentes

Faltam testes em controles físicos Xbox e PlayStation, em modo tela cheia fora do Editor e no hardware alvo. A arte do ícone é um recorte de 512 px. As tabelas passaram na conferência de dados e as cartelas foram verificadas no Editor, com revisão linguística integral ainda pendente. Antes de distribuir, verificar [permissões e arquivos locais](My%20project/QA/RC1660-licencas.md), sobretudo as sete texturas, os quatro áudios do rádio, os modelos RC149 e o efeito gerado no ElevenLabs.

## RC165.0 — Limites da validação

Os eventos foram iniciados de forma dirigida após conferir elegibilidade. A frequência espontânea em sessões longas ainda precisa de observação. Seis amostras de borda e uma queda controlada não cobrem todo o perímetro. As rotas usam posicionamento controlado, avanço de tempo e preparação de dados. A mixagem foi aferida por janelas de amostras. Faltam avaliação auditiva, revisão das 19 chaves novas em nove traduções e medição de desempenho no PC de referência.

## RC164.0 — Apuração e legibilidade

- Ao pular a escolha antes de selecionar, prevalece a abertura sobre as casas. A mesma abertura é atribuída às partidas concluídas antes da RC164 e à exploração livre que completa os 16 registros.
- As correções ficam no caderno. A última ouvida antes da entrega orienta o parágrafo da reportagem. O caso da maré é opcional e não reescreve uma matéria já entregue.
- Os testes usam entradas automatizadas, posições controladas e coleta acelerada. Permanecem pendentes a leitura por falantes nativos, sessões integrais em ordem livre, avaliação auditiva da mixagem e medidas no PC alvo.

## RC163.0 — Limites da validação

- O perfil antigo sem máscara conserva apenas contagens. A migração infere a sequência e não conhece o tempo anterior. Uma cópia recuperada pode estar um checkpoint atrás. As fotos exigem a pasta Photographs.
- O ensaio entre processos usou perfis isolados e coleta automatizada. Ainda faltam percurso manual integral, falha física de disco, verificação de todas as combinações de objetos e medição de desempenho no PC alvo.
- A tradução assistida exige revisão humana, em especial nos diálogos e documentos. As quatro dimensões de tela foram verificadas no painel de vídeo. O teste das demais páginas usou a Game View de QA.
- Ao mover imóveis, verificar a identidade dos objetos vinculados à posição. Há avisos de uso de APIs obsoletas.

## RC161.0 — Cobertura de validação

A caminhada até o largo cobre o eixo da rua. Faltam os atalhos laterais e percursos com uma partida antiga. Os ensaios dos capítulos restauram estados de progresso. As imagens da Game View usam a resolução da janela de QA. A família da fonte de título depende das fontes instaladas no Windows. Desempenho em 1080p ainda sem medição.

## RC160.0 — O terceiro toque

As capturas usam horários e câmeras de ensaio. O teste de abrigo sob chuva abrangeu a casa 1. Os estados da investigação foram exercitados em memória. Ainda falta conferir um save antigo em disco e o tempo de espera real na margem. Persistem avisos de APIs obsoletas nos geradores históricos. Não há medição de FPS em 1080p.

## RC159.6 — Casas de ofício

Os interiores mantêm as dimensões externas originais. Há quatro distribuições por ofício. Os testadores do Editor observam posições de pé nas casas e verificam a passagem da varanda para a sala. Ainda é preciso percorrer a vila inteira sem saltos de posição, em nova campanha e após carregar um save. Os ensaios de áudio medem o sinal digital. A escuta em diferentes caixas e fones e o perfil da RTX 3050 permanecem pendentes. Há avisos de APIs obsoletas em scripts anteriores.

## RC159.5 — Interiores e som

A planta das casas ainda é compartilhada. O mobiliário e os tecidos variam por família de objetos. A montagem ocorre em Play Mode. As prévias estáticas da cena sem execução continuam com a marcenaria anterior. Os componentes RC17 com função de porta indevida recebem a vinculação correta antes de restaurar o estado ao iniciar.

A prova automatizada reposiciona Miguel e mede sinais digitais. Falta verificar o acesso a pé numa campanha longa, a persistência depois de reiniciar o Editor, a percepção em sistemas de som diferentes e o custo em 1080p no hardware alvo. As partituras sintetizadas aguardam masterização. A compilação ainda emite avisos de APIs obsoletas, incluindo FindFirstObjectByType.

## Investigação, comandos e chegada

O álbum continua associado à pasta de fotografias do jogador. Uma nova partida conserva as imagens anteriores. A leitura do caderno e a progressão são independentes das fotos. O croqui indica locais de interesse sem acompanhar a posição de Miguel.

A navegação de interface usa setas, Enter e Esc fixos. Olhar e disparar continuam no mouse. As 15 ações de teclado do jogo aceitam uma tecla por vez. Ainda falta conferir teclados físicos com layouts diferentes e a campanha completa com todos os atalhos personalizados.

## Nightfall

Os 32 bits reservados para os registros de fenômenos estão ocupados. Para adicionar mais ocorrências, é preciso ampliar o armazenamento antes de atribuir novos índices. O registro atual mantém a ordem dos 28 índices anteriores.

A névoa e o feixe no ar usam camadas transparentes. A projeção das frestas é uma luz com máscara que acompanha a orientação inicial do jogador. Ela não simula o caminho físico da luz por cada janela da cena.

## RC159.1 — Living Village · Ofícios e vizinhos

A lembrança de participação nos ofícios dura a sessão. Ela não entra no salvamento da investigação. Joana e Nilo mantêm os modelos e esqueletos anteriores à RC158. As mãos usam encaixes e rotação procedural, sem simulação de dedos individuais. O encontro perto da venda depende do horário e do caminho livre.

## RC159.0 — Living Village

Os trajetos usam desvio local, sem garantia de chegada em todas as combinações de obstáculos, chuva e interferência do jogador. O encontro depende de os vizinhos estarem livres ao mesmo tempo. A montagem dos objetos acontece no início da partida, por isso a cena em modo de edição ainda mostra os varais anteriores.

As novas conversas distantes são murmúrios sintetizados. Falta avaliar a mixagem por escuta em diferentes dispositivos. A captura de amostras do mixer não mede o volume percebido em fones.

## RC158.0 — Os seis moradores

A passada usa a distância percorrida e a altura do pivô. Falta ajuste independente de cada pé em degraus. A linha e a vara de Bento seguem o mecanismo da RC157. Os pesos de pele e as poses foram verificados em sequências curtas. Ainda pode haver interseções em poses extremas e transições interrompidas. O movimento labial acompanha o ritmo dos gestos, sem dublagem.

Os componentes visuais antigos permanecem desativados para recuperação e referências. Contar renderizadores ativos não mede o custo de CPU, GPU ou memória.

## RC157.0 — Ultimate Amazon

A rua foi o trecho mais pesado do ensaio em movimento, com 45 FPS no Editor em 1080p. As janelas de amostragem duraram dez segundos por trecho. O foco da janela mudou entre rodadas. A meta de 60 FPS contínuos não foi alcançada.

A validação usa avanço dirigido dos capítulos e dos encontros. Ainda faltam uma partida longa sem atalhos, revisão do áudio em fones e ensaios de cada casco em temporais. Enquadramentos de Bento podem variar conforme sua rotina. As músicas permanecem versões de trabalho. [Detalhes](My%20project/QA/RC157.md).

## RC156.0 — The Living Island

O teste da campanha automatiza a coleta e as conversas. Ainda falta percorrer a pé todas as rotas com um salvamento antigo, inclusive na chuva. Os testes dirigidos de fenômenos cobrem a seleção, a apresentação e o encerramento. O espaçamento de cada encontro em sessões longas ainda precisa de avaliação.

Os oito moradores se deslocaram nos períodos de dia e noite. A navegação local pode desviar de uma varanda sem atingir o ponto exato. Conferir os desvios e as ondas em outras fases da travessia. A medição no Editor não comprova 60 FPS. O áudio tem sinal medido no Unity, ainda sem avaliação de escuta prolongada ou masterização.

## RC155.0 — World Reconstruction

As imagens mostram os cascos ancorados e uma travessia. Ainda falta examinar todos os ângulos com chuva e verificar colisões manualmente nas varandas. As rotinas usam pontos de aproximação, sem navegação completa pelo interior das casas. A mata ainda contém copas repetidas da versão anterior. Faltam medições de CPU, GPU e memória em 1080p. As músicas continuam provisórias e há avisos de APIs antigas no Editor.

## RC154.0 — Living World & Campaign Overhaul

A viagem é uma volta guiada a partir do trapiche. Os testes em Play Mode avançam os capítulos por código. Falta uma partida completa com entrada manual, incluindo retorno à vila, salvamento da observação opcional da canoa, chuva e inspeção de todos os pontos do casco. A posição da câmera pode ocultar parte do evento atrás das árvores. Persistem avisos de APIs antigas em scripts existentes. Os tempos de quadro no hardware de referência, os masters externos e a escuta nos alto-falantes permanecem pendentes.

## RC153.0 — Atmosphere & UFO Horror Overhaul

O teste de visada das pistas não percorre os caminhos entre elas. Falta revisão manual de todas as casas, da visibilidade das luzes entre árvores, das animações durante rotinas longas e da água dentro dos cascos em movimento. A validação do mixer é digital. Permanecem pendentes a escuta em hardware físico, a produção musical externa, a revisão de anatomia e o perfil de desempenho a 1080p.

## RC152.0 — Original Soundtrack & Dynamic Music

As dez faixas são guias instrumentais originais de 24 a 40 segundos. A composição final, a gravação, a revisão de emendas dos loops e a masterização ficam para produção externa. A validação digital no Editor não inclui escuta nos alto-falantes do usuário nem a duração completa de uma campanha.

## RC151.0 — Total Immersion Overhaul

- A medição no Editor observa a saída digital. Seleção do dispositivo, mixagem do Windows, caixas de som e fones dependem da máquina. Se necessário, confira o volume geral e os grupos de áudio no menu e aplique as alterações. O teste offline que usa o relógio do jogo não é válido com o tempo pausado.
- Murmúrios, bichos, motor, rangidos e instrumentos são sínteses originais provisórias. A produção final se beneficiaria de gravações de campo autorizadas no Pará, ruídos domésticos e de embarcações, além de revisão de mixagem e dinâmica. O diálogo permanece escrito.
- Os personagens usam o esqueleto segmentado e a animação procedural anteriores. A transição de tecidos nas articulações, o contato das mãos com objetos, os percursos noturnos e o acabamento facial ainda precisam de revisão artística.
- Faltam a travessia manual dos oito capítulos, verificação de todos os interiores e margens sob chuva, inspeção prolongada das canoas e perfil de desempenho desta versão. Os números de FPS de versões anteriores não se aplicam à RC151.0.

## World & Narrative Reconstruction

O teste de visada procura uma posição livre de pé para cada registro. Ele não comprova o percurso inteiro até essa posição. A automação usa os métodos de interação do jogo e não simula todas as teclas. Faltam uma campanha manual, a troca de modo em diferentes capítulos e a inspeção de chuva nos limites dos telhados. As capturas das canoas e da margem são do Editor. Ondas e balanço ainda precisam de observação prolongada em jogo.

## Histórico da RC149

O lote RC149 encontrou a cena de exemplo como entrada da build, instaladores RC148 ainda sem cena salva, batentes interferindo em 13 portas e uso de uma propriedade da lanterna exclusiva do Editor na compilação Windows. Os reparos e seus testes constam em [RC1490_PROGRESS.md](RC1490_PROGRESS.md).

A cobertura automatizada ainda não inclui uma campanha completa com entrada real, todo o perímetro navegável e cada superfície dos barcos. A cena contém milhares de renderizadores e avisos de APIs obsoletas nos scripts históricos.

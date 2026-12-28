# Colares — 1977 | Uma noite em Colares

**Closed Beta · Horror & Atmosphere Overhaul**
Base local `6abccbb` · Sombra Games · Unity 6000.6.11f1 · URP · Windows / D3D11

[Abrir a galeria de 57 capturas](ClosedBeta.html) · [Ler os registros selecionados do Editor](ClosedBeta-testes.txt)

A canoa deixa Miguel na vila às 20h10. Miguel sabe que o barqueiro só volta às quatro. Quando os dois toques que Miguel ouviu na água se repetem dentro da primeira casa, ele tem uma noite para confrontar testemunhos sem expor quem falou com ele. A volta às 04h15 encerra essa espera, mas a origem do sinal continua em aberto. Esses horários, personagens e acontecimentos são ficcionais.

## Ritmo e continuidade

O horário depende do capítulo salvo. Os valores da coluna **Tensão** são parâmetros do diretor, não uma medição da reação dos jogadores. A luz lunar muda gradualmente entre as etapas. A coleção antecipada de uma pista não adianta o relógio.

| Etapa | Hora | Tensão | O que orienta a investigação |
|---|---|---:|---|
| 1 · A chegada | 20h10 | 0,045 | A venda e a luz do desembarque orientam Miguel. O bilhete e duas pancadas ligam o quarto à canoa. |
| 2 · Vozes da vila | 21h05 | 0,14 | Um relato no cais conduz a Bento. Passos continuam depois que ele para. |
| 3 · O sinal | 22h20 | 0,245 | Do mapa da oficina ao rádio vizinho. A interferência resiste à mudança de estação. |
| 4 · A luz sobre o rio | 23h35 | 0,405 | O clarão pode ser fotografado. Uma ocorrência opcional cede o lugar ao registro da missão. |
| 5 · Arquivos esquecidos | 00h25 | 0,49 | A data do posto põe o primeiro relato em dúvida. Há um caminho documental para quem não tirou a foto. |
| 6 · O silêncio da capela | 01h15 | 0,63 | O caderno do zelador leva a um sino que parece soar do lado errado. |
| 7 · Além da vila | 02h05 | 0,78 | O movimento de Miguel pelo ramal desencadeia passos e recuo da luz. Sem espera de olhar fixo. |
| 8 · O relato final | 03h10 | 0,91 | A carta, o registro da clareira e as entrevistas informam a escolha da manchete. |
| Epílogo | 04h15 | 0,105 | O barco retorna. A última janela ou o rádio encerra a travessia conforme a escolha. |

A campanha mantém um objetivo no alto e as conversas escritas. O tutorial da lanterna aparece ao deixar o desembarque. Relatos sobre dias anteriores continuam como lembranças. A exploração livre conserva o ciclo solar. Mantivemos os identificadores de documentos, os slots e o formato de save. As novas memórias usam o diário do próprio slot.

## Alterações no jogo

- **Luz e cenário.** Céu nublado, direção lunar, água escura e dessaturação seletiva do cenário PSX. A névoa fecha a vista embaixo da copa e no norte. O sub-bosque do trecho da capela passou de 2.648 para 2.990 elementos, com os mesmos 419 troncos sólidos. As capturas mostram a passagem ainda livre. A chuva cessa no quarto testado.
- **Casas.** Venezianas modeladas em cedro, pavios e luz indireta quente junto à entrada. Casas 6 e 12 ficam com as fachadas apagadas e fechadas, sem trancar objetos de missão. Os moradores recolhem-se em momentos diferentes e podem puxar a porta quando o vão está livre. Há respostas distintas sobre a canoa, o café interrompido e a origem dos passos.
- **Lanterna.** Mãos livres no desembarque. O refletor concentra o centro de luz no exterior e alarga o feixe até 69° junto a obstáculos. A intensidade baixa junto à parede. A configuração de sombra é aplicada ao acender. Não há consumo de pilhas.
- **Som.** Chuva sobre a cobertura, sons de madeira, vento, igarapé, insetos, passos e rádio têm níveis e posições distintos. A respiração usa ar filtrado em momentos de tensão. A música existente dá espaço ao ambiente entre cenas, sem reinício automático após cada entrevista. Não foi criada uma trilha substituta. A faixa de vozes ambientais indistintas não pôde ser gravada localmente pelo Sound e ficou fora dos assets. As falas permanecem em texto, sem murmúrios artificiais.
- **Progressão.** O diretor respeita uma pausa de 13 a 21 segundos após diálogo ou coleta antes de considerar novos eventos opcionais. O estado da cena e a interação da história têm precedência. O intervalo entre manifestações depende também da pressão, do local, da visada e das ocorrências já registradas.

## Fenômenos verificados

A primeira coluna identifica o sinal nos logs. Os três últimos são novos. Os sete anteriores foram reaproveitados ou refinados. As durações abaixo são as das sequências em tempo de jogo.

| ID | Condição narrativa e local | Duração |
|---|---|---:|
| 46 | Cap. 6, entrada da capela. Sino deslocado e figura diante da porta. | 15 s |
| 47 | Desde o cap. 5, trilha sob as árvores. Observador imóvel atravessado pela luz. | 17 s |
| 48 | Desde o cap. 4, rio a oeste. Reflexo extra e figura vista pela câmera. | 18 s |
| 49 | Cap. 2, tábuas do cais. A pancada percorre o casco. | 13 s |
| 50 | Desde o cap. 5, olhando uma janela da vila norte desocupada. | 16 s |
| 51 | Desde o cap. 3, segunda visita a uma casa. Retrato inclinado e porta deslocada. | 14 s |
| 52 | Cap. 3, próximo de um rádio ligado. Interferência atravessa o mostrador. | 12 s |
| 53 | Desde o cap. 4, corredor sem morador no vão. Pavio apaga, vulto cruza e folhas se movem. | 9 s |
| 54 | Desde o cap. 3, eixo da trilha. Passagem rápida entre os troncos. | 10 s |
| 55 | Desde o cap. 3, diante de casa apagada com porta fechada. Batidas e uma presença na fresta. | 11 s |

## Evidências de teste

O Editor usou o perfil de QA isolado `Living159`, cena `Colares_RC149`, diretório de slots de teste e os mesmos scripts, shaders e tabelas do projeto. **Nenhuma build foi gerada.** O teste usa entradas pelo Input System, aproxima Miguel entre locais, acelera parte das cenas e carrega os arquivos de disco. Não é uma partida humana contínua. Os nomes de ensaio abaixo correspondem às seções do registro.

- **origem / mata.** Mesmas onze posições de avaliação da RC2.1, mais chegada e cutscene. Na campanha noturna, reproduzimos os estágios lunares de cada capítulo para fotografia, mantendo o primeiro objetivo. Os nomes legados dos pontos, como `manha`, permanecem no log. O instante do corte na abertura varia. Os JPEGs derivam dos PNGs do Game View, todos com 1920 × 1080 pixels.
- **mata.** A inspeção encontrou 32.781 transforms, zero scripts ausentes e zero materiais inválidos. Passaram as 24 verificações de visada de portas. Na casa 1, uma tentativa de fechar com o jogador no vão foi rejeitada. O teste comandou a porta livre e mediu quatro folhas e rotação de 148,8° na primeira veneziana. No ensaio da mata, F produziu luz com alcance configurado de 45 m, cone de 45° e sombras suaves. As amostras de áudio na saída do ouvinte registraram sinal.
- **mata, sinais.** Em trecho isolado de exploração livre, foram testados os critérios por capítulo, seleção por localização, cancelamento antes do sino e dez ativações dirigidas. Todos os sinais tiveram saída medida no canal de efeito e no ouvinte. O teste confirmou ausência de repetição imediata, limpeza de efeitos e leitura do checkpoint com máscara `FFC000`, uma foto, retrato a −26° e porta preservada. O texto fixo antigo do contador dizia 72/72, embora o laço percorresse dez sinais por oito capítulos. O log passou a calcular o total. O teste isolado do evento 49 usou pouca luz ao entardecer. Na campanha ele só pode ocorrer à noite no capítulo 2. Estas ativações não estimam a frequência natural.
- **retorno.** Oito capítulos e epílogo. A cada retomada, ausência de sol e controle do personagem. Oito releituras do slot, nove documentos finais, uma foto no cais e três cruzamentos. Uma interferência opcional injetada no trapiche cedeu à missão sem se marcar como concluída. A travessia a pé no ramal chegou a Z = 206,80. Oito moradores registrados. Recolhimento persistente de Antônio e Raimundo no capítulo 3, Nilo no 5 e Celina no 8. O teste verificou presença de objetivo nas dez línguas em cada capítulo.
- **desvio.** Na primeira tentativa sem fotografia, o arquivo do capítulo 5 mudou logo após retomar. A comparação entre JSON e backup mostrou a mesma fase e os mesmos documentos. A única diferença do diário era `Colares.Portada.1` (recolhimento de Celina). O salvamento seguinte surgiu 0,52 s depois do anterior. Agora o movimento doméstico e a posição da porta acompanham o próximo checkpoint, sem trocar a cópia de segurança ou o ponto de retorno por conta própria. As aberturas manuais e as alterações narrativas continuam pedindo gravação.
- **semfoto.** Uma carta obtida antes de chegar à primeira casa não antecipou o capítulo 2. O relatório do posto substituiu a foto do rio. Oito checkpoints relidos com o mesmo carimbo de gravação, onze documentos no final e outra resposta na partida do barco. O epílogo permaneceu noturno.
- **jornada.** Repetição da rota com foto após a correção. Oito releituras com o mesmo carimbo de gravação e comparecimento dos oito moradores. A comparação dos JSONs finais de `semfoto` e `jornada` confirmou respectivamente 11 e 9 documentos, zero e uma foto, 4 e 3 registros de recolhimento, ambos com `completed=true` e `nextFilm=9`. A quantidade de moradores recolhidos varia com o percurso. As fotos da seção Campanha da galeria vêm de `retorno`.
- **volta.** Em novo processo do Editor, o slot da rota com fotografia abriu após os créditos, sem iniciar nova cutscene. Nove documentos, sete observações de campo (máscara 127), uma foto e campanha concluída. O caderno abriu pela tecla Tab. O enquadramento restaurado diante da mesa na clareira é muito escuro sem lanterna. A captura motivou uma correção localizada.
- **clareira.** A mesma luz de preenchimento das casas agora é reutilizada dentro da cabana abandonada, sem acender uma lamparina ou criar um novo foco permanente. O último ajuste foi compilado e testado ao reabrir o mesmo save, com a lanterna apagada. O Editor registrou a mesa iluminada, intensidade de 2,83 e sol zerado. A última seção da galeria traz os dois enquadramentos e o caderno. Os percursos completos foram realizados antes desse ajuste local.
- **Idiomas.** Após o último ajuste de reações, 1.337 chaves únicas, dez tabelas de 1.337 entradas, nenhuma célula vazia e IDs anteriores preservados. O teste de presença não garante a naturalidade de cada tradução.
- **Falhas intermediárias.** O primeiro teste da lanterna interrompeu na verificação conjunta de alcance, luz e sombras. Encontramos uma janela de atualização de sombras de até 0,5 s. A causa individual não ficou isolada naquele log. Ao instrumentar o teste, o acesso a uma classe interna gerou CS0122 no assembly do Editor. Retirado o acesso indevido, o ensaio seguinte verificou a luz logo após o toque e outra vez com o feixe estabilizado. O encerramento dos ensaios interrompidos de lanterna e save também registrou JobTempAlloc. A mensagem não reapareceu nas sessões finais aprovadas. Permanecem avisos de APIs antigas em scripts auxiliares.

## Desempenho no Editor

Ryzen 5 4600G, RTX 3050, 16.252 MB de RAM reportada, 1920 × 1080, VSync desligado e limite de quadros desativado. Cada linha tem 160 intervalos de quadros por versão, por relógio real, com a câmera parada. As amostras usam `origem` e `mata`. Foram feitas antes do último ajuste de escrita dos checkpoints. Chuva e iluminação, carga do Editor e processos concorrentes podem variar. As duas medições não isolam o custo de um único efeito.

| Vista | FPS base | FPS atual | Mediana atual | P95 base → atual | Pico atual | Quadros > 50 ms | GC0 | Alocação Unity |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Entrada da vila | 18,97 | 21,82 | 44,52 ms | 63,94 → 57,89 ms | 79,17 ms | 38 | 0 | 1.144 MiB |
| Rua sob chuva | 22,83 | 20,15 | 43,83 ms | 50,78 → 80,31 ms | 168,45 ms | 47 | 0 | 1.148 MiB |
| Ramal | 55,91 | 51,52 | 18,77 ms | 22,73 → 24,40 ms | 44,00 ms | 0 | 1.148 MiB |

**A meta de 60 FPS não foi atingida.** A chuva e o ramal tiveram médias inferiores às da base nesta rodada. A métrica de alocação vem do Profiler da Unity e não mede RAM total do processo nem VRAM. Antes do teste externo, perfilar a rua da venda e a chuva com amostras mais longas de CPU e GPU. Repetir em monitor calibrado, conferir as pistas da clareira sem lanterna e percorrer todas as portas com moradores em movimento. Ainda faltam avaliação humana da mixagem e do ritmo, revisão linguística e teste prolongado com salvamentos antigos.

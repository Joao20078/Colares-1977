# COLARES — 1977 | Beta 0.9.3 · Mystery & Horror Director

RC180 parte do commit local `e1f350a`. Esta revisão de Play Mode conserva os oito capítulos, os 16 documentos, os pedidos dos moradores e o epílogo. Os seis encontros são cenas de ficção opcionais e não acrescentam requisitos à investigação. A Beta distribuída continua intacta.

## O que procurar à noite

À beira do cais, olhe para o rio. Na mata, experimente parar e escutar antes de virar. A câmera continua disponível com **P** por padrão. As abas **Sinais** e **Fotos** guardam registros separados. Uma foto pode preceder a interpretação de Miguel.

| Ambiente | Mínimo de pistas | Duração | Direção da cena | Mesmo ponto em Play Mode |
|---|---:|---:|---|---|
| Cais | 4 | 16 s | Duas batidas sob as tábuas. A água se abre em três focos, cada qual à sua distância. | [Antes](Screenshots/Mystery180/Noite/antes-40.png) · [Durante](Screenshots/Mystery180/Noite/sinal-40.png) |
| Mata | 6 | 15 s | Algo passa de um lado para o outro. A luz recua sob o olhar. O passo extra espera Miguel parar. | [Antes](Screenshots/Mystery180/Noite/antes-41.png) · [Durante](Screenshots/Mystery180/Noite/sinal-41.png) |
| Casa | 4 | 14 s | Uma veneziana projeta listras sobre os objetos. A luz muda de cor e a madeira responde atrás dele. | [Antes](Screenshots/Mystery180/Noite/antes-42.png) · [Durante](Screenshots/Mystery180/Noite/sinal-42.png) |
| Vila | 8 | 17 s | Um grupo de luzes cruza a rua enquanto os lampiões perdem a força no sentido inverso. Um sino responde sob os pés. | [Antes](Screenshots/Mystery180/Noite/antes-43.png) · [Durante](Screenshots/Mystery180/Noite/sinal-43.png) |
| Rio | 10 | 20 s | O clarão desaparece. O reflexo atravessa a corrente e sobrevive sozinho na água. | [Antes](Screenshots/Mystery180/Noite/antes-44.png) · [Durante](Screenshots/Mystery180/Noite/sinal-44.png) |
| Clareira | 12 | 22 s | Um contorno se fecha com o olhar. Entre os troncos, ouve-se um remo onde não deveria haver canoa. | [Antes](Screenshots/Mystery180/Noite/antes-45.png) · [Durante](Screenshots/Mystery180/Noite/sinal-45.png) |

[Reflexo sem a fonte](Screenshots/Mystery180/Noite/reflexo.png) · [Visor](Screenshots/Mystery180/Noite/visor.png) · [Foto após recarga](Screenshots/Mystery180/Noite/negativo.png) · [Caderno após recarga](Screenshots/Mystery180/Noite/sinais.png)

Os valores da tabela habilitam o sorteio na campanha. Na exploração livre o seletor considera 16 pistas. Todos exigem escuridão de pelo menos 0,8 e ambiente compatível. O enquadramento do rio depende da margem e da direção do olhar. A clareira também pode aparecer no trecho de mata além da capela. Não há marcador ou contagem de encontros para o jogador.

## Direção e persistência

- O catálogo passou de 40 para 46 encontros. O diretor combina pressão da campanha, local, escuridão e chuva com pistas anteriores, deslocamento, tempo parado e uso da lanterna. A seleção desfavorece efeitos parecidos em sequência. Às vezes só se ouvem folhas, água ou madeira. A decisão de adiar acontece no máximo uma vez por ciclo.
- Os seis sinais usam luzes, malhas, fontes e efeitos já disponíveis. As camadas sonoras entram em tempos diferentes. Nos três primeiros, a música cede espaço ao ambiente. Nos três últimos, a faixa de tensão pode entrar depois que Miguel vê o sinal, entre 53% e 84% da cena. Não há faixa nova, voz ou fala sintetizada.
- O visor deixa uma cena em andamento continuar. A foto usa enquadramento e linha de visão, com prioridade para a missão do rio e as fotos de campo. O registro especial é único por fenômeno e slot. Fotografias comuns continuam possíveis. A anotação espera o detalhe narrativo, inclusive o passo de resposta, o sino ou o reflexo ainda visível depois do clarão. O caderno interrompe o fenômeno e os efeitos são recolhidos.
- Os identificadores anteriores foram preservados. Os novos ocupam os bits 8 a 13 da segunda página. O diário do slot recebe também `Colares.UltimoSinal180` e `Colares.Negativos180`, sem mudar o formato de JSON. O sorteio exclui os novos relatos já registrados. Moradores próximos podem reagir por escrito ao sinal recente.
- O conjunto de tabelas soma 1.099 chaves por idioma. Conferi as 12 novas chaves nos dez idiomas, 120 valores, contra o TSV. Há seis anotações e seis reações. A conferência estrutural não substitui revisão por falantes nativos.

## Validação e capturas

O Unity Editor 6000.6.11f1 usou D3D11 no perfil isolado `ControlsQA159`, com a cena `Assets/Scenes/Colares_RC149.unity` idêntica à do projeto. Os testes partiram de `Colares.EditorTools.DayCheck159.Run` com `-controls -thresholds`. Os cinco ensaios terminaram com código zero. O log de auditoria da cena indicou 32.781 transformações, nenhum script ausente e nenhum material inválido. A compilação manteve avisos de APIs obsoletas. O Editor registrou também falha na atualização do token de licenciamento, sem impedir estes testes.

[Extratos do Editor por execução](Mystery180-validacao.txt) · [Pasta com 31 capturas em 1920 × 1080](Screenshots/Mystery180)

| Execução | Resultado e alcance |
|---|---|
| baseline | Importação das dez tabelas, percurso inicial a pé e leitura da primeira pista. Executado antes de mudar a lógica do diretor. |
| alternative | Na primeira revisão, os 16 documentos foram coletados em ordem alternativa, com oito leituras de disco e [primeira manchete](Screenshots/Mystery180/Alternativa/manchete.png). [Epílogo](Screenshots/Mystery180/Alternativa/epilogo.png) · [Retorno](Screenshots/Mystery180/Alternativa/retorno.png). |
| night | Primeira passagem pelas seis cenas. A revisão do código revelou que o caderno podia antecipar o fim de uma cena interrompida. |
| dark | Na revisão final, abrir o caderno antes do sino impediu a anotação prematura. Foram testados os limites de seleção e os seis encontros em posições e horários controlados. Houve sinal de áudio em cada cena no emissor, nas vozes de efeitos e na saída do ouvinte. Luz, ruído e parâmetros de shader foram limpos. A câmera registrou o cais e o teste recusou novo registro especial. O arquivo foi relido com as seis notas e a foto. Nenhum dos seis sinais voltou a ser sorteado nas tentativas após recarga. |
| story | Na revisão final, a rota sugerida completou as oito verificações de campo, os 16 documentos, os seis pedidos, oito leituras do disco e a [segunda escolha de manchete](Screenshots/Mystery180/Campanha/manchete.png). [Epílogo](Screenshots/Mystery180/Campanha/epilogo.png) · [Retorno](Screenshots/Mystery180/Campanha/retorno.png). |

Respostas da campanha por capítulo · [1](Screenshots/Mystery180/Campanha/resposta-01.png) · [2](Screenshots/Mystery180/Campanha/resposta-02.png) · [3](Screenshots/Mystery180/Campanha/resposta-03.png) · [4](Screenshots/Mystery180/Campanha/resposta-04.png) · [5](Screenshots/Mystery180/Campanha/resposta-05.png) · [6](Screenshots/Mystery180/Campanha/resposta-06.png) · [7](Screenshots/Mystery180/Campanha/resposta-07.png) · [8](Screenshots/Mystery180/Campanha/resposta-08.png)

As duplas de imagens registram o ambiente imediatamente antes do sinal e durante a mesma cena. Não são comparações entre versões do jogo. O teste noturno usou 320 rodadas por sinal com escuridão e progresso variados. Em seguida, iniciou cada cena diretamente para testar todas. O [sorteio livre](Screenshots/Mystery180/Noite/escolha-livre.png) ocorreu 104,4 segundos de jogo depois da retomada do ensaio final. O diretor escolheu o toque metálico na rua, evento 13 do catálogo anterior. O caderno o interrompeu sem reinício imediato. O relógio de teste estava acelerado. Esses dados não medem a frequência natural das seis novidades.

## Desempenho da rota sugerida no Editor

RTX 3050, Ryzen 5 4600G, 16 GB, janela de jogo a 1080p, filtro PSX, VSync desligado e sem limite de quadros. As amostras curtas não comprovam 60 FPS sustentados. Os números abaixo não são da execução acelerada dos seis encontros.

| Trecho | Quadros | FPS | Mediana em ms | P95 em ms |
|---|---:|---:|---:|---:|
| cais | 96 | 57,97 | 16,35 | 25,03 |
| quarto | 96 | 78,76 | 11,95 | 15,75 |
| noite | 96 | 52,89 | 18,37 | 25,53 |
| lanterna | 96 | 62,07 | 15,37 | 18,44 |
| ponte | 96 | 102,27 | 9,60 | 11,67 |

## Arquivos e reprodução

Em `Assets/Colares` foram alterados `AnomalyDirector.cs`, `AmbientSound130.cs`, `Audio/Music/DynamicMusic.cs`, `CinematicAtmosphere133.cs`, `Phenomena12.cs`, `StoryEvents1211.cs`, `InteractionFocus120.cs`, `PhotoArchive45.cs` e `VillageDialogue10.cs`. A implementação parcial do diretor fica em `Mystery180.cs` com seu próprio `.meta`. Os ensaios estão em `Editor/ControlsCheck159.cs`, `Editor/PassageCheck168.cs` e `Editor/HorizonCheck165.cs`. A localização usa `Localization/Colares.tsv`, a tabela compartilhada e os dez arquivos em `Assets/Resources/Colares/Languages`.

Para reproduzir no perfil descartável, acrescente `-campaign168 -route178 -mystery180` ao ensaio de controles. Para a campanha use `-campaign168 -director174 -horror173 -beta177 -route178` com `-quests179` na rota sugerida ou `-detour168` na alternativa. Os testes de campanha usam interação por teclado com reposicionamentos entre locais. Os arquivos de QA não devem substituir o perfil pessoal.

Ainda faltam uma campanha inteira sem reposicionamento, uma segunda rodada da rota alternativa após a última correção, fotografar os cinco outros fenômenos, ouvir o balanço em fones, medir intervalos de forma natural em várias partidas, ler saves de jogadores de versões antigas e revisar os comentários de cada morador em cada idioma. Não houve build ou publicação.

# COLARES — 1977 | Narrative & Gameplay Director

RC179 em desenvolvimento sobre a Beta 0.9.1 r2, base local `0940ec5`. Unity 6000.6.11f1, URP e D3D11. A build da Beta ficou intacta. Os arquivos de teste ficam no perfil separado ControlsQA159.

## Como jogar

A indicação no alto à esquerda mostra o próximo passo e desaparece. Use o comando de objetivo (F7 por padrão) para consultar o destino com mais detalhes. No quarto, a tecla de sintonia (T) inicia a escuta. Siga a direção dos dois toques e pare um instante. Se estiver olhando para um rádio ligado, a sintonia pertence ao aparelho. A saída pela porta dá continuidade à campanha mesmo se a escuta ficar para depois.

Abra o visor com P. O anel partido se estabiliza com a câmera e a escala acompanha a distância da superfície central. O disparo só confirma um registro de campo se o detalhe correto estiver visível, à distância e no enquadramento previstos. Fotos livres continuam possíveis. Os quatro locais dependem das respectivas anotações de campo. O clarão no cais oeste depende da posição, da linha de visão e do instante em que a luz se firma. A assistência é opcional. No caderno, use Fotos e P para comparar. Com três ou mais imagens, T alterna a foto da direita. A imagem original do horizonte pertence ao acervo da campanha.

Em uma conversa, escolha **Posso dar uma mão?**. Em Entrevistas, os pedidos abertos aparecem antes dos resolvidos. A opção **Contar o que descobri** surge quando Miguel tem o documento e a observação necessários. Termine a leitura da resposta para registrar a conclusão. É possível conferir tudo antes de conversar. Nenhum pedido aumenta a contagem de documentos da campanha.

## Direção narrativa e consequências

A investigação de Miguel preserva a distinção entre a inspiração histórica na Operação Prato e a ficção. Os pedidos, as famílias e os fenômenos do jogo são ficcionais. O dilema de Miguel é publicar algo verificável sob pressão do jornal e preservar a confiança dos moradores. A última resposta recebida antes do envio fica nas anotações particulares do epílogo. A publicação mantém as opções de manchete e as regras anteriores sobre as fontes.

| Trecho | Problema de ritmo ou interpretação | Tratamento |
|---|---|---|
| A chegada | O segundo papel encerrava a cena enquanto o jogador ainda procurava a origem do ruído. | A carta e a última anotação mantêm o capítulo 1 dentro da casa. O pedido de Celina dá significado familiar aos toques. |
| Vozes da vila | O contato com um morador já habilitava perturbações. | O testemunho de Bento ganha um contraponto na caminhada pelo cais. A preocupação dele é a segurança do filho. |
| O sinal | O defeito do rádio parecia uma ocorrência sem consequência. | Raimundo precisa sustentar sua versão diante do patrão. Testar a sintonia e ler o registro libera o que ele ouviu na canoa. |
| A luz sobre o rio | Um disparo mal enquadrado parecia ter sido aceito como prova. | O negativo do clarão tem legenda e identificação próprias. Uma tentativa livre não resolve a observação. |
| Arquivos esquecidos | A hora do atendimento podia ser confundida com a hora da luz. | Francisca explica o registro. Para novos negativos, comparar o clarão com a fotografia do horizonte faz parte da resposta. |
| O silêncio da capela | O fechamento da capela dava margem a uma conclusão fácil sobre Luzia. | Testar o eco e consultar o caderno revelam por que ela quer reunir a comunidade. |
| Além da vila | A trilha funcionava principalmente como ligação entre locais. | A observação no ramal e o mapa ajudam Antônio a decidir se vai acompanhar o irmão. |
| O relato final | A sequência podia entrar enquanto Miguel manipulava uma prova. | A direção espera o fim da ação e deixa uma pausa mais longa antes da decisão editorial. |
| Epílogo | O contexto pessoal da apuração se perdia na matéria. | A página privada guarda o último retorno. A hipótese sobre a causa permanece em aberto. |

São seis histórias curtas que combinam investigações de campo já existentes com novos pedidos, falas e consequências escritas. As promessas dos moradores são narrativas. Não há simulação de uma nova viagem de pesca ou reunião na capela, nem recompensas por pontos de amizade.

## Decisões técnicas

- `CampaignDirector174`, `VillageDialogue10`, `Objectives1201`, `Notebook107` e `Narrative121` preservam a ordem livre dos documentos. O diário do slot guarda dois conjuntos de seis decisões, o último confidente e a comparação do clarão. Não há nova tabela de progresso paralela.
- `Investigation11`, `Cinematic15`, `Arrival159`, `RadioInteraction29`, `Studio162` e `StoryEvents1211.Field173` tratam a permanência no quarto, a escuta e a passagem à próxima cena. Sair com a câmera aberta ou durante o experimento adia a cena. O recorte espacial usa os dois documentos da casa como referência. Caminhos fora da ordem continuam livres.
- `PhotoArchive45`, `FirstPerson167`, `Editor/Reportagem165` e `Resources/Reportagem165.asset` atualizam o visor, a animação do disparo e a malha da máquina de 35 mm. Ocular de borracha com aro, sapata e contador elevam a malha principal de 10.830 para 12.474 vértices. Os nove IDs serializados e o .meta original foram preservados.
- `StoryEvents1211`, `AnomalyDirector`, `CinematicAtmosphere133`, `AmbientSound130` e `Audio/Music/DynamicMusic` separam conversa, lembrança da pista e evento ambiental. A entrevista segura a faixa, mantém o ambiente, suaviza o volume e dá uma pausa aos fenômenos. As aparições dependem dos documentos e dos locais, sem alternância musical de suspense a cada 43 segundos. As faixas em loop podem retomar a posição anterior. Nenhuma voz foi adicionada.
- `Campaign163`, `Checkpoints163` e `HouseDoor91` preservam JSON v2, verificação de integridade e backup. O save reconhece tanto a identificação antiga de capítulo 2 quanto a nova identificação de capítulo 1 com os dois documentos do quarto antes do próximo filme. O gravador recebe uma cópia dos dados. Um novo pedido de salvamento durante a escrita permanece pendente. Retomar, trocar de slot e encerrar aguardam a gravação em andamento.
- `Localization/Colares.tsv` e a coleção em `Assets/Resources/Colares/Languages` têm 1.087 IDs por idioma. Os 220 valores novos foram comparados com a fonte nos dez idiomas. Falta revisão linguística por falantes de cada idioma.
## Travada ao abrir portas

A abertura solicita um checkpoint. O pico se repetia na gravação, cerca de 0,22 s depois da tecla E. Antes da mudança, o maior tempo medido para testar o arco da folha foi 0,131 ms e o maior tempo de uso foi 3,896 ms. A gravação chegou a 43,123 ms e a miniatura a 15,276 ms na thread principal. Nos cinco ciclos originais só houve uma coleta de geração 0. Não apareceu evidência de carregamento do interior ou instanciamento de modelos no trecho de uso da porta. Não houve rastreamento global de todos os shaders.

Usei `Unity.Profiling.ProfilerRecorder` no Editor, com marcadores em E, no arco, na gravação, na captura de estado e na miniatura. O teste também coleta Main Thread, GC Allocated In Frame, o contador de coletas e `Time.unscaledDeltaTime`. Cada execução alterna abrir, fechar, abrir, fechar e abrir na mesma porta do quarto. São 80 quadros por acionamento, 400 por rodada, com E no índice 8. A tela do ensaio de portas mede 1216 × 624 e o alvo PSX 935 × 480 na RTX 3050. Dados em milissegundos, exceto as duas contagens à direita.

| Ensaio | Quadro p50 | p95 | Máximo | Uso máx. | Arco máx. | Save máx. | Imagem máx. | > 33,33 ms | GC |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Original | 11,051 | 14,212 | 69,725 | 3,896 | 0,131 | 43,123 | 15,276 | 5 | 1 |
| Leitura assíncrona | 12,626 | 21,015 | 32,063 | 4,104 | 0,131 | 1,486 | 16,166 | 0 | 0 |
| JPEG assíncrono | 12,602 | 17,343 | 42,095 | 4,502 | 0,054 | 1,049 | 14,952 | 1 | 1 |
| Escrita assíncrona | 13,650 | 20,228 | 30,803 | 4,398 | 0,042 | 1,139 | 0,048 | 0 | 1 |
| Repetição | 12,094 | 15,187 | 22,146 | 3,947 | 0,062 | 0,709 | 0,026 | 0 | 0 |

O trabalho de JSON, verificação, sincronização com disco e substituição do arquivo saiu da thread principal nos checkpoints automáticos posteriores ao primeiro. A miniatura usa leitura assíncrona de GPU, codificação de JPEG em segundo plano e uma fila de gravação por slot. A primeira rodada intermediária ainda codificava e gravava a miniatura na thread principal. A segunda isolou a escrita em disco. Nas linhas finais a coluna de imagem mede o despacho da escrita. O custo de gravação no disco continua existindo fora do quadro. A captura de estado está incluída em Save. Não some todos os marcadores. O intervalo de quadro pode refletir trabalho da amostra anterior.

No primeiro ensaio com escrita assíncrona, o pior quadro caiu de 69,725 para 30,803 ms. Em nova repetição o pico foi 22,146 ms. A mediana e o percentil 95 ficaram mais altos do que na linha de base. O resultado sustenta a redução das travadas longas observadas nessa porta. Falta medir outras casas e perfis. A captura manual, o primeiro save e a alternativa sem leitura assíncrona de GPU ainda podem causar picos. Não há comprovação de 60 FPS estáveis a 1080p.

[Registros por quadro em microssegundos e bytes](Narrative179-portas.csv) · [Trechos dos logs do Editor](Narrative179-validacao.txt)

## O que o ensaio cobre

O Editor compilou e as oito execuções registradas terminaram com código 0. Permanecem avisos de APIs antigas, inclusive CS0618. As duas campanhas guiadas passaram pelos oito capítulos e o epílogo com a segunda manchete. Cada uma recuperou do disco oito checkpoints, as 16 evidências distintas, os oito registros de campo e as seis respostas pessoais. Na segunda, também recarreguei o quarto antes do capítulo 2 e conferi o par de imagens de Francisca. O registro final de cada campanha é JSON v2, com próximo filme 9, sem repetição do epílogo. O identificador e a data da miniatura coincidiram com os dois saves finais.

O percurso de chegada com medição de porta e fotografia registrou 74 verificações positivas. Miguel caminhou do desembarque até a cômoda, entrou pela porta, conversou com Raimundo sem aparição ou troca de faixa na amostra e abriu o arquivo. A seguir, o teste posicionou a câmera nos quatro locais de fotografia. As quatro evidências foram aceitas, o disparo fora do quadro e a repetição ficaram como fotos livres, o obstáculo ocultou a marca e a troca da foto direita funcionou. A comparação visual levou à retirada do aviso antigo quando o alvo entra em foco e do atalho de giro duplicado durante a comparação.

Em outra partida, com a tecla E e as setas, abri o [pedido de Dona Celina](Screenshots/Narrative179/Fotos/pedido-inicial.png) antes da escuta. Após a releitura do JSON, o [pedido continuou aberto](Screenshots/Narrative179/Fotos/entrevistas-pendentes.png) sem resposta, com uma evidência, seis fotos distintas e os quatro registros fotográficos no mesmo espaço. Essa rodada usa a opção de Editor `-proof179` em lugar de `-door179`.

A pasta contém 57 PNGs produzidos pelo Play Mode. A seleção da campanha é da segunda passagem, em português, e os registros da porta e dos alvos vêm do teste de chegada. Todos os arquivos são capturas do Editor.

O ponto de entrada dos ensaios foi `Colares.EditorTools.DayCheck159.Run` com `-controls -thresholds` no ambiente de QA já existente, cena `Assets/Scenes/Colares_RC149.unity`. A cena local e a de QA têm 80.692.998 bytes e o mesmo SHA-256, iniciado por `4515d9741d8ccad0`. Os testes são restritos ao Editor. `DoorProfile179` registra os tempos, `LandingCheck178` faz o percurso inicial, `Review169` testa as chapas, `FieldCheck173` cobre campo e moradores e `PassageCheck168` conduz os capítulos. O ensaio de campanha usa relógio acelerado em cenas e reposiciona o ator entre endereços. Ele não mede a duração de uma partida natural.

- Campanha guiada com `-campaign168 -director174 -horror173 -beta177 -route178 -quests179`.
- Chegada, porta e fotografias com `-campaign168 -first178 -walk178 -archive178 -door179 -plates179`.

## Capturas reais do Play Mode

| Antes | Depois |
|---|---|
| ![Chegada anterior](Screenshots/Narrative179/Antes/01-primeiro-passo.png) | ![Objetivo no alto](Screenshots/Narrative179/Depois/01-primeiro-passo.png) |
| ![Visor anterior](Screenshots/Narrative179/Antes/05-visor.png) | ![Visor de 35 mm](Screenshots/Narrative179/Depois/05-visor.png) |

| Campanha | Testemunhos | Fotografia |
|---|---|---|
| [Objetivo no quarto](Screenshots/Narrative179/Campanha/quarto-antes-de-sair.png) | [Bento no cais](Screenshots/Narrative179/Campanha/pedido-0.png) | [Distância](Screenshots/Narrative179/Fotos/distancia.png) |
| [Escuta](Screenshots/Narrative179/Campanha/escuta.png) | [Celina e a filha](Screenshots/Narrative179/Campanha/resposta-morador-1.png) | [Tentativa](Screenshots/Narrative179/Fotos/tentativa.png) |
| [Retomar no quarto](Screenshots/Narrative179/Campanha/retomada-quarto.png) | [Raimundo e o rádio](Screenshots/Narrative179/Campanha/resposta-morador-2.png) | [Foco](Screenshots/Narrative179/Fotos/foto-0.png) |
| [Ramal](Screenshots/Narrative179/Campanha/ramal.png) | [Luzia e o sino](Screenshots/Narrative179/Campanha/resposta-morador-3.png) | [Clarão](Screenshots/Narrative179/Campanha/luz-rio.png) |
| [Ampliação](Screenshots/Narrative179/Campanha/ampliacao.png) | [Antônio e o irmão](Screenshots/Narrative179/Campanha/resposta-morador-4.png) | [Conferir o horizonte](Screenshots/Narrative179/Campanha/contato.png) |
| [Epílogo](Screenshots/Narrative179/Campanha/plano-epilogo.png) | [Francisca e a hora da consulta](Screenshots/Narrative179/Campanha/resposta-morador-5.png) | [Trocar a cópia](Screenshots/Narrative179/Fotos/dupla.png) |

## Pendências de playtest

- **Alta**. Repetir o ensaio em residências com equipamentos e interiores diferentes, em resolução nativa e em discos mais lentos. Testar saída forçada durante a escrita, troca rápida de slot, backup corrompido e importação de saves antigos em cópias descartáveis.
- **Média**. Percorrer a campanha sem reposicionamento e com rotas divergentes. Testar os pedidos antes da coleta, abandonar e retomar cada etapa e testar a outra manchete. Medir o intervalo percebido entre aparições com fones e caixas de som. Os logs verificam estados de reprodução e fontes, sem medição acústica do sinal de saída.
- **Média**. Conferir os textos e as quebras de linha dos idiomas com maior expansão, o visor em ultrawide e o caderno com fonte ampliada. As capturas desta rodada usam português brasileiro.

# Colares — 1977 · A segunda via

**Revisão narrativa da campanha noturna**

Sombra Games · cena `Assets/Scenes/Colares_RC149.unity` · base `48f1934`

[Galeria comentada](Narrativa.html) · [Trechos do registro do Editor](Narrativa-testes.txt)

Contém o desfecho. Os acontecimentos de Miguel, os moradores, suas falas, os documentos e a matéria são ficcionais. O jogo usa os relatos sobre Colares como inspiração. A origem da luz continua em aberto. Os avisos localizados de ficção permanecem na abertura e no encerramento. Nenhum documento de jogo é apresentado como fonte histórica.

## O que mudou na investigação

Uma vez, em Belém, Miguel prometeu sigilo e o nome da fonte saiu na capa. Ele ainda carrega o recorte. Na chegada, a maré dá a ele apenas uma noite e a redação quer outro nome. O papel-carbono vira uma pista sobre o próprio repórter. A dúvida que começa na canoa volta no último depoimento e na viagem de saída.

| Trecho | Problema encontrado | Decisão narrativa e interação |
| --- | --- | --- |
| 1 · A chegada | A espera pelo barco e o compromisso do jornalista pareciam assuntos separados. | O recorte, a maré, o café no quarto e o bilhete ligam o prazo do jornal a Bento. Os dois toques do casco voltam dentro da casa. A saída do quarto continua sob controle do jogador. |
| 2 · Vozes da vila | A conversa de Celina podia ser marcada ao abrir a resposta. Contradições não alteravam a travessia final. | Bento quer proteger o neto. Miguel pode dizer se respondeu à batida ou mudar de assunto. Celina pode contradizer o gesto ou o lugar do som. A pergunta volta se a conversa for interrompida. Há uma réplica de Bento ao voltar ao assunto. |
| 3 · O sinal | A mão no mostrador e o depoimento se referiam ao fim da tarde. | O registro do rádio, a graxa na mão, o relógio e o mapa agora divergem entre 21h05 e 21h12. Perguntar a Raimundo explica por que nenhuma das horas basta para datar a luz. |
| 4 · A luz sobre o rio | A cena falava em guardar a câmera antes do disparo. Uma dedução citava a própria foto mesmo pela rota de papel. | Miguel tenta reunir a margem e a luz na mesma chapa. Pela outra rota, a vizinhança ainda vê a janela depois que Joana fecha a venda. A origem da imagem fica em dúvida. |
| 5 · Arquivos esquecidos | A cena inicial do posto antecipava o resultado da consulta. | A entrada depende da fonte disponível. Francisca contesta a contagem de casos com a história de uma sandália. Uma ficha pode registrar só a chegada de uma família. A hora do clarão permanece incerta. |
| 6 · O silêncio da capela | O mesmo esboço mostrava árvores num texto e bancos em outro. | O desenho mostra uma proa entre os bancos. A corda tem dois nós. Luzia pode explicar que o desenho marca onde ouviram a quilha. A areia aparece no depoimento e Miguel não a apresenta como algo que tocou. |
| 7 · Além da vila | O destino da trilha era pouco motivado e a pergunta da cabana surgia cedo. | Antônio reconhece o passo do irmão que leva farinha pela ponte. O bilhete recolhe recados dobrados com os nomes escondidos. O som e a foto pendurada preparam a dúvida sobre quem veio pelo ramal. O caderno distingue a pista no papel da travessia pessoal. |
| 8 · O relato final | A carta pedia sigilo sem mostrar o custo da exposição. A narrativa podia presumir uma resposta na canoa. | O trabalho da testemunha depende da travessia. Na cabana, a própria madeira parece responder. A conclusão leva em conta se Miguel bateu, ficou quieto ou não respondeu à pergunta. A via de confiança continua válida sem exigir a leitura da cabana. |
| Epílogo | A matéria pouco distinguia o caminho percorrido. | A escolha de manchete e de fonte continua com o jogador. A prova confrontada altera a matéria. No retorno, a ordem ou a posição da terceira batida pode mudar. O último nome a aparecer no verso é o do próprio Miguel. |

## Entrevistas, redação e ritmo

- O relato principal tem duas partes, um depoimento e um detalhe. As conversas já ouvidas deixam espaço para perguntas de retorno. Joana testa uma hipótese verificando o caixa. Nilo desconfia do próprio instrumento e corrige o mapa a lápis. A família, o trabalho e a confiança explicam por que as pessoas discordam ou se calam. As conversas seguem por escrito.
- A página de comparação do cais passa a registrar o relato de Celina. Se Miguel se lembra de ter batido e ouve Celina, a resposta sonora chega antes das duas batidas na volta. Na versão em que Miguel se cala, a resposta soa sob seus pés. Sem essa entrevista, os finais anteriores continuam disponíveis.
- Na matéria por evidências, o texto dá precedência ao negativo confrontado, depois aos horários de Raimundo e ao desenho interpretado por Luzia. Sem esses cruzamentos, usa o relato de campo ou as fichas. A via de depoimentos mantém a autorização, o sigilo e a redação impessoal. As informações privadas continuam separadas.
- A conclusão usa a área já existente no alto à esquerda. Pegar uma página reinicia a passagem. Há 1,65 s de respiro após a coleta, a janela de leitura localizada e a saída gradual. Esses valores são parâmetros, não medidas de duração da campanha. O avanço voluntário continua disponível. As sequências opcionais e a pausa manual foram mantidas.
- A pontuação passa a separar frases, pausas curtas, linhas e sequências como reticências. O orçamento de leitura acompanha a tradução, a velocidade escolhida e o alfabeto. O controle de câmera continua ligado à duração da legenda.

## Compatibilidade

Os dez documentos retrabalhados usam os mesmos índices de investigação (0, 2, 3, 6, 7, 9, 10, 13, 14, 15) e chaves de texto resolvidas ao abrir a página. As cenas, as posições, os GUIDs, a ordem das evidências e os arquivos de fotografia foram preservados. O leitor continua podendo consultar o texto em português na inspeção.

O JSON continua na versão 2. A flag opcional `Colares.NightEdition` segue no dicionário de diário do slot. O bit 0 marca uma edição nova. Os bits 1 a 4 guardam respectivamente a resposta de Celina e as provas da foto, do rádio e da capela. A ausência da flag em uma edição já publicada conserva os ramos antigos. Uma partida em curso cria a flag ao fechar a matéria. Ela congela a escolha de fontes, sem salvar frases traduzidas. O texto das chaves existentes acompanha a revisão. Não é necessário apagar, mover ou converter saves.

## Auditoria de conteúdo

A revisão considerou o roteiro dos oito capítulos e do epílogo, as falas e reações dos oito entrevistados, os 16 documentos principais, os oito textos de arquivo opcional, os objetivos e o disparo de cenas e eventos. A leitura das fontes não equivale a ter acionado todas as combinações em jogo. A busca por termos extraterrestres explícitos na coluna em português não encontrou ocorrências de “OVNI”, “extraterrestre”, “disco voador” ou “alienígena”. A revisão se concentrou nas inferências de Miguel e na confiabilidade das fontes.

| Evidências da cena | Continuidade verificada no texto |
| --- | --- |
| 0 e 7, carta e anotação | O café e a maré apontam para o cais. O recorte explica a cópia que ficará na vila. |
| 6 e 1, testemunha e pescador | O motor para, mas o casal discorda sobre a margem. Ver o reflexo não determina a origem. |
| 4 e 2, mapa e rádio | A graxa apaga parte do apontamento. O mostrador de ponteiros e as cifras do caderno concordam com as duas horas declaradas. |
| 5 e 9, foto antiga e carta da venda | A palavra “poente” pode ser confrontada com a janela refletida. A imagem do cais é uma prova distinta. |
| 8 e 15, ficha e rascunho | A data de consulta e a ficha de 1969 não viram a data da aparição atual. A presença no posto não confirma que todos viram o mesmo fenômeno. |
| 10 e 11, desenho e relato familiar | O desenho é uma indicação de lugar. Mãe e filha podem lembrar de sons diferentes. |
| 3 e 12, bilhete e mapa do leste | Recados dobrados resguardam os nomes. A ponte, o ramal e o igarapé situam a pista da cabana. |
| 14 e 13, carta e caderno da cabana | A testemunha precisa cruzar a ponte novamente. O gesto descrito na parede retoma o casco da chegada. |
| Arquivo opcional | Vigia, carta e rota preservam a dúvida. Recibo e prato solto permitem uma explicação comum para o tinido. A tira de filme, o vidro do rádio e a cópia sem assinatura retomam três pistas, sem obrigar a coletá-las. |

## Localização e arquivos

O catálogo em `Localization/Colares.tsv` e as onze tabelas em `Assets/Resources/Colares/Languages` foram sincronizados pelo importador do projeto. São 1.372 entradas em português brasileiro, inglês, espanhol, francês, alemão, italiano, russo, chinês simplificado, japonês e coreano. As 1.346 chaves anteriores mantiveram posição e identificador. Houve 34 revisões e 26 inclusões. Foram verificados 13.720 campos preenchidos. As 60 linhas tocadas têm valores distintos em cada idioma. Esse teste detecta lacunas e cópias literais, sem atestar qualidade linguística.

No diretório `Assets/Colares`, a lógica fica em `CampaignDirector174.cs`, `Cinematic15.cs`, `Investigation11.cs`, `Narrative121.cs`, `Narrative121.Decisions17.cs`, `Notebook107.Cross15.cs` e `VillageDialogue10.cs`. `PhotoArchive45.cs` e `InteractionFocus120.cs` tratam a confirmação fotográfica e o término da gravação. Foram estendidos os ensaios existentes `Editor/ControlsCheck159.cs`, `Editor/FieldCheck173.cs` e `Editor/PassageCheck168.cs`. Nenhum gerador histórico foi reexecutado para alterar a cena de produção.

## O que o Editor verificou

Unity 6000.6.11f1, DX11, Play Mode, projeto de QA isolado `ControlsQA159`, mesma cena e scripts do jogo. As sessões finais terminaram com código de teste zero. O ensaio usa entrada do Input System, foco, coleta, exposição e salvamento em disco. Posiciona o jogador perto de pontos de interesse e em algumas aproximações de NPCs. O tempo de captura é controlado. Não foram gerados executável nem instalador.

| Sessão | Estado observado |
| --- | --- |
| canoa | Oito capítulos e epílogo. Nove documentos e uma foto do rio. Miguel diz que bateu. Cancelar e repetir a pergunta a Celina funcionou. Resposta antes do par de batidas, matéria com a canoa no negativo. Edição 7. |
| papel | Oito capítulos e epílogo. Onze documentos, nenhuma foto obrigatória. A carta da venda foi lida antes da primeira pista sem pular a chegada. Miguel diz que ficou quieto. Celina contradiz a posição do pé de Bento. A matéria distingue consulta e clarão. Edição 3. |
| volta | Outra sessão do Editor reabriu a campanha de canoa, com nove documentos, uma foto, sete observações, a edição 7, o desfecho correto e a página do caderno. |
| moradores | Oito capítulos e epílogo, com cenas opcionais. Nove documentos e uma foto. Foram lidas 26 respostas de teste, três assuntos para cada um dos oito moradores e duas perguntas extras para Raimundo e Luzia. A prévia de Raimundo mostrou as duas horas. Ao dispensar a pergunta do casco a Celina, a viagem manteve a ordem anterior. Edição 29. |

Os três percursos terminaram com a leitura do checkpoint de cada capítulo, 24 restaurações ao todo. O teste comparou máscara de documentos, cursor das cenas, capítulo finalizado, observações, memória de Bento e respostas de investigação. O indicador de luz diurna ficou zerado nas 24 entradas de capítulo. A ferramenta de cena contou 32.781 transformações, um jogador, 24 portas articuladas, nenhum script ausente e nenhum material inválido no escopo do verificador.

A sessão de moradores abriu também uma cópia isolada de um JSON de QA anterior à mudança, com a edição ausente, nove documentos e uma foto. O cursor continuou em 9, sem repetir o epílogo. O texto de campo e a resposta antiga foram recuperados. O arquivo de origem foi comparado byte a byte e permaneceu intacto. Não foram usados os saves pessoais do jogador.

As entradas dos 16 documentos retornaram textos localizados nos dez idiomas. Os oito objetivos foram alternados entre os dez idiomas em duas rotas. O teste capturou o visor, a pausa, as transições, as decisões editoriais e a cartela de ficção. Nos dois ensaios com monitoramento do diretor de terror, o verificador registrou zero conflitos nas amostras. Isso não comprova que todas as combinações de fenômenos sejam livres de conflitos.

A [galeria](Narrativa.html) reúne 50 imagens reais do Play Mode em 1920 × 1080, convertidas de PNG para JPEG para consulta. Inclui a comparação do aviso da fotografia com o comando de embarcar, as duas versões de Celina, a rota de papel e a reabertura do caderno. As imagens não demonstram o volume nem a posição percebida do áudio. A ordem das batidas foi verificada pela fase do evento e pela legenda.

## Problemas identificados e limites

1. O primeiro ensaio de compilação não conseguiu consultar membros internos a partir da montagem de Editor. Os testes passaram a usar o acesso por reflexão já empregado no projeto. As compilações seguintes concluíram sem erro C#. Permanecem avisos de APIs antigas de busca de objetos e variáveis sem uso em geradores históricos.
2. Um ensaio parou ao consultar o álbum 25 quadros depois do clique. O PNG correspondente foi encontrado no disco. O instante preciso da conclusão assíncrona nessa tentativa não foi registrado. O teste agora aguarda o término da gravação por até 15 segundos e exige exatamente um PNG cadastrado e a marca da exposição. As duas rotas com disparo passaram. Isso não prova a correção de um eventual problema em outras máquinas ou em capturas externas do Windows.
3. Na inspeção visual, a primeira redação descrevia uma foto sem barco. O negativo efetivamente mostrou o casco e o remo. A matéria agora descreve o que aparece na imagem sem afirmar quem estava ali. A confirmação de armazenamento também cobria o comando de embarque. Ela foi movida para cima e o foco aguarda a gravação. A sessão de moradores foi executada após esse ajuste e serve de comparação com a primeira.
4. Ainda falta uma leitura contínua por jogadores novos e revisão nativa das traduções. Nem todas as opções de sigilo, favores, documentos opcionais, finais antigos e combinações de câmera foram acionadas. As aproximações automáticas às vezes deixam a pessoa baixa no quadro ou atrás de uma trave. A navegação completa a pé, a duração real, a mixagem auditiva e o desempenho não foram medidos nesta revisão.

## Repetição do ensaio

Somente no perfil de QA isolado do projeto. Usar o método de Editor `Colares.EditorTools.DayCheck159.Run`, com DX11 e os parâmetros comuns abaixo. Cada linha de variação representa uma nova sessão. A sessão de retorno depende do perfil da primeira. A última opção de acervo usa a referência de QA anterior `historiaDH.txt` e testa uma cópia temporária.

```text
-controls -thresholds -stability184 -finish18 -rc2 -flow21 -campaign168 -director174 -route178 -beta177 -release185 -closed -dynamic -noite

-vigiliaCB -watchDH -import162
-vigiliaCB -alternativa21
-vigiliaCB -reload168
-vigiliaCB -depoimentos -acervoNoite -watchDH
```

Os [registros selecionados](Narrativa-testes.txt) incluem as tentativas interrompidas. O tempo de leitura das legendas é o orçamento calculado pelo jogo, não uma medição de leitura humana.

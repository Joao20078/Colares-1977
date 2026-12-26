# COLARES — 1977 · Beta 0.9.5 · Gameplay Polish

RC182 parte de `c5098a6` na branch `codex/world-narrative-reconstruction`. As duas histórias são ficcionais. Ambas são opcionais e cabem na campanha existente. Não há novos documentos obrigatórios, vozes, moedas ou marcadores permanentes no cenário.

## Como investigar

- **P** abre o visor. O retângulo claro delimita o negativo. Com a ajuda ativa, pontos entre a mira e o detalhe indicam para onde corrigir o enquadramento. É possível tirar fotos livres. Um detalhe reconhecido gera a legenda e a anotação de campo no primeiro disparo válido. Também continua possível registrar a observação a pé com **E**.
- **Tab → Fotos** abre o álbum. **P** põe uma foto em cada página. As setas percorrem o acervo, **T** troca o negativo da direita quando há outra opção e **E** amplia o centro das duas imagens. Para estudar uma dupla, comece por uma das fotos relacionadas. O caderno procura automaticamente a outra.
- **Tab → Entrevistas** abre o índice de pessoas ouvidas e pedidos recebidos. Escolha uma pessoa pelas setas ou com o mouse. **F7** acompanha ou solta um pedido. Fora do caderno, **F7** exibe ou oculta o objetivo principal com a pista acompanhada. Com a ficha de Joana, Nilo ou Francisca aberta, **P** leva à foto já registrada, quando disponível. [Exemplo de Nilo](Screenshots/Polish182/Fotos/atalho.png). O atalho sozinho não comprova uma comparação. Acompanhamento e avanço são separados por campanha.
- Os comandos acima são os padrões de teclado. A interface usa os nomes dos comandos configurados. Quem já fez a investigação pode ler o pedido e a resposta na mesma conversa. Sair antes de concluir a resposta deixa o pedido em aberto.

## Histórias e consequências

| Morador | Situação | O que muda |
|---|---|---|
| Joana Sales | Alguém quer o nome da freguesa que viu Joana fechar a banca. Miguel compara a balança da feira e os pedidos dobrados na capela. | A vista da rua permite preservar a identidade da testemunha. A conclusão fica em Fotos e na ficha de Joana. |
| Nilo Pires | Nilo está prestes a descartar o relato de um pescador. Miguel documenta o reflexo nas escamas e observa a fita na trilha a leste. | Os dois toques depois da calmaria mudam a decisão de Nilo. A observação anotada antes da conversa também vale. |
| Francisca | Uma foto qualquer podia produzir uma conclusão indevida sobre o horário do clarão. | A conclusão exige a foto antiga e o negativo do cais. O jogo mantém o reconhecimento de registros antigos do rio anteriores ao sufixo de arquivo. |

Os outros pedidos mantêm as verificações de pesca, quarto, rádio, capela e ramal. O índice prioriza pendências, identifica quando é possível responder e reúne pedidos, confidências, correções e depoimentos por pessoa. O último pedido resolvido antes da publicação continua alimentando as notas da reportagem. Foram preservados os seis retornos pessoais do epílogo.

## Comparações reais no Editor

| Cena | Beta 0.9.4 | Beta 0.9.5 |
|---|---|---|
| Correção de enquadramento | [Antes](Screenshots/Polish182/Antes/enquadramento.png) | [Depois](Screenshots/Polish182/Fotos/enquadramento.png) |
| Salga | [Antes](Screenshots/Polish182/Antes/foto-0.png) | [Depois](Screenshots/Polish182/Fotos/foto-0.png) |
| Álbum | [Antes](Screenshots/Polish182/Antes/album.png) | [Depois](Screenshots/Polish182/Fotos/album.png) |
| Negativos lado a lado | [Antes](Screenshots/Polish182/Antes/dupla.png) | [Depois](Screenshots/Polish182/Fotos/dupla.png) |
| Pedidos em aberto | [Antes](Screenshots/Polish182/Antes/entrevistas-pendentes.png) | [Depois](Screenshots/Polish182/Fotos/entrevistas-pendentes.png) |
| Clarão e foto antiga | [Antes](Screenshots/Polish182/Antes/contato.png) | [Depois](Screenshots/Polish182/Campanha/contato.png) |

[Objetivo acompanhado](Screenshots/Polish182/Fotos/objetivo.png) · [Investigação da feira](Screenshots/Polish182/Fotos/feira.png) · [Joana](Screenshots/Polish182/Fotos/joana.png) · [Nilo](Screenshots/Polish182/Fotos/nilo.png) · [Dupla sem vínculo](Screenshots/Polish182/Campanha/sem-vinculo.png)

A referência do clarão vem da rodada `Story181-main`. As demais imagens anteriores foram capturadas na rodada `Polish182-before` sobre a Beta 0.9.4. As telas mostram o mesmo ponto de uso. A ordem dos negativos, a seleção, as condições do tempo e a posição de personagens podem variar.

## Arquivos e compatibilidade

- `PhotoArchive45.cs`, `FieldArchive134.cs` e `StoryEvents1211.Field173.cs` cuidam do visor, do recorte, das observações e das comparações. A gravação do PNG vem antes do crédito da prova. As imagens anteriores ficam no formato em que foram salvas.
- `CampaignDirector174.cs`, `VillageDialogue10.cs`, `Notebook107.cs` e `Narrative121.cs` cuidam dos pedidos, respostas, caderno e objetivo. Os dois novos moradores usam os bits 6 e 7 dos pedidos e respostas. As chaves opcionais `Colares.Follow182` e `Colares.Market182` usam o registro existente por slot. O esquema JSON foi mantido.
- `Localization/Colares.tsv` e as tabelas em `Assets/Resources/Colares/Languages` receberam 14 entradas em dez idiomas. Os GUIDs foram mantidos.
- Em `Assets/Colares/Editor`, foram ampliados `ControlsCheck159`, `FieldCheck173`, `LandingCheck178` e `Review169`. Sem configuração nova de cena, prefab ou Inspector.

## Validação no Editor

[Registros das execuções](Polish182-validacao.txt) · [Capturas](Screenshots/Polish182)

Unity 6000.6.11f1, D3D11, perfil de teste ControlsQA159. A cena `Colares_RC149` e os arquivos de jogo e teste foram conferidos por bytes entre o projeto e o perfil isolado. Os testes usam `Colares.EditorTools.DayCheck159.Run` com `-controls -thresholds`.

- `before` registrou a situação anterior. `tables` importou as tabelas e verificou chegada, caminhada até a cômoda, primeiro documento e retorno do arquivo opcional. A auditoria da cena registrou 32.781 transforms, um jogador, 24 portas e nenhum script ausente ou material inválido.
- A primeira sessão de fotos parou na inicialização do Editor, sem resultado. `photos2` concluiu o roteiro. A inspeção mostrou [um clipe fora do papel](Screenshots/Polish182/Revisao/feira.png) e [pouco contraste entre os objetivos](Screenshots/Polish182/Revisao/objetivo.png). O clipe passou a usar a borda real do negativo e a pista opcional recebeu cor e espaçamento próprios.
- `photos3` repetiu o teste na versão revisada, com `-campaign168 -first178 -walk178 -archive178 -plates179 -proof179 -polish182`. Foram registrados quatro negativos de campo de 518 × 346 pixels e duas fotos livres. O teste cobriu distância, desvio, disparo sem crédito, tentativa repetida, anotação direta da balança, troca da imagem da direita, atalho e assistência desligada. Esc interrompeu a resposta de Joana antes de concluir. No retorno, Joana e Nilo tiveram os pedidos resolvidos. Uma nova leitura do disco manteve Celina pendente, seis fotos e apenas um documento de campanha.
- `campaign` parou na observação do capítulo 7. O teste estava em z = 202,00 quando soltou o avanço, antes dos 208 necessários. A atividade foi preservada. O teste passou a registrar a posição, o estado da tecla e do controlador e a reenviar o comando se o teclado virtual soltar W. Não foi possível determinar a causa da primeira parada a partir daquele log.
- `story` repetiu a campanha em 1920 × 1080 com `-campaign168 -director174 -horror173 -beta177 -route178 -quests179 -story181 -polish182`. A observação no [ramal](Screenshots/Polish182/Campanha/ramal.png) foi registrada ao chegar a z = 208,60. Houve 60 reenvios da tecla sintética. Nas duas amostras de percurso o controlador estava ativo e sinalizou contato com o piso. Isso não comprova um defeito do teclado físico nem uma correção de colisão.
- A foto livre do cais foi rejeitada na comparação com a fotografia antiga. O negativo do clarão foi aceito em seguida. O roteiro concluiu os oito capítulos, 16 documentos, oito observações, oito releituras de checkpoint, seis pedidos originais em uma visita cada, seis confidências, segunda manchete, epílogo e créditos. Os dois novos pedidos foram testados em uma partida separada. As execuções bem-sucedidas terminaram com código 0. Não houve erro de compilação. Persistem avisos de API obsoleta, incluindo CS0618.

O conjunto tem 38 capturas reais. São seis de referência, duas do ajuste intermediário, 22 da rodada de fotografia em 1216 × 624 e oito da campanha em 1920 × 1080. As 1.118 chaves da versão anterior mantiveram os IDs. A contagem das tabelas confirma estrutura e importação. A inspeção visual foi em português.

### Desempenho e limites

Amostras de 96 quadros no Editor a 1080p durante a rodada final.

| Local ou condição | FPS | P95 em ms |
|---|---:|---:|
| Cais | 53,99 | 25,54 |
| Quarto | 75,07 | 16,69 |
| Noite | 56,03 | 20,92 |
| Lanterna | 57,08 | 19,52 |
| Ponte | 91,52 | 13,02 |

O cais, a noite e a lanterna ficaram abaixo de 60 FPS nessas amostras. A caminhada até a primeira cômoda usou os controles. Em outros trechos os ensaios usam reposicionamento entre destinos e tempo controlado. Ainda faltam um percurso contínuo com teclado físico, testes de controle físico, validação com álbuns antigos de jogadores, as demais rotas do final e revisão linguística em tela nos outros idiomas. Sem build, instalador ou push.

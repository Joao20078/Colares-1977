# Localização de Colares — 1977

O jogo usa o pacote Unity Localization 1.5.14. A fonte é [Colares.tsv](Colares.tsv). Cada coluna corresponde a uma String Table, ligada às demais por SharedTableData. A cena carrega as tabelas por Resources para funcionar sem catálogo remoto. A escolha do jogador fica em `Colares.Locale`, independente do slot. A primeira sugestão vem do sistema. Idioma desconhecido ou tradução vazia usa pt-BR.

Use o comando **Colares → Idiomas → Importar Colares.tsv** no Editor depois de editar o arquivo UTF-8. Preserve as chaves. A importação mantém os IDs já atribuídos e interrompe em caso de chave duplicada ou célula vazia. O importador converte `\n` em quebra de linha e `\s` em espaço. Rode Atlas162.Check para comparar cada entrada importada com o TSV.

## Cobertura observada

921 entradas por idioma. O agrupamento abaixo conta chaves de tabela e inclui algumas descrições internas e alternativas de apresentação. Não mede a porcentagem de texto humano revisado. O código resolve as chaves dos scripts e os textos existentes da cena. Os originais em português continuam disponíveis na inspeção do caderno. Os letreiros VENDA e PESCA permanecem em português. Os nomes dos atores e locais identificam as mesmas pessoas e lugares. Algumas línguas usam transliteração.

| Idioma | Células preenchidas | Iguais ao PT após aparar espaços | Redação ou ajuste direto e derivados | Ainda sem revisão integral |
|---|---:|---:|---:|---:|
| pt-BR | 921 | — | original | base |
| en | 921 | 3 | 774 | sim |
| es | 921 | 55 | 370 | sim |
| fr | 921 | 5 | 368 | sim |
| de | 921 | 3 | 368 | sim |
| it | 921 | 7 | 368 | sim |
| ru | 921 | 1 | 368 | sim |
| zh-Hans | 921 | 1 | 371 | sim |
| ja | 921 | 1 | 370 | sim |
| ko | 921 | 1 | 440 | sim |

[Matriz de revisão por chave](Review.tsv). “Ajuste” identifica textos redigidos ou ajustados diretamente, inclusive títulos e atalhos derivados. “Assistida” sinaliza rascunho de tradução automática. “=pt” pede inspeção da coincidência, que inclui termos válidos em mais de um idioma, como Interface. Todas as traduções ainda precisam de revisão por falantes dos respectivos idiomas. Nenhuma foi homologada para publicação.

| Origem | Chaves | Ajuste nas nove línguas |
|---|---:|---:|
| AbandonedInvestigation | 7 | 1 |
| AmbientSound | 10 | 7 |
| AnomalyDirector | 40 | 9 |
| Arrival | 15 | 15 |
| Cinematic | 46 | 27 |
| Controls | 31 | 31 |
| Copy | 11 | 11 |
| Domestic | 15 | 10 |
| FieldArchive | 22 | 0 |
| ForestSecrets | 6 | 0 |
| FoundationPlayer | 10 | 0 |
| HouseDoor | 2 | 2 |
| Interaction | 2 | 2 |
| InteractiveProp | 11 | 11 |
| Inventory | 19 | 10 |
| Investigation | 11 | 1 |
| Locations | 23 | 15 |
| Menu | 75 | 75 |
| Narrative | 61 | 23 |
| Notebook | 51 | 24 |
| Objectives | 26 | 0 |
| OptionalArchive | 8 | 3 |
| Performance | 7 | 1 |
| Phenomena | 10 | 0 |
| PhotoArchive | 9 | 8 |
| Press | 22 | 22 |
| RadioInteraction | 3 | 3 |
| Save | 15 | 15 |
| Scene | 86 | 4 |
| StoryEvents | 9 | 0 |
| Television | 2 | 2 |
| TideCase | 27 | 4 |
| Vigia | 8 | 8 |
| VillageDialogue | 197 | 24 |
| VillageResident | 18 | 0 |
| VillageSet | 6 | 0 |

## Revisão pendente

- Inglês. Revisar termos regionais de pesca, horários, registros de observação, formalidade dos depoimentos e anotações de Miguel. As 192 falas e opções de VillageDialogue até a chave 200 ganharam redação explícita em inglês.
- Espanhol, francês e italiano. Conferir falsos cognatos de venda, posto, conta, banco e margem. Revisar gênero e tratamento de cada morador.
- Alemão e russo. Revisar casos gramaticais em mensagens compostas e nomes próprios. Conferir extensão das linhas nos balões e nas legendas.
- Chinês simplificado, japonês e coreano. Revisar partículas junto aos nomes, pontuação, vocabulário ribeirinho e registro dos diálogos. Prioridade alta para coreano. O primeiro passe automático deixou termos em inglês que exigiram correções individuais.
- Revisar a campanha inteira em cada língua. A contagem cobre as tabelas importadas. Ela não garante que todo texto dinâmico, nome de objeto ou texto montado por concatenação esteja correto em todos os caminhos. Traduções de pistas ficcionais não servem como fontes históricas.
- Fontes dinâmicas do Windows com alternativas por alfabeto. Não foram empacotadas fontes comerciais. Computadores sem fontes CJK instaladas precisam de validação própria.

## Proveniência

Rascunhos gerados localmente com modelos do [índice Argos Translate](https://github.com/argosopentech/argospm-index), CTranslate2 e SentencePiece. As demais línguas utilizaram o inglês como etapa intermediária. Apenas os textos ficaram no projeto distribuível. Os pesos não acompanham o jogo.

Jörg Tiedemann e Santhosh Thottingal, *OPUS-MT — Building open translation services for the World*, EAMT 2020. Os pacotes pt→en, en→fr e en→zh identificam o modelo OPUS original sob [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Os pacotes de tradução também referenciam [OPUS](https://opus.nlpl.eu/), Stanza e, em alguns pares, Wiktionary via Wiktextract. Houve pós-edição, adaptação dos diálogos e correção de terminologia.

Pares e versões utilizados do índice local
- en → zh 1.9
- en → fr 1.9
- en → de 1.3
- en → it 1.0
- en → ja 1.1
- en → ko 1.1
- en → ru 1.9
- en → es 1.0
- pt → en 1.9

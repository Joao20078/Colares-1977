# COLARES — 1977 · Beta 0.9.4 · Cinematic Storytelling

RC181 dá a Miguel uma razão pessoal para ouvir os moradores até o fim. A reportagem e suas testemunhas continuam ficcionais. As luzes ficam sem explicação definitiva. Mantive a cena, as evidências, as duas manchetes e as reações do diretor da RC180.

## Como jogar

Depois de duas pistas, conclua o depoimento principal de um morador ou resolva o pedido dele. Na conversa, escolha **O que eu não posso deixar de contar?** e avance após ler a resposta. Dá para sair antes de concluir. A fala só entra em **Entrevistas** quando o jogador termina a página. Reler uma resposta antiga mantém a última pessoa que confiou uma informação nova a Miguel. A campanha continua mesmo que ninguém responda à pergunta.

| Pessoa | O que está em jogo |
|---|---|
| [Seu Bento](Screenshots/Story181/Depois/voz-0.png) | A história que o neto lerá sobre o dia em que ele correu. |
| [Dona Celina](Screenshots/Story181/Depois/voz-1.png) | O segundo lugar posto à mesa e a espera pela filha. |
| [Raimundo](Screenshots/Story181/Depois/voz-2.png) | O medo de abrir um aparelho que saberia consertar. |
| [Luzia](Screenshots/Story181/Depois/voz-3.png) | A vizinha que não consegue pedir abrigo. |
| [Antônio](Screenshots/Story181/Depois/voz-4.png) | O irmão que cruzou a ponte sozinho. |
| [Francisca](Screenshots/Story181/Depois/voz-5.png) | As famílias que preferiam esperar juntas, mesmo debaixo de chuva. |

## Direção dos capítulos

1. Miguel chega de Belém carregando o peso de uma promessa quebrada. A anotação do casco distingue o que ouviu do que presumiu.
2. Bento percebe o lápis antes de responder. A pergunta sobre a cor da luz dá lugar à lembrança do silêncio.
3. A pausa na canção ganha um detalhe que se pode confrontar com o movimento do ponteiro. O corte sai do rosto de Raimundo para o aparelho.
4. O rio ocupa o quadro. Mantive o intervalo sem legenda durante o movimento contrário do reflexo.
5. A pressão dos acontecimentos recua enquanto Miguel revê os horários do posto. A primeira rasura em Belém ganha contexto.
6. A lembrança da avó de Luzia prepara o plano da corda. O movimento acaba antes do ruído.
7. O aviso de Antônio prepara a contagem dos passos. O resultado da investigação opcional ainda pode alterar a legenda.
8. A máquina de escrever revela o erro de Miguel. O último documento e as correções das testemunhas continuam determinando o que pode entrar no texto.

## Epílogo · contém revelações

A manchete interfere no que Miguel percebe ao se afastar da vila. O último relato pessoal concluído dá ao morador uma resposta exclusiva durante a entrega da via. Sem esse relato, o texto distingue quem ouviu moradores de quem só recolheu papéis. A câmera volta ao rio e a última folha liga o mistério à identidade de Miguel. A versão de trabalho e as confidências são separadas no caderno.

- [Escolha da reportagem](Screenshots/Story181/Depois/prova.png) · [Francisca lê a via](Screenshots/Story181/Depois/leitura.png) · [Saída do barco](Screenshots/Story181/Depois/casco.png)
- [Outra manchete](Screenshots/Story181/Desvio/prova.png) · [Leitura sem confidências](Screenshots/Story181/Desvio/leitura.png) · [Carbono na versão revisada](Screenshots/Story181/Desvio/carbono.png) · [Cartela de ficção](Screenshots/Story181/Desvio/cartela.png)

## Comparação em Play Mode

| Plano | Beta 0.9.3 | Beta 0.9.4 |
|---|---|---|
| Chegada | [Antes](Screenshots/Story181/Antes/01.png) | [Depois](Screenshots/Story181/Depois/01.png) |
| Bento no cais | [Antes](Screenshots/Story181/Antes/02.png) | [Depois](Screenshots/Story181/Depois/02.png) |
| Raimundo | [Antes](Screenshots/Story181/Antes/03.png) | [Depois](Screenshots/Story181/Desvio/03.png) |
| Curva do posto | [Antes](Screenshots/Story181/Antes/05.png) | [Depois](Screenshots/Story181/Depois/05.png) |
| Luzia | [Antes](Screenshots/Story181/Antes/06.png) | [Depois](Screenshots/Story181/Depois/06.png) |
| Antônio | [Antes](Screenshots/Story181/Antes/07.png) | [Depois](Screenshots/Story181/Depois/07.png) |
| Relato final | [Antes](Screenshots/Story181/Antes/08.png) | [Depois](Screenshots/Story181/Depois/08.png) |
| Redação | [Antes](Screenshots/Story181/Antes/plano-epilogo.png) | [Depois](Screenshots/Story181/Depois/plano-epilogo.png) |
| Partida | [Antes](Screenshots/Story181/Antes/casco.png) | [Depois](Screenshots/Story181/Depois/casco.png) |

As imagens anteriores vêm da execução `Mystery180-story` da RC180, conferida pelo horário e nome no log. As imagens da RC181 mostram os mesmos pontos narrativos. Horário, chuva, pose e posição da câmera podem variar. A pasta **Depois** contém a primeira rodada. Ao rever [o plano inicial de Raimundo](Screenshots/Story181/Depois/03.png) encontrei uma folha grande em primeiro plano. Ajustei o lado e a distância da câmera e adicionei ao carbono o papel do caderno e a impressão da reportagem. A pasta **Desvio** documenta essa revisão.

## Mudanças técnicas

- `Cinematic15.cs` escolhe o enquadramento a partir do morador ativo, verifica obstáculos físicos, respeita o movimento reduzido nos novos planos e libera o personagem ao sair do plano. Usa enquadramentos anteriores se o morador não estiver disponível. A espera para um corte reinicia ao ler ou conversar. Os últimos 0,64 s escurecem a imagem. A volta da introdução preserva a posição e o campo de visão do jogador.
- `CampaignDirector174.cs`, `VillageDialogue10.cs`, `Narrative121.cs` e `Notebook107.cs` implementam a conversa, as anotações privadas, as reações e a pausa do quinto capítulo. O objetivo não anuncia o próximo capítulo enquanto o filme está pendente. A orientação de saída do primeiro quarto continua disponível.
- `Campaign163.cs` e `Checkpoints163.cs` conciliam a quantidade de pistas com a próxima cena. Os checkpoints novos podem manter o capítulo atual até o corte. A conclusão só ocorre após o epílogo. A leitura aceita o formato anterior por contagem. As chaves `Colares.Private181`, `Colares.Reader181` e `Colares.Copy181` usam o registro já existente de cada campanha.
- `Localization/Colares.tsv`, a tabela compartilhada e dez arquivos em `Assets/Resources/Colares/Languages` receberam 19 novas chaves e 11 revisões. São 300 valores narrativos no conjunto dos idiomas. A importação conferiu 1.118 entradas por tabela.
- `Editor/ControlsCheck159.cs`, `Editor/FieldCheck173.cs` e `Editor/PassageCheck168.cs` registram poses, respostas, interrupção e retomada. A cena e os arquivos de configuração locais ficaram fora da alteração.

## Alcance dos testes

[Resultados extraídos dos logs](Story181-validacao.txt) · [Capturas de tela](Screenshots/Story181)

Unity 6000.6.11f1, D3D11, perfil descartável ControlsQA159 e cena Colares_RC149, mesma soma SHA-256 da cena do projeto. A entrada é `Colares.EditorTools.DayCheck159.Run` com `-controls -thresholds`. Não usar um perfil pessoal. A compilação não apresentou erros. Permanecem avisos de APIs antigas em outros arquivos.

- `tables` com `-import162 -campaign168 -first178 -walk178 -archive178` validou tabelas e chegada antes da nova montagem.
- `main` com `-campaign168 -director174 -horror173 -beta177 -route178 -quests179 -story181` passou pelas oito verificações de campo e pelos seis pedidos e relatos. Francisca foi a última testemunha. O teste escolheu a segunda manchete e recuperou os relatos do disco.
- `second` substituiu `-quests179` por `-detour168`. A ordem de coleta mudou e a primeira manchete foi escolhida sem os seis relatos opcionais.
- As duas campanhas automatizadas usam teclado, reposicionamento entre destinos e tempo controlado. Cada uma conferiu 16 documentos, as oito leituras de checkpoint, os três planos de cada uma das nove sequências, a devolução dos controles, o epílogo e os créditos. Houve uma interrupção com o caderno antes do terceiro filme em cada rota.

## Desempenho observado

O Editor mediu amostras de 96 quadros em 1080p na RTX 3050, Ryzen 5 4600G e 16 GB. Os testes não estabelecem uma taxa sustentada de 60 FPS.

| Rota e local | FPS | P95 em ms |
|---|---:|---:|
| Principal · cais | 54,06 | 28,77 |
| Principal · quarto | 87,31 | 16,63 |
| Principal · noite | 58,60 | 23,41 |
| Principal · lanterna | 69,38 | 15,67 |
| Principal · ponte | 98,00 | 12,44 |
| Alternativa · cais | 67,73 | 16,37 |
| Alternativa · quarto | 95,63 | 11,09 |
| Alternativa · noite | 62,06 | 21,95 |
| Alternativa · lanterna | 64,53 | 16,60 |
| Alternativa · ponte | 82,08 | 19,42 |

Faltam uma partida contínua sem reposicionamento, testes com arquivos de jogadores de versões antigas, a inspeção visual dos demais idiomas e a reprodução das outras cinco respostas pessoais no epílogo. A captura cinematográfica de cada habitante depende de onde ele está na rotina. Não houve build, instalação ou push.

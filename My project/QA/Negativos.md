# Colares — 1977 · O que ficou no filme

[Galeria comparativa](Negativos.html) · [Trechos dos testes](Negativos-testes.txt)

Base local `ab7f8ab` da branch `codex/world-narrative-reconstruction`. Revisão da câmera no cenário de campanha `Colares_RC149`, sem geração de build. As cenas, os personagens e os depoimentos são ficcionais.

## O que Miguel pode fazer

1. P levanta ou guarda a câmera. O quadro claro delimita o que vai para o negativo. As marcas acompanham o assunto. Verde confirma foco e a indicação por escrito independe da cor. Os rótulos seguem os controles configurados.
2. Por padrão, o clique esquerdo dispara. O alcance do foco de campo passou de 1,35–6,4 m para 0,65–11 m. A área útil ocupa cerca de 83% de cada eixo do negativo. O teste de oclusão continua ativo. A luz do cais tem uma indicação própria e seu alcance depende da passagem pelo trapiche. A assistência e a redução de flashes respeitam as opções existentes.
3. Em **Caderno → Fotos**, as setas percorrem o rolo. A página esquerda mostra a ampliação. A direita traz a cópia original e as notas. E ou Lupa alterna entre 1×, 1,5× e 2×. Arrastar a ampliação permite explorar a imagem. P compara, T troca a imagem da direita. O par sugerido considera o assunto.
4. O varal de salga, as taquaras, a banca e a capela guardam quatro marcas diferentes. Examine a primeira e a última e compare as proas. A diferença só aparece na cópia examinada. Isso preserva o PNG original para conferência. A canoa no negativo da história e o terceiro vulto da manifestação do rio conservam o tratamento prévio do jogo.
5. Nos retratos opcionais de Bento e Raimundo, um espera a luz da oficina e o outro espera o barulho da amarra. As notas se contradizem quando o jogador as coloca lado a lado. Os retratos não concluem entrevistas, missões ou capítulos. Uma foto avulsa não pode mais valer como prova do clarão. Continua possível seguir pelo documento do posto.

## Implementação

- `Editor/Reportagem165.cs`, `Resources/Reportagem165.asset` e `FirstPerson167.cs` acrescentam o corpo do flash, refletor estriado, suporte, cabo de sincronismo, objetiva com para-sol, detalhes dos polegares e nova ação do indicador. Os índices da malha do conjunto passaram de 12.510 para 17.406 e os do disparador de 354 para 486. Os demais subassets, identificadores e GUID foram mantidos.
- `AmbientSound130.cs` usa o mixer de efeitos e uma amostra procedural de duas cortinas, espelho e catraca. O flash usa uma única luz temporária, regulada pela distância e desativada com a opção de conforto. Os diálogos continuam escritos.
- `PhotoArchive45.cs`, `PhotoArchive45.Negatives.cs`, `RetroDisplay36.cs`, `Mystery180.cs` e `StoryEvents1211.Field173.cs` compartilham o recorte do visor. A exposição oculta mãos e interface. O jogo só submete uma leitura por vez. Uma textura temporária mantém o recorte vivo durante a leitura da GPU. A codificação e a gravação rodam fora da thread principal. Há um caminho limitado de leitura síncrona para aparelhos sem leitura assíncrona.
- `Notebook107.cs` e `Campaign163.cs` preservam os arquivos e os vínculos com os slots. A lupa usa um atlas de 384 × 96 com granulação determinística, sem uma segunda câmera. O álbum reutiliza a textura para mostrar a prova de contato.
- `Localization/Colares.tsv` e as tabelas Unity receberam 15 chaves nos dez idiomas. As 1.372 entradas anteriores mantiveram valores e ordem. A consulta automática não substitui revisão linguística nativa.

## Arquivos, recuperação e compatibilidade

Não é necessária migração do JSON. A lista `photos` e a chave `Colares.Frame15.<arquivo>` continuam registrando o arquivo, capítulo e região. Os quatro bits originais de `Colares.Plates169` são preservados e os dois seguintes identificam os retratos. As novas fotos de campo guardam em `Colares.Detail35.<arquivo>` a posição no recorte e o estado da revelação. Ausência dessa chave em fotos antigas significa que não será inventada uma aparição retroativa.

Em `Photographs`, cada novo PNG tem uma réplica `.png.bak`. Reserve aproximadamente o dobro do espaço para as novas fotos. O sistema escreve em `.part`, descarrega os dados e publica por renomeação no mesmo volume antes de creditar evidência. Se faltar espaço para a réplica, mantém a primária e emite um aviso. O caderno verifica assinatura, dimensões e CRC dos blocos antes de decodificar. Para leitura de arquivos anteriores, admite até 48 MiB, 8.192 pixels por eixo e 16.777.216 pixels ao todo. Ao abrir uma foto danificada ou ausente que ainda consta no slot, tenta a réplica e repara a primária. Arquivos alheios ao slot não entram no álbum.

### Limites da recuperação

Se as duas cópias forem perdidas, o sistema não consegue reconstruir a imagem. Sair à força antes do checkpoint pode deixar um PNG sem vínculo. Guardar a câmera e esperar o salvamento evita essa janela. Não houve teste de falha elétrica, disco cheio ou remoção física da GPU.

## Ensaios no Editor

O roteiro usa câmera e entradas de jogo, encurta os deslocamentos e automatiza o diálogo. A execução isolada mantém os saves do jogador fora do ensaio.

| Verificação | Resultado observado |
| --- | --- |
| Compilação e abertura da cena | Unity 6000.6.11f1. A auditoria RC149 encontrou 32.781 transforms, nenhum script ausente e nenhum material inválido. |
| Rolo de Miguel | Cinco cliques comuns, quatro negativos de campo, dois retratos e uma exposição em modo nativo. O recorte PSX mediu 519 × 346. O recorte nativo foi limitado a 1152 × 768. |
| Lupa e comparação | Quatro descobertas conferidas individualmente, associação entre as proas e associação automática dos dois retratos. As imagens da galeria mostram a identificação das fotos e as comparações. |
| Persistência | As nove primeiras fotos e as quatro marcas examinadas voltaram após recarregar o slot. O PNG do cais foi aberto em uma nova sessão do Editor e comparado à cópia de arquivo depois do epílogo. |
| Integridade | Nove réplicas conferidas byte a byte. Em amostras descartáveis, a cópia restaurou uma primária ausente e outra com CRC inválido. Uma primária truncada com réplica inválida foi recusada. |
| Som e luz | O AudioSource Obturador estava tocando, com posição de amostra positiva. A luz estava ativa na mesma sequência. O perfil nativo com assistência e flash desativados gravou uma foto. |
| Idiomas | Os 150 valores foram conferidos no TSV e nas tabelas serializadas. O Editor consultou as 15 novas entradas em cada um dos dez idiomas. A galeria inclui recortes em alemão e japonês. |

Os dois percursos automatizados chegaram ao epílogo e passaram por oito recargas de checkpoint cada. O percurso do cais fechou com nove documentos, uma foto do rio e uma única exposição creditada. A alternativa usou onze documentos e dispensou o disparo.

### Tempo e memória

Ryzen 5 4600G, GeForce RTX 3050, 16.252 MB de RAM reportados pela Unity, janela de jogo em 1920 × 1080 e Direct3D 11. Cada ensaio abaixo usou a mesma sequência de cinco fotos livres e quatro de campo. As condições de carga do Windows variaram entre sessões.

| Amostra | Mediana até observar o arquivo | Intervalo | Maior aumento amostrado de memória alocada pela Unity |
| --- | ---: | ---: | ---: |
| Antes | 100,2 ms | 75,5 a 164,5 ms | 87.994 bytes |
| `revisao` com as duas rotas | 209,6 ms | 129,3 a 355,1 ms | 324.800 bytes |
| `reinicio` na troca de sessão | 250,9 ms | 121,3 a 705,2 ms | 1.006.975 bytes |
| `roteiro` após corrigir o teste | 167,6 ms | 134,7 a 283,5 ms | 146.685 bytes |

A confirmação ficou mais lenta. No ensaio `revisao`, os tempos medianos foram 0,092 ms para preparar e enviar o recorte, 31,212 ms até a leitura ficar disponível ao trabalhador, 13,084 ms para tratar e comprimir o PNG e 129,766 ms para gravar e sincronizar as duas cópias. A etapa mais longa foi a escrita em disco. A leitura da GPU e o trabalho de disco são assíncronos neste equipamento. Essas medições não representam tempo de frame nem provam ausência de travadas.

Na sessão intermediária, o clique nativo levou 2.038,8 ms até a confirmação. Depois de reutilizar buffers e retirar a passagem intermediária pela thread principal, o clique nativo na sessão `revisao` levou 396,9 ms. Houve pressão de memória variável, com uma leitura de apenas 189 MB físicos disponíveis no Windows durante um teste. Não é possível atribuir a diferença inteira à mudança de código. As amostras de memória não medem VRAM nem o pico absoluto do processo.

No ensaio de reentrada `reinicio`, o envio do primeiro disparo levou 212,859 ms e a confirmação chegou em 705,2 ms. Os oito envios seguintes do mesmo recorte ficaram abaixo de 0,1 ms cada. Ao trocar para a imagem nativa, o envio levou 71,550 ms. A máquina enfrentou pressão de memória e espera pela indexação do Editor nesse ensaio. Falta isolar a causa do pico. O custo de preparar o primeiro disparo merece um teste próprio com o Profiler. Na repetição `roteiro`, o primeiro envio ficou em 1,466 ms e o nativo em 0,668 ms. A confirmação do disparo nativo nessa última sessão veio em 214,8 ms. O maior total alocado pela Unity durante os nove disparos da sessão foi 1.193.917.426 bytes.

### Falhas encontradas na validação

- Uma textura temporária ainda não criada foi recusada no primeiro disparo em Direct3D 11. A criação explícita resolveu o erro reproduzido no ensaio.
- O roteiro inicialmente partiu da aba Documentos depois do epílogo. O jogo já abria em Relato. O teste passou a ler a aba ativa e confirmou a passagem de 0 a 6, com o PNG carregado.
- A compilação final não teve erros e incluiu avisos de APIs antigas, variáveis sem uso e UAC0005. Houve mensagens de JobTempAlloc nas duas tentativas interrompidas, sem recorrência nos testes concluídos. A investigação do comportamento de memória em sessões longas continua pendente.
- Os testes `revisao` e `reinicio` registraram três e uma asserções de `InputManager.ApplySettings` respectivamente, ao sair do Play Mode. Atribuir uma cópia a `InputSystem.settings` destruía o objeto temporário original. O roteiro de QA passou a preservar a instância e restaurar apenas duas propriedades. Na repetição `roteiro`, o Editor reabriu o álbum e completou o ensaio de outro rolo em duas sessões de Play Mode consecutivas sem a asserção.

## Captura externa e pontos ainda abertos

O Player.log de 26 de dezembro de 2026 registrou `d3d12: swapchain present failed (887a0001)` e erro irrecuperável ao apresentar a imagem. O próprio registro descarta esgotamento de memória gráfica local e não local naquele momento. O dump foi localizado. Não há registro da tecla que precedeu o erro nem evidência de que a câmera interna estava ativa. Não foi feita simbolicação do dump.

O Editor confirmou a ordem Direct3D 11, Direct3D 12 da configuração Windows já existente. As sessões usaram Direct3D 11. O teste injetou Print Screen pelo Input System com o visor aberto e conferiu que o número de fotos não mudou. As capturas de QA usaram a API da Unity. Não foram testados o atalho físico, a sobreposição do Windows, Win + Shift + S, o caminho sem suporte a leitura assíncrona nem o Player Direct3D 12. A correção do crash externo segue **sem comprovação**. No próximo teste autorizado com o Player, reproduzir em janela, sem bordas e tela cheia, com e sem o visor, registrando driver, API, modo e momento da troca de foco.

A validação usou o Editor 6000.6.11f1 e um perfil isolado. A automação controla entradas e reposiciona o jogador entre situações. Não mede duração real da campanha, estabilidade a 60 FPS nem reprodução em todas as combinações de hardware. As imagens da galeria foram convertidas de capturas PNG do Play Mode para JPEG em 1920 × 1080. Os logs selecionados preservam as tentativas com erro.

## Como repetir

No projeto isolado de testes com produto `ControlsQA159`, usar o método existente `Colares.EditorTools.DayCheck159.Run` com `-force-d3d11 -controls -thresholds -stability184 -finish18 -rc2 -flow21 -campaign168 -director174 -route178 -beta177 -release185 -closed -dynamic -filme35 -noite -vigiliaCB`. A execução simples prepara o perfil da canoa. A execução seguinte com `-serie35 -graphics11` reabre a campanha e separa os demais percursos em sessões de Play Mode. A repetição abreviada de recuperação e nova entrada acrescenta `-reentrada35` a essa segunda execução. O teste independente do rolo usa `-negativo`. O gerador de malha e a importação de tabelas já foram executados e não precisam ser repetidos. Não usar os perfis dos jogadores para o ensaio de corrupção.

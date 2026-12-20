# RC152.0 — Original Soundtrack & Dynamic Music

As dez guias são composições instrumentais originais sintetizadas para testar o jogo. Não são as gravações definitivas. O [teaser de 61 segundos](RC152-guias.mp3) reúne excertos na ordem abaixo.

| ID | Faixa | Uso principal | Duração da guia | Loop |
|---|---|---|---:|---|
| 01 | Colares 1977 | Menu e configurações da tela inicial | 36 s | Sim |
| 02 | Às Margens do Rio | Apresentação de Miguel e chegada | 24 s | Não |
| 03 | Última Luz do Dia | Vila de dia e transição para o entardecer | 32 s | Sim |
| 04 | A Floresta Silenciou | Suspeitas e tensão nas passagens de capítulo | 40 s | Sim |
| 05 | Chupa-Chupa | Interferências e incidentes da história | 28 s | Sim |
| 06 | Sinais no Céu | Aparições luminosas | 32 s | Sim |
| 07 | Operação Prato | Caderno, arquivos, documentos e investigação | 36 s | Sim |
| 08 | Ninguém Dorme | Exploração à noite | 32 s | Sim |
| 09 | O Desconhecido | Clímax a partir de 14 pistas | 24 s | Sim |
| 10 | O Que Vimos Naquela Noite | Epílogo e conclusão com 16 pistas | 32 s | Não |

## Entrega da música definitiva

Importar arquivos autorizados em `Assets/Colares/Audio/Music/Resources/ColaresOST/Finais/`. Usar apenas dois dígitos no nome, como `01.wav` ou `06.ogg`. Usar uma extensão por número. O gerenciador procura primeiro o número em Finais e usa a guia de mesmo número em Provisorias quando necessário. Manter os .meta dos arquivos anteriores e versionar os novos junto com os áudios no LFS. O título artístico fica no catálogo DynamicMusic.Titles.

Entregar os loops sem silêncio ou cauda cortada na emenda. Os temas 02 e 10 tocam uma vez. A introdução pode ser pulada. O encerramento pode continuar depois do epílogo. Usar sinal estéreo equilibrado entre faixas, mantendo espaço para o ambiente. Para masters longos, configurar Streaming no importador e testar emendas, latência e memória no Editor.

## Comportamento

O diretor usa duas fontes 2D ligadas ao grupo Musica de Colares151. A transição normal leva 2,6 segundos, e as entradas de incidentes ou luzes levam 1,1 segundo. A conversa reduz a amplitude musical a 19% e eventos importantes a 45%. A pausa atenua e suspende as duas fontes. O menu principal tem música própria. As trilhas de exploração abrem intervalos de silêncio musical e há uma pausa após fenômenos. Os canais de natureza, efeitos e interface continuam independentes.

O nível musical usa a preferência `Colares.Sound.Musica`. Para gravá-lo, use Aplicar e voltar em Configurações de áudio. A seleção segue as pistas encontradas, inclusive fora de ordem, e acompanha o modo de exploração livre sem forçar cenas.

## Validação

Executar `Colares.EditorTools.SoundCheck151.Run` no Editor em lote com áudio e gráficos habilitados, sem `-quit`. O teste encerra o processo ao terminar. Usar `-colaresViews` apenas para atualizar as capturas da RC151. Os arquivos da pasta QA não entram no jogo.

A execução final na Unity 6000.6.11f1 terminou com código 0 e nenhuma medição fora da faixa. O teste integrado observou 01 no menu, 02 na introdução, 03 ao explorar e 06 na aparição acionada pelo teste. A música pausou após uma rampa de 0,32 s e retomou a reprodução. Durante a pausa, a saída geral manteve RMS de 0,011409 com outras fontes ativas. O Master em −80 dB produziu RMS de 0,000000. O nível musical de teste foi gravado e relido com prefixo isolado, preservando os valores dos outros grupos.

Em seguida, o teste dirigiu o mixer musical por passos fixos no Play Mode. As dez fontes de conteúdo produziram sinal nas duas saídas alternadas. Foram verificadas as configurações de loop, a sobreposição, a inversão de uma transição e o silêncio musical. O volume da fonte foi de 0,280 em condição normal, 0,053 no estado simulado de diálogo e 0,126 nos incidentes. O teste não ouviu fisicamente os alto-falantes nem acompanhou cada emenda até o fim da faixa. O log local é `QA/RC152-final.log`.

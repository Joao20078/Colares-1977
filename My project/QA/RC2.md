# Colares — 1977 · RC2 — Paranormal Edition

**Candidata Windows x64 para testes internos. A validação do Print Screen continua aberta.**

[Galeria com 56 capturas](RC2.html) · [Registros de teste](RC2-testes.txt) · [1.200 quadros das portas](RC2-portas.csv) · [Manifesto dos 201 arquivos](RC2.sha256)

## Entrega

Execute `D:\Colares-1977\My project\Builds\Colares_1977_RC2_Paranormal_Edition\Colares1977.exe` mantendo as subpastas ao lado dele. O pacote tem **339.359.168 bytes (323,64 MiB)**. O total do relatório automático da Unity é anterior à separação dos arquivos auxiliares de depuração. O total informado aqui soma os arquivos efetivamente presentes na pasta de entrega. A RC1 conservou os 201 hashes originais. A pasta de símbolos da RC2 foi preservada fora do pacote, em `QA/Recovery/RC2`. Não houve publicação.

A compilação no Unity 6000.6.11f1 terminou com **0 erros e 73 avisos**. A inspeção conferiu PE x64, metadados em `app.info`, versão `1.0.0-rc.2` em `globalgamemanagers`, aviso de terceiros e ausência de arquivos PDB, MDB e bibliotecas UnityEditor. A configuração usa Mono, sem Development Build e sem Script Debugging. O carregador genérico da Unity pode ser idêntico ao da RC1. A versão e o conteúdo do jogo estão na pasta de dados.

## Resultado do executável e prioridades

| Prioridade | Evidência e limite |
| --- | --- |
| Alta · captura externa | O registro anterior indica falha de apresentação da cadeia de buffers Direct3D 12 com `887a0001`. O registro exclui esgotamento de memória gráfica local e não local naquele incidente. Dois despejos tinham a mesma interrupção `0x80000003`. Não há marcação da tecla no instante do crash. A RC2 restringe a API a Direct3D 11 e o log confirma 11.0, nível 11.1, sem argumento de seleção forçada do driver. Isto é uma mitigação. |
| Alta · testes interativos | O processo abriu no menu em 1920 × 1080 e reconheceu a partida anterior com 3 de 16 pistas. O medidor da sessão de áudio do jogo registrou 80 de 80 amostras com nível positivo e pico de 0,0744. A captura da janela por PrintWindow mostrou o menu. O Windows estava bloqueado. A tentativa de ativação retornou `failed to activate captured window`. O teste interrompeu os comandos antes de enviar Print Screen. A tecla física, a ferramenta de recorte, nova partida, retomada e encerramento no player continuam sem validação. |
| Alta · vídeo | O player registrou `Failed to change display to ExclusiveFullscreen...reverting to FullscreenWindow`. A partida permaneceu no menu sem bordas. Repetir com a área de trabalho desbloqueada nos três modos antes de aprovar. |
| Média · desempenho | Na amostra inicial do menu de 201,1 s, o processo atingiu 725,34 MiB residentes e 1.395,71 MiB de bytes privados amostrados. Os FPS abaixo são do Editor. Faltam sessões livres e prolongadas no player. |
| Média · avisos | O log de compilação tem 72 locais com APIs obsoletas. Na reimportação, o URP alertou sobre remoção de variantes de Terrain/Lit e seu passe base. A cena não contém componentes Terrain ou TerrainCollider serializados. O log inicial do player não repetiu o aviso. Rever se esses shaders passarem a ser usados. A rodada interrompida da capela registrou JobTempAlloc ao sair. A repetição corrigida e os demais ensaios finais não repetiram o aviso. |

As seis entradas de arquivo do perfil pré-existente foram comparadas com a cópia anterior e continuavam idênticas no momento da inspeção. A galeria distingue a captura do menu no player das 55 capturas da Game View. O roteiro em Play Mode cobriu a campanha, mas a duração de uma partida natural e a estabilidade da captura externa ainda dependem de teste interativo.

## O que mudou desde a RC1.8

A primeira frase de Miguel coloca uma pressão concreta sobre a viagem. O jornal de Belém quer uma manchete. A lembrança de uma promessa de sigilo quebrada prepara o momento em que o jogador decide o que fazer com uma confidência. Na redação, Miguel risca “a vila” da generalização “a vila viu”. A autoria e as diferenças entre os relatos voltam a importar no epílogo. As seis falas revistas foram atualizadas nas dez tabelas. Os depoimentos, o repórter e os fenômenos pertencem à ficção do jogo.

- **Ritmo e áudio.** No rio, na capela e no igarapé, música e ambiente recuam conforme o tempo do plano. A pausa de leitura também suspende o avanço da cena. Retirei três entradas automáticas de efeito. O retorno da música acompanha a tomada. Na exploração, o intervalo de 13 a 21 segundos após uma coleta ou conversa é sorteado uma vez por interação.
- **Direção visual.** A corda para antes da resposta de madeira e a luz segue pela parede. A câmera para à margem do igarapé e gira levemente ao ouvir o passo atrás de Miguel. A fotografia suspensa perde o balanço aos poucos. O modo de movimento reduzido atenua as animações. O modo de flashes reduzidos atenua a varredura de luz.
- **Encontros.** A sombra da capela se separa da figura, o som na mata vem de trás do ombro do jogador em movimento e remo e correnteza soam em lados opostos antes do silêncio do rio. A primeira rodada falhou em `Limpeza 46`. A sombra da capela mantinha coordenadas no shader. Corrigi a limpeza do efeito no encerramento e repeti os sete casos.
- **Progresso.** O gravador valida o estado antes de serializar, confere os bytes descarregados em disco e compara o arquivo anterior com a última gravação íntegra. Um conteúdo diferente ainda passa pelo leitor de versão e checksum. O cache guarda no máximo um registro de 512 KiB, fora da cena. Permanecem a gravação atômica, a reserva e o formato v2. O objetivo é reduzir desserializações durante os checkpoints de portas.
- **Distribuição.** A RC2 usa somente Direct3D 11. O método de compilação mantém a cena única, confere logo, símbolo, malhas e traduções, exclui as vocalizações antigas pelo perfil de testes e restaura a configuração do Editor ao sair. A pasta de saída precisa ser inédita.

## Revisão das atualizações anteriores

| Base | O que foi revisto na RC2 |
| --- | --- |
| [RC1.2](RC12.md) | Reabertura do acervo, interrupção e avanço da leitura, diagnóstico da falha gráfica e recuperação da campanha. |
| [RC1.3](RC13.md) | Oito passagens com releitura dos checkpoints e caderno após as descobertas. A rota curta de oito peças tem histórico próprio e não foi repetida nesta rodada. |
| [RC1.4](RC14.md) | 56 condições de capítulo e sete encontros dirigidos em locais diferentes, inclusive interrupção antes do sino, anotações, retrato e preservação da porta. Isso não mede a probabilidade de encontrá-los espontaneamente. |
| [RC1.5](RC15.md) | Uma foto livre não completou a tarefa do cais. O negativo correto foi aceito. Na volta, duas imagens de 518 × 346, as comparações e as respostas continuavam disponíveis. Três trechos do gravador registraram fontes em reprodução. |
| [RC1.6](RC16.md) | Perguntas e conclusão das histórias de Seu Bento, Dona Celina, Raimundo, Luzia, Antônio e Francisca. A máscara dos seis pedidos chegou a 63 e persistiu no epílogo. Não houve um novo ciclo completo de rotinas em cada clima. |
| [RC1.7](RC17.md) | Acordos de entrevista, retorno da prova, leitura de Francisca e publicação da segunda edição. Reabertura com os mesmos valores de acordo, texto e entrada. Outras combinações editoriais seguem para teste. |
| [RC1.8](RC18.md) | 40 combinações de resolução e idioma para a abertura, controle manual, pausa automática, enquadramento, volumes e cinco ciclos da porta. |

## Percurso verificado no Editor

Unity 6000.6.11f1 em Play Mode, perfil de QA sem acesso aos slots do jogador. O teste usa entradas programadas, posiciona Miguel em pontos de interesse e acelera partes do tempo de jogo. A aproximação ao quarto teve um ensaio separado a pé. As capturas dos encontros regionais usam condições dirigidas. Os capítulos abaixo são da rota de arquivo completo. A quantidade é a que foi gravada em cada ponto, não uma exigência de coleta para todos os percursos.

| Etapa | Verificação | Evidências no disco |
| --- | --- | ---: |
| 1 · A chegada | Entrega do controle com mãos livres, conversa com Raimundo, quarto, carta e escuta das batidas | 2 |
| 2 · Vozes da vila | Cais de Seu Bento, anotação do pescador, depoimento e resposta nos passos | 4 |
| 3 · O sinal | Curva do mapa, registro do rádio e assobio entre estações | 6 |
| 4 · A luz sobre o rio | Verso da fotografia, negativo investigativo, recuo do facho e retorno da cena | 8 |
| 5 · Arquivos esquecidos | Registros do posto, distinção entre o atendimento e o horário dos relatos | 10 |
| 6 · O silêncio da capela | Residência ao norte, caderno, corda e resposta atrás da capela | 12 |
| 7 · Além da vila | Bilhete, mapa do ramal, dois passos e retorno das pistas ao caderno | 14 |
| 8 · O relato final | Acordos, carta da testemunha, registro na mata, prova e escolha da abertura | 16 |
| Epílogo | Matéria, retorno de Francisca, créditos e reabertura em outro processo | 16 |

A recuperação foi testada com um JSON propositalmente inválido em um perfil descartável. A reserva de 15 pistas abriu com a próxima ficha 13, manteve as respostas e permitiu a coleta final, o epílogo e novo checkpoint. O verificador conferiu 11 checksums em arquivos de teste das versões 1.7, 1.8 e RC2, todos com 105 objetos. A análise das máscaras do caderno cobriu 65.536 conjuntos e 262.144 escolhas com par aberto. Isso verifica lógica de seleção, sem simular uma partida completa para cada conjunto.

## Legibilidade e apresentação

As 1.315 chaves são únicas e têm texto nas dez colunas. O importador conferiu as tabelas com a fonte TSV. O ensaio de legendas cobriu português brasileiro, inglês, espanhol, francês, alemão, italiano, russo, chinês simplificado, japonês e coreano em 998 × 624, 1366 × 768, 1920 × 1080 e 2560 × 1440. A revisão linguística integral por falantes nativos continua pendente.

O teste das opções alterou 43 valores no rascunho e verificou cancelamento, padrões, gravação de preferências de leitura, campo de visão, distância e retorno temporizado de vídeo. Há apenas um perfil de qualidade. A resolução física do monitor não é alterada pelo ensaio do Editor. O cursor simulado não coincidiu com a posição esperada no registro de grão. O ensaio de teclado prosseguiu. Conferir o arraste com mouse físico e gamepads em nova rodada.

A cena da campanha tem 32.781 transforms, um jogador e 24 portas articuladas. O auditor não encontrou scripts ausentes nem materiais inválidos e verificou a linha de visão das 24 portas. Revisei capturas de moradores, rádio, máquina de escrever, interiores, mata, travessia, casas e capela. Os modelos existentes foram preservados. O ensaio físico repetido foi na porta do quarto. A aproximação da ficha da floresta e a distinção entre o próximo documento opcional e o objetivo principal nos capítulos 5 e 6 merecem um teste livre.

## Desempenho e limites da medição

Ryzen 5 4600G, RTX 3050, 16.252 MB reportados, Direct3D 11. A saída em 1920 × 1080 usa uma imagem PSX de 853 × 480 na cena. O percurso manteve a amostragem pontual e o alvo nas interações. Cada amostra abaixo contém 96 quadros do Editor. O ensaio de portas também usa um passo de simulação controlado. A duração de quadro foi medida por relógio real.

| Trecho | FPS médios | Mediana em ms | P95 em ms |
| --- | ---: | ---: | ---: |
| Cais | 69,83 | 13,72 | 17,25 |
| Quarto | 104,61 | 9,16 | 11,27 |
| Noite | 70,42 | 14,06 | 15,34 |
| Lanterna | 67,07 | 14,78 | 16,13 |
| Ponte | 103,90 | 9,50 | 11,19 |

| Porta do quarto, 5 × 80 quadros | Mediana em ms | P95 em ms | Máximo em ms | Acima de 16,67 ms |
| --- | ---: | ---: | ---: | ---: |
| RC1.8 · rc18louca | 11,521 | 14,353 | 20,964 | 3 |
| RC2 intermediária · rc2base | 10,900 | 12,728 | 15,867 | 0 |
| RC2 final · rc2porta | 10,735 | 12,985 | 17,815 | 1 |

O pico final coincidiu com 3,982 ms de coleta de lixo, 0,015 ms de animação da porta e nenhum registro de gravação nesse quadro. A pior chamada de salvamento durou 3,441 ms, dos quais 3,374 ms eram captura do estado. A mediana da chamada passou de 0,282 para 0,293 ms. O total de alocações no quadro do checkpoint não caiu. Houve melhora no conjunto da amostra, mas não há prova de que o gargalo desapareceu ou de que a mudança no gravador explique sozinha a diferença.

Os cinco trechos tiveram média acima de 60 FPS. O cais e a porta tiveram quadros mais lentos. Não há garantia de 60 FPS sustentados em uma partida inteira. As janelas de áudio no Editor registraram saída em todas as nove passagens amostradas. A medição não substitui avaliação da mixagem em fones. A duração real de uma primeira campanha segue sem medição. A automação usa deslocamentos assistidos e tempo acelerado.

## Rastreabilidade

A base local é `47ef739`. Foram comparados os 278 arquivos C# de Colares, a cena, o manifesto e o bloqueio de pacotes, o arquivo de avisos e as configurações de gráficos, áudio, qualidade, entradas, camadas e cenas entre o projeto e o perfil de QA. Dos 107 itens do inventário antigo, 91 estão no perfil e os 107 permanecem no projeto com os hashes registrados. O perfil omite nove texturas antigas, seis vocalizações e o ícone do tutorial. A distribuição pública ainda depende da revisão de procedência indicada no [inventário de licenças](RC1660-licencas.md).

Código em `Assets/Colares` nos arquivos `Cinematic15.cs`, `AnomalyDirector.cs`, `AnomalyDirector.Regional14.cs`, `AmbientSound130.cs` e `Campaign163.cs`. Compilação e testes em `Editor/Immersion149.cs`, `Editor/PassageCheck168.cs` e `Editor/ControlsCheck159.cs`. Fonte dos textos em `Localization/Colares.tsv` e dez tabelas em `Assets/Resources/Colares/Languages`.

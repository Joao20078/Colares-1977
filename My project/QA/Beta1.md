# Colares — 1977 · Beta 1 para Windows x64

A primeira Beta de teste usa a RC168.0 local da branch `codex/world-narrative-reconstruction`, a partir de `3b56919`, com as correções desta entrega. A Unity 6000.6.11f1 processou a cena de campanha `Assets/Scenes/Colares_RC149.unity` com URP. A versão interna é `0.168.0-beta.1`.

## Para jogar

Na pasta local `My project/Builds/Beta1-RC1680`, abra `Colares1977-Beta1-Win64/Colares1977.exe`. Para testar em outro computador, extraia todo o arquivo `Colares1977-Beta1-Win64.zip` e mantenha as subpastas ao lado do executável. O guia `LEIA-ME.txt` inclui controles e orientações para relatos de erro. As licenças ficam em `Colares1977_Data/StreamingAssets/ThirdPartyNotices.txt`.

O ZIP tem 101.556.344 bytes e 202 arquivos. Conferi a integridade por CRC e comparei o tamanho e o SHA-256 de cada entrada com a pasta executada. A soma SHA-256 do ZIP consta também no arquivo `.zip.sha256`.

`a09d74c161b28ffe0a9cd987b6fdaa3953ae17647fd3222fc1210647da30483c`

O jogo usa o perfil próprio `%USERPROFILE%\AppData\LocalLow\Sombra Games\Colares 1977 Beta`. Os registros ficam em `Player.log` e os três espaços de campanha em `Campaigns`. Arquivei somente as partidas criadas no teste em `QA` dentro desse perfil. Os três espaços ficaram livres. O ZIP não inclui saves, logs ou símbolos de depuração da pasta de recuperação do Burst.

## Correções para o executável

- A primeira compilação voltou ao menu ao iniciar uma investigação nos espaços 1 e 3. O registro de diagnóstico identificou o colisor de um encosto de cadeira sobre a rua de chegada. O cálculo usava os limites da malha compartilhada depois do agrupamento estático.
- `Domestic159.cs` usa as medidas locais de Ripado154 quando a malha faz parte de um grupo estático. `Immersion149.cs` exclui as peças reposicionadas no início da partida desse agrupamento na cópia da cena processada para o jogo. A compilação incremental reutilizou a cena anterior, então reprocessei a cena com `CleanBuildCache`. A etapa registrou 624 renderizadores retirados do agrupamento e 13 encostos.
- `FoundationPlayer.cs` procura apoio válido sob o personagem e verifica a cápsula inteira antes de restaurá-lo. Quando a posição está bloqueada, também procura nas laterais da rua. O registro distingue chegada, retorno e bloqueios.
- `Immersion149.BuildBeta1` exige a cena esperada e verifica recursos, avisos de licença e a ausência de uma entrega anterior no destino. A identificação temporária da Beta é restaurada ao terminar. Os hashes dos 31 arquivos de configuração e controle comparados coincidiram com as cópias locais anteriores.

## Validação em 22 de dezembro de 2026

| Verificação | Resultado observado |
| --- | --- |
| Auditoria da cena | 32.781 transformações, 1 jogador, 24 portas articuladas, 0 scripts ausentes e 0 materiais inválidos. Linhas de visão para 24 de 24 itens da investigação. |
| Unity em lote | Windows x64, 0 erros, 93 avisos. Tempo reportado pela etapa de build de 2 min 13,83 s. O log inclui APIs obsoletas e variáveis sem uso. Dois conflitos locais de nome durante a correção foram resolvidos antes da compilação final. |
| Arquivos do jogo | Arquitetura x64 verificada no executável, no UnityPlayer e no runtime Mono. Identidade da Beta, versão, bibliotecas, recursos e avisos de terceiros conferidos. |
| Nova investigação | Jogo aberto em janela de 1280 × 720 numa RTX 3050 com Direct3D 12. Menu em português, espaço 3 vazio, prólogo, entrada em primeira pessoa na rua e objetivo do bilhete no quarto de Miguel. |
| Salvamento | JSON v2 e backup no espaço 3. Capítulo 1, objetivo `arrival.letter`, próximo filme 1, lanterna desligada e guardada. |
| Retomada | Fechei e reabri o executável. Continuar exibiu A chegada, Porto de chegada, 22 segundos e 0/16 evidências. A mesma posição (0,00 / 0,10 / −75,00) foi recuperada sem repetir o prólogo. A câmera respondeu ao mouse. Os dois processos terminaram com código 0. |

## Limites e próxima rodada

- F e Esc pela automação de janela não produziram resposta visível. Conferir as teclas físicas, a caminhada, a pausa, a lanterna e os controles de console. Em 720p o D ficou isolado na segunda linha da dica de movimento.
- O Direct3D 12 registrou `failed to query info queue interface (0x80004002)` nas duas inicializações. As duas sessões chegaram ao jogo sem exceções registradas.
- O teste de visibilidade não cobre o percurso até os objetos. Repetir os oito capítulos, os finais, os interiores, o áudio, os outros idiomas e a medição de desempenho em 1080p no executável. Os [ensaios da RC168.0 no Editor](RC1680.md) têm escopo próprio.
- A entrega e os backups de diagnóstico permanecem locais. Não foi gerado instalador nem feita publicação. Para reproduzir a etapa da Unity, preservar a pasta de saída em outro destino e usar `-batchmode -quit -projectPath . -buildTarget Win64 -executeMethod Colares.EditorTools.Immersion149.BuildBeta1` na raiz do projeto Unity. O empacotamento com guia e a verificação do ZIP são etapas separadas.

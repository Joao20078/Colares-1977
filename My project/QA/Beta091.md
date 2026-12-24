# COLARES — 1977 · Beta 0.9.1 para testes

Base local RC177.0 em `fad88d7` na branch `codex/world-narrative-reconstruction`. Build portátil para Windows 64 bits, sem instalador. A distribuição fica fora do controle de versão.

## Como testar

Extraia a pasta completa de `My project/Builds/Beta-0.9.1/Colares1977-Beta-0.9.1-Win64.zip` e abra `Colares1977.exe`. Mantenha as DLLs e as pastas ao lado dele. Há um guia `LEIA-ME.txt` na raiz e avisos de terceiros em `Colares1977_Data/StreamingAssets/ThirdPartyNotices.txt`.

A versão usa o perfil anterior `%USERPROFILE%\AppData\LocalLow\Sombra Games\Colares 1977 Beta\Campaigns`. Para um teste novo, escolha um espaço livre. O número do jogo é 0.9.1 em `globalgamemanagers`. O Windows mostra a versão do runtime Unity no campo de versão do arquivo executável.

## Nitidez

[Antes em 1080p](Screenshots/Beta091/Antes.png) · [Depois em 1080p](Screenshots/Beta091/Depois.png) · [Comparação em tamanho real](Screenshots/Beta091/Menu-1x.png)

![Antes à esquerda e depois à direita](Screenshots/Beta091/Menu-1x.png)

O perfil local tinha a chave antiga de tela cheia, sem largura nem altura escolhidas dentro do jogo. Com uma janela inicial de 1280 × 720, o código usava as dimensões da janela ao entrar no modo sem bordas. O sistema ampliava para 1920 × 1080 até o texto do Canvas.

- `Video169.cs` usa o monitor da janela em modo sem bordas quando faltam dimensões explícitas ou ao restaurar padrões. O jogo continua respeitando resoluções salvas pelo jogador. Selecionar deliberadamente uma saída inferior à do monitor ainda pode suavizar a imagem.
- `Studio162.cs` mantém o Canvas em pixels físicos, acentua o contraste das linhas de configuração e das informações secundárias e melhora a leitura dos números. O registro de tamanho separa a resolução da interface e a textura do cenário.
- A filtragem trilinear das imagens do título e da marca preserva detalhes em tamanhos menores. Os PNGs, GUIDs e o cenário em tempo real foram preservados.

O retângulo com a marca repetida no canto inferior direito foi retirado do menu e da pausa. O nome do estúdio continua acima do título, com a arte oficial preservada na abertura e nos créditos. [Comparação do canto sobre o rio](Screenshots/Beta091/Canto-1x.png)

A comparação usa capturas da janela do executável em Direct3D 12 na RTX 3050, com os mesmos parâmetros de inicialização `-screen-fullscreen 0 -screen-width 1280 -screen-height 720`. A preferência de tela cheia do jogo foi aplicada em seguida. A versão final registrou Canvas de 1920 × 1080 e cenário de 1440 × 810. A comparação recorta os mesmos pixels, sem aplicar nitidez depois da captura. A barra âmbar na linha 580 deixou de apresentar tons intermediários nas bordas. O menu reconheceu o slot existente com 1 de 16 evidências.

## Resultado técnico

| Etapa | Evidência |
|---|---|
| Compilação do player | Unity 6000.6.11f1, URP 17.6.0, StandaloneWindows64, Mono, CleanBuildCache. Resultado Succeeded em 3 min 18,71 s, com 0 erros e 87 avisos. |
| Cena | Apenas `Assets/Scenes/Colares_RC149.unity` habilitada. 32.781 transformações, 24 portas articuladas, um jogador, nenhum material inválido ou script ausente na auditoria. 24 de 24 linhas de visão verificadas. |
| Localização | 10 tabelas com 1.058 entradas cada, conferidas contra o TSV de origem. |
| Identidade | Sombra Games, Colares 1977 Beta, versão serializada 0.9.1. |
| Arquitetura | Executável, UnityPlayer e Mono x64. Assemblies do jogo, entrada, localização e URP presentes. |
| Teste no Windows | Abertura até o menu da versão final em Direct3D 12, captura real e encerramento com código 0. |
| Integridade | 202 arquivos no ZIP. Teste CRC e comparação de tamanho e SHA-256 de cada entrada com a pasta executada. Os símbolos do Burst ficaram fora do pacote. |
| Entrega | 121.877.979 bytes. SHA-256 `f0ca0b298b10d856fa0d9f35ba6ee2b29b64343734db16dc9d31c4ac610abfcc`. |

A rotina `Colares.EditorTools.Immersion149.BuildBeta091` é executada em lote com `-buildTarget Win64`. Ela preserva a rotina da primeira Beta, recusa sobrescrever a pasta do jogador e restaura a identificação anterior após gerar o executável. As configurações do projeto, os pacotes, a cena e os arquivos da campanha preexistente foram comparados com a base local.

## Limitações

A revisão de interface no perfil isolado de Play Mode verificou a nitidez e a navegação antes da remoção do selo do canto. A inspeção da remoção foi feita no executável final. A janela do executável perdeu o foco durante os testes de entrada. Na primeira compilação foi possível abrir o seletor de partidas em Direct3D 11. Não se iniciou uma nova partida no executável. Na primeira saída em Direct3D 12 houve um aviso de recurso gráfico não liberado. Não se repetiu no encerramento da versão final. Permanecem avisos de APIs obsoletas, entre outros apontamentos do Unity. A rodada anterior da [RC177.0](RC1770.md) cobre a campanha no Editor. Ela não certifica uma sessão completa, os tempos de quadro ou a migração de todos os saves no player desta Beta.

## Interface no Editor

[Configurações em 720p](Screenshots/Beta091/config-1280x720.png) · [Em 1080p](Screenshots/Beta091/config-1920x1080.png) · [Ultrawide](Screenshots/Beta091/config-3440x1440.png) · [Registros](Beta091-checks.txt)

O ensaio `DayCheck159.Run -controls -thresholds -beta177 -ui176` no perfil de QA isolado terminou com código 0. Ele percorreu as seis categorias, a confirmação por tempo, o carregamento, o prólogo, a pausa, o mapa, o caderno e uma entrevista. Os painéis de configurações foram renderizados em 1280 × 720, 1920 × 1080, 2560 × 1440, 3440 × 1440 e 3840 × 2160. Essas capturas são do Canvas em Play Mode e não correspondem a trocas físicas do monitor.

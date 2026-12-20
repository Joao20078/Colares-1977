# Colares — 1977 · RC149.0

## Estado do projeto

Cena do jogo: `My project/Assets/Scenes/Colares_RC149.unity`. O primeiro slot ativo da build aponta para ela. A Central de Atualizações abre a vila pelo comando **RC149.0 - Abrir vila integrada**. A câmera e o cenário do menu continuam sob controle de `Menu16`.

A cópia local estava quatro commits atrás do remoto. A sincronização avançou de `4000536` para `92f7864` por fast-forward. A Unity instalada e usada foi a 6000.6.11f1 com URP 17.6.0. A base local incluía alterações de versão e pacotes, cenas históricas e materiais fora do índice do Git. O último arquivo de cena aberto era a RC147.2, embora a configuração de build habilitasse apenas SampleScene.

## Recuperação e mudanças

- O histórico RC143–RC148.3 e as cenas salvas mostravam duas situações distintas. Ajustes de runtime entravam pela recompilação, enquanto os quatro instaladores RC148 existiam no código sem suas cenas de saída. A RC147.2 contém oito grupos arquitetônicos RC147.2 e as transições de terreno RC147.1.
- O lote abriu a RC147.2 e aplicou somente os quatro instaladores ausentes, em cópias sucessivas. Cada um processou oito residências do norte. A cena RC147.2 permaneceu como base recuperável em `Assets/Colares/Generated/RC1472/Colares_RC1472.unity`.
- Oito residências receberam seis composições de varanda, perfis de cobertura, lambrequins de madeira e acabamentos de fachada. Dezesseis águas de telhado ganharam relevo de chapa ou cerâmica. Cinco canteiros preexistentes receberam folhagem modelada. As cercas, bancos, varais, ferramentas e móveis históricos continuam na vila.
- Oito entradas passaram a usar a folha, ferragens, colisor e interação das portas originais. Os batentes históricos interferiam na rotação de outras 13 folhas. O pivô e a largura foram ajustados, e a animação verifica o espaço livre ao longo do arco. O fechamento tem retorno sonoro.
- A cena recebeu céu noturno com lua, estrelas e nuvens, neblina e ajustes em 82 luzes de lampiões e residências. A lanterna atenua o feixe perto de superfícies e parte mais perto da câmera. A build revelou uma atribuição de iluminação disponível apenas no Editor, removida do código do jogador.
- O ambiente ganhou 149 samambaias, copas de palmeira de folhas pinadas e três trechos de barranco irregulares nas bordas expostas dos terrenos norte e leste. As novas margens são visuais e ficam além dos limites jogáveis anteriores. A água, as canoas, o píer e a recuperação de queda já existentes continuam ativos.
- Os moradores receberam movimentos de cabeça durante a conversa, e Antônio ganhou passada e gestos próprios. A auditoria de Assets/Colares não encontrou modelos FBX para substituir os personagens. Os seis moradores usam os sistemas existentes.
- As reflexões de Miguel conectam as pistas do rádio, do rio, do distrito norte e da capela nos oito capítulos. As mudanças de áudio acompanham o ritmo dos passos, a superfície e a posição ao longo da margem. Nenhuma fala foi gravada ou adicionada aos diálogos.
- A verificação de foco reutiliza referências aos painéis e a lista de moradores ativos. O menu reconhece o quadro em que um diálogo, inventário, mapa de locais ou arquivo é fechado com Esc. Há leitura de checkpoints RC147.2–RC148.3 com validação de piso e espaço para o jogador.
- Malhas decorativas compartilham materiais e não acrescentam colisores individuais. A cena conserva 2.210 grupos LOD serializados. As coberturas têm um colisor simplificado por varanda para detectar abrigo da chuva.

## Arquivos e evidências

| Área | Arquivos principais |
| --- | --- |
| Cena e recuperação | `Assets/Scenes/Colares_RC149.unity`, `Assets/Colares/Generated/RC1472/Colares_RC1472.unity`, dependências e respectivos arquivos .meta |
| Arte | `Assets/Colares/Art/RC149/` com modelos OBJ, materiais, malhas de margem e shader do céu |
| Integração, auditoria e build | `Assets/Colares/Editor/Immersion149.cs`, `ProjectSettings/EditorBuildSettings.asset`, pacotes e configurações de Unity/URP |
| Jogador e moradores | `FoundationPlayer.cs`, `HouseDoor91.cs`, `InteractionFocus120.cs`, `VillageResident10.cs`, `ResidentAnimation14.cs` |
| Interface, som e história | `Menu16.cs`, `VillageDialogue10.cs`, `AmazonAudio09.cs`, `Narrative121.cs` |
| Medição | `Performance59.cs`, opção de execução `-colaresBenchmark` |
| Capturas | [RC147.2](My%20project/QA/RC1472-varanda.png) e [RC149.0](My%20project/QA/RC149-varanda.png). Mesma residência, mesma posição relativa à fachada, 960 × 540, renderizadas no Editor com D3D11. |

Caminhos de Assets, Packages, Builds e QA nesta página são relativos a `My project/`. A lista completa por arquivo está no Git. A Unity identificou 1.114 dependências locais da cena integrada, incluindo a própria cena. Todos os caminhos e .meta correspondentes foram encontrados no índice. A publicação da base requer Git LFS para os tipos configurados em .gitattributes.

## Testes

| Verificação | Resultado |
| --- | --- |
| Compilação inicial em batch | Concluída. Havia avisos de APIs obsoletas nos scripts históricos. |
| Componentes e materiais | Cena final reaberta com 27.596 transforms, um jogador ativo, zero componentes de script ausentes e zero slots de material inválidos. A análise estática não encontrou nomes duplicados de classes públicas nos 187 scripts de Colares. |
| Menu, lanterna e diálogo | Play Mode abriu o menu, retomou o jogo, localizou a lanterna ligada e abriu e fechou uma conversa com morador. Abertura/fechamento do diálogo foram acionados pelo teste diretamente. |
| Portas | O teste de volume detectou o batente a 57° antes do reparo. Após o ajuste, as 21 folhas passaram por 30 amostras de arco cada. Falta percorrer todas as entradas manualmente com o personagem. |
| Introdução, capítulos e checkpoint | Play Mode verificou entrada e saída da introdução e os oito limiares de capítulos. Gravou um checkpoint em chaves isoladas, deslocou o jogador e recuperou a posição na estrada norte usando a identificação de cena antiga. |
| Comparação visual | Fachada, céu, iluminação e vegetação comparados em capturas. A inspeção cobre uma residência e sua vizinhança. |

Os logs locais ficam em `QA/RC149-*.log`. A conclusão do Play Mode está em `QA/RC149-play-verified.log`.

## Build e desempenho

Build bem-sucedida em `Builds/RC1490/Colares1977.exe`. A verificação do cabeçalho PE retornou AMD64 (0x8664). A Unity reportou **193.870.142 bytes**. O executável iniciou com Direct3D 11, carregou a cena, executou o benchmark e encerrou com código zero. A pasta da build é local.

| Cenário | Saída | Amostra | Média | P95 de tempo de quadro | Memória alocada pela Unity ao final |
| --- | --- | --- | --- | --- | --- |
| Chegada, sem deslocamento comandado, após 25 s de aquecimento | 1920 × 1080 | 3.365 quadros em 30,00 s | 112,2 FPS | 14,8 ms | 696 MiB |

Hardware identificado: AMD Ryzen 5 4600G, GeForce RTX 3050 (8.042 MB de VRAM informados pelo driver) e 16.252 MB de memória física. A resolução é a da janela de saída, com a apresentação PSX do jogo. A amostra atende a 60 FPS médios nesse trecho. Ainda falta medir os piores casos de chuva, deslocamento e concentração de moradores. Evidências locais: `QA/RC149-build-final.log` e `QA/RC149-player.log`.

## Git e retomada

- `92f7864` — referência RC148.3 sincronizada antes da implementação.
- `f2bf8ff` — primeira etapa de modelos, ambiente e integração de controles.
- `f5b59e4` — cena RC149 jogável, base recuperável, dependências da Unity, ajustes de runtime e testes integrados.
- Checkpoint documental — commit com assunto `RC149.0-registra-build-Windows-benchmark-e-cobertura-de-testes`.

O GitHub aceitou os commits da implementação em `main` por avanço normal. O envio inicial ao Git LFS registrou 43 objetos, 24 MB. O remoto aceitou as duas cenas YAML com aviso de tamanho acima dos 50 MB recomendados. As demais cenas históricas e os arquivos locais que não participam da entrega permanecem no workspace.

## Pendências de cobertura

Restam um percurso completo dos oito capítulos com entrada real, testes de todas as janelas e objetos carregáveis, inspeção de cada cais/canoa e de todo o perímetro, revisão dos interiores e diferenciação dos modelos corporais e roupas dos seis moradores. As seis composições implementadas concentram-se nas fachadas e varandas do norte. A remodelagem integral das plantas e estruturas de todas as casas continua aberta. As novas margens cobrem três trechos. Não foi feito bake de oclusão nem uma campanha completa em cada nível de qualidade.

**Próxima etapa:** abrir a cena RC149 e percorrer do cais até o distrito norte durante chuva, registrar os tempos de quadro, testar as entradas pelos dois lados e conferir a linha d'água a partir das canoas. Usar esse percurso para priorizar os interiores e os trechos de margem restantes.


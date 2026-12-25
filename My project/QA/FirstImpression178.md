# Colares — 1977 · RC178.0
## First Impression & Player Experience Overhaul

[Comparação interativa e galeria](Screenshots/FirstImpression/index.html) · [Registros dos ensaios](FirstImpression178-checks.txt)

Base local `15d3341`, Beta 0.9.1. Trabalho na branch `codex/world-narrative-reconstruction`, Unity 6000.6.11f1 e URP. Sem geração de executável, instalador ou publicação.

## Primeira impressão

![Miguel recebe o controle no porto sul](Screenshots/FirstImpression/Campaign/trapiche.png)

| O que observar | Beta 0.9.1 | RC178.0 |
|---|---|---|
| Onde o jogador recebe o controle | [Entre as barracas](Screenshots/FirstImpression/Before/01-primeiro-passo.png) | [No trapiche](Screenshots/FirstImpression/After/01-primeiro-passo.png) |
| Da venda em direção ao igarapé | [Terreno plano](Screenshots/FirstImpression/Before/09-porto.png) | [Acesso e vegetação](Screenshots/FirstImpression/After/09-porto.png) |
| Margem | [Corte anterior](Screenshots/FirstImpression/Before/10-barranco.png) | [Barranco](Screenshots/FirstImpression/After/10-barranco.png) |
| Segundo plano da chegada | [Cais oeste](Screenshots/FirstImpression/Before/plano-01.png) | [Entrada pelo sul](Screenshots/FirstImpression/Campaign/plano-01.png) |

O ponto medido de entrega mudou de `X 0  Y 0,10  Z −75` para `X 0  Y 0,37  Z −96,61`, olhando pela passarela em direção à venda. As posições são em metros, na ordem X, Y e Z. Os arquivos antigos ainda passam primeiro pelo posicionamento salvo. O novo ponto também serve de recuperação se a posição anterior e sua vizinhança forem inválidas. A abertura identifica Miguel Almeida como repórter, situa o motivo da viagem e acompanha a chegada da canoa até a visão em primeira pessoa. O relato continua ficcional.

A zona de desembarque aproveita a venda, o abrigo, os modelos das canoas, a água e a vegetação existentes. Sete malhas novas agrupam 28.662 triângulos em tábuas, postes, redes, caixas, letras, solo, raízes, marcas de chuva e de passos. O total exclui os modelos reutilizados. A barreira central em Z −89 deu lugar a solo inclinado, passarela e rampa com colisão. As laterais externas permanecem protegidas. O código de exclusão da água reconhece os dois cascos adicionais. O material do rio recebe ondulações localizadas junto aos pilares e luz refletida ao anoitecer.

[Amarra](Screenshots/FirstImpression/After/17-amarra.png) · [Margem](Screenshots/FirstImpression/After/20-margem.png) · [Vila](Screenshots/FirstImpression/After/21-vila.png) · [Placa](Screenshots/FirstImpression/After/22-tabua.png) · [Rede](Screenshots/FirstImpression/After/23-rede.png) · [Noite](Screenshots/FirstImpression/After/24-noite.png) · [Lanterna](Screenshots/FirstImpression/After/25-lanterna.png)

## Diagnóstico e correções

| Gravidade | Evidência e intervenção |
|---|---|
| Alta | Na Beta o cenário passava de 935 × 480 para a tela direta ao abrir conversa, mapa e caderno. `RetroDisplay36` soltava o alvo explicitamente. Agora acompanha a lente ativa em LateUpdate e mantém a textura sob os elementos de leitura. Menu e créditos continuam em seu Canvas. Nenhum perfil URP foi regravado. |
| Alta | A mudança de posição exigiu rever o limite antigo e o retorno pelo salvamento. O ensaio leu o arquivo inicial, deslocou Miguel e recarregou o mesmo slot. Verificou chão, posição, objetivo e ausência de repetição do prólogo. |
| Média | A orientação removia a parte do endereço depois do separador. As pistas agora preservam cômodo e apoio. O mapa distingue o porto sul e o cais oeste. A pista de Seu Bento indica o cais correto. Os indicadores continuam opcionais. |
| Média | Raimundo verifica o rádio por mais tempo e orienta a primeira visita junto às redes. A rotação do corpo tem velocidade limitada e o olhar acompanha Miguel com pequenos desvios. Nenhuma fala foi gravada ou sintetizada. |
| Média | O visor diferencia enquadramento, proximidade excessiva e distância. Mostra o disparador configurado quando pronto e informa quando uma foto de campo foi guardada sem registrar a pista. A mudança mantém as assistências desligáveis. |
| Visual | Na primeira revisão, um poste cobria a placa e as raízes formavam uma sequência repetida. A placa foi deslocada, a orientação inversa ganhou a pintura PORTO e o barranco ganhou tufos e raízes agrupadas. A legenda inferior do mapa deixou espaço para a posição de Miguel. |

[Conversa anterior](Screenshots/FirstImpression/Before/07-conversa.png) · [Antes de E](Screenshots/FirstImpression/After/06-antes.png) · [Durante](Screenshots/FirstImpression/After/07-conversa.png) · [Depois de Esc](Screenshots/FirstImpression/After/08-depois.png) · [Caderno](Screenshots/FirstImpression/After/03-caderno.png) · [Mapa final](Screenshots/FirstImpression/Campaign/mapa-do-porto.png)

## Percurso e testes

As verificações ocorreram no perfil de teste preexistente `ControlsQA159` com slots descartáveis, Direct3D 11 e entrada simulada do Unity Input System. A cena `Assets/Scenes/Colares_RC149.unity` foi comparada com a cena local. A auditoria contou 32.781 transformações, um jogador, 24 portas articuladas, zero scripts ausentes, zero materiais inválidos e 24 de 24 verificações de visibilidade. O compilador não registrou erros C# nas rodadas aprovadas. Há avisos de APIs obsoletas no projeto.

- O teste da chegada verificou a continuidade da textura do cenário em 27 momentos. Abriu e fechou conversas nos modos 0, 1 e 2. O modo sem filtro conserva a saída direta. A troca de lente foi verificada em nove sequências e oito retomadas na campanha.
- O percurso de 23,1 m do trapiche à venda foi feito com o controlador ativo. Foram testados os dois lados e a ponta da passarela. O teste também confirmou cinco recortes de casco ou mais e duas fontes de amarra com reprodução espacial, amostras em avanço e volume espacial configurado. Isso não constitui avaliação auditiva de cada efeito.
- A primeira versão do ensaio consultou o slot depois de outras ações que solicitavam salvamento. O arquivo já correspondia a outra posição. A leitura foi movida para o momento da entrega e a restauração real foi acrescentada. O ensaio inicial também desativava o controlador para fotografar pontos fixos. O ensaio corrigido o reativa antes de mover o jogador.
- O percurso de campanha usou poses orientadas e avanço de tempo entre os locais. Coletou as 16 evidências por E, passou por oito transições e pelo epílogo e releu oito checkpoints. Conferiu máscara de evidências, objetivo, decisão, quantidade de fotografias, notas e próxima sequência em cada carga. Quinze evidências responderam à primeira aproximação. A parede lateral da cabana impediu a leitura da evidência 13 pela primeira posição. A segunda posição permitiu recolhê-la. Ao fim foram registradas oito respostas de campo, uma fotografia e nenhum objetivo pendente.
- As dez tabelas foram importadas e comparadas ao TSV, com 1.065 entradas por idioma. Não houve revisão linguística nativa completa.

**Teste adicional sem reposicionamento.** Após recuperar o checkpoint no trapiche, a automação conduziu Miguel pelo caminho com entrada de movimento e controle de direção. Abriu caderno, mapa e visor, conversou com Raimundo, saiu com Esc e caminhou até a [primeira casa](Screenshots/FirstImpression/Walk/28-pouso.png). Subiu a escada, abriu a [porta](Screenshots/FirstImpression/Walk/29-porta.png) e guardou o [bilhete](Screenshots/FirstImpression/Walk/30-carta.png) com E. Os cinco pontos de aproximação registraram contato com o chão. A próxima pista foi selecionada e o [aviso de salvamento](Screenshots/FirstImpression/Walk/31-descoberta.png) apareceu.

**Inspeção opcional.** Depois da caminhada, o ensaio posicionou a câmera junto a um documento opcional. [Leitura por E](Screenshots/FirstImpression/Walk/33-leitura.png), [transferência para o caderno por Enter](Screenshots/FirstImpression/Walk/34-arquivo.png) e [retorno por Esc](Screenshots/FirstImpression/Walk/35-retorno.png) conservaram o mesmo alvo PSX.

| Trecho | Destinos verificados em ordem |
|---|---|
| 1 · A chegada | Cômoda do quarto e rádio na sala |
| 2 · Vozes da vila | Caixa do cais oeste e bancada ao norte |
| 3 · O sinal | Oficina no quintal e casa do rádio |
| 4 · A luz sobre o rio | Casa da encruzilhada e balcão do comércio |
| 5 · Arquivos esquecidos | Rádio externo e mesa de registros do posto |
| 6 · O silêncio da capela | Primeira varanda norte e mesa lateral da capela |
| 7 · Além da vila | Altar e última varanda à direita |
| 8 · O relato final | Sala da segunda casa e cabana após a ponte |

## Desempenho

Game View 1920 × 1080, cenário PSX de 853 × 480, VSync desligado, RTX 3050, Ryzen 5 4600G, 16 GB. Cada amostra usou 96 quadros em tempo real, incluindo a sobrecarga do Editor. O percentil 95 indica o tempo abaixo do qual ficaram 95% dos quadros da amostra.

| Local | FPS médios | Mediana (ms) | Percentil 95 (ms) |
|---|---:|---:|---:|
| Porto sul | 63,96 | 14,89 | 18,80 |
| Quarto | 94,74 | 9,83 | 13,40 |
| Rua à noite | 60,66 | 15,89 | 20,77 |
| Rua com lanterna | 64,40 | 15,21 | 17,95 |
| Ponte | 94,13 | 10,28 | 13,46 |

O percentil 95 no porto, na rua à noite e com a lanterna excede o orçamento de 16,67 ms. Ainda é preciso medir sessões longas com o Profiler, especialmente com chuva. As amostras não comprovam 60 FPS estáveis.

## Arquivos e reprodução

- `Assets/Colares/VillageSet159.Landing178.cs`, `VillageSet159.cs`, `Editor/Desembarque178.cs`, `Assets/Resources/Colares/Desembarque178.asset` e respectivos metadados contêm a integração e as malhas do porto. Para reproduzir as malhas isoladamente, usar o comando **Colares → Cenário → Preparar desembarque sul**. Elas já acompanham o projeto.
- `CanoeMotion25`, `CanoeWater92`, `River25.shader`, `AmazonAudio09`, `FoundationPlayer`, `Cinematic15`, `Campaign163` e `RetroDisplay36` tratam da chegada, do rio e das câmeras.
- `Arrival159`, `Investigation11`, `Locations1213`, `PhotoArchive45`, `VillageDialogue10`, `VillageResident10`, `ResidentAnimation14`, `Localization/Colares.tsv` e as tabelas em `Assets/Resources/Colares/Languages` integram orientação, falas, animações e leitura.
- As rotinas do Editor estão em `DayCheck159`, `ControlsCheck159`, `PassageCheck168` e `LandingCheck178`. Executar `Colares.EditorTools.DayCheck159.Run` somente no perfil de QA. Usar `-controls -thresholds -campaign168 -first178` para o desembarque e acrescentar `-walk178` para o trajeto inicial. Incluir também `-archive178` para o teste de leitura. Para a campanha usar `-controls -thresholds -campaign168 -director174 -horror173 -beta177 -route178`. O tamanho efetivo da Game View fica no log.
- O relatório reúne 58 capturas de Play Mode. As comparações locais usam a mesma posição de observação prescrita sempre que possível. O enquadramento inicial mudou com o ponto de entrega. A campanha em 1080p foi capturada depois dos últimos ajustes de pintura das placas e identificação do cais oeste. As vistas de 1216 × 624 combinam a medição original, a verificação da margem e o ensaio a pé. Algumas vistas da margem antecedem o retoque das placas.

## Limites

A automação não substitui quinze minutos observados com um jogador novo. Não foram verificados todos os controles físicos, combinações de idioma e escala de texto, todos os finais, rejeições fotográficas possíveis, condições meteorológicas e entradas de todas as regiões. A inspeção visual dos cascos cobre as vistas registradas. Em 1216 × 624, a parte inferior da página rolável do Registro do armazém exibe uma linha parcial. A leitura ampliada nesse tamanho ainda requer revisão. O escopo artístico concentrou-se no desembarque e no eixo da primeira casa. A UI remasterizada, os identificadores das evidências e o formato dos saves foram preservados.

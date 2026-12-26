# Colares — 1977 · Beta 0.9.9 · Release Preparation

**Decisão de QA** — a rota principal chegou ao epílogo no Editor. A RC1 continua pendente de revisão da distribuição e de testes em ambiente de jogador. Nenhuma build, publicação ou alteração nos perfis reais foi feita.

[Galeria de inspeção com 70 capturas e 5 provas de Canvas](Release185.html) · [Trechos das execuções](Release185-validacao.txt) · [Quadros da porta](Release185-portas.csv) · [Inventário de arquivos](Release185-assets.tsv)

## Base e método

Trabalho local a partir de `c63a146`, Beta 0.9.7, em `codex/world-narrative-reconstruction`. RC185 é o número interno de acompanhamento, anterior à RC1. A revisão aproveitou o [acabamento do mundo](World183.md), a [validação anterior de estabilidade](Stability184.md), a [interface](RC1760.md) e o [histórico de licenças](RC1660-licencas.md). A única cena habilitada permanece `Assets/Scenes/Colares_RC149.unity`.

Unity 6000.6.11f1, URP 17.6.0, Direct3D 11, Ryzen 5 4600G, RTX 3050, 16 GB. A automação entrou em Play Mode no projeto de QA existente, com produto `ControlsQA159`, em processos separados e com teclas e mouse simulados. A cena, os 268 scripts C#, os GUIDs dos scripts, os dois manifestos e as tabelas finais foram conferidos com o projeto. A identidade do produto ficou deliberadamente isolada. A campanha, as provas de retomada e as primeiras capturas precedem a adição do botão de exclusão. Houve recompilação e novas rodadas de interface e slots depois disso.

## Apresentação e arte

- A abertura de três segundos revela primeiro o símbolo e depois a assinatura da imagem oficial. Permanece pulável. A redução de movimento e de flashes evita a defasagem entre os dois elementos. O menu conserva a câmera do cenário, o contraste de leitura e a tipografia no Canvas de saída. A pausa identifica capítulo e local do checkpoint. A transição do carregamento, a seleção e a passagem dos créditos usam o tempo do menu.
- A banca da peixaria ganhou balança presa à estrutura, pratos, pesos, bandejas de pescado, tecido listrado e travessas. O balcão foi ajustado sem encobrir a caderneta. A chegada recebeu dois matapis. Três variações de louça ficam sobre os armários de 13 casas, com iluminação diferenciada. Os modelos usam as malhas compartilhadas de `Ribeira185.asset`. As peças antigas ficam disponíveis como alternativa. A cena e seus IDs foram preservados.
- A primeira conferência, ainda durante a geração, falhou ao contar os objetos. A contagem passou a distinguir os matapis novos dos já existentes e a verificação foi repetida após reimportar os subassets. Foram encontrados seis modelos na biblioteca, uma peixaria, dois matapis e 13 conjuntos de louça. O teste confirmou a ausência dos conjuntos antigos sobre o pescado.
- A auditoria da cena registrou 32.781 transforms, um jogador, 24 portas com dobradiças, zero scripts ausentes e zero materiais inválidos. O roteiro encontrou 24/24 alvos de porta em pé, 13/13 interiores secos e 8.704 amostras de piso sem falha, duplicação ou falta de apoio nos pontos dos moradores. O maior desnível medido em 12,5 cm foi de 2,95 cm. Esses pontos não cobrem cada canto do mapa.

## Chegada, investigação e desfecho

A última tomada do desembarque aponta brevemente para a venda antes de alinhar a lente com a visão de Miguel. O jogador recebeu o controle em (0,00 · 0,37 · −96,61), com as mãos livres e campo de visão de 67°. O primeiro lembrete espera cerca de um segundo. Uma dica de caminhada expirada deixa de bloquear as demais por 35 segundos. As lições continuam gravadas com a campanha.

O trecho percorrido a pé incluiu orientação, caderno, mapa, visor, conversa escrita com Raimundo, saída da conversa, primeira porta, bilhete na cômoda e próximo objetivo. A cena manteve o alvo PSX de 853 × 480 antes, durante e depois do diálogo, com saída em 1920 × 1080. O roteiro usa passos de simulação controlados e reposicionamento nas demais regiões. **Falta observar uma sessão de 30 minutos sem assistência** com um jogador novo.

Os capítulos 1 a 8 e o epílogo terminaram com devolução do controle. As 16 evidências foram registradas com E. A de ID 13, registro de observação na floresta, precisou de uma segunda tentativa. A automação confirmou as oito respostas, as seis histórias opcionais e a segunda edição da matéria, com leitura de Francisca. O tempo da legenda da travessia acompanha a resposta do casco. A mesma frase reaparece no caderno. O relato recebeu papel texturizado e a via de carbono recebeu dobras e furos. O nome invertido é intencional. A cartela distingue personagens e diálogos ficcionais da inspiração histórica. O outro tempo de resposta e as demais escolhas editoriais ainda precisam de revisão visual.

## Salvamentos e exclusão

- O roteiro leu o JSON em disco em cada uma das oito transições. Outro processo retomou 16/16 evidências, duas fotos e a memória das oito respostas, sem reiniciar o epílogo. O teste de objetivos exercitou 65.536 máscaras e 262.144 escolhas recentes. Isso cobre combinações lógicas, não partidas completas distintas.
- O perfil isolado leu um JSON anterior com 105 objetos, importou dados legados, gravou nove estados e os reabriu em outro processo. A recuperação do terceiro slot com o principal truncado usou a cópia. Foram exercitados arquivo adulterado, versão futura, posição subterrânea e posição dentro de obstáculo.
- Na lista de partidas, selecione **Excluir** na linha desejada. Também é possível usar Delete ou direita e confirmar. A caixa mostra o número do espaço e abre em **Cancelar**. Esc volta sem alterar a partida. Para apagar a campanha em uso, volte primeiro ao menu principal. Espaços vazios, versões futuras e gravações em andamento ficam protegidos.
- O procedimento retira apenas o JSON escolhido, o backup, temporários e prévias correspondentes. Um marcador vazio impede que o perfil antigo reapareça após a remoção do último arquivo. O álbum compartilhado é mantido para proteger fotos que outro slot ainda usa. Não foi ensaiado corte de energia durante a remoção.
- O teste clicou no botão com o mouse, confirmou o cancelamento padrão, usou Delete e Esc, e só então escolheu excluir pelas setas e Enter. O primeiro layout quebrava o contador de evidências. Após a correção, os três contadores ficaram em uma linha a 140% em todos os idiomas. O terceiro e o segundo slots permaneceram idênticos em bytes. Após reiniciar o Editor, o primeiro permaneceu vazio mesmo com progresso legado presente. [Antes da confirmação](Screenshots/Release185/Slots/excluir.png) · [Confirmação](Screenshots/Release185/Slots/confirmar-exclusao.png) · [Depois](Screenshots/Release185/Slots/excluido.png).

## Interface, idiomas e acessibilidade

O Editor percorreu os dez idiomas, as seis categorias e as cinco cartelas de crédito. As String Tables da Unity coincidem com as 1.135 chaves do TSV por idioma. Não foram encontradas células vazias nem divergências nos parâmetros numéricos. Restam 85 traduções idênticas ao português, contando nomes e termos comuns. Isso requer revisão humana. As capturas incluem o caderno ampliado em alemão, o menu em japonês e russo e slots em coreano.

O ensaio alterou 40 campos no rascunho de opções, incluindo balanço da câmera, contraste, legendas, redução de flashes, granulação, filtro PSX e sete canais de volume. Verificou cancelamento, padrões, 300 conflitos de tecla, remapeamento e restauração de 15 comandos no Editor, incluindo F10 de diagnóstico. A configuração comum de jogador tem 14 comandos editáveis. O painel de estatísticas e o benchmark exigem o Editor ou a definição explícita `COLARES_DIAGNOSTICS`. O menu de vídeo percorreu 20 tamanhos e três modos, confirmou reversão por tempo e alteração de campo de visão e distância. Existe só o perfil de qualidade PC. As cinco provas adicionais do Canvas usam RenderTexture entre 720p e 4K, inclusive 3440 × 1440. Faltam mudanças físicas de monitor, gamepads reais e avaliação auditiva.

## Desempenho no Editor

Saída 1080p, VSync desligado e alvo PSX de 853 × 480. O roteiro mediu o intervalo real de 96 quadros em cada ponto.

| Ponto | Média de FPS | Mediana em ms | P95 em ms |
|---|---:|---:|---:|
| Cais | 62,32 | 15,62 | 18,36 |
| Quarto | 95,33 | 9,95 | 12,90 |
| Noite | 70,69 | 13,70 | 16,67 |
| Lanterna | 62,79 | 15,30 | 19,12 |
| Ponte | 90,91 | 10,89 | 13,69 |

A primeira porta completou cinco ciclos de abertura ou fechamento, com 80 quadros por ciclo. Mediana de 10,94 ms, P95 de 13,45 ms e máximo de 17,073 ms, com dois quadros acima de 16,67 ms. O P95 anterior registrado na Beta 0.9.7 foi 13,30 ms. A diferença não estabelece uma regressão ou ganho repetível. Não houve coleta registrada na janela. O contador de memória alocada da Unity marcou 1.148 a 1.149 MiB, sem medir o total do processo nem a VRAM. Os trechos curtos, em especial o cais e a lanterna, não comprovam 60 FPS sustentados.

## Identidade, arquivos e dependências

- O projeto utiliza **Sombra Games**, **Colares — 1977**, versão **0.9.9** e identificador Standalone `com.sombragames.colares1977`. O PNG de 512 × 512 do símbolo oficial já estava atribuído. A abertura usa a arte fornecida de 1.672 × 941. Os créditos mantêm João Gabriel Rosa Lima e Sombra Games nas funções informadas. O leitor de avisos continua acessível nos créditos.
- O seletor de diretório usa o perfil atual quando há campanha nele. Se estiver vazio, reconhece o caminho de `Colares 1977 Beta`, incluindo backup e temporário. A versão de Editor distingue seu perfil do jogador. Os testes usam caminhos descartáveis. **Não houve teste de atualização de um executável instalado.** O registro de preferências do Windows depende do nome do produto e pode exigir nova configuração. O comando histórico `BuildBeta091` fixa a identidade antiga e não serve para a próxima candidata.
- Os 48 pacotes diretos conferem com o arquivo de bloqueio, que inclui 64 entradas. [O verificador existente](../Tools/notices166.py) confirmou 23 documentos de 17 pacotes no [arquivo de créditos de terceiros](../Assets/StreamingAssets/ThirdPartyNotices.txt). Burst e Graph Authoring não tinham aviso separado na raiz local. Essa conferência de arquivos não certifica permissões comerciais.
- O [inventário](Release185-assets.tsv) abrange 107 arquivos de imagem, áudio e modelo em Assets. Os 102 presentes no inventário anterior de Assets coincidem por hash. Os cinco novos no levantamento são reproduzíveis pelo gerador de papel da RC176. `Earth_Normal.png` e `Road_Normal.png` são idênticos em bytes, com GUIDs referenciados separadamente. Foram preservados. A contagem de referências varre arquivos serializados, inclusive históricos, e não prova uso em jogo.
- [A verificação de distribuição](../Tools/release185.py) parte da cena habilitada, Resources e StreamingAssets. Executar `python Tools/release185.py` na pasta do projeto. O resultado local foi **código 1**, com 2.082 arquivos alcançados e seis WAV antigos de moradores apenas locais em `Resources/Colares/Voices`. O menu e os diálogos usam texto. O diretório Resources ainda pode levar esses arquivos para uma distribuição. Os arquivos do usuário ficaram intactos. O exame por GUID não substitui uma importação limpa nem detecta todos os carregamentos dinâmicos.
- O compilador aceitou as alterações no Editor. Foram eliminados os avisos das buscas de serviços alteradas e das seis diretivas de diagnóstico obsoletas. Ainda aparecem alertas CS0618 de outras APIs, variáveis sem uso em geradores históricos e uma consulta de assemblies no verificador antigo de capela. A contagem varia conforme as assemblies recompiladas.

## Decisão antes da RC1

| Prioridade | Pendência | Evidência necessária |
|---|---|---|
| Bloqueante para distribuir | Excluir os seis WAV locais do conjunto de distribuição e fechar procedência de 17 OBJ, sete texturas antigas, rádio, guias musicais e do efeito Banzeiro156. | Checkout limpo com LFS, auditoria sem as vozes, autorizações e atribuições correspondentes. |
| Alta | Validar a troca de perfil no Windows e a identidade efetiva do produto. | Migração com dados descartáveis, preferências, álbuns, ícone e identificação da versão em teste autorizado posterior. |
| Alta | Primeira meia hora, documento 13 e demais desfechos. | Sessão sem reposicionamentos, aproximação à mesa na floresta por ângulos diferentes e revisão das outras escolhas. |
| Alta | Estabilidade e acessibilidade fora do Editor. | Percurso prolongado com chuva e lanterna, áudio, gamepads, modos de vídeo e revisão linguística. |
| Média | Reduzir os avisos dos geradores antigos. | Nova compilação completa sem regenerar a vila. |

O relatório registra a preparação da Beta. A criação de executável e instalador continua fora desta etapa.

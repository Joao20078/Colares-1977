# RC166.0 — Procedência da arte, do som e das traduções

A verificação é documental. O inventário associa os arquivos disponíveis à sua origem técnica e marca as lacunas. Um arquivo na cena, um hash ou um commit por si só não demonstram autorização de uso comercial.

## Materiais no projeto

O [inventário por arquivo](RC1660-assets.tsv) registra 103 arquivos com SHA-256. São 88 destinados ao Git e 15 preexistentes apenas na máquina. O levantamento abrange OBJ, PNG, Ogg, WAV e MP3 em Assets, mais a fonte Blender dos rostos. Os 15 locais ficaram fora do commit e não foram apagados.

| Grupo | Evidência e crédito | O que falta conferir |
|---|---|---|
| Marca e ícone | Sombra Games. O PNG oficial fornecido deu origem ao recorte de 512 × 512. | Conferir a redução no Explorer em uma futura etapa autorizada. |
| 17 OBJ da RC149 | O [histórico da RC149](../../RC1490_PROGRESS.md) registra coberturas, peças de varanda e vegetação. A montagem está em Immersion149. | Confirmar os arquivos de autoria ou as permissões individuais dos modelos antigos. |
| Rostos de moradores | [Gerador em Blender](../Tools/rostos158.py) e fonte Rostos158.blend. | Preservar a fonte com a versão distribuída no repositório. |
| Imagens de superfície | AmazonSurface04 e GraphicsOverhaul13 geram texturas. Há nove variações locais desses grupos. | As sete imagens em Art/Textures entram na cena. Faltam fontes ou documentação de autoria de cada uma. O PNG de TutorialInfo pertence ao material de introdução URP e precisa de conferência se for redistribuído. |
| Trilha | [Guias da RC152](RC152-music.md), [partituras da ilha](../Tools/score156.py) e [arranjos e sons de estuário](../Tools/mare159.py). Os geradores usam síntese, sem gravações de outros jogos. | As dez guias continuam provisórias. A faixa 15 é um arranjo original sintetizado nesta atualização. As gravações externas definitivas ainda dependem de documentação própria. |
| Efeitos internos | AmazonAudioSetup09, gerador Python local da RC151 para passos e interiores e 14 efeitos de Estuario. | Preservar os arquivos de origem e a documentação da produção. |
| Água contra madeira | [Registro da RC156](RC156.md). Banzeiro156.mp3 foi gerado com ElevenLabs e recebeu crédito no jogo. | Faltam comprovante do plano, data de geração e termos aplicáveis. |
| Rádio e vozes | Os três boletins e a estática de Resources/Colares/Radio constam na lista de dependências. Os seis WAV de Voices estão somente no disco local. | Confirmar autoria e permissões. Verificar a inclusão de Voices em Resources antes de qualquer distribuição. A atualização não ativou dublagem. |

O levantamento dos arquivos serializados rastreados também encontrou 1.575 malhas Unity, 113 texturas Unity, 44 materiais em .asset e 265 arquivos .mat. A classificação usa o identificador de classe no YAML. Não foi possível comprovar a cadeia de autoria de cada malha ou imagem embutida. Os materiais de origem incerta continuam pendentes.

## Avisos disponíveis para o jogador

Em **Créditos**, use a tecla configurada para o caderno, por padrão **Tab**, ou clique na legenda de licenças. O leitor pausa a apresentação. As setas percorrem o conteúdo e a ação de voltar retoma as cartelas. As condições e os créditos de terceiros mantêm o texto de origem. A interface acompanha o idioma selecionado.

O arquivo [ThirdPartyNotices.txt](../Assets/StreamingAssets/ThirdPartyNotices.txt) reúne 23 documentos de 17 pacotes locais nas versões de Packages/packages-lock.json, com a autoria das ferramentas de tradução e a indicação da CC BY 4.0 nos pares identificados. A [documentação de localização](../Localization/README.md) registra os pares e a pós-edição. Os pesos não são distribuídos.

O [verificador](../Tools/notices166.py) compara o arquivo com as licenças e os avisos na raiz dos pacotes instalados. Execute `python Tools/notices166.py Library/PackageCache` na pasta do projeto. A opção `--write` atualiza o arquivo. Nesta rodada foi usado o cache completo do Editor de QA, conferindo as versões do arquivo de bloqueio do projeto principal. Burst 2.0.0 e Graph Authoring 1.0.0 não trouxeram aviso separado na raiz do pacote. Módulos internos da engine, integrações de IDE, ferramentas de colaboração e infraestrutura de testes não entram nessa coleta. Uma distribuição futura ainda requer revisar os componentes efetivamente incluídos e os avisos da engine.

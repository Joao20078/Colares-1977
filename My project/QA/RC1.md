# Colares — 1977 · RC1

**Candidata para testes internos.** Base local `40ed1d4`, Beta 0.9.9. [Galeria do executável](RC1.html) · [Registros de validação](RC1-testes.txt) · [SHA-256 dos 201 arquivos](RC1.sha256).

Pasta exclusiva `D:\Colares-1977\My project\Builds\Colares_1977_RC1`. Execute `Colares1977.exe` mantendo as subpastas. Total medido em disco de 339.125.196 bytes (323,41 MiB). As versões anteriores permaneceram no lugar. Não houve publicação.

## Changelog

- A rotina de compilação da RC1 reutiliza o auditor de cena e as verificações de chegada e interface. Confere o símbolo, logo e acervo de malhas, desativa Development Build e Script Debugging e restaura as preferências do Editor. Recusa sobrescrever a pasta de saída.
- O perfil de compilação isolado deixou fora as seis gravações locais de moradores em Resources. As cópias de QA estão em `QA/Recovery/Living159/RC1-Excluded`, fora de Assets. O projeto principal mantém os arquivos originais. Os diálogos permanecem escritos.
- Inclusão da cena de campanha da Beta 0.9.9 com desembarque, peixaria e interiores revisados, caderno, fotografia, seis histórias opcionais, epílogo, três slots e exclusão com confirmação. As regras de jogo foram preservadas.

## Verificações antes da entrega

Unity 6000.6.11f1, Windows x64, URP. A compilação terminou com 0 erros e 77 avisos. Permanecem avisos de API obsoleta, inclusive a consulta do ícone, e variáveis sem uso em geradores históricos. A auditoria registrou 32.781 transforms, um jogador, 24 portas, zero scripts ausentes e zero materiais inválidos. As dez String Tables passaram pela comparação integral com o TSV (1.135 entradas cada). Os avisos de 17 pacotes e 23 documentos conferem com o arquivo distribuído.

Conferência em bytes dos scripts, cena, pacotes, texto e recursos com o perfil de QA. Entre os arquivos de arte e áudio inventariados, 91 correspondem por hash. Além das vozes, nove texturas procedurais históricas locais e um ícone do tutorial da Unity não estão no perfil. Não foram detectadas dependências desses arquivos na rota. O símbolo extraído do PE de 64 bits confere visualmente com a marca oficial. O produto e o estúdio estão em app.info e a versão 1.0.0-rc.1 em globalgamemanagers. Os campos de versão do carregador PE mostram a versão da Unity. A pasta auxiliar de símbolos foi preservada fora da entrega.

## Execução real

O player iniciou pelo executável em três processos, sem depender de iniciar o jogo pelo Editor. A primeira sessão foi aberta com o Editor fechado. Teste em janela 1920 × 1080, Direct3D 12. A seleção inicial ficou em italiano durante a automação. O menu permitiu aplicar português brasileiro e a opção persistiu após reinício. A aba Vídeo, o menu, Nova investigação, a primeira cena legendada, caminhada, caderno, visor, lanterna, pausa e confirmação de saída foram exercitados. F10 não mostrou estatísticas. Os testes interrompidos por perda de foco foram retomados na janela do jogo. As capturas da galeria vieram apenas do player.

A campanha de teste ficou no **slot 3** que estava livre. Os dois primeiros saves e seus backups e prévias foram comparados com as cópias de segurança e ficaram idênticos. O checkpoint restaurou o objetivo inicial no cais sem repetir a cena. A saída pelo menu gravou o progresso. Os outros dois encerramentos usaram o fechamento normal da janela. Todos retornaram código 0. Não foram encontrados erros ou exceções nos três logs do player.

O medidor de áudio do Windows por PID registrou sinal em 80 de 80 leituras em cada uma de duas sessões, com picos lineares de 0,086 e 0,108. Isso confirma reprodução, sem certificar a mixagem de cada canal. Pico de memória residente do processo de 1.611.919.360 bytes (1,50 GiB) durante esses trechos.

## Campanha e limites de validação

No Editor, o roteiro automatizado percorreu os oito capítulos e o epílogo com reposicionamentos e entradas simuladas. Interagiu com as 16 evidências via E, confirmou seis pedidos opcionais, fotografias de investigação, fenômenos e nove sequências com devolução de controle. Releu os arquivos nas oito transições. A retomada em outro processo restaurou 16 evidências, duas fotos e as oito respostas sem repetir o epílogo. A segunda edição da matéria foi lida por Francisca. A campanha completa não foi percorrida no executável.

A [validação da Beta](Release185.md) complementa a atual para recuperação de JSON corrompido, exclusão seletiva, 40 ajustes, remapeamento e reversão de resolução. Não repetimos todas as combinações em Windows. Não certificamos gamepads físicos, todas as traduções, finais alternativos ou operação em máquina limpa.

## Desempenho e riscos

Ryzen 5 4600G, RTX 3050 e 16 GB. O Play Mode em Direct3D 11 usou saída 1080p com imagem PSX de 853 × 480. Em janelas de 96 quadros mediu 40,61 FPS no cais, 102,08 no quarto, 35,35 à noite, 35,08 com lanterna e 32,08 na ponte. O player também esteve aberto durante o percurso. A concorrência por recursos limita a interpretação. Não há amostra de FPS isolada do executável. Repetir sem concorrência antes de aprovar o desempenho.

Antes de qualquer distribuição pública, confirmar procedência das texturas, modelos antigos, rádio, efeito Banzeiro156 e guias musicais conforme [inventário de licenças](RC1660-licencas.md). Revisar a aproximação da evidência 13 na floresta, que exigiu duas tentativas na automação. Revalidar migração de preferências de perfis antigos, direitos, desempenho prolongado e toda a rota em um PC de teste sem Unity.

# Estado
World & Narrative Reconstruction está na branch `codex/world-narrative-reconstruction`, sobre a RC149.0 (`ef848b6`). A cena jogável continua em `Assets/Scenes/Colares_RC149.unity`, com a mesma identidade para carregar checkpoints. Use Unity 6000.6.11f1 e URP 17.6.0. A cena já contém as alterações. Abrir diretamente, sem reaplicar geradores.

A auditoria da cena encontrou 19 registros alcançáveis, nenhum suporte de demonstração, um jogador, 24 portas, nenhum script ausente e nenhum material inválido. As 1.149 dependências da cena em Assets e seus arquivos .meta foram conferidos no índice Git. A detecção de abrigo respondeu nos centros dos 24 edifícios verificados.

O build Windows x64 foi concluído e executado em `My project/Builds/WorldNarrative/Colares1977.exe`. No teste de chegada em janela a 1920 × 1080, Direct3D 11, Ryzen 5 4600G e RTX 3050, a build registrou 3.678 quadros em 30,01 s após 25 s de aquecimento. Média de 122,6 FPS, tempo de quadro no percentil 95 de 14,9 ms e 677 MiB alocados pela Unity. Essa amostra é local à chegada. O utilitário de medição conserva o rótulo RC149 no log `QA/RC150-player.log`.

Capturas do Editor mostram a [rua](My%20project/QA/RC150-rua.png), a [carta](My%20project/QA/RC150-carta.png), a [venda](My%20project/QA/RC150-venda.png), o [posto](My%20project/QA/RC150-posto.png), a [margem](My%20project/QA/RC150-margem.png) e as [canoas](My%20project/QA/RC150-trapiche.png).

Em Play Mode, a automação verificou menu, retomada, lanterna ligada, abertura e fechamento da conversa e da introdução, 24 arcos de porta em intervalos de 3°, checkpoint, três configurações de filtro e os oito capítulos. O teste de investigação registrou as 16 pistas fora de ordem, rejeitou duplicatas e recarregou cada etapa com chaves isoladas. Também verificou a migração de um progresso antigo com dez documentos.

Para repetir a validação em lote, usar `Colares.EditorTools.Reconstruction150.Audit` e `Colares.EditorTools.Immersion149.Smoke` em execuções separadas. O teste de Play Mode encerra o Editor por conta própria. As capturas de inspeção são geradas por `Colares.EditorTools.Reconstruction150.Preview` com renderização habilitada. O [relatório anterior](RC1490_PROGRESS.md) documenta a base RC149.

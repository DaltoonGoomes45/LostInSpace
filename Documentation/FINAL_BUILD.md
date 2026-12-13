# Lost in Space — entrega 1.0.0

Adalton Gomes Gerino · Game Development · UniFECAF · 11/12/2026

## Configuração

| Parâmetro | Valor |
|---|---|
| Product Name | Lost in Space |
| Company Name | Adalton Gomes Gerino |
| Unity | 6000.7.0f1 |
| Plataforma | Windows x64, Mono |
| Renderização | Universal 2D URP |
| Resolução de referência | 1920 × 1080 |
| Development Build e Script Debugging | Desativados |
| Cenas em ordem | MainMenu, Level01, Level02, Level03 |

A lista de cenas está em ProjectSettings/EditorBuildSettings.asset. As cenas de teste continuam disponíveis no projeto. Para repetir a exportação, confira a lista em File > Build Profiles, selecione Windows, Intel 64-bit, e use Build em uma pasta vazia com o nome LostInSpace.exe. Mantenha o runtime Mono, as DLLs e os dados junto ao aplicativo.

## Verificação na Unity

O validador de exportação inspecionou 120 componentes no menu e 295, 416 e 526 nas fases. Não detectou scripts ausentes nem referências serializadas quebradas. A verificação de dependências localizou 166 arquivos em Assets e 13 referências nos pacotes da Unity, incluindo o prefab de áudio na análise.

O teste em Play Mode passou nas verificações de menu, versão, controles, retorno, nova partida, três fases, animações em execução, coleta, pontuação acumulada, checkpoint, queda, respawn, dano da Sentinela, Game Over, reinício, vitória e saída. Também confirmou a reprodução contínua da música, os dez eventos sonoros, os volumes e a instância única do gerenciador. O registro local está em Logs/Stage09.txt.

O teste reposiciona Orion e aciona botões por código. A campanha de 4.500 pontos foi concluída manualmente pelo jogador na Etapa 07. A verificação de animações mede o avanço dos estados e a presença dos sprites. A avaliação visual de cada sequência e a escuta do áudio permanecem manuais.

## Resultado da exportação

A Unity concluiu o BuildPipeline com Succeeded, zero erros e zero avisos. A primeira compilação do utilitário de validação apresentou CS0619. A leitura de referências passou a usar objectReferenceEntityIdValue e a recompilação foi bem-sucedida. Os seis CS9057 da compilação externa não apareceram no log desta compilação pela Unity. SDK e pacotes foram mantidos.

O resumo textual de opções incluiu também Il2CPP. A configuração Standalone, o Player.log e o carregamento de MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll pelo processo confirmaram o uso de Mono. A inspeção do cabeçalho PE confirmou x64. O diretório de backup gerado pela Unity ficou fora da distribuição.

| Item em Entregaveis/Executavel | Bytes |
|---|---:|
| LostInSpace_v1.0.0/LostInSpace.exe | 575.488 |
| LostInSpace_v1.0.0_Windows_x64.zip | 41.437.437 |
| Pasta extraída com LEIA-ME.txt e 219 arquivos no total | 110.554.418 |

SHA-256 do ZIP — `269E4C16A1B819E1AB3442E3859C1E7FFBD5AABE5BE88CA5E27135B9FCDE5D17`

A leitura integral validou os CRCs e o SHA-256 de cada arquivo contra a extração. Os arquivos extraídos também coincidiram byte a byte com a cópia de preparação.

## Execução inicial antes da correção de tela

A cópia extraída foi iniciada em janela de 960 × 540 para inspeção. O menu mostrou v1.0.0. Controles, Voltar e Sair responderam ao mouse e o processo encerrou. UnityPlayer.dll e Mono foram carregados da própria pasta, sem módulos do Editor. O equipamento de teste tem a Unity instalada. A portabilidade para outro computador ainda requer teste.

Em %USERPROFILE%/AppData/LocalLow/Adalton Gomes Gerino/Lost in Space/Player.log, o Direct3D 12 registrou falha na consulta de info queue (0x80004002). Ao sair, houve dois avisos de descarte de ComputeBuffer pelo coletor e dois recursos D3D12 de 4.096 bytes sinalizados como não liberados. Não houve exceção de script ou travamento observado. A causa dos avisos gráficos não foi isolada.

Para validar em outra máquina, extraia o ZIP por completo, execute LostInSpace.exe sem parâmetros e confira a resolução, o áudio e os controles. Selecione Jogar e repita [o percurso da campanha](LEVEL_TEST.md) e [o teste auditivo](AUDIO_TEST.md). Confira os 4.500 pontos, o reinício, a vitória e a saída. O primeiro teste autônomo ficou restrito ao menu.

## Correção de tela cheia — versão 1.0.0

O executável Windows inicia em Fullscreen Window na resolução do monitor. A inicialização aplica o modo uma única vez antes da primeira cena, preservando as preferências do usuário. Alt + Enter alterna os modos durante a execução. Em janela, arraste a borda para redimensionar.

A nova exportação terminou sem erros ou avisos. Os tamanhos e o SHA-256 acima correspondem ao ZIP atualizado. Os 219 arquivos passaram na verificação de CRC e na comparação SHA-256 com a pasta de entrega.

No teste sem parâmetros, o menu abriu em 1920 × 1080. Foram verificados Controles, Voltar, Jogar, o HUD da Level01 e a alternância nos dois sentidos. A janela passou de 960 × 540 para 843 × 540 ao arrastar a borda. Vidas, pontos, células, objetivo e instruções permaneceram visíveis. Após encerrar em janela e confirmar a preferência salva de 843 × 540, o executável da entrega reabriu em tela cheia a 1920 × 1080. O botão Sair encerrou o jogo.

Game Over e vitória passaram no teste automatizado da Unity. A inspeção visual do executável se concentrou no menu e na primeira fase. Outras resoluções nativas ainda não foram testadas.

# Lost in Space — The Last Signal

Jogo de plataforma 2D com temática espacial, desenvolvido por **Adalton Gomes Gerino** para a disciplina de **Game Development da UniFECAF**.

**Versão 1.0.0 · Windows x64 · Português brasileiro**

![Menu principal](Screenshots/01_Menu_Principal.png)

## História e missão

O astronauta Orion precisa recuperar os componentes de sua nave para voltar ao espaço. Explore um planeta desconhecido, cavernas de energia e uma estação abandonada para encontrar os módulos de energia, propulsão e navegação. Supere os perigos e reúna as células de energia ao longo do caminho.

## Download e execução

Baixe a versão Windows na [release v1.0.0](https://github.com/DaltoonGoomes45/LostInSpace/releases/tag/v1.0.0).

1. Baixe [LostInSpace_v1.0.0_Windows_x64.zip](https://github.com/DaltoonGoomes45/LostInSpace/releases/download/v1.0.0/LostInSpace_v1.0.0_Windows_x64.zip).
2. Extraia o ZIP inteiro.
3. Abra a pasta `LostInSpace_v1.0.0` e execute `LostInSpace.exe`.
4. Mantenha o executável, as DLLs, os dados e as subpastas juntos.

**Não é necessário instalar a Unity para jogar.** O pacote inclui o runtime necessário. O jogo inicia em tela cheia na resolução do monitor; Alt + Enter alterna para janela, que pode ser redimensionada.

## Controles

| Tecla | Ação |
|---|---|
| A/D ou setas horizontais | Movimentação |
| Shift esquerdo | Corrida |
| Espaço | Pulo |
| W/S ou setas verticais | Escalada |
| Alt + Enter | Alternar tela cheia e modo janela |

Mantenha Espaço pressionado para alcançar o salto completo.

## Mecânicas

- Movimentação, corrida, pulo variável, escalada e plataformas móveis.
- Câmera que acompanha Orion, fundos em camadas e três ambientes distintos.
- Três vidas por fase, dano, invulnerabilidade temporária e retorno ao último checkpoint após quedas.
- Checkpoints preservam os pontos e as células coletadas durante a tentativa; não recuperam vidas.
- Ao perder todas as vidas, a tela de Game Over permite tentar novamente. A pontuação das fases concluídas permanece; a fase atual reinicia.
- Cada célula vale **100 pontos**. São **45 células opcionais**, totalizando **4.500 pontos**.
- Recuperar os três módulos conclui a missão. Jogar novamente após a vitória inicia uma nova partida com zero pontos.
- Menu principal, tela de controles, HUD, Game Over e tela de missão concluída.

## Três fases

| Fase | Missão | Células | Checkpoints |
|---|---|---:|---:|
| O Planeta Desconhecido | Recuperar o módulo de energia | 10 | 1 |
| Cavernas de Energia | Recuperar o módulo de propulsão | 15 | 2 |
| A Estação Abandonada | Recuperar o módulo de navegação | 20 | 2 |

Slimes alienígenas, Drones de segurança e Sentinelas com projéteis compõem os inimigos. Vãos, espinhos, barreiras de laser temporizadas e plataformas móveis exigem atenção ao percurso. Os lasers exibem um aviso amarelo antes de ativar.

![Planeta desconhecido](Screenshots/03_Fase_01_Planeta_Desconhecido.png)
![Cavernas de energia](Screenshots/04_Fase_02_Cavernas_de_Energia.png)
![Estação abandonada](Screenshots/05_Fase_03_Estacao_Abandonada.png)

## Animações e áudio

Orion possui animações de movimento, salto, queda e reação ao dano. Os inimigos e elementos do cenário têm efeitos visuais próprios, incluindo avisos de disparo e ativação de obstáculos.

A trilha original acompanha a campanha. Dez efeitos sonoros representam pulo, coleta, dano, queda, disparo, checkpoint, módulo, derrota, vitória e seleção. Música e efeitos têm controles independentes no menu; os ajustes permanecem durante a execução.

## Capturas de tela

As **15 imagens** estão na pasta [Screenshots](Screenshots), incluindo controles, escalada, inimigos, checkpoints, lasers, estados de vidas, Game Over e conclusão da missão.

![Missão concluída](Screenshots/07_Missao_Concluida.png)

## Tecnologias e abertura na Unity

- Unity **6.7 LTS (6000.7.0f1)**, conforme [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- C# e Universal 2D URP.
- Distribuição Windows x64 com runtime Mono.

Para editar o projeto, clone ou baixe este repositório, adicione sua pasta no Unity Hub e abra com a versão indicada. Aguarde a importação de Assets e a resolução dos pacotes. Abra `Assets/Scenes/MainMenu.unity`, pressione Play e selecione **Jogar**.

As cenas da distribuição são, nesta ordem: MainMenu, Level01, Level02 e Level03. As cenas de desenvolvimento foram preservadas. A Unity recria Library, caches e arquivos de solução; esses arquivos não são versionados.

## Organização das pastas

| Pasta/arquivo | Conteúdo |
|---|---|
| `Assets/` | Scripts C#, sprites, animações, prefabs, cenas, áudio, materiais e arquivos `.meta` |
| `Assets/Editor/` | Utilitários e validadores utilizados no desenvolvimento |
| `Packages/` | Manifesto e versões dos pacotes |
| `ProjectSettings/` | Configurações do projeto Unity |
| `Documentation/` | Registros de desenvolvimento, roteiros de teste e relatório da versão |
| `Screenshots/` | As 15 capturas do jogo |
| `.vscode/` | Configuração de edição e depuração |
| `CREDITS.md` | Créditos, transparência e informações de licenciamento |

## Testes e resultados

O responsável pelo projeto confirmou a validação manual das três fases e a pontuação máxima de **4.500 pontos**.

O [relatório da versão](Documentation/FINAL_BUILD.md) registra a exportação pela Unity sem erros ou avisos, verificação de referências e testes automatizados em Play Mode para menu, progressão, coleta, vidas, checkpoints, animações, áudio, Game Over e vitória. Esses testes usam reposicionamentos e ações programáticas.

Na versão Windows corrigida, foram verificados a abertura em tela cheia a 1920 × 1080, Controles, Voltar, Jogar, HUD da primeira fase, Alt + Enter nos dois sentidos, redimensionamento e saída. O ZIP passou pela leitura integral dos CRCs e comparação SHA-256 com os 219 arquivos da pasta de entrega.

Limitações registradas: ainda não foi realizado teste em outro computador sem Unity nem em outras resoluções nativas. O teste inicial registrou avisos de recursos gráficos D3D12 ao sair, sem travamento ou exceção de script observados; a causa não foi isolada. Consulte o relatório para distinguir os testes manuais dos automatizados.

Veja também o [registro de desenvolvimento](Documentation/DEVELOPMENT_LOG.md) e o [roteiro da campanha](Documentation/LEVEL_TEST.md).

## Créditos e licenciamento

**Adalton Gomes Gerino** é o autor e responsável pelo projeto acadêmico, desenvolvido para a **UniFECAF**, disciplina de **Game Development**.

Consulte [CREDITS.md](CREDITS.md) para a origem dos recursos e a transparência sobre o uso do OpenAI Codex. Os recursos e pacotes da Unity permanecem sujeitos às respectivas licenças. Este repositório não atribui uma licença de código aberto ao projeto; sua publicação pública não concede automaticamente direitos de reutilização.

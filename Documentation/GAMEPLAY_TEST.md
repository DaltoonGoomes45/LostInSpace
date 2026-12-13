# GameplayTest — validação manual da Etapa 04

Abra `Assets/Scenes/GameplayTest.unity` na Unity 6000.7.0f1 e pressione Play. O HUD deve mostrar VIDAS 3/3, PONTOS 0000 e CÉLULAS 0/10.

## Controles e percurso

- A/D ou setas: andar; Shift: correr; Espaço: pular; W/S ou cima/baixo: escalar.
- A pista vai de x=0 a x=84. Os vãos ficam em x=18–20, 38–40 e 62–64; atravesse pulando. Os espinhos ficam em x=9, 24, 48 e 73 e também podem ser saltados.
- Checkpoints laranja em x=35 e 61 tornam-se verdes ao tocar. O anterior volta a laranja. O respawn fica 1,5 unidade à esquerda da bandeira e não recupera vidas.
- Células: (5,1), (12,1), (22,1), (27.5,3.5), (32.5,5.9), (42,1), (46.5,7.1), (59,11.1), (68,1), (80,1).
- Para as células altas, use os degraus entre x=25 e 32.5 e as escadas em x=44 e 56.5; saia lateralmente para os patamares. Não há progressão de fase nem vitória nesta etapa.

## Roteiro

1. Confira andar, correr, pular, pulo variável, escalar e sair da escada; a câmera acompanha sem perder Orion.
2. Pegue uma célula: ela pulsa antes da coleta, desaparece e soma 100 pontos e 1 item. Voltar ao lugar não soma novamente. As dez células somam 1000 pontos.
3. Toque nos espinhos: perca uma vida e observe Orion piscar por 1,5 segundo. O contato contínuo só pode causar outro dano depois desse intervalo. Saia para evitar perder todas as vidas.
4. Em uma partida nova, caia no primeiro vão: perca uma vida e retorne ao ponto inicial; câmera e movimento devem estar normais.
5. Ative o primeiro checkpoint, depois o segundo; perca uma vida e confira o retorno ao último, sem restaurar vidas, pontos ou células já coletadas.
6. Caia enquanto pisca: a proteção impede outra perda de vida, mas o respawn ainda ocorre para não prender Orion no precipício.
7. Ao chegar a zero vidas, confira pausa, bloqueio de controles/dano/coleta, pontuação final e botão Tentar novamente.
8. Clique no botão (ou use Enter com o botão selecionado): confira três vidas, zero pontos/itens, dez células restauradas, checkpoints inativos, ponto inicial, câmera e controles normais.
9. Teste a Game View em 1920x1080, 1280x720, 4:3 e retrato. Confira legibilidade e ausência de sobreposição do HUD e do botão. O Canvas usa Scale With Screen Size, referência 1920x1080.
10. Abra PlayerTest e CameraTest, separadamente, e repita o roteiro das etapas anteriores; elas não recebem sistema de vidas nem HUD.

## Automação e reutilização

Menu `Tools > Lost in Space`:

- `Create Missing Gameplay Test Scene`: gera somente a cena ausente; preserva cenas e prefabs existentes.
- `Validate Gameplay Test`: verifica estrutura, referências essenciais, IDs únicos, pontos seguros e dados da partida.
- `Run Gameplay Test Play Validation`: executa integração em Play Mode e restaura a cena anterior. Requer uma única cena salva e sem alterações pendentes.
- `Run Camera Test Play Validation`: regressão das mecânicas anteriores.

Relatórios em `Logs/Stage04Validation.txt`, `Logs/Stage04PlayValidation.txt`, `Logs/Stage03Validation.txt` e `Logs/Stage03PlayValidation.txt`.

Os prefabs EnergyCell, Checkpoint, Spikes e GameplayHUD ficam em `Assets/Prefabs` nas respectivas subpastas. Ao reutilizar: atribua GameplaySession nos componentes/HUD, um ID estável e único a cada célula e ajuste Total Cells na sessão. IDs devem incluir a identificação da fase. Em OrionHealth, configure vidas iniciais/máximas e invulnerabilidade; em ContactDamage2D, Damage; em EnergyCell, Points. Checkpoints só aceitam posições apoiadas, livres de sólidos, escadas, espinhos e zonas de queda.

RunProgress separa os dados da partida dos objetos de cena para futura persistência entre fases. Nesta etapa não há gravação em disco nem transporte automático entre cenas. Reiniciar recarrega GameplayTest, registrada na lista de cenas de build, mantendo as entradas anteriores.

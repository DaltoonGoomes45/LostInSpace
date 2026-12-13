# Registro de desenvolvimento

## 2026-12-09 — Etapa 01: preparação

### Escopo e inspeção

- Projeto acadêmico Lost in Space, Game Development, UniFECAF; autor Adalton Gomes Gerino.
- Inspecionados Assets, Packages, ProjectSettings, UserSettings, .vscode, soluções geradas e logs.
- Versão confirmada em ProjectVersion.txt, executável e log: Unity 6000.7.0f1 (ea2b73bb28cf).
- Template confirmado: com.unity.template.universal-2d@8.0.4; URP 17.7.0.
- Os seis níveis de qualidade referenciam UniversalRP.asset, que referencia Renderer2D.asset. A referência global de pipeline em GraphicsSettings está vazia no template, mas os níveis de qualidade definem o URP. Configuração preservada.
- O log confirma a abertura no caminho atual LostInSpace. SampleScene e os recursos originais foram preservados.

### Alterações

- Criada a estrutura de diretórios do projeto, com .meta para Assets e .gitkeep nos diretórios vazios.
- Criados README.md, CREDITS.md, este registro e .gitignore para Unity.
- Git inicializado na branch main, sem commit, remoto ou publicação.
- Adicionado Assets/Editor/ProjectPreparation.cs para aplicar os dados do produto e a integração local pelo editor, sem código de jogo.
- Preservadas as configurações existentes de VS Code: recomendação Unity, Attach to Unity e LostInSpace.slnx.
- Verificadas as extensões instaladas Unity, C#, C# Dev Kit e .NET Runtime. A consulta produziu avisos de permissão ao gravar logs do VS Code.

### Referências antigas

- Product Name original: My project; Company Name: DefaultCompany; versão: 1.0.
- My project.slnx é uma solução gerada antiga, preservada e ignorada pelo Git. A configuração ativa aponta para LostInSpace.slnx.
- ProjectSettings.asset contém projectName: My project associado ao vínculo de nuvem existente, além de metroPackageName e metroApplicationDescription com o nome antigo e identificadores Android/Standalone com DefaultCompany. Os vínculos de nuvem e os identificadores de distribuição foram preservados.
- Não foram encontrados caminhos absolutos Windows em Assets, Packages, ProjectSettings e .vscode.

### Verificações e limites

- Compilação executada pela Unity aberta após importar ProjectPreparation.cs: log registra Csc Assembly-CSharp-Editor.dll, ExitCode 0 e Tundra build success (4,83 s), seguido de recarga dos assemblies.
- Não foram executados testes de gameplay, Play Mode, build de distribuição ou batch mode.
- .gitignore verificado com git check-ignore para Library, Temp, Logs, UserSettings e soluções geradas.
- Comparação SHA-256 dos assets de configuração e de GraphicsSettings/QualitySettings: nenhuma alteração do URP.
- Log inicial contém erro de atualização de token de licença, seguido de atualização bem-sucedida e resolução de entitlement. Não foi necessário alterar a licença.
- A automação da janela falhou ao ativar a Unity; nenhuma janela foi fechada.

### Integridade detalhada

- Nenhum asset sem .meta e nenhum GUID de Assets duplicado.
- A varredura textual encontrou 12 referências sem correspondência nos .meta de Assets/PackageCache: 11 campos antigos de Renderer2D.asset e uma dependência de textura de Lit2DSceneTemplate.scenetemplate (b3ab972b21db85d48ade9657efdd4771).
- O código instalado do URP declara probeVolumeResources como legado em Deprecated.cs e documenta a fusão dos antigos shaders de sombra em Renderer2DResources.cs. As referências antigas foram preservadas para não modificar o URP; a dependência do template de cena permanece como ressalva de integridade, sem comprovação de relação com a movimentação.
- A consulta inicial de GUIDs duplicados teve erro no script PowerShell; foi corrigida e reexecutada com resultado zero duplicatas.

### Configuração final e pendências

- Gravados em ProjectSettings/ProjectSettings.asset: Company Name = Adalton Gomes Gerino; Product Name = Lost in Space; Bundle Version = 0.1.0.
- A execução automática inicialmente ficou pendente; posteriormente a Unity compilou a revisão intermediária (Tundra build success, 4,22 s) e executou a preparação. Logs/Stage01Preparation.txt confirma os três valores, o caminho correto de Assets, Code.exe como editor externo e Compilation failed: False.
- A inicialização automática foi removida na revisão final: o utilitário é acionado apenas pelo menu e não redefine versões futuras ao abrir o editor.
- Integração VS Code configurada pelo CodeEditor da Unity e solução sincronizada. Depuração attach não foi testada.
- A estrutura contém os 20 diretórios previstos.
- A última alteração apenas removeu a inicialização automática. No encerramento, o assembly ainda tinha horário anterior a essa alteração: sua recompilação final não foi confirmada. Ação manual: ativar a Unity, usar Assets > Refresh e conferir o Console. Não é necessário batch mode nem fechar a Unity.
- Não foi realizada validação visual do template de cena; sua dependência não resolvida continua registrada acima. Nenhum erro C# foi encontrado nos logs consultados.

## 2026-12-09 — Etapa 02: Orion e movimentação

### Implementação

- Conferidos Input System 6.7.0 e activeInputHandler=1 (somente novo Input System). Nenhum pacote ou asset de ações existente foi alterado.
- Criados Assets/Scripts/Player/OrionInput.cs, OrionController.cs e OrionLadder.cs.
- Leitura em Update e consumo de botões enfileirados em FixedUpdate; física por Rigidbody2D.linearVelocity, compatível com as referências locais da Unity 6000.7.0f1.
- Implementados caminhada 4, corrida 7, pulo 12, escalada 3, gravidade 3, coyote time 0,12 s, buffer 0,15 s, corte de velocidade ao soltar pulo e inversão de SpriteRenderer. Parâmetros ajustáveis no Inspector.
- Detecção de solo com cast da cápsula, LayerMask Ground e filtro de normal; triggers de escada rastreados por collider. Pulo consome autorização até novo contato com solo; saída da escada restaura gravidade. Não há pulo duplo.
- Criado Assets/Editor/PlayerTestBuilder.cs: gera somente assets ausentes, aloca layers vazias sem substituir nomes e usa cena aditiva temporária sem salvar a cena do usuário. A geração exige acionamento explícito e não se repete na abertura do projeto.
- Criados Assets/Prefabs/Player/Orion.prefab, Assets/Scenes/PlayerTest.unity, Assets/Materials/OrionPhysics.physicsMaterial2D, Assets/Sprites/Characters/OrionPlaceholder.png e Assets/Sprites/Environments/TestBlock.png, com respectivos .meta.
- Criadas layers Ground, Player e Ladder. Prefab com cápsula, material sem atrito/quique, Rigidbody2D contínuo/interpolado com rotação travada e SpriteRenderer.
- Cena com câmera ortográfica, Global Light 2D, instância do prefab, pisos separados por pequenos vãos, plataformas em alturas diferentes, escada até o piso inferior e limites laterais. Sem respawn, vidas ou sistemas fora do escopo.
- Adicionado Documentation/PLAYER_TEST.md; atualizados README.md e CREDITS.md.

### Verificações

- Unity executou a compilação dos scripts runtime e Editor: log registra Tundra build success e geração concluída. Validação estrutural inicial passou; resultado local em Logs/Stage02Validation.txt.
- Gameplay não foi executado: caminhada, corrida, pulo, colisões em movimento, escada, coyote time, buffer, pulo variável e inversão visual exigem o roteiro manual em PLAYER_TEST.md.
- A validação foi executada na sessão aberta do Editor.
- Compilação final do gerador confirmada (Tundra build success, 4,32 s); segunda execução da geração concluída e validada: um Orion, uma escada trigger, uma câmera ortográfica, uma Global Light 2D e plataformas sólidas em Ground.
- Teste de repetição: SHA-256 de Orion.prefab, PlayerTest.unity e ambos os sprites permaneceu idêntico após a segunda geração. Nenhuma duplicação identificada pelo validador.
- Preservação: hashes de SampleScene, assets de configuração URP, GraphicsSettings, QualitySettings e ProjectSettings.asset permaneceram idênticos ao início da Etapa 02.
- Sem erros C# ou novos avisos relevantes no trecho de log consultado; todos os assets possuem .meta. A validação automatizada é estrutural, não substitui a verificação em Play Mode.

## 2026-12-09 — Etapa 03: câmera dinâmica, ambiente e respawn

### Contexto

- A validação manual da Etapa 02 confirmou o funcionamento das mecânicas. O Console não apresentou erros ou avisos.
- O escopo da Etapa 03 abrange câmera, respawn, ambiente e automação dos testes.

### Alterações

- Criado Assets/Scripts/Core/CameraFollow2D.cs: acompanhamento em LateUpdate, suavização, antecipação horizontal, limites levando em conta orthographicSize/aspect e SnapToTarget com limpeza das velocidades de suavização.
- Criados Assets/Scripts/Player/OrionRespawn.cs e Assets/Scripts/Core/RespawnZone2D.cs. Respawn por triggers, com cooldown, validação de espaço e apoio, busca vertical limitada, fallback ao ponto inicial, velocidades zeradas, restauração de gravidade, estados limpos e câmera reposicionada. APIs SetSpawnPoint/RequestRespawn e evento Respawned permitem integração posterior.
- OrionController recebeu ResetMovementState; OrionInput recebeu ClearTransientState com bloqueio de pulo mantido até soltar a tecla. O comportamento normal e os parâmetros da Etapa 02 foram mantidos; as novas chamadas são usadas pelo respawn.
- Criado Assets/Editor/CameraTestBuilder.cs. Gera apenas a cena ausente e preserva arquivos existentes. Instancia o prefab Orion com componente de respawn como override da instância, sem modificar o prefab original.
- Criada Assets/Scenes/CameraTest.unity: pista de 84 unidades, três vãos de 2 unidades, plataformas com desníveis de 1,2, duas escadas, quatro zonas de respawn incluindo a zona inferior de segurança, ponto inicial seguro, Global Light 2D e guias visuais de distância/altura. Câmera ortográfica 5, smooth 0,15, look-ahead 1,5; referência 1920×1080, 16:9, sem forçar resolução.
- Adicionados CameraTestValidation.cs e CameraTestPlayValidation.cs em Assets/Editor, além de Documentation/CAMERA_TEST.md; README atualizado.
- Nenhum pacote, sistema de vida, dano, Game Over ou checkpoint foi acrescentado.

### Verificações e correções

- A Unity estava minimizada e em Play Mode na PlayerTest. A janela foi restaurada e a execução encerrada para importar os scripts; nenhum arquivo da PlayerTest foi salvo ou substituído.
- A primeira compilação apresentou UAL0010/UAL0013 sobre o campo estático de sprite do gerador. O campo foi removido e o gerador recompilado.
- Geração executada duas vezes: a segunda execução confirmou que CameraTest.unity permaneceu byte a byte idêntica.
- Testes de Editor executados em uma cena de preview descartável: estrutura/referências, limites em 16:9, 4:3, 21:9, 9:16 e proporção maior que o mundo; spawn apoiado aceito, spawn bloqueado/sem chão rejeitado; caminho real de respawn invocado com estados sujos, incluindo velocidades, gravidade, pulo, escalada, câmera, evento e restauração da interpolação. Todos passaram. Relatório local em Logs/Stage03Validation.txt.
- O primeiro teste de integração em Play Mode detectou a caminhada, mas falhou no deslocamento mínimo esperado da câmera com a proporção livre da janela. O teste foi fixado na proporção de referência 16:9; nenhum ajuste no controlador de câmera foi necessário. Foram também corrigidos avisos CS0618 do próprio teste, substituindo FindFirstObjectByType por FindAnyObjectByType, conforme a API instalada.
- Segunda execução em Play Mode: PASS para caminhada + câmera horizontal, corrida, pulo + câmera vertical, queda em precipício com disparo real de trigger, limpeza do respawn e reposicionamento imediato da câmera, escalada + acompanhamento vertical e restauração da gravidade ao sair da escada. Foi usado um teclado virtual do Input System, removido ao terminar. Relatório em Logs/Stage03PlayValidation.txt; a cena anterior foi restaurada sem salvar alterações de teste.
- Console inspecionado após a execução final: zero erros, zero avisos e uma mensagem informativa de sucesso.
- Comparação SHA-256 confirmou preservação de PlayerTest, SampleScene, prefab Orion, assets URP, configurações do projeto e manifesto de pacotes.
- Limites da cobertura: não foi feita avaliação visual de tremores em diferentes taxas de quadros, nem percurso completo em todas as proporções. O teste de Play Mode cobriu uma escada e um precipício; a segunda escada, os demais vãos e toda a rota superior ficam no roteiro manual. O dimensionamento usa vãos de 2 unidades e degraus de 1,2, abaixo da altura teórica de aproximadamente 2,45 do pulo atual com gravidade padrão.

## 2026-12-10 — Etapa 04: vidas, dano, pontuação, coletáveis e checkpoints

### Implementação

- Criados `Assets/Scripts/Player/OrionHealth.cs`, `Assets/Scripts/Core/GameplaySession.cs`, `Assets/Scripts/Collectibles/EnergyCell.cs`, `Assets/Scripts/Environment/ContactDamage2D.cs`, `Assets/Scripts/Environment/Checkpoint2D.cs` e `Assets/Scripts/UI/GameplayHUD.cs`.
- Orion inicia com três vidas; máximo, vidas iniciais e invulnerabilidade são configuráveis. Dano reduz vidas sem valores negativos, emite eventos e produz piscadas durante 1,5 s de proteção. Dano por contato pode ser configurado nos obstáculos.
- OrionRespawn e RespawnZone2D integram a perda de vida opcional: cenas sem OrionHealth mantêm respawn ilimitado. Queda letal não solicita respawn. Queda durante invulnerabilidade retorna ao ponto seguro sem outra perda. Pedidos pendentes/cooldown evitam duplicação. Verificação de segurança agora também rejeita espinhos.
- Pontuação/IDs coletados ficam em RunProgress, separado dos objetos da cena; célula vale 100 por padrão, pulsa, desativa após coleta e rejeita duplicação. Respawn não recria itens nem limpa pontos. Preparação para futura persistência entre fases, sem implementá-la agora.
- Checkpoints validam apoio/espaço livre, mudam de laranja para verde, atualizam o respawn por evento e não curam; o anterior fica inativo quando outro é selecionado.
- HUD por eventos com vidas numéricas, pontuação e células/total; Canvas 1920x1080 com escala adaptável. Game Over pausa a partida, desabilita movimento/input/respawn/física e impede danos/coletas; botão recarrega a cena e restaura todos os estados.
- Criados `Assets/Scenes/GameplayTest.unity` e prefabs `Assets/Prefabs/Collectibles/EnergyCell.prefab`, `Assets/Prefabs/Environment/Checkpoint.prefab`, `Assets/Prefabs/Environment/Spikes.prefab`, `Assets/Prefabs/UI/GameplayHUD.prefab`, com arquivos .meta.
- GameplayTest usa a geometria já validada da CameraTest: pista de 84 unidades, três vãos de 2 unidades, plataformas com desnível de 1,2 e duas escadas. Inclui 10 células, 4 grupos de espinhos, 2 checkpoints, Orion, câmera dinâmica, luz URP 2D, HUD e Game Over.
- Criados `Assets/Editor/GameplayTestBuilder.cs`, `GameplayTestValidation.cs` e `GameplayTestPlayValidation.cs`. Gerador preserva cenas/prefabs existentes e adiciona a cena à lista de build sem remover entradas anteriores. Testes ficam disponíveis em Tools > Lost in Space.
- Criado `Documentation/GAMEPLAY_TEST.md` com percurso, controles, parâmetros e roteiro de validação manual. Nenhum recurso externo, pacote, som, inimigo ou fase definitiva acrescentado.

### Verificações executadas

- Unity 6000.7.0f1 compilou scripts runtime/Editor. Avisos iniciais CS0618 (sobrecarga obsoleta de FindObjectsByType) e UAL0010/UAL0013 (ciclo de vida dos campos estáticos do teste) foram corrigidos. A recompilação posterior não emitiu esses avisos.
- Geração executada duas vezes, com verificação byte a byte de que a segunda execução preserva GameplayTest.
- Validação estrutural PASS: Orion/vida, HUD, 10 IDs únicos, 2 checkpoints apoiados e livres, 4 obstáculos, referência 1920x1080, spawn inicial seguro e deduplicação dos dados. Relatório `Logs/Stage04Validation.txt`.
- Integração em Play Mode PASS: três vidas iniciais, gatilho físico de coleta, 100 pontos/item, rejeição de coleta repetida, atualização do HUD, contato real com espinhos, invulnerabilidade antes/depois do prazo, dois checkpoints por contato e seleção do último sem cura, queda real com dano único/respawn, persistência de pontos/célula, queda protegida, queda letal sem respawn, Game Over/pausa/bloqueios, botão de retry e restauração de vidas/pontos/10 itens/checkpoints/controles/HUD, retorno inicial sem checkpoint. Relatório `Logs/Stage04PlayValidation.txt`.
- Regressão Editor Etapa 03 PASS: limites de câmera em diferentes proporções, posições bloqueadas/sem apoio rejeitadas, limpeza de movimento/gravidade/velocidades/interpolação e snap da câmera no respawn. Relatório `Logs/Stage03Validation.txt`.
- Regressão Play Mode Etapa 03 PASS: caminhada, corrida, pulo, câmera horizontal/vertical, precipício real, respawn, escalada e saída restaurando gravidade. Relatório `Logs/Stage03PlayValidation.txt`.
- SHA-256 confirmou preservação de SampleScene, PlayerTest, CameraTest, Orion.prefab, GraphicsSettings, QualitySettings e manifesto de pacotes. Relatório `Logs/Stage04Preservation.txt`.
- HUD inicial inspecionado visualmente na Game View: três blocos de status e instruções legíveis, sem sobreposição na proporção atual.

### Limites de validação

- Não foi produzido executável standalone. O percurso completo das dez células, aparência das piscadas, todas as taxas de quadros e o HUD em todas as resoluções ainda exigem o roteiro manual.
- O teste automático de retry invoca o evento do botão; navegação com teclado/mouse deve ser conferida manualmente.
- Interface e arte são provisórias; vidas são exibidas numericamente, sem corações. Persistência entre cenas/disco e progressão das três fases não estão implementadas.

## 2026-12-10 — Etapa 05: inimigos e obstáculos

### Contexto

- Os 19 testes manuais da Etapa 04 passaram, incluindo a coleta de dez células (1.000 pontos) e o Game Over. O Console não apresentou erros ou avisos.
- A sessão Unity estava em Play Mode no Game Over da GameplayTest. O Play Mode foi encerrado para importar os scripts, sem salvar alterações na cena anterior.

### Funcionalidades e arquitetura

- Slime: patrulha horizontal a 2 unidades/s, sondas de parede/borda, inversão de direção/sprite, contato com dano de uma vida. Movimento cinemático para plataformas horizontais estáticas, sem cair durante a patrulha normal.
- Drone: patrulha por pontos relativos à posição inicial, a 3 unidades/s, Rigidbody2D interpolado, inversão horizontal e pulsação de cor. A cena contém trajetos horizontal e diagonal; não há perseguição.
- Sentinela: direção configurável, intervalo de 3 s, aviso vermelho de 0,5 s, projétil a 6 unidades/s. Relevância exige distância de até 16 unidades do jogador e presença na área expandida da câmera. Limite padrão de dois projéteis vivos por torre; sem rajada acumulada após ficar fora da área.
- Projétil: componente reutilizável com varredura do collider a cada passo de física e gatilho de impacto. Consome o projétil antes de tentar dano, evitando duplicação inclusive com invulnerabilidade; obstáculos sólidos o removem e o tempo máximo padrão é 4 s.
- Laser: 2 s ativo e 2,5 s inativo, incluindo aviso amarelo final de 0,5 s. Azul translúcido quando inativo e vermelho quando ativo. Dano passa pelo ContactDamage2D e OrionHealth existentes.
- Plataformas: movimento cinemático interpolado a 2 unidades/s, pontos configuráveis, ida/volta e espera de 0,5 s. Orion incorpora a velocidade do apoio, sem parenting nem mudança de gravidade. O controle de pulo diferencia a subida sobre plataforma de um pulo, e o estado anterior de apoio estabiliza as inversões de sentido.
- Respawn rejeita perigos atuais, lasers mesmo apagados e apoio sobre plataformas móveis ou inimigos sólidos (incluindo o teto da Sentinela). Os checkpoints da cena estão em chão estático fora das rotas inimigas.
- Game Over usa a pausa da sessão existente: física, cronômetros, patrulhas, disparos e armadilhas param. Recarregar EnemyTest restaura os estados iniciais. Pontos/células persistem no respawn.
- EnemyTest possui cinco setores identificados: Slimes, Drones, Sentinelas, Lasers e Plataformas. Reutiliza Orion, câmera, dez células, dois checkpoints, HUD e Game Over. Contém plataformas estáticas, vãos curtos, um vão longo atravessado por plataforma horizontal e uma escada alternativa ao elevador. Sem combate do jogador, fases definitivas, áudio ou arte final.

### Arquivos criados

- `Assets/Scripts/Core/RespawnHazard2D.cs` e `WaypointMotion2D.cs`.
- `Assets/Scripts/Enemies/SlimePatrol2D.cs`, `DronePatrol2D.cs`, `Sentry2D.cs` e `EnergyProjectile2D.cs`.
- `Assets/Scripts/Environment/TimedLaser2D.cs` e `MovingPlatform2D.cs`.
- `Assets/Editor/EnemyTestBuilder.cs`, `EnemyTestValidation.cs` e `EnemyTestPlayValidation.cs`.
- `Assets/Scenes/EnemyTest.unity`.
- Prefabs: `Assets/Prefabs/Enemies/Slime.prefab`, `Drone.prefab`, `Sentry.prefab`, `EnergyProjectile.prefab`; `Assets/Prefabs/Environment/LaserBarrier.prefab` e `MovingPlatform.prefab`.
- Sprites originais por código: `Assets/Sprites/Enemies/SlimePlaceholder.png`, `DronePlaceholder.png`, `SentryPlaceholder.png`, `EnergyBolt.png`; `Assets/Sprites/Environments/LaserBeam.png` e `MovingPlatform.png`.
- Respectivos arquivos .meta, diretório de prefabs de inimigos e `Documentation/ENEMY_TEST.md`.

### Arquivos modificados

- `Assets/Scripts/Player/OrionController.cs`: suporte físico móvel, reconhecimento do apoio nas inversões, exclusão da subida sobre apoio do corte de pulo e limpeza no reset.
- `Assets/Scripts/Player/OrionRespawn.cs`: detecção de perigos na área e exclusão de apoio móvel/perigoso.
- `Assets/Scripts/Environment/ContactDamage2D.cs`: habilitação de dano usada pelo laser; respeita componente desabilitado e pausa.
- `ProjectSettings/EditorBuildSettings.asset`: EnemyTest adicionada preservando entradas anteriores.
- `README.md`, `CREDITS.md` e este registro.

### Testes executados e resultados

- Compilação inicial encontrou CS1061 no código do teste: a constante `Key` escondia o enum de teclas do Input System. Renomeada para `Prefix`. Recompilação runtime/Editor bem-sucedida, sem novos erros/avisos.
- Geração executada duas vezes; segunda execução compara a cena byte a byte e confirma preservação. O gerador só cria assets ausentes, sem reescrever cenas/prefabs existentes.
- Validação estrutural PASS (`Logs/Stage05Validation.txt`): dois Slimes, dois Drones, duas Sentinelas, dois lasers, duas plataformas móveis, dez células com IDs únicos, dois checkpoints, seis prefabs, parâmetros/referências, física cinemática/interpolada e pontos seguros. Rejeição de spawn sobre Slime, laser inativo, plataforma móvel e Sentinela confirmada.
- Integração Play Mode PASS (`Logs/Stage05PlayValidation.txt`): Slimes viram em paredes/bordas e mantêm altura; Drones horizontal/diagonal se deslocam; projétil expira; torres fora da área não disparam; contato Slime e invulnerabilidade no contato Drone; aviso da torre, disparo, colisão/remoção na cobertura e limite de projéteis; laser inativo inofensivo, aviso, ativação e dano; projéteis simultâneos causam Game Over sem vidas negativas; inimigos/plataformas/projéteis/lasers/torres congelam durante Game Over; retry restaura partida e inimigos.
- O mesmo teste transportou Orion nas plataformas horizontal e vertical durante 6,5 s cada, cobrindo esperas e inversões, com tolerância de deriva de 0,2 unidade. Verificou gravidade 3, caminhada e pulo usando teclado virtual. Depois coletou uma célula, ativou checkpoint e caiu: dano único, respawn no apoio estático, pontuação preservada e movimento limpo.
- Regressão Play Mode Etapa 04 PASS, executada novamente após os ajustes (`Logs/Stage04PlayValidation.txt`): vidas, coleta, invulnerabilidade, checkpoints, quedas, pontuação, HUD, Game Over e retry.
- Regressão Play Mode Etapa 03 PASS, executada novamente (`Logs/Stage03PlayValidation.txt`): caminhada, corrida, pulo, câmera horizontal/vertical, queda com respawn/snap, escalada e saída da escada.
- SHA-256 confirma preservação de SampleScene, PlayerTest, CameraTest, GameplayTest, Orion.prefab, GraphicsSettings, QualitySettings e manifesto de pacotes (`Logs/Stage05Preservation.txt`).
- Inspeção visual do início da EnemyTest confirmou HUD, identificação de setor e sprite provisório do Slime.

### Limitações e validação manual

- Não foi gerado executável standalone nem executado o percurso completo por controle manual. A disposição foi dimensionada para o pulo existente; use o roteiro em `Documentation/ENEMY_TEST.md` para validar ritmo, dificuldade, todas as células e as duas rotas até o patamar alto.
- O teste de Drone verificou deslocamento e contato durante invulnerabilidade; conferir manualmente contato sem proteção. O teste do botão invoca seu evento; conferir mouse/teclado manualmente.
- O teste de plataformas mede transporte/deriva na física; suavidade visual em diferentes FPS, resoluções, transições de câmera e aterrissagem nas bordas ainda exigem avaliação manual.
- O prefab de plataforma permite rotas horizontais/verticais/diagonais, sem rotação; não há sistema de esmagamento. Configure rotas com espaço livre, como as da cena gerada. O Slime provisório foi projetado para superfícies horizontais estáticas, não terrenos inclinados ou plataformas móveis.
- Persistência entre fases, combate, menus finais, animações definitivas e áudio continuam fora do escopo.

## 2026-12-11 — Etapa 06, identidade visual e animações

A Etapa 05 foi validada manualmente. VisualTest.unity deriva de uma cópia da EnemyTest. A geometria física foi mantida e a nova cena entrou em ProjectSettings/EditorBuildSettings.asset para permitir o reinício. Os hashes SHA-256 das cinco cenas anteriores coincidiram com a captura anterior à geração.

Foram adicionados 90 PNGs originais em Assets/Sprites, 19 clipes e nove controladores Signal em Assets/Animations, o prefab Enemies/SignalBolt, os scripts Environment/SignalPose e SignalParallax e os utilitários Assets/Editor/SignalBuilder e SignalValidation. Documentation/SignalArt.py gera as imagens. CREDITS.md foi atualizado. ART_GUIDE.md e VISUAL_TEST.md registram os padrões e o percurso.

A apresentação usa apenas curvas de sprite, sem Root Motion. Orion tem sete estados. Slime alterna repouso e compressão, Drone alterna flutuação e patrulha e Sentinela responde ao aviso e à contagem de disparos. Célula, baliza, laser, elevador e projétil têm sequências próprias. O planeta, as cavernas e a estação usam duas camadas de fundo, terreno repetido e decoração. Luzes pontuais URP 2D e partículas complementam a luz global.

A primeira importação acusou CS0103 enquanto SignalValidation ainda não estava disponível. As duas compilações seguintes passaram sem novos diagnósticos C#. Duas execuções em Play Mode passaram. O relatório ampliado Logs/Stage06PlayValidation.txt cobre texturas e curvas, inicialização dos controladores, estados Idle, Walk, Run, Fall e Climb, parâmetros de Hurt e Jump, aviso e disparo, patrulhas, colisões, lasers, coleta, plataformas, morte, reinício e respawn. A cobertura dos fundos foi medida pelos limites dos renderizadores em três proporções. A regressão usou as mecânicas da Etapa 05 na nova cena. As suítes antigas não foram executadas separadamente nesta etapa.

Os três setores foram observados na Game View. A arte ainda depende de avaliação manual de contraste, repetição e fluidez. Trocas de fundo por corte, sem transição gradual. Thorns é um recurso separado, sem novos espinhos na pista. Sem Tile Palette, fases finais ou build independente.

## 2026-12-11 — Etapa 07, campanha de três fases

A campanha começa em Assets/Scenes/Level01.unity. Level02.unity e Level03.unity vêm a seguir na lista global de cenas de ProjectSettings/EditorBuildSettings.asset. As entradas anteriores continuam disponíveis. Os hashes SHA-256 das seis cenas anteriores coincidiram com os originais. Os recursos gráficos vêm da Etapa 06, inclusive o painel usado como módulo. Nenhum recurso externo novo.

LevelBuilder.cs em Assets/Editor monta cópias isoladas da VisualTest com a câmera, personagem, HUD, iluminação e bioma correspondente. As pistas têm 10, 15 e 20 células opcionais e 1, 2 e 2 checkpoints. Escadas dão acesso aos patamares altos. A segunda fase acrescenta travessias móveis, Drones e espinhos. A terceira inclui quatro lasers e três Sentinelas com espaço plano para desviar e coberturas. O gerador preserva os arquivos de fase já existentes.

ShipModule.cs e GameplaySession.cs em Assets/Scripts/Core implementam a coleta por toque e o transporte em memória apenas da pontuação das fases concluídas. Cada carregamento cria uma coleção local vazia e repõe vidas e checkpoints. GameplayHUD.cs reutiliza o painel de fim de partida para a vitória, com pontuação e Jogar novamente. A identificação de fase e o objetivo ficam na faixa superior.

Sentry2D.cs e EnergyProjectile2D.cs em Assets/Scripts/Enemies e os prefabs Sentry, EnergyProjectile e SignalBolt foram atualizados. A torre reconhece Orion até 12 unidades sem depender do enquadramento. Testa a linha de visão no terreno, ignora o próprio collider e aponta para Orion no disparo. O ciclo é de 2,5 s com aviso final de 0,5 s. Até dois projéteis vivos por torre. Cada projétil segue uma reta a 8 unidades/s por até 16 unidades, aplica um ponto de dano por OrionHealth e é consumido no primeiro impacto. O contato com a torre é sólido e não causa dano. Esses parâmetros substituem as descrições históricas das Etapas 05 e 06.

LevelCheck.cs em Assets/Editor verifica a campanha em Play Mode. EnemyTestValidation.cs, EnemyTestPlayValidation.cs e SignalValidation.cs foram ajustados para o novo intervalo e a exigência de linha de visão. README.md e Documentation/LEVEL_TEST.md descrevem acesso, objetivos e validação.

### Verificações e correções

A importação inicial das cópias em modo aditivo registrou luz global duplicada durante a montagem. O gerador passou a abrir uma cena por vez e restaurar a anterior. As fases já geradas foram preservadas. A montagem do zero com a nova estratégia não foi repetida.

As duas primeiras simulações de desvio por reposicionamento falharam. O teste passou a usar Espaço pelo Input System. O projétil foi observado em x=81,55 e y=0,76 enquanto Orion estava em x=81,20 e y=2,81, sem perder vida. A verificação de vitória identificou acentos corrompidos e o texto foi corrigido em UTF-8.

Logs/Stage07.txt registrou PASS para carregamento, totais e vidas, inicialização dos Animators, segurança dos checkpoints, ativação por toque, pontuação, Game Over e retry, módulos opcionais quanto à coleta de células, vitória e nova partida. Também passaram disparo a dez unidades, dano e invulnerabilidade, ausência de dano por contato, desvio por pulo, colisão na cobertura, bloqueio da linha de visão, limite de percurso e pausa durante Game Over.

O teste usa reposicionamentos e eventos dos botões. Não percorreu integralmente as pistas por comandos, não cronometrou as durações e não avaliou manualmente o equilíbrio de todos os obstáculos. Não houve exportação, áudio, menu principal ou publicação.

Na regressão da VisualTest a segunda torre passou a atingir o setor do laser dentro do novo raio. O teste falhou ao atribuir o dano exclusivamente à barreira. Os validadores agora suspendem as torres durante a medição isolada do laser e as reativam depois. A nova execução da VisualTest passou em Logs/Stage06PlayValidation.txt, incluindo animações, patrulhas, avisos, obstáculos, plataformas, caminhada, corrida, salto, escalada, respawn e parallax. A compilação final não emitiu novos avisos ou erros C#. As outras cenas antigas foram verificadas por hash, sem execução individual.

## Etapa 08 — Menu e áudio

MainMenu abre a campanha e reutiliza os fundos do planeta e Orion. MenuBuilder cria os recursos ausentes e LevelBuilder mantém a ordem MainMenu, Level01, Level02 e Level03. SignalMenu trata as ações e os volumes. GameplayHUD e GameplaySession oferecem retorno ao menu após derrota ou vitória e limpam a progressão.

SignalAudio usa um prefab persistente com um AudioListener e duas fontes. Orbit toca em loop. Dez efeitos originais usam PlayOneShot com intervalo mínimo de 75 ms por efeito. OrionController, OrionHealth, OrionRespawn, Sentry2D, Checkpoint2D, GameplaySession e SignalMenu acionam os sons. Consulte CREDITS.md e AUDIO_TEST.md.

A primeira validação falhou na verificação dos clipes carregados. A correção incluiu o pré-carregamento explícito dos clipes e ajustes na inicialização e nos intervalos do teste. Duas execuções seguintes de MenuCheck passaram na Unity 6000.7.0f1. Logs/Stage08.txt registra menu, controles, nova partida, coleta, queda, progressão com 100 pontos, dano da Sentinela, derrota, reinício, vitória, retornos, dez efeitos, volumes e continuidade com uma única instância. Compilação concluída sem erros. SHA-256 idêntico nas nove cenas preexistentes.

O teste usa reposicionamento e eventos programáticos. Os 4.500 pontos foram validados pelo jogador na Etapa 07. A escuta, a campanha completa com áudio e a saída do executável Windows ainda requerem teste manual. Sem exportação ou publicação.

## 11/12/2026 — Etapa 09 — Entrega 1.0.0

Configuração de Windows x64 com Mono e URP em 1920 × 1080 de referência. A lista de exportação contém MainMenu e Level01 a Level03. As cenas de teste foram preservadas. O teste em Play Mode passou nas verificações de campanha, animação, menu, áudio e saída. Após a correção de CS0619 no validador, a Unity exportou com zero erros e zero avisos, sem CS9057.

O pacote inclui LEIA-ME.txt e as dependências de execução. Foram conferidos os 219 arquivos e o menu da cópia extraída. O botão Sair encerrou o processo. O [relatório final](FINAL_BUILD.md) registra tamanhos, hash, avisos gráficos no Player.log e testes manuais pendentes.

### Correção de exibição — 1.0.0

O build Windows x64 passou a aplicar Fullscreen Window na resolução do monitor ao iniciar, inclusive após sair em janela. A janela aceita redimensionamento e Alt + Enter alterna os modos. O teste automatizado agora aguarda até cinco segundos pelo início da música após uma leitura inicial de tempo zero. A nova execução passou nas três fases. A Unity exportou sem erros ou avisos. O menu, os controles e o HUD da Level01 foram conferidos no executável. O ZIP atualizado contém 219 arquivos verificados. Consulte [FINAL_BUILD.md](FINAL_BUILD.md) para os resultados e o hash atual.

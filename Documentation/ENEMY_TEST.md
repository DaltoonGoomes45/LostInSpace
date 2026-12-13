# EnemyTest — Etapa 05

Abra `Assets/Scenes/EnemyTest.unity` na Unity 6000.7.0f1 e pressione Play. A partida começa com três vidas, zero pontos e dez células disponíveis. O HUD, checkpoints, invulnerabilidade, respawn e Game Over reutilizam a Etapa 04.

## Controles e setores

A/D ou setas: andar; Shift: correr; Espaço: pular; W/S ou cima/baixo: escalar. Não há ataque do jogador.

| Setor | Região X | Conteúdo e percurso |
| --- | --- | --- |
| 01 — Slimes | 0–30 | Slime verde na plataforma x=8–15, com parede à esquerda; outro na plataforma x=22–28, com duas bordas. É possível passar por baixo ou saltar nas plataformas para testar contato/coletar. |
| 02 — Drones | 32–56 | Drone horizontal x=36–41, y=2; drone diagonal de (45,1.5) a (50,3.5). Observe o ciclo antes de passar. Checkpoint em x=55. |
| 03 — Sentinelas | 58–84 | Torres em x=71 e 81, voltadas à esquerda. Coberturas em x=65 e 77 bloqueiam os tiros e podem ser saltadas. Espere o disparo atrás da cobertura e avance entre tiros. |
| 04 — Lasers | 86–106 | Barreira vertical em x=90, de y=0 a 3; espere apagar para cruzar. Barreira horizontal em x=99, y=0.35; pode ser saltada ou atravessada quando apagada. Checkpoint em x=104. |
| 05 — Plataformas | 106–130 | Plataforma horizontal cruza o vão x=106–114. Aguarde sua aproximação antes de embarcar e saia no piso direito. Elevador em x=119 sobe cinco unidades, permitindo alcançar o patamar x=122–125. Escada em x=126 oferece acesso alternativo. |

Vãos curtos: x=18–20, 30–32, 56–58 e 84–86. Podem ser saltados com as mecânicas existentes. O vão longo exige a plataforma horizontal.

Células: (5,1), (15,3), (28,2.4), (35,1), (50,1), (62,1), (75,1), (95,1), (116,1), (123.5,6). Total: 1000 pontos. Não há tela de vitória nem próxima fase nesta etapa.

## Validação manual

1. Confira o HUD inicial: vidas 3/3, pontos 0000 e células 0/10.
2. Observe ambos os Slimes por vários ciclos. Devem virar na parede/borda, inverter o sprite e permanecer na plataforma.
3. Encoste em um Slime: uma vida perdida e 1,5 s de invulnerabilidade com piscadas. Contato repetido nesse intervalo não causa dano adicional.
4. Observe os dois Drones: um segue horizontalmente, outro diagonalmente, sem perseguir Orion. Confira fluidez e orientação visual.
5. Encoste em um Drone sem invulnerabilidade para conferir perda de vida; repita durante a proteção e confira a rejeição de dano.
6. Aproxime-se da primeira Sentinela usando a cobertura. Ela deve avisar em vermelho nos últimos 0,5 s de cada intervalo de 3 s, antes de disparar.
7. Confira projéteis a 6 unidades/s, colisão/remoção nas coberturas e expiração após quatro segundos quando não atingem nada.
8. Seja atingido por um projétil: uma vida por impacto, sem duplicação. Durante invulnerabilidade, ele desaparece sem causar outra perda.
9. Afaste-se das torres: fora da área da câmera ou além de 16 unidades de Orion, não devem iniciar novos tiros. Cada torre permite no máximo dois projéteis vivos; os existentes expiram normalmente.
10. Observe cada laser: azul translúcido inativo (2,5 s, incluindo aviso amarelo final de 0,5 s), vermelho ativo (2 s). O gatilho permanece presente, mas só causa dano no estado ativo.
11. Atravesse o laser apagado e depois toque no ativo; confira dano/invulnerabilidade e as duas orientações.
12. Embarque na plataforma horizontal e solte os controles. Orion deve acompanhá-la na ida, volta e esperas de 0,5 s, sem se deslocar em relação à plataforma.
13. Caminhe, corra e pule sobre a plataforma; confira saída e pouso normais e ausência de pulo extra no ar.
14. Repita no elevador, incluindo as inversões superior/inferior. Confira gravidade, fluidez e câmera em taxas de quadros diferentes.
15. Colete células e ative os checkpoints. Caia após usar uma plataforma: retorne ao último checkpoint estático, com pontuação/células preservadas e sem velocidade residual da plataforma.
16. Morra próximo aos inimigos. Game Over deve parar patrulhas, plataformas, projéteis, ciclos de laser e disparos, além de impedir controles/coletas/danos.
17. Clique em Tentar novamente: três vidas, zero pontos, dez células, checkpoints inativos e inimigos/armadilhas reiniciados. Os sistemas retomam seus movimentos a partir da nova partida.
18. Percorra todos os setores até a última célula. Teste o acesso alto pela plataforma vertical e pela escada.
19. Execute os roteiros de PlayerTest, CameraTest e GameplayTest para conferir regressão. As quatro cenas anteriores foram preservadas.

## Inspector, prefabs e geração

- `Slime.prefab`: SlimePatrol2D (Speed=2, Ground Layers, direção inicial, alcance das sondas), ContactDamage2D (Damage=1). Prefab projetado para superfícies horizontais estáticas; configure as sondas de acordo com o tamanho do collider.
- `Drone.prefab`: WaypointMotion2D (Speed=3, pontos relativos à posição inicial), DronePatrol2D e ContactDamage2D.
- `Sentry.prefab`: Sentry2D. Atribua Session, Relevance Camera e Projectile Prefab; configure Direction, intervalo, aviso, alcance e limite de projéteis. O sprite tem cano à esquerda por padrão.
- `EnergyProjectile.prefab`: EnergyProjectile2D (Speed=6, Lifetime=4, Damage=1, máscaras de obstáculos/jogador). O movimento usa varredura do collider, além do gatilho, para evitar atravessar obstáculos finos.
- `LaserBarrier.prefab`: TimedLaser2D (Active Duration=2, Inactive Duration=2.5, Warning Duration=0.5). Rotacione o objeto para mudar a orientação. O aviso está incluído no período inativo.
- `MovingPlatform.prefab`: WaypointMotion2D (Speed=2, Endpoint Wait=0.5) e MovingPlatform2D. Mantenha Rigidbody2D cinemático, interpolado e collider sólido na layer Ground. Points são deslocamentos nos eixos do mundo em relação à posição inicial; o primeiro ponto deve ser (0,0). Dois pontos definem ida/volta horizontal, vertical ou diagonal. Evite trajetos que prendam Orion contra tetos/paredes.

Prefabs de inimigos em `Assets/Prefabs/Enemies`; laser/plataforma em `Assets/Prefabs/Environment`. Sprites PNG originais de 32×32 são gerados por código nas pastas Sprites correspondentes. Nenhum asset externo/pago ou áudio é utilizado.

O transporte usa a velocidade física da plataforma como velocidade de apoio de Orion; não altera a hierarquia nem a gravidade. Checkpoints devem ficar em chão estático e fora das trajetórias inimigas. RespawnHazard2D impede seleção de posições sobre perigos, inclusive lasers apagados.

Menu `Tools > Lost in Space`:

- `Create Missing Enemy Test Scene`: gera assets/cena ausentes; repetir preserva os existentes, sem duplicação. Não reconstrói uma cena já editada.
- `Validate Enemy Test`: estrutura, referências e segurança do spawn.
- `Run Enemy Test Play Validation`: integração automatizada, requer uma cena salva e sem alterações pendentes; restaura a cena anterior e remove o teclado virtual ao terminar.

Relatórios locais: `Logs/Stage05Validation.txt`, `Logs/Stage05PlayValidation.txt` e `Logs/Stage05Preservation.txt`. Resultados efetivamente executados e limitações estão em `Documentation/DEVELOPMENT_LOG.md`.

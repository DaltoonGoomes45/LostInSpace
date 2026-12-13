# CameraTest — Etapa 03

## Abrir e testar

Abra `Assets/Scenes/CameraTest.unity`, entre em Play Mode e clique na aba Game. Os controles de Orion permanecem os mesmos: A/D ou setas para mover, Shift esquerdo para correr, Espaço para pular e W/S ou setas verticais para escalar.

A pista tem 84 unidades de comprimento, com vãos de 2 unidades em x=18–20, 38–40 e 62–64. Há uma sequência de plataformas em x=25–32,5 e duas escadas em x=44 e x=56,5, com patamares de saída à direita. As diferenças de altura entre degraus são de 1,2 unidade; as plataformas altas são acessíveis pelas escadas. Os muros das extremidades delimitam a pista.

As linhas de fundo a cada 2 unidades de altura e as marcações a cada 4 unidades de distância ajudam a observar a câmera. Os riscos vermelhos indicam os precipícios. Cair em um deles retorna Orion ao ponto inicial em (2; 0,9), sem dano, vidas ou Game Over. Uma zona abaixo do mundo cobre quedas fora dos vãos previstos.

## Câmera

`CameraFollow2D` fica no objeto Main Camera. Configuração inicial: Orthographic Size 5, Smooth Time 0,15 s, Look Ahead Distance 1,5 e suavização da antecipação de 0,15 s. O deslocamento vertical padrão é 1 unidade.

Os limites representam bordas do mundo: mínimo (-6; -7), máximo (90; 20). O cálculo desconta metade da largura/altura visível usando a proporção atual da câmera. O tamanho ortográfico mantém a área vertical; telas mais largas mostram mais área horizontal. A referência de teste é 1920×1080 (16:9); nenhuma resolução é forçada por código. Se a área visível exceder os limites, a câmera centraliza nesse eixo.

O acompanhamento ocorre em LateUpdate sobre o Transform interpolado do Rigidbody2D. A antecipação segue a direção do deslocamento e permanece na última direção ao parar. `SnapToTarget()` limpa a suavização e reposiciona imediatamente a câmera, inclusive após respawn.

## Respawn reutilizável

`OrionRespawn` está na instância de Orion desta cena; o prefab original foi preservado. Para usar em outra cena, adicione o componente à instância e configure Spawn Point, Follow Camera, Solid Layers e Ground Layers. O ponto é a posição do centro do personagem, não a superfície do piso. Use um local com espaço para toda a cápsula e apoio sob os dois lados dos pés.

`RespawnZone2D` usa BoxCollider2D marcado como trigger. Destination pode ficar vazio para usar o ponto atual do personagem ou apontar para um destino específico. Ajuste posição e tamanho do collider para definir a zona.

O respawn é executado em FixedUpdate após o controlador: zera velocidades linear/angular, limpa pulo em buffer, coyote time e escadas, restaura a gravidade configurada e reposiciona a câmera. A interpolação é suspensa durante o teleporte e restaurada no próximo passo de física. Um Espaço mantido durante o respawn precisa ser solto antes do próximo pulo; comandos direcionais atuais podem continuar no próximo frame.

Antes de teleportar, o sistema testa a cápsula contra obstáculos e exige apoio em três pontos. Também rejeita escadas e zonas de respawn como destino. Tenta pequenos deslocamentos para cima e, se necessário, o local inicial. Se todos os destinos estiverem bloqueados, não teleporta para dentro deles e emite um aviso. A configuração pressupõe o Orion atual: cápsula vertical, rotação travada e escala positiva.

Integração futura: `SetSpawnPoint(Transform)`, `RequestRespawn(Transform)` e evento `Respawned`. Não há checkpoint, vida ou dano implementado.

## Automação e verificações

- `Tools > Lost in Space > Create Missing Camera Test Scene`: cria a cena apenas quando o arquivo ainda não existe. Nunca atualiza silenciosamente uma cena existente.
- `Validate Camera Test`: usa uma cópia temporária de preview para verificar estrutura, limites em várias proporções, destinos seguros e reset de estados. Não salva a cena original.
- `Run Camera Test Play Validation`: inicia um teste curto com teclado virtual, verifica movimento/câmera, queda real em trigger, respawn e escada; retorna à cena anterior. Requer uma única cena salva e sem alterações pendentes. Não use o teclado durante a execução. Relatórios em `Logs/Stage03Validation.txt` e `Logs/Stage03PlayValidation.txt` (ignorados pelo Git).

## Validação visual complementar

Os testes de Editor e a integração em Play Mode passaram durante a implementação. A integração executou caminhada, corrida, pulo, acompanhamento nos dois eixos, queda em um precipício com respawn real e subida/saída de uma escada em 16:9. As verificações abaixo ampliam essa cobertura e incluem a avaliação visual.

1. Caminhe, corra, inverta a direção e pare: observe suavização, antecipação e ausência de tremores.
2. Pule nas plataformas e suba/desça ambas as escadas: confira o acompanhamento vertical e as saídas laterais.
3. Caia nos três precipícios, inclusive segurando Espaço: a câmera deve saltar ao ponto inicial sem percorrer o cenário; não deve ocorrer pulo residual.
4. Repita em 1920×1080, 4:3, 21:9 e orientação retrato. Confira os limites perto das extremidades.
5. Percorra toda a rota superior e confira o Console. Os testes automatizados não equivalem a uma validação visual de todas as resoluções e de toda a pista.

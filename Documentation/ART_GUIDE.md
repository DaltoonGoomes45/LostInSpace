# Lost in Space — The Last Signal

A silhueta de Orion combina casco branco, visor ciano à direita, mochila à esquerda e botas escuras com ponta laranja. O SpriteRenderer espelha o conjunto. A leitura do visor e das botas tem prioridade sobre detalhes internos.

| Cor | Uso |
|---|---|
| #080D1C | Contorno e espaço profundo |
| #241B45 | Sombras minerais |
| #00D9FF | Energia e visor |
| #E8F1FA | Traje e reflexos |
| #65E572 | Slime |
| #FF4057 | Perigo e alerta |
| #FFAD42 | Ferragens e detalhes do traje |

A base é 32 pixels por unidade, filtro Point, textura sem compressão e sem mipmaps. Orion mede 32 × 48 px e usa pivô central. Os tiles e quadros dos objetos têm 32 × 32 px antes da escala das instâncias. As duas camadas de cada bioma medem 512 × 384 px. O Canvas mantém a referência de 1920 × 1080.

O planeta usa montanhas recortadas, um astro com anéis e vegetação azulada. Nas cavernas, cristais em dois tons contrastam com as silhuetas das rochas. A estação usa painéis, condutos, cabos e indicadores vermelhos. Deck e Prop ficam em Sprites/Environments por bioma. Use Deck em grade de uma unidade ou no modo Tiled. Os setores atuais usam renderizadores repetidos sobre colisores existentes. Não há Tile Palette salva.

Execute python Documentation/SignalArt.py na raiz para repor PNGs ausentes. O script usa apenas a biblioteca padrão e preserva arquivos existentes. Os clipes Signal em Assets/Animations trocam exclusivamente m_Sprite. Pose usa a ordem Idle, Walk, Run, Jump, Fall, Climb, Hurt de 0 a 6. Não anime o Transform nem habilite Root Motion.

A direção é uma primeira versão para avaliação. Verifique a leitura em movimento, especialmente o contraste entre o laser em aviso, o feixe ativo e os cristais decorativos.

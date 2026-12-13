# Lost in Space — teste da campanha

Abra Assets/Scenes/Level01.unity na Unity 6000.7.0f1 e pressione Play. Clique na Game View. Na versão final, a primeira cena da lista de build é MainMenu; abra-a para testar a campanha desde o menu.

Use A/D ou as setas para andar, Shift esquerdo para correr, Espaço para saltar e W/S ou as setas verticais para escalar. Mantenha Espaço pressionado para alcançar o salto completo. Suba até os pés passarem do topo do bloco antes de sair da escada pela direita.

| Fase | Objetivo | Células | Checkpoints |
| --- | --- | --- | --- |
| 01 · O Planeta Desconhecido | Recuperar a energia | 10 | 1 |
| 02 · Cavernas de Energia | Recuperar a propulsão | 15 | 2 |
| 03 · A Estação Abandonada | Recuperar a navegação | 20 | 2 |

1. No planeta, confira a introdução, o HUD e os controles. Salte os vãos curtos e suba nas plataformas quando o Slime se afastar. Ative a baliza e caia. Confira a perda de uma vida e a preservação dos pontos.
2. Toque no painel sob o nome do módulo no fim da pista. Deixe algumas células para trás. A próxima fase deve começar com três vidas e contador local zerado. Cada célula vale 100 pontos. O máximo acumulado é 4500.
3. Nas cavernas, espere a plataforma se aproximar da borda antes de embarcar. Passe pelos Drones quando subirem e pule os espinhos. Confira as duas balizas. Perca todas as vidas e clique em Tentar novamente. Só os pontos conquistados no planeta devem permanecer.
4. Na estação, atravesse os lasers quando apagados. O amarelo indica ativação iminente. Aproxime-se de uma torre pela área plana entre as coberturas. A cerca de dez unidades, fique parado para confirmar o acerto. Em outra tentativa, espere o clarão e pule após o disparo. O tiro segue a direção original. Repita do outro lado e atrás de um bloco sólido. A torre é sólida e pode ser saltada. Encostar nela não causa dano, mas um projétil próximo pode atingir Orion.
5. Toque no módulo de navegação. Confira MISSÃO CONCLUÍDA, o total e as três fases concluídas. Jogar novamente deve retornar ao planeta com três vidas e zero pontos.

Para testar a automação, abra uma única cena salva sem alterações pendentes e use Tools > Lost in Space > Validate Campaign. O teste usa reposicionamentos e uma cobertura temporária em Play Mode. Veja Logs/Stage07.txt. O comando Create Missing Campaign gera apenas cenas ausentes e ordena a lista de build.

Cronometre uma partida normal e avalie a dificuldade. As metas são 1–2 minutos no planeta e 2–3 em cada fase seguinte. O tempo depende de corrida, exploração e tentativas.

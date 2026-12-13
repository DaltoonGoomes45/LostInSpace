# VisualTest — avaliação da Etapa 06

Abra Assets/Scenes/VisualTest.unity e pressione Play. Clique na Game View. A pista segue o percurso da EnemyTest. Consulte [o mapa de obstáculos](ENEMY_TEST.md) para localizar as dez células, os dois checkpoints e os vãos.

1. Comece parado e observe a respiração. Ande com A/D, corra com Shift, mude de direção e pule com Espaço. Compare a subida e a queda, o apoio dos pés e a orientação do visor. Observe a reação ao dano e as piscadas.
2. No planeta, observe o astro com anéis, os dois planos das montanhas, as plantas e a compressão dos Slimes. A primeira plataforma permite passagem por baixo. Para acessar o topo, salte pela borda direita.
3. Quando a câmera cruzar x=32, confira as cavernas. Observe o núcleo vermelho dos Drones e os propulsores. Confira o aviso das torres em x=71 e 81, o clarão do disparo e a remoção do projétil na cobertura.
4. A partir de x=86 da câmera, confira a estação. Espere o laser vermelho apagar. O amarelo antecipa a ativação. Use a plataforma horizontal no vão x=106–114. Teste o elevador e a escada em x=126 com W/S.
5. Ative os checkpoints em x=55 e 104. Caia e confira se o fundo acompanha a câmera imediatamente, mantendo pontos e itens. Confira Game Over e Tentar novamente.
6. Avalie em 1920 × 1080, retrato e ultralargo. Procure lacunas entre repetições, tremores ao inverter a direção, ocultação de plataformas, avisos pouco visíveis e contraste insuficiente. Registre setor, resolução e estado observado.

Em Tools > Lost in Space, Create Missing Visual Test cria a demonstração apenas quando ausente. Run Visual Test Play Validation usa teclado virtual e teletransportes de teste. Comece com uma única cena salva e sem edições pendentes. Aguarde o retorno ao modo de edição. O relatório fica em Logs/Stage06PlayValidation.txt.

As trocas de bioma são cortes diretos. Os espinhos estão disponíveis como sprite Thorns para uso futuro. A pista mantém os obstáculos da EnemyTest. Os fundos usam repetição horizontal e duas velocidades configuráveis em Signal Skies. O HUD é o da Etapa 04.

# Validação do menu e do áudio

Use Unity 6000.7.0f1. Abra Assets/Scenes/MainMenu.unity e pressione Play. Confira se o áudio da aba Game está habilitado. Comece com volume confortável.

1. Confira título, subtítulo, créditos e versão. Espere pelo menos 50 segundos para ouvir a primeira repetição de Orbit. Observe se há estalo, pausa ou mudança brusca.
2. Zere Música e pressione Controles e Voltar. Deve restar apenas o som dos botões. Confira as quatro instruções. Aumente Música e zere Efeitos. Repita e confirme que só a música toca. Restaure ambos.
3. Clique em Jogar. Confira Level01, três vidas e zero pontos. Pule, colete uma célula e ative um checkpoint. Confira os três sons distintos e o acréscimo de 100 pontos. Passe pelo checkpoint ativo outra vez e verifique se o som não se repete.
4. Receba dano e depois caia em um abismo. Compare os sons. Verifique a perda de vida, o retorno ao checkpoint e a ausência de dano sonoro duplicado na queda.
5. Recupere os componentes e confira o efeito de cada coleta. A trilha deve continuar sem reiniciar entre fases. Na estação, ouça a Sentinela ao disparar. Confira se os efeitos ficam claros sobre a música.
6. Perca todas as vidas. Ouça a derrota, tente novamente e confira os pontos das fases concluídas. Após outra derrota, escolha Menu principal. Confira os volumes. Jogar deve zerar a campanha.
7. Complete as três fases seguindo [o roteiro da campanha](LEVEL_TEST.md). Confira a vitória, a distinção entre o último componente e a comemoração, e o retorno ao menu. Inicie outra partida e confirme três vidas, zero células e zero pontos na primeira fase.
8. No menu, Sair deve encerrar o Play Mode. Verifique o fechamento do aplicativo quando houver uma versão Windows.

## Teste automatizado

Com uma única cena salva aberta e fora do Play Mode, use **Tools > Lost in Space > Validate Menu and Audio**. Aguarde o retorno à MainMenu e confira a linha RESULT PASS em `Logs/Stage08.txt`. O teste aciona botões por código, simula o pulo e reposiciona Orion para provocar eventos. Verifica fontes, progresso da música, volumes e os dez disparos. A escuta, o uso do mouse e o percurso completo ficam para a validação manual.

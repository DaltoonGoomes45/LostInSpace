# Orion — teste da Etapa 02

## Abrir

Abra `Assets/Scenes/PlayerTest.unity`, entre em Play Mode e clique na aba Game para dar foco ao teclado. Use proporção 16:9 para visualizar toda a pista. Pare o Play Mode antes de editar os assets.

## Controles

| Ação | Tecla |
| --- | --- |
| Esquerda / direita | A / D ou setas |
| Correr | Shift esquerdo + direção |
| Pular | Espaço |
| Subir / descer escada | W / S ou setas verticais |

Segurar Espaço mantém a subida; soltá-lo cedo reduz a altura. Na escada, solte W/S para parar; mova-se lateralmente para sair ou pressione Espaço para saltar. Após saltar de uma escada, solte o eixo vertical antes de agarrá-la novamente enquanto ainda estiver no trigger.

## Parâmetros

No componente `OrionController` do prefab: caminhada 4, corrida 7, pulo 12, escalada 3, gravidade 3, coyote time 0,12 s, jump buffer 0,15 s e multiplicador de corte do pulo 0,45. Ground Mask usa a layer Ground. Distância de detecção do solo: 0,06; normal mínima: 0,65. Não há pulo duplo.

O Rigidbody2D usa colisão contínua, interpolação e rotação travada. A cápsula usa material sem atrito e sem quique. O desenho provisório é original, gerado por código; o visor assimétrico torna a inversão horizontal visível.

## Roteiro de gameplay — validação manual pendente

1. Ande para ambos os lados e confira a inversão do visor. Segure Shift esquerdo e compare a velocidade.
2. Pule no piso e nas plataformas; confira pousos e colisões laterais. Segure Espaço ao pousar: não deve ocorrer outro pulo sem novo pressionamento.
3. Pressione repetidamente Espaço no ar: não deve ocorrer pulo duplo.
4. Compare um toque curto em Espaço com um pressionamento sustentado: o segundo deve atingir maior altura.
5. Saia da borda de uma plataforma e pressione Espaço imediatamente, dentro de aproximadamente 0,12 s: deve pular. Repita após esse intervalo: não deve pular no ar.
6. Durante uma queda, pressione Espaço pouco antes de tocar o chão (até aproximadamente 0,15 s): deve pular ao pousar. Pressionar muito antes não deve enfileirar um pulo indefinidamente.
7. Entre na escada em x=2,5; suba e desça com W/S. Sem entrada vertical, Orion deve permanecer parado enquanto agarrado. Saia lateralmente e confirme a queda por gravidade. Pule da escada e confirme que a gravidade volta.
8. Suba até acima da plataforma à direita da escada e saia lateralmente. O topo da escada fica aberto, sem plataforma bloqueando a subida.
9. Confira o Console durante todos os testes. Registre eventuais erros e o comportamento observado.

O piso inferior impede queda sem fim. Se necessário, pare e reinicie o Play Mode para retornar ao início; não há sistema de morte ou respawn. A câmera é fixa, e a cena é apenas uma pista provisória.

## Geração segura

`Tools > Lost in Space > Create Missing Player Test Assets` cria apenas arquivos ausentes. Assets existentes, inclusive a cena, são preservados. A geração não substitui modificações posteriores; para criar uma versão alternativa, altere explicitamente os caminhos do gerador. `Validate Player Test Assets` verifica estrutura, sem executar gameplay.

Os scripts não usam o antigo Input Manager nem alteram o asset de ações original do template. As ações de teclado de Orion são criadas e liberadas por `OrionInput`; não há necessidade de configurar PlayerInput manualmente.

# Créditos

- **Autor e responsável pelo projeto acadêmico:** Adalton Gomes Gerino.
- **Instituição:** UniFECAF.
- **Disciplina:** Game Development.
- **Projeto:** Lost in Space.
- **Engine e template:** Unity Technologies — Unity, Universal 2D e Universal Render Pipeline.


Os recursos e pacotes originais da Unity permanecem sujeitos às respectivas licenças.

## Transparência sobre o uso de ferramentas

Adalton Gomes Gerino utilizou o OpenAI Codex na preparação do projeto, na implementação e revisão de código, na criação de testes e na documentação. A assistência também abrangeu a geração programática dos sprites provisórios, da arte dos três biomas, das animações, da trilha e dos efeitos sonoros. O registro de desenvolvimento distingue os testes automatizados das validações manuais.

## Etapa 02

`OrionPlaceholder.png` e `TestBlock.png`: desenhos provisórios originais gerados por código para este projeto. Não utilizam assets de terceiros ou recursos pagos.

## Etapa 05

`SlimePlaceholder.png`, `DronePlaceholder.png`, `SentryPlaceholder.png`, `EnergyBolt.png`, `LaserBeam.png` e `MovingPlatform.png`: sprites provisórios originais de 32×32, desenhados por código no EnemyTestBuilder para este projeto. Os sprites não incorporam recursos externos ou pagos.

## Etapa 06 — The Last Signal

Os 90 PNGs de Signal, Planet, Caves, Station e dos fundos dos três biomas são desenhos originais gerados para Lost in Space. O código de desenho está em Documentation/SignalArt.py. Os clipes e controladores foram montados por Assets/Editor/SignalBuilder.cs. Nenhum pacote de arte, fonte, áudio ou imagem externa foi incorporado. Permanecem as licenças dos componentes Unity já usados no projeto.

## Etapa 08 — Áudio original

A trilha e os efeitos foram sintetizados para Lost in Space. Não foram usadas gravações, amostras, bibliotecas sonoras externas ou recursos pagos. Não há licença de áudio de terceiros a atribuir.

- `Assets/Audio/Music/Orbit.wav` é uma composição instrumental de 48 segundos com oito acordes e notas sobrepostas em ciclo.
- `Assets/Audio/SFX/` contém Jump (pulo), Cell (coleta), Hurt (dano), Fall (queda), Shot (Sentinela), Beacon (checkpoint), Module (componente), Defeat (Game Over), Victory (vitória) e Select (botão), todos em WAV.

O gerador `Documentation/SignalAudio.py` combina ondas senoidais, harmônicos, variações de frequência e envelopes de volume. Normaliza o pico e grava PCM mono de 16 bits a 24 kHz. Execute `python Documentation/SignalAudio.py` na raiz para recriar arquivos ausentes. Os existentes são preservados. O jogo usa os WAV importados pela Unity e dispensa Python em execução.

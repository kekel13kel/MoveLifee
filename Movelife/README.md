# MoveLife

MoveLife e um jogo feito na Unity com C# sobre atividade fisica. O jogo usa a webcam para capturar movimentos simples do jogador e controlar um avatar em uma pista.

Esta primeira versao cria a base do jogo: avatar, chao, obstaculos, itens de coleta, pontuacao, 3 vidas, tela de vitoria, tela de derrota e interface simples.

O projeto tambem foi adaptado para ser mais inclusivo para pessoas com deficiencia intelectual: usa frases curtas, poucas informacoes na tela, botao grande, ritmo mais lento, movimentos faceis e feedback positivo.

## Tecnologia

- Unity 2022.3 LTS ou superior
- C#
- `WebCamTexture` para acesso a webcam
- UI simples com `UnityEngine.UI`

## Como o jogo funciona

O jogador se move na vida real:

- Levantar os dois bracos: faz o avatar pular
- Mexer bastante o corpo ou correr parado: faz o avatar correr
- Ficar parado: faz o avatar parar ou ficar mais lento

A webcam compara o frame atual com o frame anterior e mede a quantidade de movimento em regioes da imagem. O sistema nao faz reconhecimento corporal avancado; ele usa deteccao leve por diferenca de pixels para funcionar sem dependencias externas.

## Regras

- Colete esferas amarelas para ganhar pontos.
- Desvie dos cubos vermelhos.
- O jogador comeca com 3 vidas.
- Ao chegar na pontuacao alvo, aparece a tela de vitoria.
- Ao perder todas as vidas, aparece a tela de derrota.
- O jogo mostra mensagens positivas como `Muito bem!`, `Continue!` e `Voce conseguiu!`.

## Acessibilidade

- Interface simples, com poucos elementos na tela.
- Textos grandes e instrucoes curtas.
- Botao final grande com texto curto.
- Movimento mais lento para dar tempo de reagir.
- Obstaculos menores e menos frequentes.
- Itens de coleta maiores e mais frequentes.
- Feedback positivo durante a partida.

## Organizacao de pastas

```text
MoveLife/
  Assets/
    Art/
      Materials/
    Editor/
      MovelifeSceneBuilder.cs
    Prefabs/
    Scenes/
    Scripts/
      Core/
        GameManager.cs
      Gameplay/
        FollowCamera.cs
        ObstacleSpawner.cs
        TrackRecycler.cs
      Motion/
        PlayerMotion.cs
        WebcamMotionDetector.cs
      Player/
        AvatarCollisionHandler.cs
        AvatarMovementController.cs
      UI/
        GameUIController.cs
  Packages/
    manifest.json
  ProjectSettings/
  GUIA_PASSO_A_PASSO.md
  .gitattributes
  .gitignore
  README.md
```

## Como rodar

1. Abra o Unity Hub.
2. Clique em **Add project from disk**.
3. Selecione a pasta `Movelife`.
4. Abra o projeto com Unity 2022.3 LTS ou superior.
5. No menu superior do Unity, clique em **Movelife > Criar cena jogavel**.
6. Abra `Assets/Scenes/Movelife.unity`, se ela nao abrir automaticamente.
7. Clique em **Play**.
8. Permita o uso da webcam quando o sistema operacional solicitar.

Para uma explicacao mais detalhada de onde colocar cada script, leia `GUIA_PASSO_A_PASSO.md`.

## Como testar os movimentos

- Levante os dois bracos para o avatar pular.
- Mexa bastante o corpo ou corra parado para o avatar correr.
- Fique parado para o avatar ficar mais lento.
- Colete os itens amarelos para ganhar pontos.
- Evite os obstaculos vermelhos para nao perder vidas.

## Calibragem da webcam

Se a webcam estiver sensivel demais ou pouco sensivel, ajuste estes campos no objeto `WebcamMotionDetector`:

- `Movement Threshold`
- `Arm Threshold`
- `Run Threshold`
- `Still Threshold`
- `Gesture Cooldown`

Ambientes com boa iluminacao e fundo menos movimentado melhoram a deteccao.

## Como subir para o GitHub

Este projeto ja inclui `.gitignore` e `.gitattributes` apropriados para Unity. Para publicar, crie um repositorio vazio no GitHub e use os comandos abaixo:

```bash
cd Movelife
git init
git add .
git commit -m "Initial MoveLife Unity project"
git branch -M main
git remote add origin https://github.com/SEU_USUARIO/movelife.git
git push -u origin main
```

Observacao: nao versionar as pastas `Library`, `Temp`, `Obj`, `Build`, `Builds`, `Logs` e `UserSettings`.

## Possiveis melhorias

- Integrar MediaPipe ou OpenCV para reconhecimento corporal mais preciso.
- Adicionar modo de calibragem por altura e mobilidade do jogador.
- Criar niveis com dificuldade progressiva.
- Salvar recordes locais.

# MoveLife - Guia passo a passo

Este guia explica como montar e testar a primeira versao do jogo MoveLife na Unity.

O objetivo desta versao e criar uma base simples:

- Personagem/avatar simples
- Chao
- Obstaculos
- Itens de coleta
- Movimento para frente controlado pela camera
- Pontos ao coletar itens
- 3 vidas
- Tela de vitoria
- Tela de derrota
- Mensagens positivas durante o jogo
- Interface simples e inclusiva
- Botoes grandes
- Frases curtas
- Ritmo mais lento
- Base de deteccao por camera/webcam

## 1. Onde criar cada arquivo

Crie os arquivos dentro da pasta `Assets/Scripts` do projeto Unity:

```text
Assets/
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
      AvatarMovementController.cs
      AvatarCollisionHandler.cs
    UI/
      GameUIController.cs
```

Neste projeto, esses arquivos ja foram criados.

Tambem existe um script especial de editor:

```text
Assets/
  Editor/
    MovelifeSceneBuilder.cs
```

Ele serve para criar uma cena jogavel automaticamente dentro da Unity.

## 2. Onde colocar cada script na Unity

Voce pode montar manualmente ou usar o gerador automatico.

### Jeito mais facil

1. Abra o projeto `Movelife` na Unity.
2. No menu superior, clique em `Movelife > Criar cena jogavel`.
3. A Unity vai criar:
   - Avatar
   - Chao
   - Camera
   - Luz
   - Interface
   - Obstaculos
   - Itens de coleta
   - Detector de webcam
4. Salve a cena, se necessario.
5. Clique em Play.

### Jeito manual

Use esta distribuicao:

| Script | Onde colocar |
|---|---|
| `GameManager.cs` | Objeto vazio chamado `GameManager` |
| `AvatarMovementController.cs` | No personagem/avatar |
| `AvatarCollisionHandler.cs` | No personagem/avatar |
| `FollowCamera.cs` | Na camera principal |
| `ObstacleSpawner.cs` | Objeto vazio chamado `ObstacleSpawner` |
| `TrackRecycler.cs` | Objeto vazio que agrupa partes do chao |
| `WebcamMotionDetector.cs` | Objeto vazio chamado `WebcamMotionDetector` |
| `GameUIController.cs` | Objeto vazio chamado `GameUIController` |

## 3. O que cada script faz

### `GameManager.cs`

Controla o estado principal do jogo:

- Guarda a pontuacao
- Guarda as 3 vidas iniciais
- Comeca o jogo
- Detecta vitoria
- Detecta derrota
- Reinicia a cena
- Mostra mensagens positivas como `Muito bem!`, `Continue!` e `Você conseguiu!`

Campos importantes no Inspector:

- `Starting Lives`: quantidade inicial de vidas. Deixe como `3`.
- `Target Score`: pontos necessarios para vencer.
- `Points Per Collectible`: pontos ganhos ao coletar cada item.

### `PlayerMotion.cs`

Define os tipos de movimento que a webcam pode detectar:

- Nenhum movimento
- Braco esquerdo levantado
- Braco direito levantado
- Pulo
- Corrida parada

### `WebcamMotionDetector.cs`

Liga a webcam usando `WebCamTexture`.

Ele compara o frame atual com o frame anterior e tenta identificar movimento em regioes da imagem.

Nesta versao:

- Se detectar os dois bracos levantados, envia o comando `ArmsRaised`.
- Se detectar muito movimento no corpo, envia o comando `RunInPlace`.
- Se detectar pouco ou nenhum movimento, envia o comando `Still`.

A deteccao e simples, feita por diferenca de pixels. Ela serve como base para evoluir depois com OpenCV ou MediaPipe.

### `AvatarMovementController.cs`

Controla o personagem:

- Move para frente
- Pula quando a webcam detecta os bracos levantados
- Corre quando a webcam detecta bastante movimento
- Fica mais lento quando a webcam detecta que o jogador esta parado

Para deixar o jogo mais inclusivo, a velocidade padrao foi reduzida. Os campos principais sao:

- `Slow Speed`: velocidade quando o jogador fica parado.
- `Walking Speed`: velocidade normal.
- `Running Speed`: velocidade quando o jogador se mexe bastante.
- `Speed Change Rate`: suavidade da troca de velocidade.

### `AvatarCollisionHandler.cs`

Detecta colisao do avatar com:

- Itens de coleta: soma pontos
- Obstaculos: perde vida

### `ObstacleSpawner.cs`

Cria obstaculos e itens de coleta na frente do jogador durante a partida.

Nesta versao inclusiva:

- Os obstaculos aparecem com mais tempo entre eles.
- Os itens de coleta aparecem com mais frequencia.
- O jogador tem mais tempo para reagir.

### `TrackRecycler.cs`

Reaproveita partes do chao para dar a sensacao de pista infinita.

### `FollowCamera.cs`

Faz a camera seguir o avatar.

### `GameUIController.cs`

Atualiza a interface:

- Pontos
- Vidas
- Mensagens de movimento
- Mensagens positivas
- Tela de vitoria
- Tela de derrota
- Botao para jogar novamente

A interface usa poucas informacoes na tela, textos grandes e frases curtas.

## 4. Como testar o jogo

1. Abra a Unity.
2. Abra a pasta do projeto:

```text
Movelife
```

3. Espere a Unity importar os arquivos.
4. Clique em `Movelife > Criar cena jogavel`.
5. Abra a cena:

```text
Assets/Scenes/Movelife.unity
```

6. Clique em Play.
7. Permita o uso da webcam, se o sistema pedir.
8. Teste os movimentos:
   - Levante os dois bracos para o avatar pular.
   - Mexa-se bastante ou corra parado para o avatar correr.
   - Fique parado para o avatar ficar mais lento.
9. Colete as esferas amarelas para ganhar pontos.
10. Evite os cubos vermelhos para nao perder vidas.
11. Quando chegar na pontuacao alvo, aparece a tela de vitoria.
12. Quando perder as 3 vidas, aparece a tela de derrota.

## Sistema de pontuacao, vidas e telas finais

### Pontuacao

O script responsavel e:

```text
Assets/Scripts/Core/GameManager.cs
```

Quando o personagem coleta um item, o script `AvatarCollisionHandler.cs` chama:

```csharp
GameManager.Instance?.CollectItem();
```

Isso soma pontos e mostra uma mensagem positiva.

### 3 vidas

No objeto `GameManager`, o campo `Starting Lives` deve ficar com valor:

```text
3
```

Quando o personagem bate em um obstaculo, ele perde 1 vida. Se chegar a 0 vidas, o jogo mostra a tela de derrota.

### Tela de vitoria

A tela de vitoria aparece quando a pontuacao chega ao valor de `Target Score`.

Mensagem mostrada:

```text
Você conseguiu! Muito bem!
```

### Tela de derrota

A tela de derrota aparece quando as vidas chegam a 0.

Mensagem mostrada:

```text
Continue! Sem pressa.
```

### Mensagens positivas

Durante a partida, o jogo mostra frases como:

- `Muito bem!`
- `Continue!`
- `Você conseguiu!`
- `Otimo movimento!`
- `Isso ai!`

Essas mensagens aparecem principalmente quando o jogador coleta itens ou continua tentando depois de perder uma vida.

## Adaptacao inclusiva

O MoveLife foi ajustado para pessoas com deficiencia intelectual usando estas escolhas:

- Interface simples: mostra apenas pontos, vidas, uma mensagem e uma instrucao curta.
- Botoes grandes: o botao final aparece maior e com texto curto.
- Poucas informacoes: a tela evita muitos textos ao mesmo tempo.
- Frases curtas: exemplos: `Vamos jogar!`, `Muito bem!`, `Continue!`.
- Movimentos faceis: levantar os bracos para pular, mexer o corpo para correr, ficar parado para ir devagar.
- Ritmo mais lento: velocidade menor, obstaculos menores e mais tempo entre obstaculos.
- Feedback positivo: o jogo incentiva o jogador mesmo quando ele erra.

Para deixar ainda mais facil:

1. Selecione o objeto `Avatar`.
2. No script `AvatarMovementController`, reduza `Walking Speed` e `Running Speed`.
3. Selecione o objeto `ObstacleSpawner`.
4. Aumente `Spawn Interval`.
5. Reduza `Target Score` no objeto `GameManager`, se quiser partidas mais curtas.

## Como colocar e ativar a webcam na Unity

### Onde colocar o script da webcam

1. Na Hierarchy, crie um objeto vazio:

```text
GameObject > Create Empty
```

2. Renomeie esse objeto para:

```text
WebcamMotionDetector
```

3. Arraste o script abaixo para esse objeto:

```text
Assets/Scripts/Motion/WebcamMotionDetector.cs
```

4. No personagem/avatar, coloque o script:

```text
Assets/Scripts/Player/AvatarMovementController.cs
```

5. No Inspector do avatar, encontre o campo `Motion Detector`.
6. Arraste o objeto `WebcamMotionDetector` da Hierarchy para esse campo.

Assim o avatar vai receber os movimentos detectados pela camera.

### Como mostrar a imagem da webcam na tela

1. Crie um Canvas:

```text
GameObject > UI > Canvas
```

2. Dentro do Canvas, crie um Raw Image:

```text
GameObject > UI > Raw Image
```

3. Selecione o objeto `WebcamMotionDetector`.
4. No Inspector, encontre o campo `Camera Preview`.
5. Arraste o `Raw Image` para o campo `Camera Preview`.

Quando o jogo iniciar, a imagem da webcam aparece nesse Raw Image.

### Como ativar a camera

O script `WebcamMotionDetector.cs` ativa a camera automaticamente no metodo `Start()` usando:

```csharp
TryStartCamera();
```

Entao, para ativar a camera, basta:

1. Ter uma webcam conectada.
2. Ter o script `WebcamMotionDetector.cs` em um objeto ativo da cena.
3. Clicar em Play.
4. Permitir o acesso a camera quando o Windows ou o navegador pedir permissao.

Se a camera nao ligar, confira:

- A webcam esta conectada.
- Nenhum outro programa esta usando a webcam.
- O objeto `WebcamMotionDetector` esta ativo na cena.
- O Console da Unity nao mostra erro.

### Como ajustar a sensibilidade

Selecione o objeto `WebcamMotionDetector` e ajuste estes campos:

- `Movement Threshold`: sensibilidade geral do movimento.
- `Arm Threshold`: sensibilidade para detectar bracos levantados.
- `Run Threshold`: quantidade de movimento para correr.
- `Still Threshold`: limite para considerar que o jogador esta parado.
- `Gesture Cooldown`: tempo minimo entre pulos.

## Observacoes importantes

- A deteccao por webcam desta versao e propositalmente simples.
- Use boa iluminacao.
- Evite fundo com muita movimentacao.
- Se a deteccao estiver sensivel demais, ajuste os valores no objeto `WebcamMotionDetector`.
- Esta base ja esta pronta para ser enviada ao GitHub.

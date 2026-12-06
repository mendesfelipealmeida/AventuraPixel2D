# Aventura Pixel 2D

Aventura Pixel 2D é um jogo de plataforma para um jogador. Escolha Fox ou Luna e atravesse a **Floresta Encantada**, a **Caverna dos Cristais** e a **Fortaleza de Fogo**. Colete moedas, use o pulo duplo para superar blocos e precipícios e chegue ao portal de cada fase.

## Identificação acadêmica

| Campo | Identificação |
| --- | --- |
| Instituição | UniFECAF |
| Disciplina | Game Development |
| Aluno | Felipe Mendes de Almeida |

## Fases e personagens

| Fase | Cenário e desafios |
| --- | --- |
| 1 · Floresta Encantada | Saltos entre plataformas, tocos, patrulhas e 10 moedas. |
| 2 · Caverna dos Cristais | Oito plataformas, obstáculos de cristal, Slimes e Escorpiões de Cristal e 10 moedas. |
| 3 · Fortaleza de Fogo | Dez plataformas, lava, obstáculos de basalto, Slimes de Fogo e Escorpiões de Lava e 15 moedas. |

**Fox** é uma raposa laranja com cachecol azul. **Luna** é uma aventureira animal cinza com acessórios verdes. Os dois usam os mesmos controles e podem completar as três fases.

## Baixar e jogar no Windows

1. Baixe [AventuraPixel2D.zip](https://github.com/mendesfelipealmeida/AventuraPixel2D/releases/download/v1.0.0/AventuraPixel2D.zip) na [Release v1.0.0](https://github.com/mendesfelipealmeida/AventuraPixel2D/releases/tag/v1.0.0).
2. No Windows de 64 bits, extraia o ZIP inteiro e abra a pasta `AventuraPixel2D`.
3. Execute `AventuraPixel2D.exe`. Mantenha as subpastas e DLLs junto do executável.
4. No menu principal, clique em **Jogar**, escolha Fox ou Luna e inicie a campanha.

## Executar o projeto no Unity

Clone o repositório, adicione a pasta raiz ao Unity Hub e use o **Unity 6.6 (6000.6.8f1)**. Abra a cena `Assets/Scenes/MainMenu.unity` e pressione **Play**. No Build Profile da campanha, a ordem é MainMenu, CharacterSelection, Floresta, Caverna e Fortaleza.

## Controles

| Entrada | Ação |
| --- | --- |
| A / D ou setas ← / → | Mover para a esquerda ou para a direita |
| Espaço | Pular. Solte e aperte de novo no ar para dar o segundo pulo |
| Esc | Abrir a pausa ou voltar de uma tela secundária |
| Mouse | Escolher personagem, acionar botões e ajustar volumes |
| Enter na seleção | Iniciar a fase com o personagem escolhido |

O segundo pulo fica disponível novamente após aterrissar. Pule sobre os inimigos para derrotá-los. O contato lateral, a lava e as quedas custam uma vida.

## Funcionalidades

- Campanha de três fases com dois personagens jogáveis, sprites animados, cenários em pixel art e parallax.
- A campanha começa com **3 vidas**. Perder a última vida leva ao Game Over.
- Moedas de **100 pontos** e inimigos que valem **200 pontos** por derrota. O HUD mostra moedas da fase, pontuação acumulada e vidas restantes.
- As transições mantêm personagem, vidas e pontos. O contador de moedas começa em zero na nova fase.
- Reiniciar uma fase restaura os valores de entrada, incluindo a pontuação trazida das fases anteriores.
- Menu principal, instruções, pausa, créditos editáveis, Game Over e tela de vitória.
- Trilhas de fase em loop, efeitos sonoros e volumes independentes para música e efeitos. As preferências são salvas localmente.

## Tecnologias

- Unity 6.6, C#, Unity Input System e física 2D.
- Universal Render Pipeline (URP) com Renderer 2D, SpriteRenderer, Animation Clips e Animator Controllers.
- Interface com Unity IMGUI e preferências com PlayerPrefs.

## Demonstração visual

Capturas reais do jogo em execução, em **1920 × 1080**, com o URP ativo. A navegação pelos menus e o posicionamento em trechos das fases foram automatizados para registrar cada tela.

| | |
| --- | --- |
| <img src="Screenshots/01_Menu.png" alt="Menu principal" width="450"><br>Menu principal | <img src="Screenshots/02_Como_Jogar.png" alt="Como jogar" width="450"><br>Como jogar |
| <img src="Screenshots/03_Configuracoes.png" alt="Configurações" width="450"><br>Configurações | <img src="Screenshots/04_Creditos.png" alt="Créditos" width="450"><br>Créditos |
| <img src="Screenshots/05_Selecao_Personagens.png" alt="Seleção de personagens" width="450"><br>Seleção de personagens | <img src="Screenshots/06_Floresta_Jogabilidade.png" alt="Floresta · jogabilidade" width="450"><br>Floresta · jogabilidade |
| <img src="Screenshots/07_Floresta_Concluida.png" alt="Floresta · conclusão" width="450"><br>Floresta · conclusão | <img src="Screenshots/08_Caverna_Jogabilidade.png" alt="Caverna · jogabilidade" width="450"><br>Caverna · jogabilidade |
| <img src="Screenshots/09_Caverna_Concluida.png" alt="Caverna · conclusão" width="450"><br>Caverna · conclusão | <img src="Screenshots/10_Fortaleza_Jogabilidade.png" alt="Fortaleza · jogabilidade" width="450"><br>Fortaleza · jogabilidade |
| <img src="Screenshots/11_Vitoria_Final.png" alt="Vitória final" width="450"><br>Vitória final | <img src="Screenshots/12_Game_Over.png" alt="Game Over" width="450"><br>Game Over |

[Ver a lista detalhada de capturas](Screenshots/README.md).

# Aventura Pixel 2D

Aventura Pixel 2D é um jogo de plataforma para um jogador. Escolha Fox ou Luna e atravesse a **Floresta Encantada**, a **Caverna dos Cristais** e a **Fortaleza de Fogo**. Colete moedas, use o pulo duplo para superar blocos e precipícios e chegue ao portal de cada fase.

A chama que iluminava o vale desapareceu. Fox, uma raposa de cachecol azul, e Luna, uma aventureira de lenço verde, seguem os portais da floresta até a fortaleza para trazê-la de volta.

## Identificação acadêmica

| Campo | Identificação |
| --- | --- |
| Instituição | UniFECAF |
| Disciplina | Game Development |
| Aluno | Felipe Mendes de Almeida |

## Fases e personagens

| Fase | Cenário e desafios |
| --- | --- |
| 1 · Floresta Encantada | Escadas de madeira, saltos entre plataformas, tocos, patrulhas e 10 moedas. |
| 2 · Caverna dos Cristais | Oito plataformas, escadas com encaixes de cristal, Slimes e Escorpiões de Cristal e 10 moedas. |
| 3 · Fortaleza de Fogo | Dez plataformas, escadas de metal, lava, Slimes de Fogo, Escorpiões de Lava e 15 moedas. |

**Fox** é uma raposa laranja com cachecol azul. **Luna** é uma aventureira animal cinza com acessórios verdes. Os dois usam os mesmos controles e podem completar as três fases.

## Baixar e jogar no Windows

1. Baixe [AventuraPixel2D.zip para Windows x64](https://github.com/mendesfelipealmeida/AventuraPixel2D/releases/download/v1.1.0/AventuraPixel2D.zip) na [Release v1.1.0](https://github.com/mendesfelipealmeida/AventuraPixel2D/releases/tag/v1.1.0).
2. No Windows de 64 bits, extraia o ZIP inteiro e abra a pasta `AventuraPixel2D`.
3. Execute `AventuraPixel2D.exe`. Mantenha as subpastas e DLLs junto do executável.
4. No menu principal, clique em **Jogar**, escolha Fox ou Luna e inicie a campanha.

## Executar o projeto no Unity

Clone o repositório, adicione a pasta raiz ao Unity Hub e use o **Unity 6.6 (6000.6.8f1)**. Abra a cena `Assets/Scenes/MainMenu.unity` e pressione **Play**. No Build Profile da campanha, a ordem é MainMenu, CharacterSelection, Floresta, Caverna e Fortaleza.

## Controles

| Entrada | Ação |
| --- | --- |
| A / D ou setas ← / → | Caminhar. Segure Shift junto da direção para correr |
| W / S ou setas ↑ / ↓ | Subir e descer quando estiver junto de uma escada |
| Espaço | Pular. Solte e aperte de novo no ar para dar o segundo pulo |
| Esc | Abrir a pausa ou voltar de uma tela secundária |
| Mouse | Escolher personagem, acionar botões e ajustar volumes |
| Enter na seleção | Iniciar a fase com o personagem escolhido |

O segundo pulo fica disponível novamente após aterrissar. Caminhe até a base da escada e segure W ou ↑. Ao chegar ao topo, o personagem passa para a plataforma. Use S ou ↓ perto do topo para descer. Também é possível soltar a escada com Espaço. Pule sobre os inimigos para derrotá-los. O contato lateral, a lava e as quedas custam uma vida.

## Funcionalidades

- Campanha de três fases com dois personagens jogáveis, sprites animados, cenários em pixel art e parallax.
- Caminhada e corrida com velocidades e animações próprias, pulo duplo e três escadas obrigatórias em cada fase. Cada subida começa em uma base firme e vence um desnível de 6,10 unidades, acima do alcance do pulo duplo.
- A campanha começa com **3 vidas**. Perder a última vida leva ao Game Over.
- Moedas de **100 pontos** e inimigos que valem **200 pontos** por derrota. O HUD mostra moedas da fase, pontuação acumulada e vidas restantes.
- O máximo da campanha é **5.900 pontos**, com 35 moedas e 12 inimigos. O HUD separa os rótulos dos valores e usa um painel opaco para leitura sobre cenários claros.
- As transições mantêm personagem, vidas e pontos. O contador de moedas começa em zero na nova fase.
- Reiniciar uma fase restaura os valores de entrada, incluindo a pontuação trazida das fases anteriores.
- Menu principal, instruções, pausa, créditos editáveis, Game Over e tela de vitória.
- Trilhas de fase em loop, efeitos sonoros e volumes independentes para música e efeitos. As preferências são salvas localmente.

## Tecnologias

- Unity 6.6, C Sharp (C#), Unity Input System e física 2D.
- Universal Render Pipeline (URP) com Renderer 2D, SpriteRenderer, Animation Clips e Animator Controllers.
- Interface com Unity IMGUI e preferências com PlayerPrefs.
- Projeto de Felipe Mendes de Almeida, com Visual Studio Code e ChatGPT (OpenAI) entre as ferramentas utilizadas.

## Créditos

- Desenvolvimento de Felipe Mendes de Almeida, para a disciplina de Game Development da UniFECAF.
- Ferramentas utilizadas incluem Unity, C Sharp (C#), Visual Studio Code e ChatGPT (OpenAI).
- A arte e o áudio da campanha foram produzidos para o projeto. O registro abaixo identifica as origens e as ferramentas utilizadas.

## Origem dos recursos

- A revisão visual da versão 1.1.0 usou as capturas do backup 1.0.0 como referência. Os fundos, os personagens e parte do terreno e da decoração foram recriados para o jogo. As fontes e os métodos estão descritos no [registro da arte](Arte_1.1.0.md).
- As moedas, os portais, a arte da Fortaleza e as trilhas e os efeitos sonoros originais das etapas anteriores foram reaproveitados.
- O template e as dependências da Unity seguem os termos distribuídos com cada pacote. URP, 2D Animation e Input System incluem a Unity Companion License nos seus arquivos `LICENSE.md`.

## Scripts próprios na versão 1.1.0

Os scripts de jogo ficam em `Assets/Scripts`. O importador de sprites e o configurador do protótipo ficam em `Assets/Editor`. Os nomes da coluna anterior permitem localizar os componentes em guias e registros da versão 1.0.0.

O componente `EscadaFase.cs` define as zonas de escada usadas pelo `ControladorPersonagem.cs` na versão 1.1.0.

| Nome anterior | Nome na versão 1.1.0 |
| --- | --- |
| `AudioManager.cs` | `GerenciadorAudio.cs` |
| `AudioOptions.cs` | `ConfiguracaoAudio.cs` |
| `CharacterSelection.cs` | `SelecaoPersonagem.cs` |
| `CharacterSpriteImporter.cs` | `ImportadorSpritesPersonagem.cs` |
| `CharacterVisuals.cs` | `VisualPersonagem.cs` |
| `ForestBackground.cs` | `CenarioParalaxe.cs` |
| `ForestCoin.cs` | `MoedaColetavel.cs` |
| `ForestEnemy.cs` | `InimigoPatrulha.cs` |
| `ForestLevel.cs` | `ControladorFase.cs` |
| `MainMenu.cs` | `MenuPrincipal.cs` |
| `PixelUi.cs` | `InterfacePixel.cs` |
| `PlayerController.cs` | `ControladorPersonagem.cs` |
| `SetupPrototype.cs` | `ConfiguradorPrototipo.cs` |

## Demonstração visual

Capturas reais da **versão 1.1.0** em execução, em **1920 × 1080**, com o URP ativo. A automação abriu os menus e posicionou os personagens em trechos das fases para registrar cada tela.

| | |
| --- | --- |
| <img src="Screenshots/01_Menu.png" alt="Menu principal" width="450"><br>Menu principal | <img src="Screenshots/02_Como_Jogar.png" alt="Como jogar" width="450"><br>Como jogar |
| <img src="Screenshots/03_Configuracoes.png" alt="Configurações" width="450"><br>Configurações | <img src="Screenshots/04_Creditos.png" alt="Créditos" width="450"><br>Créditos |
| <img src="Screenshots/05_Selecao_Personagens.png" alt="Seleção de personagens" width="450"><br>Seleção de personagens | <img src="Screenshots/06_Floresta_Jogabilidade.png" alt="Floresta · jogabilidade" width="450"><br>Floresta · jogabilidade |
| <img src="Screenshots/07_Floresta_Concluida.png" alt="Floresta · conclusão" width="450"><br>Floresta · conclusão | <img src="Screenshots/08_Caverna_Jogabilidade.png" alt="Caverna · jogabilidade" width="450"><br>Caverna · jogabilidade |
| <img src="Screenshots/09_Caverna_Concluida.png" alt="Caverna · conclusão" width="450"><br>Caverna · conclusão | <img src="Screenshots/10_Fortaleza_Jogabilidade.png" alt="Fortaleza · jogabilidade" width="450"><br>Fortaleza · jogabilidade |
| <img src="Screenshots/11_Vitoria_Final.png" alt="Vitória final" width="450"><br>Vitória final | <img src="Screenshots/12_Game_Over.png" alt="Game Over" width="450"><br>Game Over |

[Ver a lista detalhada de capturas](Screenshots/README.md).

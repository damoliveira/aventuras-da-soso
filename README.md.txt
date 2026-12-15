# Aventuras da Soso

**Aventuras da Soso** é um jogo de plataforma 2D desenvolvido na engine **Unity 6** com scripts em **C#** para a disciplina de *Game Development* do curso de Análise e Desenvolvimento de Sistemas do **Centro Universitário UniFECAF**.

Com estética pixel art em estilo 16 bits, o jogo acompanha a pequena heroína **Sophia (Soso)** em uma jornada por três fases temáticas inspiradas em narrativas bíblicas. Em cada nível, o jogador deve superar obstáculos, desviar de inimigos e coletar cinco itens simbólicos para ajudar os personagens da história e desbloquear sequências ilustradas em formato de história em quadrinhos (HQ) seguidas de cenas de comemoração.

---

## Capturas de Tela

| Menu Inicial | Fase 1 – É o Golias |
| :---: | :---: |
| ![Menu Inicial](Prints/menu.png) | ![Fase 1 - Davi](Prints/fase1.png) |

| Fase 2 – Xô Leão | Fase 3 – Onde está Jonas? |
| :---: | :---: |
| ![Fase 2 - Daniel](Prints/fase2.png) | ![Fase 3 - Jonas](Prints/fase3.png) |

| Cutscene HQ |
| :---: |
| ![Cutscene HQ](Prints/cutscene.png) |

---

## Fases e Progressão

O jogo possui progressão linear com desbloqueio persistente via `PlayerPrefs`:

1. **Fase 1 – É o Golias (Davi):** ambientada em campo aberto com plataformas de pedra e escadas. Introduz movimentação, pulo duplo, escalada básica e coleta de **5 Pedras** enquanto evita espinhos e Golias.
2. **Fase 2 – Xô Leão (Daniel):** ambientada em cova subterrânea de múltiplos andares. Eleva o desafio com fosso central de espinhos, escalada sob pressão, **3 Leões em patrulha** e coleta de **5 Pergaminhos**.
3. **Fase 3 – Onde está Jonas? (Jonas):** cenário marítimo tempestuoso com plataformas suspensas sobre o mar e a **Baleia gigante** ao centro. Exige domínio de pulo duplo e precisão para coletar **5 Estrelas** e chegar até Jonas.

---

## Mecânicas Implementadas

- **Movimentação fluida:** caminhada horizontal com inversão automática do sprite (*flip*) e corrida (*sprint*) para saltos mais longos.
- **Pulo e Pulo Duplo:** controle aéreo com até dois saltos consecutivos e detecção de solo dedicada (`Physics2D.OverlapCircle`).
- **Escalada de Escadas:** transição automática de física (gravidade zerada ao escalar) e animação dedicada de costas.
- **Coleta Dinâmica e Cutscenes:** contador de itens adaptado automaticamente à fase ativa (`PEDRAS`, `PERGAMINHOS` e `ESTRELAS`), disparando uma sequência de 3 quadros de HQ e animação de comemoração ao falar com o personagem final.
- **Sistema de Vidas, Dano e Game Over:** 3 vidas exibidas por corações no HUD, feedback visual e sonoro ao sofrer dano e tela de *Game Over* com reinício rápido ou retorno ao menu.
- **Áudio Completo:** trilha sonora contínua em loop, efeitos sonoros pontuais (pulo, coleta, conclusão de missão, dano e derrota), redução dinâmica de volume na celebração e botão de mudo (*mute*) no HUD.

---

## Controles

| Ação | Teclas |
| :--- | :--- |
| **Mover para esquerda / direita** | `A` / `D` ou `Seta Esquerda` / `Seta Direita` |
| **Correr (Sprint)** | Segurar `Shift` |
| **Pular / Pulo Duplo** | `Espaço` |
| **Subir / Descer escadas** | `W` / `S` ou `Seta Cima` / `Seta Baixo` |
| **Silenciar / Ativar música** | Clique no botão de áudio no canto inferior direito |

---

## Estrutura do Projeto

```text
├── Assets/
│   ├── Animations/       # Animation Clips e Animator Controllers (Player, inimigos e comemorações)
│   ├── Audio/            # Trilhas sonoras e efeitos sonoros (SFX)
│   ├── HQ/               # Quadros ilustrados das cutscenes de cada fase
│   ├── Prefabs/          # Objetos reutilizáveis do jogo
│   ├── Scenes/           # Cenas: Menu, Fase1, Fase2 e Fase3
│   ├── Sprites/          # Spritesheets, personagens, cenários e UI
│   └── _Scripts/         # Scripts em C# (PlayerController, CutsceneDavi, MenuManager, etc.)
├── Packages/             # Manifestos de pacotes da Unity
├── ProjectSettings/      # Configurações de física, input, tags, layers e Build Profiles
├── Prints/               # Capturas de tela das fases e menus
└── README.md             # Documentação do repositório





Tecnologias Utilizadas
Engine: Unity 6 (2D URP / Built-in 2D, Tilemap, Physics 2D, Animator, TextMeshPro)

Linguagem: C#

Versionamento: Git e GitHub

Como Executar o Jogo
Opção 1 — Executável (Build)
Baixe e extraia a pasta compactada (.zip) do build do jogo.

Mantenha todos os arquivos e subpastas (*_Data, UnityPlayer.dll, MonoBleedingEdge) no mesmo diretório.

Execute o arquivo .exe principal para jogar.

Opção 2 — Abrir o Projeto na Unity
Clone este repositório:

Bash
git clone [https://github.com/SEU-USUARIO/aventuras-da-soso.git](https://github.com/SEU-USUARIO/aventuras-da-soso.git)
Abra o Unity Hub, clique em Add > Add project from disk e selecione a pasta clonada.

Abra o projeto na Unity 6 (a pasta Library será gerada automaticamente).

Em Assets/Scenes, abra a cena Menu e clique no botão Play.

Créditos e Informações Acadêmicas
Desenvolvedor: Daniel de Oliveira Andrade

Curso: Análise e Desenvolvimento de Sistemas — Centro Universitário UniFECAF

Disciplina: Game Development

Professor: Vitor Vieira

Ano: 2026


Só confira se os nomes das pastas dentro da sua pasta `Assets/` (`_Scripts`, `HQ`, `Anima
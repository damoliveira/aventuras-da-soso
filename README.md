<div align="center">

  <img src="Prints/menu.png" alt="Banner Aventuras da Soso" width="100%" />

  <br />
  <br />

  <h1>⚔️ Aventuras da Soso ⭐</h1>

  <p>
    <strong>Um jogo de plataforma 2D em pixel art 16 bits desenvolvido na Unity 6 com C#.</strong><br />
    Embarque com Sophia (Soso) em três aventuras bíblicas repletas de desafios, coletáveis, cutscenes em HQ e muita ação!
  </p>

  <p>
    <img src="https://img.shields.io/badge/Unity-6_2D-1D4ED8?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6" />
    <img src="https://img.shields.io/badge/C%23-Game_Logic-D62828?style=for-the-badge&logo=sharp&logoColor=white" alt="C#" />
    <img src="https://img.shields.io/badge/Gênero-Plataforma_2D-F4B400?style=for-the-badge&logoColor=black" alt="Plataforma 2D" />
    <img src="https://img.shields.io/badge/Arte-Pixel_Art_16--Bit-2E7D32?style=for-the-badge&logoColor=white" alt="Pixel Art" />
  </p>

  <p>
    <a href="#-sobre-o-jogo">Sobre</a> •
    <a href="#-galeria-de-gameplay">Galeria</a> •
    <a href="#-as-3-fases">Fases</a> •
    <a href="#-mecânicas-e-recursos">Mecânicas</a> •
    <a href="#-controles">Controles</a> •
    <a href="#-como-executar">Como Jogar</a>
  </p>

</div>

---

## 📖 Sobre o Jogo

**Aventuras da Soso** é um jogo de plataforma 2D original desenvolvido para a disciplina de *Game Development* do curso de **Análise e Desenvolvimento de Sistemas (Centro Universitário UniFECAF)**.

Acompanhando a pequena heroína **Sophia (Soso)**, o jogador percorre três mundos temáticos inspirados em narrativas clássicas — **Davi e Golias**, **Daniel na Cova dos Leões** e **Jonas e o Grande Peixe**. Em cada fase, é preciso dominar saltos, corridas e escaladas, desviar de obstáculos e inimigos, e reunir **5 itens simbólicos** para ajudar o personagem da história e desbloquear sequências exclusivas em **História em Quadrinhos (HQ)** com cena final de comemoração.

> [!TIP]
> O progresso do jogador é salvo automaticamente com `PlayerPrefs`, desbloqueando cada nova fase no Menu Principal conforme você conclui a anterior.

---

## 📸 Galeria de Gameplay

<div align="center">

| 🪨 Fase 1 — É o Golias | 🦁 Fase 2 — Xô Leão |
| :---: | :---: |
| <img src="Prints/fase1.png" alt="Fase 1 - É o Golias" width="100%" /> | <img src="Prints/fase2.png" alt="Fase 2 - Xô Leão" width="100%" /> |
| *Vale aberto, plataformas de pedra e coleta de pedras* | *Cova subterrânea com tochas, escadas e leões em patrulha* |

| 🐋 Fase 3 — Onde está Jonas? | 🎞️ Cutscene em HQ |
| :---: | :---: |
| <img src="Prints/fase3.png" alt="Fase 3 - Onde está Jonas?" width="100%" /> | <img src="Prints/cutecene.png" alt="Cutscene em HQ" width="100%" /> |
| *Mar agitado, plataformas suspensas e a grande baleia* | *Quadros ilustrados desbloqueados ao completar a missão* |

</div>

---

## 🗺️ As 3 Fases

| Fase | Cenário | Coletáveis (5 un.) | Obstáculos & Inimigos | Foco de Habilidade |
| :--- | :--- | :---: | :--- | :--- |
| **1. É o Golias** | Vale de Elá / campo aberto | 🪨 Pedras | Espinhos e Golias | Movimentação, pulo duplo e escalada inicial |
| **2. Xô Leão** | Cova subterrânea com múltiplos andares | 📜 Pergaminhos | Fosso de espinhos e 3 Leões em patrulha | Corrida, escalada sob pressão e timing |
| **3. Onde está Jonas?** | Cenário costeiro tempestuoso | ⭐ Estrelas | Mar perigoso e Baleia gigante ao centro | Precisão aérea e plataformas espaçadas |

---

## ⚙️ Mecânicas e Recursos

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>🏃 Movimentação & Física</h3>
      <ul>
        <li><strong>Caminhada e Corrida (Sprint):</strong> controle horizontal responsivo com inversão automática do sprite (<em>flip</em>) e aceleração no <code>Shift</code>.</li>
        <li><strong>Pulo & Pulo Duplo:</strong> até 2 saltos consecutivos com verificação física dedicada de solo (<code>Physics2D.OverlapCircle</code>).</li>
        <li><strong>Escalada de Escadas:</strong> gravidade anulada dinamicamente na zona da escada com animação exclusiva de costas.</li>
        <li><strong>Colisões Suaves:</strong> terreno em <code>Tilemap</code> com <code>Composite Collider 2D</code> e limites de câmera por fase.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>❤️ HUD, Narrativa & Áudio</h3>
      <ul>
        <li><strong>HUD Minimalista:</strong> 3 corações de vida no topo esquerdo e contador dinâmico que adapta o rótulo automaticamente à fase (<code>PEDRAS</code>, <code>PERGAMINHOS</code> e <code>ESTRELAS</code>).</li>
        <li><strong>Cutscenes em HQ:</strong> 3 quadros ilustrados em sequência + animação celebratória da Soso com cada herói.</li>
        <li><strong>Sistema de Dano & Game Over:</strong> feedback visual e sonoro, retorno seguro e tela de reinício rápido.</li>
        <li><strong>Trilha & SFX:</strong> música em loop com botão de mudo (<em>mute</em>), redução dinâmica de volume na comemoração e efeitos pontuais via <code>PlayOneShot</code>.</li>
      </ul>
    </td>
  </tr>
</table>

---

## 🎮 Controles

<div align="center">

| Ação | Teclas |
| :---: | :---: |
| **Andar para Esquerda / Direita** | <kbd>A</kbd> <kbd>D</kbd> &nbsp;ou&nbsp; <kbd>←</kbd> <kbd>→</kbd> |
| **Correr (Sprint)** | Segurar <kbd>Shift</kbd> |
| **Pular / Pulo Duplo** | <kbd>Espaço</kbd> |
| **Subir / Descer Escadas** | <kbd>W</kbd> <kbd>S</kbd> &nbsp;ou&nbsp; <kbd>↑</kbd> <kbd>↓</kbd> |
| **Silenciar / Ativar Música** | Clique no ícone de áudio no canto inferior direito |

</div>

---
## 🚀 Como Executar

### ▶️ Opção 1 — Jogar pelo Executável (Build)

1. Baixe e extraia a pasta compactada (`.zip`) da entrega.
2. Mantenha todos os arquivos e subpastas (`*_Data`, `UnityPlayer.dll`, `MonoBleedingEdge`) juntos na mesma pasta.
3. Dê um duplo clique no arquivo **`.exe`** principal para jogar.

### 🛠️ Opção 2 — Abrir no Editor da Unity

1. Clone o repositório no terminal:

<pre><code>git clone [https://github.com/damoliveira/aventuras-da-soso.git](https://github.com/damoliveira/aventuras-da-soso.git)</code></pre>

2. Abra o **Unity Hub**, clique em **Add > Add project from disk** e selecione a pasta clonada.
3. Abra o projeto na **Unity 6** *(a pasta `Library` será gerada automaticamente)*.
4. Em `Assets/Scenes`, abra a cena **`Menu`** e clique no botão **Play**.

<details>
  <summary><strong>📂 Ver estrutura organizada do repositório</strong></summary>

| Pasta / Arquivo | Descrição |
| :--- | :--- |
| `Assets/Animations` | Animation Clips e Animator Controllers (Soso, inimigos e comemorações) |
| `Assets/Audio` | Trilhas sonoras e efeitos sonoros (SFX) |
| `Assets/HQ` | Quadros ilustrados das cutscenes |
| `Assets/Prefabs` | Objetos reutilizáveis do projeto |
| `Assets/Scenes` | Cenas: `Menu`, `Fase1`, `Fase2` e `Fase3` |
| `Assets/Sprites` | Spritesheets, personagens, cenários e UI |
| `Assets/_Scripts` | Scripts C# (`PlayerController`, `CutsceneDavi`, `MenuManager`, etc.) |
| `Packages/` | Manifestos de pacotes da Unity |
| `ProjectSettings/` | Configurações de física, input, tags, layers e Build Profiles |
| `Prints/` | Capturas de tela do jogo |
| `.gitignore` | Ignora pastas temporárias e `Library/` da Unity |

</details>

---

<div align="center">

  <h3>🎓 Créditos Acadêmicos</h3>

  <p>
    Desenvolvido por <strong>Daniel de Oliveira Andrade</strong><br />
    Análise e Desenvolvimento de Sistemas — <strong>Centro Universitário UniFECAF</strong><br />
    Disciplina: <em>Game Development</em> • Professor: <strong>Vitor Vieira</strong> • 2026
  </p>

  <p>
    <img src="[https://img.shields.io/badge/UniFECAF-ADS_2026-1D4ED8?style=flat-square](https://img.shields.io/badge/UniFECAF-ADS_2026-1D4ED8?style=flat-square)" alt="UniFECAF" />
    <img src="[https://img.shields.io/badge/Game_Development-Unity_2D-D62828?style=flat-square](https://img.shields.io/badge/Game_Development-Unity_2D-D62828?style=flat-square)" alt="Game Development" />
    <img src="[https://img.shields.io/badge/Status-Concluído-F4B400?style=flat-square](https://img.shields.io/badge/Status-Concluído-F4B400?style=flat-square)" alt="Concluído" />
  </p>

</div>
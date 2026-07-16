# Ricardinho Coelho

Jogo de plataforma 2D desenvolvido na Unity como projeto acadêmico.

O jogador controla Ricardinho, um coelho que precisa atravessar fases, coletar cenouras, evitar obstáculos e encontrar o Rabbit Hole para avançar ao próximo nível.

## Mecânicas

- Movimento horizontal
- Corrida
- Pulo com altura variável
- Subida e descida de escadas
- Plataformas atravessáveis
- Coleta de cenouras
- Sistema de vidas
- Obstáculos que causam dano
- Respawn do personagem
- Reinício da fase ao perder todas as vidas
- Portais Rabbit Hole para transição entre níveis
- Escolha da cor do personagem
- Menu de pausa

## Controles

| Ação | Tecla |
|---|---|
| Mover para a esquerda | A ou seta esquerda |
| Mover para a direita | D ou seta direita |
| Subir escada | W ou seta para cima |
| Descer escada | S ou seta para baixo |
| Pular | Espaço |
| Correr | Shift esquerdo |
| Atravessar plataforma para baixo | Seta para baixo + Espaço |
| Pausar ou continuar | Esc |
| Navegar pelos menus | Setas direcionais |
| Confirmar opção | Enter |

## Como executar

### Versão compilada

1. Extraia todo o conteúdo do arquivo ZIP.
2. Mantenha o executável e suas pastas auxiliares no mesmo local.
3. Execute o arquivo `.exe`.

### Projeto na Unity

1. Clone ou baixe este repositório.
2. Abra o projeto pelo Unity Hub.
3. Aguarde a Unity importar os assets.
4. Abra a cena `MainMenu`, localizada em `Assets/Scenes`.
5. Pressione o botão Play.

## Fases

O jogo possui duas fases completas:

- `Level01`
- `Level02`

Ao concluir a segunda fase, o jogador retorna ao menu principal.

## Tecnologias utilizadas

- Unity 6
- C#
- TextMeshPro
- Visual Studio Code
- Git e GitHub

## Estrutura principal do projeto

```text
Assets/
├── Animations/
├── Art/
├── Audio/
├── Palettes/
├── Prefabs/
├── Scenes/
├── Scripts/
├── TileAssets/
└── Tiles/

## O que faltou fazer (só não fiz por falta de tempo, caprichei no que está entregue, mas gostaria de fazer essas coisas):
- mais níveis;
- power ups como correr mais rapido, saltar mais alto, ataques etc;
- inimigos e bosses;
- mais colecionáveis;
- fases secretas e especiais;

## Recursos implementados
Menu inicial com introdução da HR Games
Música e efeitos sonoros
Fundo animado no menu
Seleção de cor do coelho
Interface com vidas e cenouras
Background com efeito parallax
Sistema de coleta
Sistema de dano e respawn
Menu de pausa
Transição entre fases
Build executável para Windows

## Capturas de tela

### Menu principal

![Menu principal](Screenshots/01.png)

### Tela de opções

![Tela de opções](Screenshots/02.png)

### Fase 1

![Fase 1](Screenshots/03.png)

### Fase 2 / Demonstração do menu de Pausa

![Fase 2](Screenshots/04.png)


### Desenvolvedor

Desenvolvido por Rafael — HR Games.
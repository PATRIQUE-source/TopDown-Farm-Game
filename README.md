# 🌾 CSJ_1 - Farm & Adventure RPG

<div align="center">

![Unity](https://img.shields.io/badge/Unity-6000.0.31f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

*Um RPG 2D de aventura e fazenda desenvolvido em Unity*

</div>

---

## 📋 Sobre o Projeto

CSJ_1 é um jogo 2D que combina elementos de RPG de ação com mecânicas de farming e construção. O jogador pode explorar o mundo, coletar recursos, cultivar plantações, pescar, construir estruturas e combater inimigos em um ambiente pixel art envolvente.

## ✨ Funcionalidades Principais

### 🎮 Sistema de Personagem
- **Movimentação fluida** com animações de caminhada e corrida
- **Sistema de rolagem** para movimento rápido e evasão
- **Troca dinâmica de ferramentas** (Machado, Pá, Regador, Espada)
- **Sistema de inventário** com limites configuráveis para recursos

### ⚔️ Sistema de Combate
- Combate corpo a corpo com espada
- Sistema de detecção de hitbox circular
- Animações de ataque e dano
- IA básica de inimigos (Esqueletos)

### 🌳 Sistema de Recursos
- **Corte de Árvores**: Colete madeira com machado e sistema de física realista para queda de troncos
- **Mineração**: Use a pá para cavar e preparar terreno
- **Pesca**: Sistema de pesca com mecânica de chance aleatória
- **Água**: Colete e use água para irrigação

### 🌱 Sistema de Fazenda
- **Plantio de Cenouras**: Cave buracos, plante sementes e irrigue
- **Sistema de Crescimento**: Plantas crescem com base na quantidade de água recebida
- **Colheita**: Colete recursos quando maduros
- **Feedback Visual e Sonoro**: Indicadores visuais de progresso e sons de ação

### 🏗️ Sistema de Construção
- Construa estruturas usando recursos coletados
- Sistema modular de construção

### 💬 Sistema de Diálogo
- NPCs com diálogos interativos
- Sistema de navegação de NPCs com pathfinding
- Múltiplos personagens com diferentes diálogos

### 🎨 Interface (HUD)
- Barras de recursos em tempo real (Madeira, Água, Cenouras, Peixes)
- Sistema de ícones de ferramentas com feedback visual
- UI responsiva e intuitiva

## 🎯 Controles

| Ação | Tecla/Botão |
|------|-------------|
| Movimento | `WASD` ou `Setas` |
| Correr | `Shift Esquerdo` |
| Rolar | `Botão Direito do Mouse` |
| Usar Ferramenta/Atacar | `Botão Esquerdo do Mouse` |
| Interagir | `E` |
| Selecionar Machado | `1` |
| Selecionar Pá | `2` |
| Selecionar Regador | `3` |
| Selecionar Espada | `4` |

## 🛠️ Tecnologias Utilizadas

- **Engine**: Unity 6000.0.31f1
- **Linguagem**: C#
- **Gráficos**: Universal Render Pipeline (URP)
- **Física**: Unity 2D Physics
- **Input**: Unity Input System
- **Animação**: Unity Animator
- **Pós-processamento**: Unity Post Processing
- **Câmera**: Cinemachine 3.1.3
- **Navegação**: NavMesh Plus (2D pathfinding)

## 📁 Estrutura do Projeto

```
Assets/
├── Animation/          # Animações de personagens e objetos
├── Prefabs/           # Prefabs reutilizáveis
├── Scenes/            # Cenas do jogo
├── Scripts/           # Scripts organizados por categoria
│   ├── Character/     # Movimento, animação e inventário do jogador
│   ├── Enemy/         # IA e comportamento de inimigos
│   ├── Farm/          # Mecânicas de fazenda
│   ├── Crafting/      # Sistema de coleta de recursos
│   ├── Building/      # Sistema de construção
│   ├── Dialogue/      # Sistema de diálogos
│   ├── NPC/           # Comportamento de NPCs
│   ├── HUD/           # Interface do usuário
│   ├── Drop_Items/    # Física de itens dropados
│   └── Audio/         # Controle de áudio
├── Sounds/            # Efeitos sonoros e músicas
├── Settings/          # Configurações do projeto
└── TextMesh Pro/      # Assets do TextMesh Pro
```

## 🚀 Como Executar

### Pré-requisitos
- Unity Hub instalado
- Unity Editor 6000.0.31f1 ou superior
- Git (para clonar o repositório)

### Passos

1. **Clone o repositório**
   ```bash
   git clone https://github.com/seu-usuario/CSJ_1.git
   ```

2. **Abra no Unity Hub**
   - Abra o Unity Hub
   - Clique em "Add" (Adicionar)
   - Navegue até a pasta do projeto clonado
   - Selecione a pasta raiz do projeto

3. **Aguarde a importação**
   - O Unity irá importar todos os assets e pacotes
   - Isso pode levar alguns minutos na primeira vez

4. **Execute o jogo**
   - Abra a cena principal em `Assets/Scenes/`
   - Pressione o botão Play no editor

## 🎨 Características Técnicas

### Sistema de Física Customizado
- **Queda de Madeira**: Sistema de física simulada com gravidade, quiques e amortecimento
- **Cálculo Dinâmico de Posição**: Adaptação automática à altura de instanciação
- **Movimento Horizontal Aleatório**: Variação na direção de queda para naturalismo

### Sistema de Animação
- Estados de animação complexos com transições suaves
- Animações contextuais baseadas na ferramenta equipada
- Sistema de recuperação após receber dano

### Sistema de Recursos
- Limites configuráveis para cada tipo de recurso
- Sistema de barra de preenchimento visual
- Feedback sonoro para ações

## 🔧 Scripts Principais

| Script | Descrição |
|--------|-----------|
| `Character.cs` | Controla movimento, input e estados do jogador |
| `CharAnim.cs` | Gerencia animações e eventos de animação |
| `PlayerInventory.cs` | Sistema de inventário e recursos |
| `Wood_Log.cs` | Física customizada para queda de troncos |
| `TreeChop.cs` | Mecânica de corte de árvores |
| `SlotFarm.cs` | Sistema de plantio e crescimento |
| `Skeleton.cs` | IA de inimigos |
| `DialogueControl.cs` | Sistema de diálogo |
| `HUDController.cs` | Atualização da interface |

## 🎯 Roadmap

- [ ] Sistema de save/load
- [ ] Mais tipos de culturas
- [ ] Sistema de crafting expandido
- [ ] Mais variedade de inimigos
- [ ] Sistema de progressão/níveis
- [ ] Clima dinâmico
- [ ] Ciclo dia/noite
- [ ] Mais NPCs e missões
- [ ] Sistema de pets/companheiros
- [ ] Melhorias visuais e efeitos de partículas

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Fazer um Fork do projeto
2. Criar uma Branch para sua feature (`git checkout -b feature/NovaFuncionalidade`)
3. Commit suas mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
4. Push para a Branch (`git push origin feature/NovaFuncionalidade`)
5. Abrir um Pull Request

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 👤 Autor

Desenvolvido com ❤️ por Patrique Rodrigues Nascimento

---

<div align="center">

**⭐ Se você gostou do projeto, considere dar uma estrela!**

</div>

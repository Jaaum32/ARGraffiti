# AR Graffiti

Aplicativo Android de **realidade aumentada** que transforma qualquer parede em tela de grafite: a câmera detecta superfícies verticais e, com um toque, uma arte é "pintada" na parede no tamanho real, alinhada à superfície.

Projeto acadêmico desenvolvido na **UTFPR** (2025) com **Unity 6** e **AR Foundation / ARCore**.

| | | |
|:---:|:---:|:---:|
| <img src="Assets/Images/amarelo.png" width="220"> | <img src="Assets/Images/carinha.png" width="160"> | <img src="Assets/Images/forever.png" width="180"> |
| <img src="Assets/Images/jinx.png" width="120"> | <img src="Assets/Images/rostinho.jpg" width="120"> | <img src="Assets/Images/sla.png" width="180"> |

---

## Sumário

- [Como funciona](#como-funciona)
- [Tecnologias e versões](#tecnologias-e-versões)
- [Requisitos](#requisitos)
- [Replicando o ambiente](#replicando-o-ambiente)
- [Testando no editor (sem celular)](#testando-no-editor-sem-celular)
- [Gerando o APK para Android](#gerando-o-apk-para-android)
- [Adicionando novas artes](#adicionando-novas-artes)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Problemas comuns](#problemas-comuns)

---

## Como funciona

1. O **AR Session** e o **XR Origin** iniciam o rastreamento do ambiente via ARCore.
2. O `ARPlaneManager` detecta planos (chão, mesas, paredes) enquanto o usuário move o celular.
3. Ao tocar na tela, o script [`GraffitiPlacer.cs`](Assets/Scripts/GraffitiPlacer.cs) (no objeto **XR Origin**) faz um *raycast* com o `ARRaycastManager` contra os planos detectados.
4. Se o plano atingido for **vertical** (uma parede), uma arte é sorteada da coleção e instanciada:
   - um `Plane` recebe o material da arte;
   - a escala é calculada a partir da largura/altura configuradas (`valor × 0,0005` sobre o Plane de 10 m do Unity → **`valor × 0,5 cm`**);
   - o objeto é rotacionado para ficar de frente, seguindo a normal da parede, e afastado **1 mm** dela para evitar *z-fighting*.
5. No editor, o clique do mouse substitui o toque, o que permite testar com o XR Simulation.

### Coleção de artes configurada na cena

| Material | Largura × Altura (configurado) | Tamanho na parede |
|---|---|---|
| `mat_amarelo` | 142 × 56 | ~71 × 28 cm |
| `mat_carinha` | 128 × 96 | ~64 × 48 cm |
| `mat_forever` | 120 × 68 | ~60 × 34 cm |
| `mat_jinx` | 92 × 130 | ~46 × 65 cm |
| `mat_rostinho` | 80 × 80 | ~40 × 40 cm |
| `mat_sla` | 128 × 73 | ~64 × 37 cm |

> Os materiais usam o shader **URP/Lit** com superfície **Transparent**, então PNGs com fundo transparente ficam bem recortados na parede.

---

## Tecnologias e versões

| Componente | Versão |
|---|---|
| Unity Editor | **6000.0.46f1** (Unity 6) |
| Universal Render Pipeline (URP) | 17.0.4 |
| AR Foundation | 6.0.6 |
| Google ARCore XR Plugin | 6.0.6 |
| XR Interaction Toolkit | 3.0.8 |
| OpenXR Plugin | 1.14.3 |
| Input System | 1.14.0 |
| XR Simulation Environments | 2.0.1 (incluído em [`ContentPackages/`](ContentPackages)) |

As versões exatas de todos os pacotes estão travadas em [`Packages/manifest.json`](Packages/manifest.json) e [`Packages/packages-lock.json`](Packages/packages-lock.json). O Unity baixa tudo sozinho ao abrir o projeto.

### Configurações de Player (Android)

| Configuração | Valor |
|---|---|
| Package name | `br.edu.utfpr.casadamaejoana` |
| Minimum API Level | **Android 9.0 (API 28)** |
| Scripting Backend | IL2CPP |
| Arquitetura | ARM64 |
| Graphics API | OpenGL ES 3 |
| Color Space | Linear |
| XR Plug-in (Android) | ARCore |
| XR Plug-in (Desktop/Editor) | XR Simulation |

---

## Requisitos

**No computador**
- [Unity Hub](https://unity.com/download)
- **Unity 6000.0.46f1** com os módulos:
  - ✅ Android Build Support
  - ✅ OpenJDK
  - ✅ Android SDK & NDK Tools
- Git

> Dica: no Unity Hub, se a versão não aparecer na lista, use o [arquivo de versões da Unity](https://unity.com/releases/editor/archive) e clique em **Install** na 6000.0.46f1. O Hub abre direto na instalação.

**No celular**
- Android **9 ou superior**, 64 bits
- Aparelho [compatível com ARCore](https://developers.google.com/ar/devices), com o app **Google Play Services for AR** instalado
- Depuração USB ativada (Opções do desenvolvedor → Depuração USB)

---

## Replicando o ambiente

```bash
git clone https://github.com/Jaaum32/ARGraffiti.git
```

1. Abra o **Unity Hub** → **Add** → **Add project from disk** e selecione a pasta clonada.
2. Se o Hub avisar que a versão não está instalada, instale a **6000.0.46f1** com os módulos listados acima.
3. Abra o projeto. Na primeira vez o Unity gera a pasta `Library/` e baixa os pacotes, o que pode levar alguns minutos.
4. Abra a cena **`Assets/Scenes/SampleScene.unity`**.

Pronto: não há chaves, contas ou pacotes externos para configurar.

---

## Testando no editor (sem celular)

O projeto já vem com o **XR Simulation** habilitado para a plataforma Desktop, que simula um ambiente 3D com paredes.

1. Confira em **Edit → Project Settings → XR Plug-in Management → aba Desktop** que **XR Simulation** está marcado.
2. Dê **Play**.
3. Navegue pelo ambiente simulado (botão direito do mouse + **WASD**) até as paredes serem detectadas.
4. **Clique** numa parede para aplicar um grafite.

Para trocar o ambiente simulado: **Window → XR → AR Foundation → XR Environment**.

---

## Gerando o APK para Android

1. **File → Build Profiles** (ou *Build Settings*) → selecione **Android** → **Switch Platform**.
2. Confirme que `Assets/Scenes/SampleScene` está na lista de cenas.
3. Conecte o celular via USB (com depuração ativada).
4. Clique em **Build And Run**. O APK é gerado, instalado e aberto no aparelho.

Ao abrir o app, aponte a câmera para uma parede bem iluminada e com alguma textura, mova o celular devagar até a parede ser detectada e toque nela.

---

## Adicionando novas artes

1. Coloque a imagem (de preferência **PNG com fundo transparente**) em `Assets/Images/`.
2. Duplique um dos materiais em `Assets/Materials/` (ex.: `mat_sla`) e troque a textura **Base Map** pela nova imagem.
3. Selecione o objeto **XR Origin** na cena → componente **Graffiti Placer** → **Graffiti Collection** → **+**.
4. Arraste o material novo e preencha **Width** e **Height**. Cada unidade vale 0,5 cm na parede; mantenha a proporção da imagem.

---

## Estrutura do projeto

```
ARGraffiti/
├── Assets/
│   ├── Images/          # Artes de grafite (texturas)
│   ├── Materials/       # Um material URP transparente por arte
│   ├── Prefabs/         # Plane base do grafite e plano de debug do AR
│   ├── Scenes/          # SampleScene (cena principal)
│   ├── Scripts/
│   │   ├── Graffiti.cs        # Dados de uma arte (material + dimensões)
│   │   └── GraffitiPlacer.cs  # Raycast em paredes e instanciação do grafite
│   ├── Settings/        # Assets do URP
│   ├── XR/              # Configuração de loaders (ARCore, XR Simulation, OpenXR)
│   └── XRI/             # Configurações do XR Interaction Toolkit
├── ContentPackages/     # Ambientes do XR Simulation (pacote local)
├── Packages/            # manifest.json e lock de pacotes
└── ProjectSettings/     # Configurações do projeto e do Player
```

---

## Problemas comuns

| Problema | Solução |
|---|---|
| Erro de pacote `com.unity.xr-content.xr-sim-environments` não encontrado | Verifique se a pasta `ContentPackages/` veio no clone; o manifest aponta para o `.tgz` dentro dela. |
| A parede não é detectada | Ambientes com pouca luz ou paredes lisas e brancas dificultam o rastreamento. Tente uma parede com textura e mova o celular devagar. |
| Toque não faz nada | Só planos **verticais** recebem grafite; tocar no chão ou em mesas é ignorado de propósito. |
| "This device does not support AR" | O aparelho não está na lista do ARCore ou falta o Google Play Services for AR. |
| Build falha por SDK/NDK | Reinstale o módulo **Android SDK & NDK Tools** da mesma versão do editor pelo Unity Hub. |

---

Feito por [Jaaum32](https://github.com/Jaaum32).

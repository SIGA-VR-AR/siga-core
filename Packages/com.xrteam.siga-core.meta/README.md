# SIGA Core Meta

`com.xrteam.siga-core.meta` — implementação inicial dos contratos do [SIGA Core](../com.xrteam.siga-core/README.md) com o Meta XR Interaction SDK.

Um projeto instala o `com.xrteam.siga-core` e **uma** implementação. Este pacote oferece o prefab `PF_PlayerRig_Meta` e implementa o contrato `IGrabbable`.

## Dependências

| Pacote | Versão |
|---|---|
| `com.xrteam.siga-core` | 1.0.0 |
| `com.meta.xr.sdk.interaction.ovr` | 210.0.0 |

O pacote `com.meta.xr.sdk.interaction.ovr` instala também o Interaction SDK e o Core SDK do Meta. Os módulos nativos AI e Physics 2D são declarados para compilar o SDK mesmo em projetos sem esses módulos.

## Instalação

Antes de resolver as dependências do Meta XR SDK, adicione o registry com escopo do Meta ao `Packages/manifest.json`:

```json
"scopedRegistries": [
  {
    "name": "Meta XR",
    "url": "https://npm.developer.oculus.com",
    "scopes": ["com.meta.xr.sdk"]
  }
]
```

Adicione o `com.xrteam.siga-core` primeiro e, em seguida, instale `com.xrteam.siga-core.meta`. Consulte as [URLs Git e o fluxo de atualização](../../README.md#instalação-pelo-unity-package-manager-url-git).

O Package Manager resolve `com.meta.xr.sdk.interaction.ovr` pelo registry do Meta.

## Rig do jogador

O [`PF_PlayerRig_Meta`](Prefabs/Player/PF_PlayerRig_Meta.prefab) combina os prefabs `OVRCameraRig` e `OVRComprehensiveInteractionRig` do Meta XR SDK. Ele inclui uma câmera XR, rastreamento e visualização das duas mãos e dos controles, e interactors para pegar objetos. O foco desta versão é o grab: os interactors de poke e ray estão desabilitados, e o prefab não configura locomoção nem `ScreenFader`.

1. No projeto consumidor, configure **XR Plug-in Management** para Android (por exemplo, OpenXR com o grupo de recursos **Meta XR**) e defina **Hand Tracking Support** como **Controllers and Hands** nas configurações do Meta. O prefab não altera as configurações do projeto.
2. Na janela **Project**, arraste o prefab de `Packages > SIGA Core Meta > Prefabs > Player` para a cena. Deixe apenas um rig XR ativo e desative a câmera e o `AudioListener` da cena inicial, se houver.
3. Configure um objeto para grab com o assistente **Add Grab Interaction** do Meta e adicione `MetaGrabbable` ao GameObject que contém o `Grabbable`. O rig fornece os interactors do jogador; os objetos da cena ainda precisam dos seus próprios interactables.
4. Para personalizar o rig, crie um **Prefab Variant** em `Assets/_Project/Prefabs/Player/PF_PlayerRig.prefab`, em vez de alterar o prefab do pacote.

## Componentes

| Contrato | Componente | Uso |
|---|---|---|
| `IGrabbable` | `MetaGrabbable` | Adicione ao GameObject que tem o `Oculus.Interaction.Grabbable` (adicionado automaticamente). |

O projeto acessa o objeto pela interface `SIGA.Core.Interaction.IGrabbable`. O `MetaGrabbable` observa os eventos do `Grabbable`, então funciona com qualquer interactable de grab do Meta (mão, controle, distância e ray) que encaminhe os eventos a ele. Os interactables costumam ficar em objetos filhos, e o campo **Pointable Element** de cada um deve apontar para o `Grabbable`. O `HandGrabInteractable` e o `DistanceHandGrabInteractable` preenchem esse campo sozinhos com o `Grabbable` do objeto pai; nos demais, configure-o no Inspector (o assistente **Add Grab Interaction** do Meta já faz isso).

O estado dos contratos está em [Documentation~/Coverage.md](Documentation~/Coverage.md).

## Estrutura

```text
com.xrteam.siga-core.meta/
├── Runtime/                  Assembly SIGA.Core.Meta e MetaGrabbable
├── Prefabs/Player/           PF_PlayerRig_Meta.prefab
├── Tests/
│   └── Runtime/              Testes de contrato (SIGA.Core.Meta.Tests)
├── Documentation~/
│   └── Coverage.md           Cobertura dos contratos
├── package.json
├── README.md
├── CHANGELOG.md
└── LICENSE.md
```

## Testes

Os testes deste pacote herdam os testes de contrato do `com.xrteam.siga-core`. Para executá-los, os dois pacotes precisam estar em `testables` no `Packages/manifest.json` do projeto:

```json
"testables": [
  "com.xrteam.siga-core",
  "com.xrteam.siga-core.meta"
]
```

## Licença

Distribuído sob a licença MIT. Consulte [LICENSE.md](LICENSE.md).

# SIGA Core Meta

`com.xrteam.siga-core.meta` — implementação inicial dos contratos do [SIGA Core](../com.xrteam.siga-core/README.md) com o Meta XR Interaction SDK.

Um projeto instala o `com.xrteam.siga-core` e **uma** implementação. Este pacote implementa atualmente apenas `IGrabbable`; não inclui rig, prefabs, Settings ou Samples.

## Dependências

| Pacote | Versão |
|---|---|
| `com.xrteam.siga-core` | 1.0.0 |
| `com.meta.xr.sdk.interaction.ovr` | 210.0.0 |

O pacote `com.meta.xr.sdk.interaction.ovr` instala também o Interaction SDK e o Core SDK do Meta. O Core SDK inclui a integração com OVR necessária para um futuro rig Meta.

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

Adicione o `com.xrteam.siga-core` ao projeto primeiro (por registry da equipe ou URL Git) e, em seguida, instale `com.xrteam.siga-core.meta`. Ao usar URL Git, as duas entradas devem apontar para a mesma tag:

```json
"dependencies": {
  "com.xrteam.siga-core": "https://github.com/<org>/SIGA-Core.git?path=/Packages/com.xrteam.siga-core#v1.0.0",
  "com.xrteam.siga-core.meta": "https://github.com/<org>/SIGA-Core.git?path=/Packages/com.xrteam.siga-core.meta#v1.0.0"
}
```

O Package Manager resolve `com.meta.xr.sdk.interaction.ovr` pelo registry do Meta.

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

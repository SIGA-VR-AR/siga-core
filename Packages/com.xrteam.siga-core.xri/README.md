# SIGA Core XRI

`com.xrteam.siga-core.xri` — implementação dos contratos do [SIGA Core](../com.xrteam.siga-core/README.md) com o XR Interaction Toolkit (XRI) e o XR Hands.

Um projeto instala o `com.xrteam.siga-core` e **uma** implementação. Use este pacote quando o projeto for baseado no XRI; para o Meta XR SDK, use o `com.xrteam.siga-core.meta`.

## Dependências

| Pacote | Versão |
|---|---|
| `com.xrteam.siga-core` | 1.0.0 |
| `com.unity.xr.interaction.toolkit` (XRI) | 3.6.1 |
| `com.unity.xr.hands` (XR Hands) | 1.9.0 |

O XRI e o XR Hands são instalados automaticamente pelo Package Manager. O `com.xrteam.siga-core` precisa ser adicionado ao projeto **antes** deste pacote quando a instalação é feita por URL Git (veja o [README do repositório](../../README.md#instalação-em-um-projeto)).

## Componentes

| Contrato | Componente | Uso |
|---|---|---|
| `IGrabbable` | `XRIGrabbable` | Adicione a um objeto com `XRGrabInteractable` (adicionado automaticamente). |

O estado de cada contrato está em [Documentation~/Coverage.md](Documentation~/Coverage.md).

## Estrutura

```
com.xrteam.siga-core.xri/
├── Runtime/                  Assembly SIGA.Core.XRI
│   ├── AssemblyInfo.cs       Marca a assembly como implementação ([assembly: SIGAImplementation("XRI")])
│   └── Interaction/          XRIGrabbable
├── Tests/
│   └── Runtime/              Testes de contrato (SIGA.Core.XRI.Tests)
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
  "com.xrteam.siga-core.xri"
]
```

## Licença

Distribuído sob a licença MIT. Consulte [LICENSE.md](LICENSE.md).

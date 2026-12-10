# SIGA Core

`com.xrteam.siga-core` — contratos e lógica independente de SDK da base SIGA para aplicações VR em Unity.

> Este pacote **requer um pacote de implementação** (`com.xrteam.siga-core.xri` ou `com.xrteam.siga-core.meta`). A arquitetura completa, a instalação e o fluxo de um novo projeto estão no [README do repositório](../../README.md).

## O que é o SIGA Core

O SIGA Core é um pacote Unity (UPM — Unity Package Manager) que reúne o que é comum a diferentes jogos e aplicações VR e não depende de um SDK XR: os **contratos** (interfaces) que os pacotes de implementação cumprem e a lógica reutilizável que funciona com qualquer SDK. Ele **não é um projeto Unity completo**: é instalado em outros projetos pelo Package Manager.

- Versão mínima do Unity: **6000.6** (Unity 6.6)
- Linguagem: C#
- Dispositivos-alvo dos projetos consumidores: Meta Quest 2 e Meta Quest 3

Princípios do pacote:

- Independente de projetos específicos.
- Namespaces organizados sob `SIGA.Core`.
- **Sem dependência de SDK XR** (XR Interaction Toolkit, XR Hands, Meta XR SDK): nenhuma assembly do pacote os referencia. O módulo nativo `UnityEngine.XR` é permitido.
- Contratos desenhados a partir do que o projeto precisa, não como cópia da API de um SDK.
- Sem dependência obrigatória de URP.
- Sem funcionalidades multiplayer.

## Funcionalidades

| Área | Componente | Para que serve |
|---|---|---|
| Contratos | `IGrabbable` | Objeto que o jogador pega e solta, implementado pelos pacotes de SDK |
| Serviços | `SIGAServices` | Registro central dos serviços globais implementados pelos pacotes de SDK |
| Serviços | `SIGAImplementationAttribute` | Identifica a assembly de um pacote de implementação |
| Editor | Validação da implementação | Avisa quando nenhuma implementação está instalada e mostra erro quando há mais de uma (menu **Tools > SIGA Core > Validate Implementation**) |
| Testes | `GrabbableContractTests` | Testes de contrato herdados por cada pacote de implementação |
| Cenas | `ScreenFader` | Cortina presa à cabeça que cobre a visão durante trocas e carregamentos |
| Cenas | `SceneLoader` | Carregamento assíncrono (único ou aditivo) com cortina, espera de FPS estável e aquecimento opcional |
| Cenas | `ScenePrewarmer` | Renderiza a cena fora da tela para evitar travadas na primeira olhada |
| Jogador | `PlayerTeleporter` | Leva o jogador a um ponto, colocando a cabeça sobre o destino |
| Jogador | `InactivityMonitor` | Detecta quando o jogador fica parado sem agir (base para dicas) |
| Configuração | `XRPerformanceConfigurator` | Aplica a renderização foveada pela API XR do Unity |
| Utilitários | `ResultFeedback` | Feedback de acerto/erro com cor e som |
| Utilitários | `TriggerRelay` | Repassa eventos de trigger de um Collider em outro objeto |
| Utilitários | `PerformanceHud` | FPS e tempo de quadro dentro do headset (desenvolvimento) |
| Utilitários | `CameraDiagnostics` | Relatório de câmeras e AudioListeners (menu **Tools > SIGA Core > Diagnose Cameras**) |
| Utilitários | `FrameRateUtility`, `XRDisplayUtility` | Espera de FPS estável e acesso ao display XR |

Detalhes de uso de cada componente em [Documentation~/index.md](Documentation~/index.md).

### Dependências

| Pacote | Versão | Usado por |
|---|---|---|
| `com.unity.modules.audio`, `com.unity.modules.physics`, `com.unity.modules.xr` | 1.0.0 (módulos nativos) | Todo o pacote |

Não há dependência de URP, OpenXR ou de SDKs XR; o provedor XR (ex.: OpenXR) é escolhido pelo projeto consumidor, e o SDK de interação vem do pacote de implementação.

## Instalação

A instalação em projetos (URL Git, registry e desenvolvimento local) está descrita no [README do repositório](../../README.md#instalação-em-um-projeto). Adicione este pacote **antes** do pacote de implementação.

## Atualizando o pacote durante o desenvolvimento

Pacotes instalados a partir do disco (`file:`) são referenciados **no local**, sem cópia. Portanto:

- Alterações feitas nos arquivos do pacote são detectadas automaticamente quando o Unity Editor recebe o foco, e os scripts são recompilados.
- Caso as mudanças não apareçam, use **Assets > Refresh** (`Ctrl+R`).
- Alterações no `package.json` (ex.: versão, descrição) são aplicadas após o refresh; se necessário, reabra o Package Manager.
- Os arquivos `.meta` são gerados pelo Unity dentro da pasta do pacote e **devem ser versionados** junto com ele.

Ao publicar uma nova versão (todos os pacotes do repositório são publicados juntos):

1. Atualize o campo `version` no `package.json` de cada pacote (SemVer) e a versão do `com.xrteam.siga-core` declarada nas dependências dos pacotes de implementação.
2. Atualize `SIGACoreInfo.PackageVersion` em `Runtime/SIGACoreInfo.cs` com o mesmo valor.
3. Registre as mudanças no `CHANGELOG.md` de cada pacote.

## Estrutura de pastas

```
com.xrteam.siga-core/
├── Runtime/                  Código de runtime (assembly SIGA.Core)
│   ├── SIGA.Core.asmdef
│   ├── SIGACoreInfo.cs       Informações do pacote (nome e versão)
│   ├── SIGAImplementationAttribute.cs
│   ├── Interaction/          Contratos de interação (IGrabbable)
│   ├── Services/             SIGAServices
│   ├── Bootstrap/            Inicialização da aplicação
│   ├── Configuration/        XRPerformanceConfigurator
│   ├── Scenes/               ScreenFader (+ SH_ScreenFade.shader), SceneLoader, ScenePrewarmer
│   ├── Events/               Eventos
│   ├── Player/               PlayerTeleporter, InactivityMonitor
│   ├── Audio/                Áudio
│   └── Utilities/            ResultFeedback, PerformanceHud, diagnósticos e utilitários
├── Editor/                   Código exclusivo do Editor (assembly SIGA.Core.Editor)
│   ├── SIGA.Core.Editor.asmdef
│   ├── CameraDiagnosticsMenu.cs
│   └── ImplementationValidator.cs
├── Tests/
│   └── Runtime/              Testes PlayMode (assembly SIGA.Core.Tests), espelhando Runtime/,
│                             incluindo os testes de contrato
├── Documentation~/           Documentação (ignorada pelo importador do Unity)
├── package.json              Manifesto do pacote UPM
├── README.md
├── CHANGELOG.md
└── LICENSE.md                Licença MIT
```

Pastas vazias previstas na estrutura do pacote podem ser mantidas com um arquivo `.gitkeep` e o `.meta` da pasta, ambos versionados. O `.gitkeep` pode ser removido quando a pasta receber conteúdo.

### Assemblies e namespaces

| Assembly           | Pasta            | Plataformas | Namespace raiz     |
|--------------------|------------------|-------------|--------------------|
| `SIGA.Core`        | `Runtime/`       | Todas       | `SIGA.Core`        |
| `SIGA.Core.Editor` | `Editor/`        | Editor      | `SIGA.Core.Editor` |
| `SIGA.Core.Tests`  | `Tests/Runtime/` | Todas (só com o Test Framework) | `SIGA.Core.Tests` |

Subpastas devem seguir o namespace correspondente, por exemplo `Runtime/Audio` → `SIGA.Core.Audio`.

## Testes

Os testes PlayMode ficam em `Tests/Runtime` e só são compilados quando o projeto tem o **Test Framework** (`com.unity.test-framework`); sem ele, o assembly de testes é ignorado e o pacote funciona normalmente.

Para executá-los no projeto de desenvolvimento, adicione ao `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.unity.test-framework": "1.8.0"
  },
  "testables": [
    "com.xrteam.siga-core",
    "com.xrteam.siga-core.xri"
  ]
}
```

Depois abra **Window > General > Test Runner**, aba **PlayMode**, e execute os testes. O `com.xrteam.siga-core` precisa estar em `testables` também para os testes dos pacotes de implementação, que herdam os testes de contrato deste pacote.

A cena `Tests/Runtime/Scenes/SIGACoreTestScene.unity` é incluída na lista de build apenas durante o teste do `SceneLoader` e removida em seguida.

## Uso

```csharp
using SIGA.Core;
using UnityEngine;

Debug.Log($"{SIGACoreInfo.DisplayName} {SIGACoreInfo.CurrentVersion}");
```

## Licença

Distribuído sob a licença MIT. Consulte [LICENSE.md](LICENSE.md).

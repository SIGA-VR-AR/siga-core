# Changelog

Todas as mudanças relevantes deste pacote são documentadas neste arquivo.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e o projeto adota o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

## Unreleased

### Alterado

- **Pacote renomeado de `com.xrteam.xr-core` (XR Core) para `com.xrteam.siga-core` (SIGA Core).** Assemblies e namespaces passaram de `XR.Core` para `SIGA.Core` (`SIGA.Core`, `SIGA.Core.Editor`, `SIGA.Core.Tests`), e `XRCoreInfo` passou a se chamar `SIGACoreInfo`.
- Repositório reorganizado em `Packages/`: este pacote fica em `Packages/com.xrteam.siga-core`.
- O pacote passa a conter apenas contratos e lógica que não depende de SDK. O XR Interaction Toolkit e o XR Hands deixaram de ser dependências; o antigo assembly `XR.Core.Interaction` foi movido para o pacote `com.xrteam.siga-core.xri` como `SIGA.Core.XRI`.
- Shader renomeado para `Hidden/SIGA Core/Screen Fade`, menu para **Tools > SIGA Core** e prefixo das mensagens de log para `[SIGA Core]`.
- Titular do copyright definido como Lucas de Lagos e campo `author` adicionado ao `package.json`.
- Dependências dos módulos nativos `com.unity.modules.audio`, `com.unity.modules.physics` e `com.unity.modules.xr`.
- Arquivo do shader de cortina renomeado de `ScreenFade.shader` para `SH_ScreenFade.shader`, seguindo o prefixo `SH_` da arquitetura base. O GUID e o nome `Hidden/SIGA Core/Screen Fade` foram mantidos, então as referências existentes continuam válidas.
- Campo interno `SIGAServices._services` renomeado para `Services`, seguindo a convenção de campos `static readonly`.

### Adicionado

- `SIGAServices`: registro central dos serviços globais implementados pelos pacotes de SDK.
- `SIGAImplementationAttribute`: identifica a assembly de um pacote de implementação.
- Validação no Editor (**Tools > SIGA Core > Validate Implementation**): avisa quando nenhuma implementação está instalada e mostra erro quando há mais de uma.
- Contrato `IGrabbable` e testes de contrato `GrabbableContractTests`, herdados por cada pacote de implementação.
- `ScreenFader` e shader de cortina presa à cabeça, compatível com Built-in e URP.
- `SceneLoader`: carregamento assíncrono de cenas com cortina, espera de FPS estável e aquecimento opcional.
- `ScenePrewarmer`: renderização fora da tela para aquecer shaders e texturas.
- `PlayerTeleporter`: teleporte que posiciona a cabeça do jogador sobre o destino.
- `InactivityMonitor`: detecção de inatividade do jogador.
- `XRPerformanceConfigurator`: foveação pela API XR do Unity.
- `ResultFeedback`: feedback de acerto e erro com cor e som.
- `TriggerRelay`, `FrameRateUtility`, `XRDisplayUtility`, `PerformanceHud` e `CameraDiagnostics`.
- Menu **Tools > SIGA Core > Diagnose Cameras**.
- Testes PlayMode (`SIGA.Core.Tests`) cobrindo todos os componentes, compilados apenas quando o Test Framework está presente.

## [1.0.0] - 2026-12-01

### Adicionado

- Estrutura inicial do pacote UPM `com.xrteam.xr-core`.
- Assembly de runtime `XR.Core` e assembly de Editor `XR.Core.Editor`.
- Classe `XR.Core.XRCoreInfo` com nome e versão do pacote.
- Documentação inicial (`README.md` e `Documentation~/index.md`).
- Licença MIT (`LICENSE.md`).

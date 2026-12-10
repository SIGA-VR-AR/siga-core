# Changelog

Todas as mudanças relevantes deste pacote são documentadas neste arquivo.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e o projeto adota o [Versionamento Semântico](https://semver.org/lang/pt-BR/). Este pacote é versionado junto com o `com.xrteam.siga-core`.

## Unreleased

### Adicionado

- Estrutura inicial do pacote `com.xrteam.siga-core.xri`, com dependências do SIGA Core, do XR Interaction Toolkit 3.6.1 e do XR Hands 1.9.0.
- Assembly `SIGA.Core.XRI` (antigo `XR.Core.Interaction`), marcada como implementação do SIGA Core (`[assembly: SIGAImplementation("XRI")]`).
- `XRIGrabbable`: implementação do contrato `IGrabbable` sobre o `XRGrabInteractable`.
- Testes de contrato (`SIGA.Core.XRI.Tests`) herdando `GrabbableContractTests`.
- Tabela de cobertura dos contratos (`Documentation~/Coverage.md`).

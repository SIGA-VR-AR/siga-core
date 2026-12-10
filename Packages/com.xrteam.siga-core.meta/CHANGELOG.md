# Changelog

Todas as mudanças relevantes deste pacote são documentadas neste arquivo.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e o projeto adota o [Versionamento Semântico](https://semver.org/lang/pt-BR/). Este pacote é versionado junto com o `com.xrteam.siga-core`.

## Unreleased

### Adicionado

- Estrutura inicial do pacote `com.xrteam.siga-core.meta`, com dependências do SIGA Core e do Meta XR Interaction SDK 210.0.0.
- Assembly `SIGA.Core.Meta`, marcada como implementação do SIGA Core (`[assembly: SIGAImplementation("Meta")]`).
- `MetaGrabbable`: implementação do contrato `IGrabbable` sobre `Oculus.Interaction.Grabbable`.
- `PF_PlayerRig_Meta`: prefab com câmera XR, mãos, controles e grab, baseado nos prefabs do Meta XR SDK.
- Dependências dos módulos nativos AI e Physics 2D exigidas pelo Meta XR SDK.
- Testes de contrato (`SIGA.Core.Meta.Tests`), incluindo o comportamento com duas mãos.
- Tabela de cobertura dos contratos (`Documentation~/Coverage.md`).

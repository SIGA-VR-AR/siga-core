# Instruções do GitHub Copilot

## Consulta de skills

- Antes de responder ou começar a executar qualquer novo pedido, consulte as skills do repositório em `.agents/skills/`. Confira os nomes e as descrições nos arquivos `SKILL.md` para identificar quais se aplicam à tarefa.
- Use as skills relevantes mesmo quando o usuário não as mencionar. Carregue cada skill aplicável, leia seu `SKILL.md` e siga o fluxo indicado antes de executar a parte correspondente da tarefa.
- Se nenhuma skill for relevante, prossiga normalmente.

## Contexto e limites dos pacotes

- O SIGA Core é uma base reutilizável de VR para Meta Quest 2 e 3, distribuída como pacotes UPM em `Packages/`. A raiz do repositório não é um projeto Unity executável. Consulte o campo `unity` dos manifestos para confirmar a versão mínima do Editor (Unity 6.6).
- `com.xrteam.siga-core` (`SIGA.Core`) contém os contratos e a lógica compartilhada. Mantenha-o independente de SDKs XR no código, no `package.json` e nos `.asmdef`; o módulo nativo `UnityEngine.XR` é permitido. Mantenha código exclusivo do Editor em `Editor/`, separado de `Runtime/`.
- `com.xrteam.siga-core.meta` (`SIGA.Core.Meta`) integra o Meta XR Interaction SDK e fornece `MetaGrabbable` e o prefab `PF_PlayerRig_Meta`. `com.xrteam.siga-core.xri` (`SIGA.Core.XRI`) integra XRI e XR Hands e fornece `XRIGrabbable`, mas não inclui um rig. Não trate recursos planejados como implementados.
- As implementações dependem do core e do SDK correspondente, nunca uma da outra. Cada projeto consumidor instala o core e apenas uma implementação, identificada pelo atributo de assembly `SIGAImplementation`.

## Alterações em código e assets

- Modele contratos a partir da necessidade do projeto, não da API de um SDK. Para comportamentos em objetos, siga o padrão de `IGrabbable`: o consumidor acessa a interface com `GetComponent<T>()`. Para serviços globais, reutilize `SIGAServices` e remova o registro quando o objeto que fornece o serviço for destruído.
- Ao alterar um contrato compartilhado, ajuste as duas implementações e seus testes de contrato. Quando um SDK não puder oferecer o comportamento, documente o motivo no `Documentation~/Coverage.md` da implementação e sinalize a limitação em runtime com aviso explícito ou `NotSupportedException`; não deixe operações silenciosamente sem efeito.
- Preserve os GUIDs dos assets existentes. Ao mover ou renomear um asset ou uma pasta, mova o `.meta` correspondente junto; versione os `.meta` gerados pela Unity para os novos assets importados. Personalizações do rig de um projeto consumidor devem usar um Prefab Variant, não alterar o prefab compartilhado.

## Validação no Unity

- Use um projeto Unity de desenvolvimento separado com dependências locais `file:` para o core e a implementação em teste. Para Meta, configure o registry do SDK conforme o [README do pacote Meta](../Packages/com.xrteam.siga-core.meta/README.md#instalação).
- Com o Unity Test Framework instalado, inclua o core e a implementação em `testables` no `Packages/manifest.json` do projeto de desenvolvimento. Execute os testes de `Tests/Runtime/` na aba **PlayMode** do **Window > General > Test Runner**. Para mudanças compartilhadas, valide com Meta e XRI separadamente.
- Para comportamento comum aos adaptadores, estenda os testes compartilhados (por exemplo, `GrabbableContractTests`) e mantenha os testes concretos nos respectivos pacotes. Para alterações de instalação ou integração, execute **Tools > SIGA Core > Validate Implementation**. Se não houver um projeto Unity compatível disponível, informe que a validação não foi executada.

## Documentação e releases

- Consulte o [README do repositório](../README.md) para arquitetura e instalação, e a [documentação do core](../Packages/com.xrteam.siga-core/Documentation~/index.md) para uso dos componentes. Atualize a documentação e a cobertura dos contratos quando o comportamento público mudar.
- Somente ao preparar uma release, sincronize a versão e a tag dos três pacotes, as dependências do core nas implementações e `SIGACoreInfo.PackageVersion`. Registre a release nos changelogs de cada pacote; mudanças incompatíveis em contratos exigem nova versão major (SemVer).

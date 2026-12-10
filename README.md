# SIGA Core

Base reutilizável para o desenvolvimento de aplicações VR em Unity, distribuída como pacotes do Unity Package Manager (UPM).

O SIGA-Core é dividido em um pacote de **contratos** e um pacote de **implementação** para cada SDK suportado. Cada projeto escolhe o SDK **antes de começar** e instala o SIGA-Core com **uma** implementação. Trocar de SDK durante o desenvolvimento não faz parte do fluxo previsto.

O objetivo dos pacotes de implementação é formar a base completa dos projetos, com o que é comum à equipe pronto e configurado. Atualmente, ambos oferecem o contrato de grab, e o pacote Meta também inclui um rig inicial do jogador. O que não estiver nos pacotes é desenvolvido no próprio projeto e, se passar a se repetir entre projetos, é promovido ao SIGA-Core (ver [Evolução do SIGA-Core](#evolução-do-siga-core)).

- Versão mínima do Unity: **6000.6** (Unity 6.6)
- Dispositivos-alvo: Meta Quest 2 e Meta Quest 3

## Pacotes

| Pacote | Conteúdo | Depende de | Situação |
|---|---|---|---|
| [`com.xrteam.siga-core`](Packages/com.xrteam.siga-core/README.md) | Contratos (interfaces), lógica que não depende de SDK, registro de serviços, validações de Editor e testes de contrato. | Apenas módulos da Unity | Disponível |
| [`com.xrteam.siga-core.xri`](Packages/com.xrteam.siga-core.xri/README.md) | Implementação XRI; atualmente oferece `IGrabbable` via `XRIGrabbable` (sem rig ou prefabs). | `siga-core` + XRI + XR Hands | Em construção |
| [`com.xrteam.siga-core.meta`](Packages/com.xrteam.siga-core.meta/README.md) | Implementação Meta: `IGrabbable` via `MetaGrabbable` e rig inicial com câmera XR, mãos, controles e grab. | `siga-core` + Meta XR Interaction SDK | Em construção |

Regras:

- O `siga-core` **não declara nenhum SDK XR** no `package.json`, e nenhuma assembly dele referencia um SDK. O módulo nativo `UnityEngine.XR` é permitido, pois funciona com qualquer provedor.
- Uma implementação depende apenas do `siga-core` e do seu SDK. Uma implementação **nunca** depende de outra.
- Os pacotes ficam neste repositório e são **versionados juntos** (mesma versão, mesma tag). Cada implementação declara no `package.json` a versão do `siga-core` com que é compatível.
- Um novo SDK (ex.: AR Foundation, PICO) entra como um novo pacote `com.xrteam.siga-core.<sdk>`, sem alterar os existentes.

## Estrutura do repositório

```text
SIGA-Core/
├── Packages/
│   ├── com.xrteam.siga-core/             ← contratos + lógica sem SDK
│   │   ├── Runtime/                      ← SIGA.Core
│   │   ├── Editor/                       ← SIGA.Core.Editor (validações)
│   │   ├── Tests/                        ← SIGA.Core.Tests (inclui os testes de contrato)
│   │   └── Documentation~/
│   ├── com.xrteam.siga-core.xri/         ← implementação XRI
│       ├── Runtime/                      ← SIGA.Core.XRI
│       ├── Tests/                        ← SIGA.Core.XRI.Tests
│       └── Documentation~/Coverage.md    ← cobertura dos contratos
│   └── com.xrteam.siga-core.meta/        ← implementação Meta
│       ├── Runtime/                      ← SIGA.Core.Meta
│       ├── Prefabs/Player/               ← PF_PlayerRig_Meta
│       ├── Tests/                        ← SIGA.Core.Meta.Tests
│       └── Documentation~/Coverage.md    ← cobertura dos contratos
├── README.md
└── LICENSE.md
```

Estrutura prevista para cada pacote de implementação quando estiver completo:

```text
com.xrteam.siga-core.<sdk>/
├── Runtime/                      ← SIGA.Core.<SDK>
├── Editor/                       ← SIGA.Core.<SDK>.Editor (validação do projeto)
├── Prefabs/                      ← PF_PlayerRig_<SDK> e prefabs prontos
├── Settings/                     ← input actions e presets
├── Samples~/                     ← cena inicial de exemplo
├── Tests/                        ← SIGA.Core.<SDK>.Tests
└── Documentation~/Coverage.md    ← cobertura dos contratos
```

## Instalação em um projeto

1. Definir o SDK do projeto (XRI ou Meta) a partir dos requisitos do cliente.
2. Criar o projeto Unity.
3. Adicionar o `com.xrteam.siga-core`.
4. Adicionar **uma** implementação: `com.xrteam.siga-core.xri` **ou** `com.xrteam.siga-core.meta`. O Package Manager instala o SDK correspondente.
5. Configurar o provedor XR no XR Plug-in Management e executar a validação (**Tools > SIGA Core > Validate Implementation**).
6. Para Meta, use o [rig do pacote](Packages/com.xrteam.siga-core.meta/README.md#rig-do-jogador) e, se precisar personalizá-lo, crie um Prefab Variant (`PF_PlayerRig`). Para XRI, configure o rig no próprio projeto.
7. Desenvolver o projeto.

### Instalação pelo Unity Package Manager (URL Git)

No Unity, abra **Window > Package Management > Package Manager**, clique em **+ > Add package from git URL...** e use a URL correspondente:

| Pacote | URL |
|---|---|
| `com.xrteam.siga-core` | `https://github.com/SIGA-VR-AR/siga-core.git?path=/Packages/com.xrteam.siga-core` |
| `com.xrteam.siga-core.meta` | `https://github.com/SIGA-VR-AR/siga-core.git?path=/Packages/com.xrteam.siga-core.meta` |
| `com.xrteam.siga-core.xri` | `https://github.com/SIGA-VR-AR/siga-core.git?path=/Packages/com.xrteam.siga-core.xri` |

Adicione primeiro o `com.xrteam.siga-core` e depois **somente uma** implementação (`.meta` ou `.xri`). Por exemplo, para XRI, as dependências em `Packages/manifest.json` ficam assim:

```json
"dependencies": {
  "com.xrteam.siga-core":     "https://github.com/SIGA-VR-AR/siga-core.git?path=/Packages/com.xrteam.siga-core",
  "com.xrteam.siga-core.xri": "https://github.com/SIGA-VR-AR/siga-core.git?path=/Packages/com.xrteam.siga-core.xri"
}
```

- Para Meta, use as mesmas entradas, substituindo a URL de `com.xrteam.siga-core.xri` pela URL de `com.xrteam.siga-core.meta` da tabela. Não instale as duas implementações no mesmo projeto.
- As URLs sem sufixo usam a branch padrão do repositório (`main`), que concentra as atualizações liberadas. A Unity registra o commit baixado em `Packages/packages-lock.json`; versione esse arquivo para que toda a equipe use o mesmo commit.
- Para receber as atualizações mais recentes da `main`, use **+ > Add package from git URL...** com a mesma URL (a Unity ignora o commit registrado nesse caso) e versione o `packages-lock.json` atualizado. Faça isso com o `siga-core` e a implementação juntos, para que fiquem no mesmo commit.
- **Sem registry, o `siga-core` não é baixado automaticamente:** o `package.json` aceita apenas versões, não URLs Git. Por isso, adicione o core explicitamente junto com a implementação.
- **Com registry com escopo** (OpenUPM para repositório público; Verdaccio ou serviço equivalente para repositório privado), basta declarar a implementação: o `siga-core` vem como dependência. O GitHub Packages não é compatível com os nomes de pacote da Unity (`com.xrteam.*`).
- **Meta XR SDK:** antes de instalar o `com.xrteam.siga-core.meta`, configure o registry oficial do Meta no `Packages/manifest.json`:

  ```json
  "scopedRegistries": [
    {
      "name": "Meta XR",
      "url": "https://npm.developer.oculus.com",
      "scopes": ["com.meta.xr.sdk"]
    }
  ]
  ```

  O pacote declara `com.meta.xr.sdk.interaction.ovr` como dependência; veja o [README do pacote Meta](Packages/com.xrteam.siga-core.meta/README.md) para os detalhes de instalação.
- **Uma implementação por projeto.** Instalar as duas não é suportado: a validação do `siga-core` mostra erro nesse caso e um aviso quando nenhuma implementação está instalada.

### Durante o desenvolvimento dos pacotes

Para editar os pacotes e ver o resultado na hora, referencie as pastas locais com caminhos relativos à pasta `Packages` do projeto de desenvolvimento:

```json
"dependencies": {
  "com.xrteam.siga-core":     "file:../../SIGA-Core/Packages/com.xrteam.siga-core",
  "com.xrteam.siga-core.xri": "file:../../SIGA-Core/Packages/com.xrteam.siga-core.xri"
},
"testables": [
  "com.xrteam.siga-core",
  "com.xrteam.siga-core.xri"
]
```

Para desenvolver a implementação Meta, substitua a dependência `.xri` por `.meta` e inclua o registry Meta mostrado acima. Em `testables`, substitua também `com.xrteam.siga-core.xri` por `com.xrteam.siga-core.meta`. Não instale as duas implementações no mesmo projeto.

Detalhes de atualização e publicação de versões no [README do `siga-core`](Packages/com.xrteam.siga-core/README.md).

## Arquitetura

### O que cada implementação entrega pronto

O quadro abaixo descreve o objetivo de cada pacote quando estiver completo. No estado atual, XRI e Meta implementam `IGrabbable`, e Meta oferece o `PF_PlayerRig_Meta` com câmera XR, mãos, controles e grab. Os demais itens do quadro ainda são planejados.

| Item | Descrição |
|---|---|
| Rig do jogador | `PF_PlayerRig_XRI` / `PF_PlayerRig_Meta`: câmera, controles e mãos (hand tracking com visual das mãos), interações (grab, poke, ray), locomoção (teleporte e giro) e `ScreenFader` já configurados. |
| Implementação dos contratos | Componentes e serviços que implementam todos os contratos do `siga-core`. |
| Prefabs prontos | Objetos interativos base (ex.: `PF_Grabbable_<SDK>`, `PF_Button_<SDK>`, `PF_Socket_<SDK>`) com os componentes do SDK e do contrato. |
| Configurações | Input actions, perfis de interação e presets recomendados para o SDK. |
| Registro automático | Serviços globais registrados sem configuração manual. |
| Validação do projeto | Menu do Editor que verifica provedor XR, plataforma e configurações exigidas pelo SDK. |
| Cena de exemplo | Sample importável com o rig e as mecânicas em uso. |
| Cobertura | `Documentation~/Coverage.md` com o estado de cada contrato. |

O rig e os prefabs dos pacotes oferecem as **mesmas mecânicas** pelos mesmos contratos; muda apenas o SDK por trás.

### Contratos e implementações

O `siga-core` define **contratos** com o que o projeto precisa saber ("foi pego", "foi solto", "teleportar para X"), sem mencionar SDKs. Os contratos são desenhados a partir da necessidade do projeto, e **não** como cópia da API de um SDK; caso contrário, o segundo SDK não se encaixa neles.

Há duas formas de conectar o projeto a uma implementação.

**Mecânicas em objetos** (pegar, soltar, apertar botão): o componente do pacote implementa a interface, e o projeto o encontra pela interface. Não há registro.

```csharp
// SIGA.Core  —  com.xrteam.siga-core (sem SDK)
public interface IGrabbable
{
    bool IsGrabbed { get; }
    event Action Grabbed;
    event Action Released;
}

// SIGA.Core.XRI  —  com.xrteam.siga-core.xri
[RequireComponent(typeof(XRGrabInteractable))]
public sealed class XRIGrabbable : MonoBehaviour, IGrabbable { /* usa XRGrabInteractable */ }

// Código do projeto (sem SDK)
public class Lever : MonoBehaviour
{
    void Awake()
    {
        var grabbable = GetComponent<IGrabbable>();
        grabbable.Grabbed  += OnGrab;
        grabbable.Released += OnRelease;
    }

    void OnGrab()    { /* regra da alavanca */ }
    void OnRelease() { /* ... */ }
}
```

A Unity não exibe campos de interface no Inspector; por isso, o projeto usa `GetComponent<IGrabbable>()` em vez de `[SerializeField]`.

**Serviços globais** (teleporte, posição do jogador, hápticos): não há um objeto onde procurar, então o `siga-core` oferece um registro central (`SIGAServices`), e a implementação se registra nele.

```csharp
// SIGA.Core.<SDK> — serviço sem dependência de cena:
// a Unity chama o método sozinha ao iniciar o jogo
static class MetaBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init() => SIGAServices.Register<IHaptics>(new MetaHaptics());
}

// SIGA.Core.<SDK> — serviço que depende de objetos da cena:
// um componente do rig se registra ao carregar e se remove ao ser destruído
public class XRIPlayer : MonoBehaviour, IPlayer
{
    void Awake()     => SIGAServices.Register<IPlayer>(this);
    void OnDestroy() => SIGAServices.Unregister<IPlayer>(this);
}

// Código do projeto
SIGAServices.Get<IPlayer>().TeleportTo(destino);
```

Cada implementação marca a sua assembly com `[assembly: SIGAImplementation("<SDK>")]`, o que permite ao `siga-core` validar no Editor que há exatamente uma implementação instalada.

### Cobertura e testes de contrato

- **Cada implementação implementa todos os contratos** do `siga-core` da mesma versão.
- **Exceções são explícitas.** Se uma mecânica não puder ser implementada em um SDK, ela é registrada no `Coverage.md` do pacote com o motivo e, em tempo de execução, gera uma mensagem clara (`NotSupportedException` com descrição ou `Debug.LogWarning`). Um método que silenciosamente não faz nada não é permitido. Quando a ausência for legítima, o contrato pode expor uma verificação de suporte (ex.: `IsSupported`).
- **Testes de contrato.** O `siga-core` fornece classes de teste abstratas (ex.: `GrabbableContractTests`) que cada implementação herda e executa. Uma versão só é publicada quando todas as implementações passam nos testes ou têm a exceção documentada.

### Uso no projeto

- A lógica do projeto usa apenas os contratos do `SIGA.Core`; a assembly de lógica do projeto referencia `SIGA.Core`, nunca o SDK nem `SIGA.Core.<SDK>`.
- O SDK é usado diretamente apenas para o que o SIGA-Core não cobre e é específico do projeto, em uma assembly de integração própria do projeto.
- Como o SDK é fixo no projeto, prefabs do projeto podem usar diretamente os componentes e prefabs do pacote de implementação, sem variantes por SDK.

### Evolução do SIGA-Core

1. Uma necessidade nova surge em um projeto e é desenvolvida nele.
2. Se ela se repetir em outro projeto, ou claramente for se repetir, é proposta como contrato do SIGA-Core. Critérios: ser genérica, não depender de um cliente e ser útil a vários projetos.
3. O contrato é criado no `siga-core` e implementado em todos os pacotes de implementação (ou registrado como exceção no `Coverage.md`), com testes de contrato.
4. Os pacotes são publicados juntos em nova versão, com registro no `CHANGELOG.md` de cada pacote. Mudanças incompatíveis em contratos exigem nova versão major (SemVer).
5. Os projetos que tinham a versão local migram para o contrato ao atualizar o SIGA-Core.

## Migração do XR-Core

O SIGA-Core substitui o antigo pacote `com.xrteam.xr-core` (XR Core).

- [x] Renomear o pacote para `com.xrteam.siga-core` e as assemblies e namespaces de `XR.Core` para `SIGA.Core`.
- [x] Reorganizar o repositório na estrutura `Packages/`.
- [x] Mover `XR.Core.Interaction` para `com.xrteam.siga-core.xri` como `SIGA.Core.XRI` e remover XRI e XR Hands do `package.json` do core.
- [x] Criar o `SIGAServices`, o atributo `SIGAImplementation` e a validação de implementação no Editor.
- [x] Primeiro contrato: `IGrabbable`, com `XRIGrabbable` e testes de contrato.
- [ ] Demais contratos (jogador/teleporte, hápticos, poke, socket).
- [ ] Montar o `PF_PlayerRig_XRI` e os prefabs prontos.
- [x] Criar o `com.xrteam.siga-core.meta` com `MetaGrabbable` e testes de contrato para validar o contrato de grab no Meta XR SDK.

## Licença

Distribuído sob a licença MIT. Consulte [LICENSE.md](LICENSE.md).

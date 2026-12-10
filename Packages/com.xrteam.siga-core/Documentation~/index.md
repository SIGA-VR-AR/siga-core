# SIGA Core

Documentação do pacote `com.xrteam.siga-core`.

Consulte o [README](../README.md) para instalação, atualização durante o desenvolvimento e organização das pastas.

Este pacote contém os contratos e a lógica que não depende de SDK. As mecânicas que usam um SDK XR vêm do pacote de implementação instalado no projeto (ex.: `com.xrteam.siga-core.xri`).

## Montagem recomendada

Em projetos VR, a forma mais simples de usar os componentes de cena é uma **cena de bootstrap**, carregada uma única vez, contendo:

- o rig XR do pacote de implementação com `PlayerTeleporter`;
- um objeto raiz com `SceneLoader` e `ScreenFader` (com *Persist Across Scenes* ligado);
- opcionalmente `XRPerformanceConfigurator` e `PerformanceHud`.

As cenas de conteúdo são então carregadas aditivamente pelo `SceneLoader`.

## Contratos e serviços

### Contratos de interação (`SIGA.Core.Interaction`)

| Contrato | Para que serve |
|---|---|
| `IGrabbable` | Objeto que o jogador pega e solta: `IsGrabbed`, eventos `Grabbed` e `Released`. |

O código do projeto encontra a implementação pela interface; o componente concreto vem do pacote de implementação:

```csharp
var grabbable = GetComponent<IGrabbable>();
grabbable.Grabbed  += OnGrab;
grabbable.Released += OnRelease;
```

A Unity não exibe campos de interface no Inspector; por isso, use `GetComponent<IGrabbable>()` em vez de `[SerializeField]`.

### SIGAServices (`SIGA.Core.Services`)

Registro central dos serviços globais (contratos que não pertencem a um objeto específico).

- `Register<T>(serviço)`: usado pelos pacotes de implementação.
- `Get<T>()`: retorna o serviço ou lança `InvalidOperationException` com o nome do contrato que faltou.
- `TryGet<T>(out serviço)` e `IsRegistered<T>()`: consultas sem exceção. Componentes destruídos contam como não registrados.
- `Unregister<T>(serviço)`: remove somente se o registro ainda for daquela instância, para que o rig sendo destruído não apague o rig da cena seguinte.

Serviços sem dependência de cena são registrados com `[RuntimeInitializeOnLoadMethod]`; serviços que dependem da cena são registrados pelo rig no `Awake` e removidos no `OnDestroy`. O registro é limpo ao entrar em Play Mode.

### Validação da implementação

Cada pacote de implementação marca a sua assembly com `[assembly: SIGAImplementation("<SDK>")]`. Ao abrir o Editor, o SIGA Core verifica:

- **nenhuma implementação**: aviso no Console (uma vez por sessão do Editor);
- **mais de uma implementação**: erro no Console, pois cada projeto usa um único SDK.

O menu **Tools > SIGA Core > Validate Implementation** repete a verificação e informa a implementação encontrada.

### Testes de contrato

O assembly de testes `SIGA.Core.Tests` contém classes abstratas com os testes de cada contrato (ex.: `GrabbableContractTests`). Cada pacote de implementação as herda informando como criar o objeto e simular a ação com o seu SDK; assim, todas as implementações são verificadas pelos mesmos testes.

## Cenas (`SIGA.Core.Scenes`)

### ScreenFader

Cobre a visão com uma esfera presa à cabeça, desenhada por cima de tudo (sem bordas, mesmo com objetos perto do rosto).

- **Head**: câmera da cabeça. Vazio = `Camera.main` (reavaliada quando a câmera troca, ex.: troca de cena).
- **Start Opaque**: começa coberto, útil para esconder a abertura do aplicativo.
- API: `FadeOut()`, `FadeIn()` (para UnityEvents), `FadeOutAsync()`, `FadeInAsync()`, `FadeToAsync(opacidade, duração)`, `SetOpacity(valor)`.

> Adicione o componente **pelo Editor**. O campo *Fade Shader* é preenchido automaticamente e garante que o shader entre na build. Se o componente for criado por código (`AddComponent`), inclua `Hidden/SIGA Core/Screen Fade` em **Project Settings > Graphics > Always Included Shaders**.

### SceneLoader

Fluxo: cobre a visão → carrega a cena → aquece (opcional) → espera o FPS estabilizar (opcional) → libera a visão.

- `Load(nome)`, `LoadAdditive(nome)`, `Unload(nome)` para UnityEvents; `LoadAsync` e `UnloadAsync` para código.
- **Persist Across Scenes**: mantém o objeto raiz entre trocas de cena (necessário em trocas do tipo *Single*).
- **Wait For Stable Frame Rate**: mantém a cortina até o FPS ficar acima do mínimo por alguns segundos, com tempo máximo.
- **Prewarm Directions**: número de direções do aquecimento (0 = desligado).
- Eventos: *Load Started*, *Progress Changed* (0 a 1) e *Load Completed*.

As cenas precisam estar na lista de cenas da Build Profile.

### ScenePrewarmer

`ScenePrewarmer.PrewarmAsync(centro, direções)` renderiza a cena fora da tela para enviar malhas e texturas à GPU e compilar shaders antes de o jogador olhar para eles. Usado pelo `SceneLoader`, mas pode ser chamado diretamente.

## Jogador (`SIGA.Core.Player`)

### PlayerTeleporter

Coloque na raiz do rig (ex.: XR Origin, com a raiz no nível do chão).

- `TeleportTo(Transform)`: vai até o ponto e, com *Match Target Forward*, passa a olhar para a frente (eixo Z azul) do destino.
- `TeleportTo(Vector3)` e `TeleportTo(Vector3, Quaternion)` para código.
- **Start Point**: destino aplicado ao iniciar.
- Considera onde a cabeça está dentro da área rastreada e desliga temporariamente os `CharacterController` do rig durante o movimento.

Para um teleporte com cortina:

```csharp
await fader.FadeOutAsync();
teleporter.TeleportTo(destino);
await fader.FadeInAsync();
```

### InactivityMonitor

Dispara *Became Inactive* quando o jogador passa *Inactivity Seconds* sem agir, e *Became Active* quando ele volta.

- Conta como atividade: deslocar a cabeça além de *Head Movement Threshold*, mover algum dos *Watched Objects*, ou chamar `ReportActivity()` (ligue aos eventos de interação).
- **Repeat**: dispara de novo a cada *Repeat Interval* enquanto o jogador continuar inativo.

## Configuração (`SIGA.Core.Configuration`)

### XRPerformanceConfigurator

Aplica a renderização foveada (`XRDisplaySubsystem.foveatedRenderingLevel`) quando o display XR estiver em execução. Fora do headset não faz nada.

- **Foveation Level**: 0 (desligado) a 1 (máximo).
- **Allow Gaze Foveation**: foveação guiada pelo olhar; Quest 2 e Quest 3 não têm rastreamento ocular.

No Quest com OpenXR, habilite também o recurso de foveação nas configurações do OpenXR do projeto.

## Utilitários (`SIGA.Core.Utilities`)

### ResultFeedback

`ShowSuccess()`, `ShowFailure()`, `ShowNeutral()` e `Show(bool)` pintam os *Targets* e tocam o som correspondente. `Restore()` volta à cor original; *Restore After* faz isso automaticamente.

### TriggerRelay

Repassa `OnTriggerEnter`/`OnTriggerExit` de um Collider em outro objeto pelos eventos `TriggerEntered` e `TriggerExited`.

### PerformanceHud

Mostra FPS, tempo de quadro e versão na frente do jogador. O alvo padrão é a taxa do display XR. Destinado a desenvolvimento.

### CameraDiagnostics

`CameraDiagnostics.BuildReport()` ou o menu **Tools > SIGA Core > Diagnose Cameras** listam as câmeras e apontam câmeras duplicadas desenhando na tela, mais de uma `MainCamera` e AudioListeners duplicados.

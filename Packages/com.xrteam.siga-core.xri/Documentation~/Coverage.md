# Cobertura dos contratos — XRI

Estado de cada contrato do `com.xrteam.siga-core` neste pacote. Todo contrato deve estar implementado; exceções ficam registradas aqui com o motivo e geram uma mensagem clara em tempo de execução.

| Contrato | Estado | Implementação | Observação |
|---|---|---|---|
| `IGrabbable` | ✅ Implementado | `XRIGrabbable` | Ao trocar de mão, dispara `Released` seguido de `Grabbed` (seleção única do `XRGrabInteractable`). |

Legenda: ✅ implementado · ⚠️ implementado com limitação · ❌ não implementado.

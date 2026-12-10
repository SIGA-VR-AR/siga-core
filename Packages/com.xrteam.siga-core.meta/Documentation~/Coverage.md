# Cobertura dos contratos — Meta

Estado de cada contrato do `com.xrteam.siga-core` neste pacote. Todo contrato deve estar implementado; exceções ficam registradas aqui com o motivo e geram uma mensagem clara em tempo de execução.

| Contrato | Estado | Implementação | Observação |
|---|---|---|---|
| `IGrabbable` | ✅ Implementado | `MetaGrabbable` | `Grabbed` é disparado quando a primeira mão seleciona o objeto; `Released`, quando a última o solta. Com `TransferOnSecondSelection`, a troca de mão dispara `Released` seguido de `Grabbed`. |

Legenda: ✅ implementado · ⚠️ implementado com limitação · ❌ não implementado.

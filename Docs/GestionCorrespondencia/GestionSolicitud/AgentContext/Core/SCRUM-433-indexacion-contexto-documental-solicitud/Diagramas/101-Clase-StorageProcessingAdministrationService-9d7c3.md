# 101-Clase-StorageProcessingAdministrationService-9d7c3

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_9d7c3dd4aa79["StorageProcessingAdministrationService [code]"]
code_class_9d7c3dd4aa79 : -string Prefix
code_class_9d7c3dd4aa79 : +StorageProcessingAdministrationService(currentUser, connections, settings, dispatchSettings, identities, policies, policyResolver, reads, operations, backfills, versions)
code_class_9d7c3dd4aa79 : -AcreditarAdministrador(permisoRequerido) int
code_class_9d7c3dd4aa79 : +ActualizarPausaAsync(request, requestId, token) Task~StorageProcessingPauseDto~
code_class_9d7c3dd4aa79 : +ActualizarPoliticaAsync(request, requestId, token) Task~StorageProcessingPolicyDto~
code_class_9d7c3dd4aa79 : +ConsultarIntencionAsync(intentId, token) Task~StorageProcessingIntentSummaryDto~
code_class_9d7c3dd4aa79 : +ConsultarIntencionesAsync(request, token) Task~StorageProcessingIntentPageDto~
code_class_9d7c3dd4aa79 : +ConsultarOperacionAsync(operationId, token) Task~StorageProcessingOperationStatusDto~
code_class_9d7c3dd4aa79 : +ConsultarPoliticaAsync(request, token) Task~StorageProcessingPolicyDto~
code_class_9d7c3dd4aa79 : +IniciarBackfillAsync(request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
code_class_9d7c3dd4aa79 : -NormalizarFechaUtc(value) DateTime
code_class_9d7c3dd4aa79 : -NormalizarFechaUtcOpcional(value) DateTimeNullable
code_class_9d7c3dd4aa79 : -ProyectarAceptacion(id, status) StorageProcessingOperationAcceptedDto
code_class_9d7c3dd4aa79 : -ProyectarIntencion(row) StorageProcessingIntentSummaryDto
code_class_9d7c3dd4aa79 : -ProyectarPolitica(cabinet, basis, cabinetPolicy, effective) StorageProcessingPolicyDto
code_class_9d7c3dd4aa79 : +ReanudarOperacionAsync(operationId, request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
code_class_9d7c3dd4aa79 : -ResolverAmbito() StorageProcessingScope
code_class_9d7c3dd4aa79 : -ResolverGabineteAsync(scope, cabinet, token) Task~string~
code_class_9d7c3dd4aa79 : -ResolverPoliticaAsync(scope, basis, cabinet, token) Task~StorageProcessingEffectivePolicy~
code_class_9d7c3dd4aa79 : +SolicitarReintentoIntencionAsync(intentId, request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
code_class_9d7c3dd4aa79 : -ValidarSolicitud(request, code) void
code_class_9d7c3dd4aa79 : -bool DespachoHabilitado
```

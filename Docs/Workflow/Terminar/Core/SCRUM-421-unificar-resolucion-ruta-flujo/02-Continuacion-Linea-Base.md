# SCRUM-421 — Continuación y línea base, 2026-10-19

**Estado posterior:** las notas de decisión pendiente al final de este documento son históricas y quedaron sustituidas por `03-Identidad-Conector-Y-Destinatario.md` y el diseño aprobado. Se confirmó eliminación previa y creación con otro ID también al cambiar grupo responsable; no se implementa token manual firmado ni cambio de frontend. La implementación y sus pruebas están registradas en `07-Pruebas.md`; la composición final requiere PR de Models, Repository, Services y coordinador, sin PR API vacío.

## Resultado verificado

El proyecto de pruebas compila. Ejecución final: **150 aprobadas, 0 fallidas, 0 omitidas**. De ellas, **65** corresponden al filtro focal WorkflowPreview / TransitionConnector / WorkflowTerminationPreparation y **85** verifican los contratos de Expedientes e Instrumentos afectados por la actualización de pruebas. No se modificó código productivo de Workflow en esta continuación.

Evidencia local: `.tmp/scrum421-baseline/scrum421-baseline.trx` y `.tmp/scrum421-baseline-run.log`. La primera ejecución tras resolver compilación tuvo 139 aprobadas y 11 fallidas; se corrigieron los contratos y fixtures desactualizados y se repitió la misma selección, sin excluir casos.

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation|FullyQualifiedName~ExpedienteCreateModelTests|FullyQualifiedName~Scrum400DocumentationContractTests|FullyQualifiedName~CrearExpedienteTests|FullyQualifiedName~ExpedienteEditResponsableTests|FullyQualifiedName~ExpedienteEditCycleContextTests|FullyQualifiedName~InstrumentoArchivistico" --logger "trx;LogFileName=scrum421-baseline.trx" --results-directory .tmp/scrum421-baseline
openspec.cmd validate scrum-421-terminar-tarea-unificar-resolucion-ruta --strict
git diff --check
```

OpenSpec estricto y comprobación de whitespace aprobados. Persisten advertencias de compilación/NuGet preexistentes; no se cambian dependencias con este ajuste. No se ejecutó E2E autenticado.

## Causa y corrección de la incompatibilidad

SCRUM-424, incluido el commit API `99e64ab`, retiró ResponsablesGestionController y sustituyó el buscador antiguo por autocomplete de campos del expediente. También incorporó el contexto inicial de dependencia, responsable por texto e identificación y selección de series por área autorizada. Los tests coordinadores aún compilaban contra las firmas anteriores.

Se actualizaron constructores y fixtures de creación/edición, el contexto inicial, la validación y límite del autocomplete, las comprobaciones de autorización y área, y la ausencia de búsqueda de responsable en el directorio. No se restauraron APIs eliminadas. El manifiesto documental SCRUM-400 ahora declara AutocompleteAsync, ya referenciado en su diagrama. Se conservaron pruebas activas; ninguna fue omitida ni excluida de compilación.

## Avance del flujo

Propuesta funcional y requisitos RQ-01 a RQ-07, RQ-09 y RQ-10 formalizados. D-04 define comparación por valor de duplicados, alcance global NULL/0 solo para usuario fuente, orden ordinal por nombre destino e ID y rechazo de resultados contradictorios. La matriz HTTP está documentada y se conserva la precedencia del replay y de autorización.

La composición base prevé Models → Repository → Services → API → coordinador #705. No publicar ni declarar aceptación mientras quede pendiente el alcance de 3.5 y su incidencia en 3.3/RQ-08.

## 3.5 — Decisión de alcance pendiente

La búsqueda en Services/Repository/DTOs de Workflow no encontró una evidencia de preview manual vinculada al POST. StateId versiona el estado de tarea, no la configuración de conectores; idConector conserva su valor aunque cambie destino. Los tokens PolicyVersion/ManagedDestinationPreviewToken pertenecen a modalidad gestionada. Una relectura actual no permite reconstruir lo mostrado en un GET anterior. Una caché por tarea/usuario tampoco distingue previews simultáneos y añadir escrituras al GET contradice el requisito de preview sin escrituras.

Propuesta concreta pendiente de autorización: devolver evidencia firmada por opción manual y exigirla en POST manual. Vincular versión del formato, tarea/StateId, identidad y ámbito autenticados, fuente/ID del conector, actividad destino, actividad de flujo destino, destinatario efectivo y caducidad. El servidor verifica firma y vínculo y después revalida autorización/configuración actuales; no acepta datos firmados como autorización durable. No incluir nombre, grupo o toda la lista en la comparación de destino para no invalidar cambios permitidos. Si el destinatario efectivo depende de una resolución posterior, calcular la misma huella efectiva en ambos recorridos antes de firmar/comparar.

Esta propuesta requiere definir campo DTO, proyección y consumidor frontend, transición de clientes sin evidencia, catálogo de errores y pruebas de múltiples previews/replay. No se implementa ni se da por aprobada: se consultó al usuario si autoriza ampliar el alcance o difiere expresamente la detección de cambio de destino. Mantener tokenVersion numérico, no reutilizar clave idempotente ni token gestionado y no modificar tablas.

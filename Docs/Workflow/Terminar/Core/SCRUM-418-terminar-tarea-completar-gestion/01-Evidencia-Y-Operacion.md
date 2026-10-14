# SCRUM-418 — evidencia y operación

## Alcance entregado

La política produce un preview ejecutable de `Enviar a gestión`. Preview y POST usan el mismo
resolvedor; la confirmación no consulta ni sintetiza conectores y recalcula respuesta, aprobaciones
y destino. La transición cierra Workflow, crea la sucesora y actualiza Radicación `0 -> 2` en una
UoW. La auditoría usa `ManagedDestination` y `ConnectorId=null`.

La resolución corregida toma el responsable interno desde `ra_respuesta_radicado.ID_REMIT_DEST_INT`
de la respuesta única asociada a tarea y radicado. No interpreta las columnas históricamente cruzadas
de la plantilla. Radicación conserva el DTO público y adapta su escritura al contrato físico legacy:
responsable interno en `Destinatario_Externo_id_Dest_Ext` y remitente externo en
`Remit_Dest_Interno_id_Remit_Dest_Int`.

## Verificación reproducible (2026-10-14)

Los comandos .NET usaron
`-p:SatelliteRoot=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\opsxj\scrum-418`.

| Filtro | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|
| `FullyQualifiedName~ManagedDestination` | 35 | 0 | 0 |
| `FullyQualifiedName~CompleteWorkflowTask` | 72 | 0 | 0 |
| `WorkflowTerminationPreparation` o `CompleteWorkflowTask` | 90 | 0 | 0 |
| política, gateway, controller, JSON y DI | 53 | 0 | 0 |
| repositorio/transacción Radicación e integración de motores | 3 | 0 | 7 |
| regresión final combinada ManagedDestination/CompleteWorkflowTask/preparación/sucesora | 127 | 0 | 0 |
| regresión corregida ManagedDestination/CompleteWorkflowTask/preparación/Radicación | 184 | 0 | 0 |

Los builds se ejecutaron en orden `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository`,
`MiApp.Services`, `DocuArchi.Api` y `TramiteDiasVencimiento.Tests`; todos terminaron con exit code
0. Hubo warnings preexistentes y `NU1900` al consultar vulnerabilidades sin acceso a NuGet, sin
errores de compilación.

Commits verificados: Models `59112a8`, DTOs `81c049a`, Repository `c222a45`, Services
`b380505` y API `029829f`. El artefacto E2E conserva los SHAs exactos usados por la API, incluido el
commit Repository que normaliza el marcador legacy. El SHA coordinador capturado fue `abb091b`.

Inventario E2E:

`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-418 --format json`

Resultado final: `specificCoverageFound=true`, mediante el escenario vivo
`scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Ejecución real:

```powershell
$env:RUN_SCRUM418_REAL_RADICADO_E2E='1'
$env:FeatureFlags__RADICACION_TERMINATION_POLICY='true'
$env:E2E_BASE_URL='http://localhost:5023'
$env:E2E_SCRUM418_RADICADO='2600466700071'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum418
```

Resultado TAP final posterior a la corrección: 2 aprobadas, 0 fallidas y 1 omitida por diseño. La
corrida trazable finalizó en `2026-10-14T12:10:35.151Z` y usa el run ID
`scrum418-real-2600466700071-1791979835151`. La API satélite se inició con la política habilitada.

La prueba operó directamente el radicado de prueba `2600466700071`; no creó una copia y no ejecutó
cleanup funcional. Antes de confirmar, asignó el estado Workflow `2637` al actor autenticado `137`,
registró `Fecha_Seleccion` y completó/vinculó la respuesta real `727` con la tarea `1009`. El preview
gestionado respondió 200 con `tokenVersion=2637`, mostró Carolina/Secretaría General y el POST canónico
comprometió la terminación.

El resultado persistido y conservado es: origen `2637` cerrado con
`ESTADO_ACTIVIDA_MODULO_RAD=0`; sucesora `2638` para Workflow `139`, grupo `63`, actividad `116` y
ruta `9`, también con marcador `0`; y una fila de asignación operacional en
`dat_adic_tarCONTABILIDADCCV`. Radicación cambió `0 -> 2`; la auditoría `159` registra
`managed_destination` con conector nulo y la idempotencia `22`, clave
`scrum418-real-2600466700071-v1`, quedó `COMPLETED`. El replay respondió `replayed` sin crear estados.

La auditoría independiente comparó esta forma con el caso legacy homogéneo
`2500466700035`/tarea `933`: origen `2449` cerrado en `0`, sucesor `2450` activo para Workflow `139`,
grupo `63`, actividad `116`, ruta `9`, marcador `0` y fila operacional
`estado_modulo_radicado=1`. Radicación también está en `2`, con usuario `27` y plantilla `67`. El
radicado `2600466700067` fue descartado como comparador completo porque su fila operacional usa la
variante `0`. Por tanto, la nueva transición reproduce la semántica histórica aplicable sin migrar
registros productivos.

El comparador legacy no conserva fila en `ra_respuesta_radicado`; esa tabla no se utilizó para inferir
paridad histórica. En `0071` sí se comprobó la respuesta `727` porque es una precondición explícita del
nuevo flujo, no porque deba existir retrospectivamente en todos los casos antiguos.

La visibilidad de bandeja queda demostrada en persistencia por la asignación operacional exacta a
Workflow `139`/actividad `116`. La consulta HTTP autenticada como `carolina.cruz` es una comprobación
adicional que el mismo runner ejecuta cuando se suministra `E2E_SCRUM418_DESTINATION_PASSWORD`; esa
credencial no existe en el repositorio ni se incluyó en la evidencia.

Evidencia versionada: `Evidencias/e2e-real.json`. El artefacto conserva run ID, fecha UTC, request IDs,
IDs técnicos, SHAs base, estado de worktrees, invariantes y retención autorizada; excluye credenciales, JWT y token
opaco de preview.

## Key ring y despliegue

El preview usa Data Protection, propósito versionado y TTL de cinco minutos. La configuración falla
cerrado fuera de 30 segundos–15 minutos o con `SharedKeyRingConfirmed=false`. Para múltiples
réplicas, operaciones debe comprobar que la ruta configurada es un volumen compartido, durable,
con permisos mínimos y rotación coordinada. Perder claves invalida previews pendientes; el replay
comprometido se resuelve antes de validar el token actual.

## Limitaciones y riesgos residuales

- Siete pruebas de integración genéricas quedaron omitidas al no configurarse sus fixtures dedicados;
  la E2E específica SCRUM-418 sí se ejecutó con MySQL real y API Kestrel.
- El SHA coordinador del artefacto precede únicamente la actualización documental posterior a la
  ejecución; el binario probado referencia Repository `c222a45`, que contiene la corrección.
- La confirmación del key ring es un gate operativo; el código no demuestra el montaje entre hosts.
- No se modificó frontend, `CloseRadication`, conectores Ruta/Flujo ni scripts legacy.

## Rollback

Deshabilitar la modalidad si el key ring no está garantizado y revertir el conjunto multi-repo en
orden inverso: API, Services, Repository, DTOs y Models. No separar versiones incompatibles ni
revertir estados ya confirmados; idempotencia conserva su resultado canónico.

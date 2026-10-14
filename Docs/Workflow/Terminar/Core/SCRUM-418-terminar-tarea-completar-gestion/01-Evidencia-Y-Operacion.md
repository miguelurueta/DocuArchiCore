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

Commits verificados: Models `59112a8`, DTOs `81c049a`, Repository `60982cf`, Services
`b380505` y API `029829f`. La compilación usada por el E2E contenía exactamente las correcciones luego
confirmadas en Repository y Services; el artefacto conserva los SHAs base capturados al iniciar la
corrida y este documento registra los commits finales. El SHA coordinador se completa mediante el
flujo OPSXJ de publicación.

Inventario E2E:

`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-418 --format json`

Resultado final: `specificCoverageFound=true`, mediante el escenario vivo
`scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Ejecución real:

```powershell
$env:RUN_SCRUM418_REAL_RADICADO_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
$env:E2E_SCRUM418_RADICADO='2600466700070'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum418
```

Resultado TAP final: 1 aprobada y 0 fallidas; el escenario técnico alterno quedó omitido por diseño. La
corrida trazable inició en `2026-10-14T11:18:57.886Z`, se verificó de nuevo en
`2026-10-14T11:23:28.258Z` y usa el run ID `scrum418-real-2600466700070-1791976737886`. La API satélite
se inició con `FeatureFlags__RADICACION_TERMINATION_POLICY=true` y un key ring local durable de prueba.

La prueba operó directamente el radicado de prueba `2600466700070`; no creó una copia y no ejecutó
cleanup funcional. Antes de confirmar, asignó el estado Workflow `2634` al actor autenticado `137`,
registró `Fecha_Seleccion` y completó/vinculó la respuesta real `726` con la tarea `1008`. El preview
gestionado respondió 200 con `tokenVersion=2634`, mostró Carolina/Secretaría General y el POST canónico
comprometió la terminación.

El resultado persistido y conservado es: estado origen cerrado, estado sucesor `2636`, usuario destino
Workflow `139`, grupo `63`, actividad `116`, ruta `9`, `ESTADO_ACTIVIDA_MODULO_RAD=0` y una fila de
asignación operativa al unir `dat_adic_tarCONTABILIDADCCV` con el estado sucesor. Radicación cambió
`0 -> 2`; la auditoría `158` registra `managed_destination` con conector nulo y la clave
`scrum418-real-2600466700070-v1` quedó `COMPLETED` apuntando a la sucesora. La primera comprobación
alcanzó el commit y después falló al autenticar a Carolina con la contraseña del actor técnico; el replay
final no repitió la transición y validó el commit mediante idempotencia, auditoría y estado persistido.

La visibilidad de bandeja queda demostrada en persistencia por la asignación operacional exacta a
Workflow `139`/actividad `116`. La consulta HTTP autenticada como `carolina.cruz` es una comprobación
adicional que el mismo runner ejecuta cuando se suministra `E2E_SCRUM418_DESTINATION_PASSWORD`; esa
credencial no existe en el repositorio ni se incluyó en la evidencia. El radicado anterior
`2600466700069` también quedó finalmente reasignado a Workflow `139`/actividad `116` y terminado.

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
- Los SHAs Repository, Services y Core del artefacto son commits base; las correcciones descubiertas por
  el E2E permanecen en sus worktrees hasta la composición/publicación final.
- La confirmación del key ring es un gate operativo; el código no demuestra el montaje entre hosts.
- No se modificó frontend, `CloseRadication`, conectores Ruta/Flujo ni scripts legacy.

## Rollback

Deshabilitar la modalidad si el key ring no está garantizado y revertir el conjunto multi-repo en
orden inverso: API, Services, Repository, DTOs y Models. No separar versiones incompatibles ni
revertir estados ya confirmados; idempotencia conserva su resultado canónico.

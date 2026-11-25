# E2E real de Radicación sin permiso con Carolina — SCRUM-500

Actualización posterior: [37](37-Caso-Real-Workflow-Cambio-Serie-15398.md) completa el caso Workflow entre clasificaciones y [38](38-Cobertura-E2E-Real-Acordada.md) cierra las tareas E2E 6.14/6.15 por la matriz acordada. Este documento conserva el alcance propio del negativo RA.


**Estado: caso REAL-RA-03-PERMISO ejecutado con PASS técnico y verificación independiente.** Login productivo real de Carolina, JWT nuevo y un único PATCH bajo la supervisión solicitada. No se cambió ningún permiso durante esta E2E. Los hosts temporales están detenidos. El resultado corresponde a este caso; no cierra por sí solo 6.14/6.15 ni la entrega.

Continúa [35 — actualización autorizada del permiso](35-Actualizacion-Manual-Permiso-Carolina-Cruz.md), la [matriz 14](14-E2E-Real-Supervisado.md), el [contrato HTTP 06](06-Contrato-HTTP.md) y [20 — no-op de Radicación](20-Caso-Real-Radicacion-Misma-Tipologia-16281.md).

## Resultado observado

| Comprobación | Resultado |
|---|---|
| Identidad real | carolina.cruz; Gestión 136 / WF 139 / RA 30 |
| JWT emitido por login real | wf.documentos.cambiar-tipologia presente; ra.documentos.cambiar-tipologia ausente |
| Aliases / destino | DA y WF, destinos contrastados con las conexiones reales consultadas |
| Documento / inventario | CONTABIL / 16281 / 23411; radicado 2600496700166 |
| Solicitud | RADICACION, selección Factura 44 ya existente; un PATCH |
| HTTP | 403 en 96 ms; TIPDOC-UPD-ACCESS-DENIED |
| Diagnóstico | auth / AutorizarActualizacionTipologia; TechnicalCode=null |
| RequestId | 0HNQAFA7C8BA1:00000001 |
| Tipología antes / después | Factura 44 / Factura 44; clasificación 49/5/9 conservada |
| Auditoría de inventario | 1 → 1; mismo ID 12709 y hash |
| Auditoría de documento | 1 → 1; mismo ID 57366 y hash |
| Expedientes / índices | Ausentes antes y después; XML no aplicable |
| Fuente y almacenamiento | 61 fuentes productivas y 20 fuentes de almacenamiento con hashes vigentes |
| Host | Production, seis ensamblados iguales a los del directorio de las pruebas; PID 40888 detenido |

El resultado demuestra que el permiso WF no concede la capacidad RA y que la misma selección exige autorización antes de devolver un no-op. El documento protegido pertenece al contexto del radicador 27; no se acredita que Carolina, radicador 30, tenga acceso a ese recurso. El rechazo se registra en auth/AutorizarActualizacionTipologia, antes de resolverlo.

## Petición ejecutada

```http
PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281
Content-Type: application/json
```

```json
{
  "Contexto": "RADICACION",
  "NombreGabinete": "CONTABIL",
  "Radicado": "2600496700166",
  "Tipo": "entrante",
  "IdTipologiaDocumental": 44
}
```

La respuesta serializada tiene success=false, message y errors[].Code=TIPDOC-UPD-ACCESS-DENIED, data=null y UserMessage controlado. RequestId coincide con el log de auth del usuario 136; no se inventa un código técnico SQL para un rechazo de capacidad. Se comprobaron ausencia de los secretos configurados y de SQL, rutas absolutas o stackTrace en la respuesta. JWT y contraseña no se guardaron en las evidencias.

## Verificación y límites

La ejecución pasa once comprobaciones de contrato, sanitización y conservación. Una lectura posterior independiente pasa ocho comprobaciones de estado y correlación: campos documentales capturados y sus hashes auxiliares, inventario, ausencia de expedientes/índices, firma/versiones, auditorías, contexto, regla y perfiles/relaciones de Carolina. Las auditorías conservan IDs y hashes; no hubo altas funcionales. Un marcador impide repetir automáticamente el PATCH.

Límite de la instantánea heredada del caso 20: el texto NOMBREAREA del gabinete queda excluido del hash auxiliar y no figura en su proyección documental. No se certifica esa columna mediante esta comparación; sí ID_AREA y los demás campos capturados. No se agrega retroactivamente una comprobación que no tuvo línea base. Los controles de inventario y los ocho resultados independientes conservan el alcance exacto del runner. XML no aplica a este caso.

## Preparación y problema de infraestructura conservados

309 acreditó los datos antes de disponer de la credencial local; 313/314 conservan ese estado histórico. La contraseña quedó posteriormente disponible en el perfil local y se pudo efectuar el login real sin publicarla. El primer intento con el host del sandbox falló por acceso denegado al EventLog de Windows, antes de obtener JWT y sin PATCH. 315 conserva el diagnóstico; tras autorización del entorno, 316 acredita el arranque de la misma API fuera del sandbox, sin cambiar configuración de aplicación o almacenamiento. Solo el segundo arranque llegó al PATCH. El primer proceso y el host final se comprobaron ausentes en 317.

No se volvió a aplicar el SQL de permisos. Carolina conserva WF=1/RA=0. La tarea 931 del caso positivo entre clasificaciones sigue asignada a Melbaa; el documento 15398 no fue modificado durante este negativo. La revisión del usuario y los restantes escenarios de la matriz siguen separados.

## Evidencias

[309 — preflight](Evidencias/309-preflight-real-radicacion-sin-permiso-carolina.json), [310 — primer arranque](Evidencias/310-host-real-radicacion-sin-permiso-carolina-arranque.json), [315 — fallo EventLog](Evidencias/315-primer-login-carolina-interrumpido-eventlog.json), [316 — arranque fuera del sandbox](Evidencias/316-host-carolina-arranque-fuera-sandbox.json), [311 — ejecución HTTP y lecturas antes/después](Evidencias/311-e2e-real-radicacion-sin-permiso-carolina-resultado.json), [312 — verificación independiente y correlación](Evidencias/312-e2e-real-radicacion-sin-permiso-carolina-verificacion.json), [317 — host detenido](Evidencias/317-host-real-carolina-detenido-tras-verificacion.json).

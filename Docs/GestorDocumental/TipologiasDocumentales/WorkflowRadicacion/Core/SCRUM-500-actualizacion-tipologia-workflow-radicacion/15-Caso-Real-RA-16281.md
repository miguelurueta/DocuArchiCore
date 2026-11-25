# Caso real de Radicación — Contabil / 16281

Estado vigente: **caso positivo real ejecutado y verificado — PASS técnico**. Se realizó un único PATCH solicitado por el usuario, con login real y bases reales, después de su confirmación «permiso activado». El documento quedó en Factura; no se revirtió al finalizar. La revisión del usuario sobre los resultados y los demás casos reales de Radicación/Workflow se mantienen separados. Las pruebas con fixtures no completan esos casos.

## Resultado real observado

| Comprobación | Antes | Después |
|---|---|---|
| Contabil, documento 16281 | 46 / Certificacion Bancaria | **44 / Factura** |
| Inventario 23411 | 46 / Certificacion Bancaria | **44 / Factura** |
| Área / serie / subserie | 49 / 5 / 9 | 49 / 5 / 9 |
| Auditorías de inventario para el registro | 1 | 2; nueva PK **12709** |
| Auditorías de documento para el registro | 2 | 3; nueva PK **57366** |
| Expediente directo / índices | Ausentes / 0 | Ausentes / 0 |

HTTP **200 OK**, success=true, CambioAplicado=true, duración observada del PATCH **267 ms**. RequestId **0HNQ9DAIFG82B:00000001**. El login emitió un JWT real para Gestión **141**, radicador **27**, alias **DA**, con ra.documentos.cambiar-tipologia. Se verificó el destino de la conexión contra la base documental consultada, sin registrar credenciales ni JWT.

Ambas auditorías contienen el mismo payload y la operación **a470aa85-4245-4d47-927d-70a479d8312a**, regla **111**, actor **141**, contexto RADICACION, anterior 46/nuevo 44 y CambiaXml=false. La lectura posterior independiente confirma los otros **12 campos** documentales incluidos en la instantánea previa. El RequestId coincide con el log de aplicación, stage=persistence y metaStatus=ok. Las **20 fuentes de almacenamiento** cotejadas conservan sus hashes, también en el worktree API.

La consulta de permisos [154](Evidencias/154-revalidacion-permiso-activado-ra-16281.json) encontró flags [1,0]. El login existente emitió la capacidad desde el perfil leído y la autorización real del endpoint pasó; no se forzaron claims ni se cambió el otro perfil desde el agente. La verificación posterior encontró los mismos flags.

La API completa se inició en localhost:5001 con environment=Production, ensamblados iguales a los comprobados en 150 y las conexiones reales disponibles en la configuración privada local. Sus valores vacíos de conexión/firma se suministraron únicamente al proceso: conexiones privadas existentes y clave de firma local efímera. El JWT fue emitido por el login productivo, sin fabricarlo. No se editaron appsettings del usuario, Program.cs, DI ni configuración de almacenamiento. El preflight del arranque comprobó cero candidatos a borrado del limpiador existente. La API temporal se detuvo después de verificar el resultado; Factura permanece guardada.

Evidencias: [155 — host real](Evidencias/155-host-real-scrum500-arranque.json), [156 — login y lectura previa](Evidencias/156-login-real-ra-resultado.json), [157 — petición/respuesta HTTP y SQL antes/después](Evidencias/157-e2e-real-ra-16281-resultado.json), [158 — auditorías, campos y correlación independientes](Evidencias/158-e2e-real-ra-16281-verificacion-independiente.json), [159 — cierre del host temporal](Evidencias/159-host-real-detenido-tras-verificacion.json).

No se envió una segunda petición para probar no-op, retirada o permisos negativos. Requieren sus casos supervisados. Este PASS del caso positivo no completa por sí solo 6.15 ni la E2E Workflow 6.14.

## Historial de preparación

Revalidación tras la instrucción «continua»: [153](Evidencias/153-revalidacion-real-ra-permiso-y-documento.json) vuelve a encontrar los dos flags del radicador 27 en 0. Documento 16281 e inventario 23411 siguen con tipología 46; las auditorías siguen en 1 y 2 respectivamente. La API configurada en localhost:5001 no responde todavía y sus conexiones del checkout API están vacías; las credenciales de lectura y autenticación disponibles en la configuración local se conservan privadas. No se inició el host, no se emitió login ni se envió PATCH. Se espera la habilitación manual acordada para el caso positivo; no se interpreta «continua» como permiso para omitir autorización ni como prueba de que el SQL se aplicó.

## Selección concreta y comprobaciones previas

| Dato | Valor acreditado en consultas reales de solo lectura |
|---|---|
| Gabinete canónico | CONTABIL, registrado en system1; tabla física InnoDB. |
| Radicado | 2600496700166. |
| Documento | 16281; ENLASE coincide con el radicado. |
| Inventario | 23411, único vínculo de ese documento/gabinete, no eliminado y sin error de almacenamiento. |
| Actual | ID 46, Certificacion Bancaria, en gabinete e inventario. |
| Destino | ID público 44, Factura; no usar los otros ID 51/115 que comparten nombre. |
| Regla | 111, única para Factura en el trámite 296, FACTURA SERVICIOS PUBLICOS, dirección entrante. UNICO=0, OBLIGATORIO=0. |
| Clasificación de la regla | Área 49 ADMINISTRACION; serie 5 COMPROBANTES; subserie 9 Comprobantes De Egresos. Coincide con la clasificación actual del caso. |
| Expedientes | Ninguno directo ni por índice. No corresponde crear expediente/índice ni escribir XML de expediente. |
| Firmas | Flags actuales en 0; sin registros de certificado ni versiones relacionadas encontrados. La API revalida antes de escribir. |
| Actor de módulo requerido | Radicador 27. Se acreditaron relaciones de Gestión 32 y 141; el actor real se comprobará en el JWT emitido por el login existente, sin fabricar claims. |
| Permiso | Dos perfiles existentes del radicador 27, ambos con UTIL_RA_UPDATE_TIPOLOGIA=0. Falta habilitación expresa y reemisión del JWT para el caso positivo. |
| Auditoría previa | Una fila de ra_log_inventario para 23411 y dos filas de logdocuarchi para Contabil/16281 al leer la instantánea. No constituyen auditoría de este PATCH. |

Fuentes: [142](Evidencias/142-preflight-real-ra-16281-readonly.json), [143](Evidencias/143-preflight-real-ra-esquema-readonly.json), [144](Evidencias/144-preflight-real-ra-acceso-readonly.json), [147](Evidencias/147-preflight-real-ra-catalogo-subtipologia-readonly.json) y [148](Evidencias/148-preflight-real-ra-referencias-catalogo-readonly.json). Son lecturas previas; no sustituyen la autorización ni revalidación transaccional del endpoint.

## Petición a ejecutar durante la supervisión

`PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281`

```json
{
  "Contexto": "RADICACION",
  "NombreGabinete": "CONTABIL",
  "Radicado": "2600496700166",
  "Tipo": "entrante",
  "IdTipologiaDocumental": 44
}
```

Usar la API con las fuentes SCRUM-500 actuales, login real y JWT recién emitido. La API local configurada es localhost:5001; no se declara iniciada ni se supone que contiene esta versión. No incluir credenciales/JWT en evidencia.

Resultado positivo esperado: HTTP 200, CambioAplicado=true, documento 16281 e inventario 23411, tipología 44/Factura y clasificación 49/5/9. Comprobar mediante conexión independiente la persistencia en ambas filas y una auditoría nueva por tabla asociada a la misma operación. La ausencia legítima de expediente no bloquea ni crea filas/XML. Registrar el RequestId recibido. La repetición/no-op será otro caso supervisado, no una segunda mutación automática.

Si no se habilita el permiso, solo puede plantearse el caso negativo de 403 con una identidad real de radicador 27; conservar la ausencia de cambios mediante lectura posterior. No presentar un rechazo como éxito del cambio a Factura.

## Correcciones del código descubiertas por este caso

1. **NOMBREAREA no existe en Contabil.** El lector nuevo la exigía indebidamente y el escritor la incluía siempre. Se conserva ID_AREA y se acredita mediante metadatos si esa columna textual existe; cuando falta, se proyecta null en la representación del gabinete y no se escribe ni agrega la columna. El inventario conserva NOMBRE_AREA_DEPARTAMENTO. El plan, la escritura y la comprobación/recuperación contrastan esa aplicabilidad física. La respuesta pública procede de la clasificación del inventario acreditada. Gabinetes que sí tienen NOMBREAREA conservan su comportamiento.
2. **La tabla histórica tipos_doc_subseries no alimenta el catálogo operativo.** La consulta real encuentra 195 reglas con subserie, todas con referencia igual al ID público; ninguna tiene la fila adicional que el lector nuevo pretendía exigir. Las FK declaradas de la regla son las de trámite entrante/saliente. El catálogo productivo existente, SolicitaListaTipologiasDocumentalesRepository.SolicitaDetallePorTramiteAsync, obtiene el ID desde tipo_doc_series; SolicitaPorSubSerieAsync también consulta esa tabla. Se elimina exclusivamente la lectura adicional de tipos_doc_subseries. Se mantienen regla única, referencia pública coherente, catálogo por ID+serie, relación subserie/serie, área y flags válidos. No se crean filas ni se arreglan datos de negocio para hacer pasar la prueba.

La integración nueva reproduce esas diferencias solo en un contenedor desechable: gabinete sin NOMBREAREA y tabla histórica sin sus filas. Comprueba misma asignación con subserie, asignación positiva, repetición/no-op, retirada, conservación de clasificación y ausencia de nuevas columnas. [146](Evidencias/146-resultados-http/) pasó la primera corrección; [150](Evidencias/150-resultados-http/) pasa **337/337, cero fallos y cero omitidas**, con la versión conjunta. La composición cambia respecto de 133: se retiran dos negativos que exigían la fila histórica no operativa y se agregan un unitario del catálogo real y una integración del esquema sin NOMBREAREA. Son pruebas automatizadas, no E2E real supervisado.

Instalaciones de código: [145](Evidencias/145-compatibilidad-gabinete-sin-nombre-area.json) y [149](Evidencias/149-compatibilidad-regla-catalogo-operativo.json). Cambian únicamente componentes propios de SCRUM-500; no almacenamiento ni esquema real.

## Habilitación manual pendiente

El SQL concreto es [05-permiso-ra-27-prueba-supervisada.sql](Sql/05-permiso-ra-27-prueba-supervisada.sql), preparado para que lo ejecute el usuario, conforme a lo acordado en la conversación. Comprueba las identidades de este caso y los dos perfiles existentes antes de conceder solo el nuevo flag al radicador 27. Esa capacidad se comparte con las cuentas de Gestión vinculadas al mismo radicador; no se modifican esas relaciones ni otros permisos. Si cambian las precondiciones, no actualiza permisos. No cambia el documento ni su tipología.

Después de que el usuario lo ejecute y avise, releer el flag, iniciar/verificar el host real acordado y el JWT actual, presentar la petición concreta anterior y ejecutar el caso con supervisión activa. Resultado real: **pendiente**; evidencia HTTP posterior: **pendiente**; veredicto E2E: **pendiente**.

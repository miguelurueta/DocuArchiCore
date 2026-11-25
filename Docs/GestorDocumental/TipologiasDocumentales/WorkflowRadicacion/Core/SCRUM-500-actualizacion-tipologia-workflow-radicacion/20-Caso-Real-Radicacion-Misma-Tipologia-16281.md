# Caso real Radicación de misma tipología — Contabil / 16281

Estado: **REAL-RA-03-NOOP ejecutado y verificado — PASS técnico**. El usuario pidió continuar con la repetición de Factura en el radicado 2600496700166. El [cambio positivo anterior](15-Caso-Real-RA-16281.md) dejó Factura aplicada; esta prueba tiene su propio runner, directorio operativo y marcador de intento. No se borraron ni reutilizaron los del cambio positivo ni los de Workflow.

## Resultado observado

HTTP **200 OK**, success=true y **CambioAplicado=false**, en **211 ms**. Un único PATCH supervisado, sin reintentos automáticos. RequestId **0HNQ9IM325A4G:00000001**, correlacionado con el log persistence/ok, usuario 141 y cambioAplicado=false.

Login real: **Gestión 141 / radicador 27**, alias **DA** y capacidad independiente ra.documentos.cambiar-tipologia. El contexto canónico corresponde al trámite **296 FACTURA SERVICIOS PUBLICOS**, dirección entrante, y regla **111** para Factura 44. No se usó identidad ni autorización Workflow como sustituto.

| Dato / representación | Antes | Después independiente |
|---|---|---|
| Documento CONTABIL / 16281 | Factura 44 | Factura 44, campos comparados intactos |
| Inventario 23411 | Factura 44 | Factura 44, campos comparados intactos |
| Área / serie / subserie | 49 ADMINISTRACION / 5 COMPROBANTES / 9 Comprobantes De Egresos | Clasificación completa idéntica |
| Expediente directo | Ausente en documento e inventario | Sigue ausente |
| Índices / expedientes relacionados | 0 / 0 | **0 / 0**, sin crear relaciones |
| XML de expediente | No aplicable | No aplicable |
| Auditorías de actualización del inventario | 1 | **1**, mismos IDs y hashes comparados |
| Auditorías de actualización del documento | 1 | **1**, mismos IDs y hashes comparados |

Se comprobó la clasificación completa antes de enviar: igualdad del ID de tipología no basta para este escenario. La respuesta serializada coincide con los ocho campos canónicos de clasificación. La lectura posterior del runner y otra lectura independiente comparan 41 campos ajenos a clasificación del documento y 45 del inventario, junto con los campos de clasificación e identidad explícitos.

## Auditoría, ausencia de expediente y alcance

Las auditorías del recurso con la descripción de actualización de tipología del escritor se comparan por conjunto ordenado de PK y hashes de payload/columnas seleccionadas. No aparecen nuevas auditorías de cambio ni desaparecen las existentes; los valores comparados permanecen iguales. Se distinguen de otras entradas ajenas que pudieran aparecer al consultar documentos.

La ausencia de expediente se acredita por los campos directos, la tabla de índices y los expedientes de todas esas relaciones. No se agregó documento, inventario, índice ni expediente. Este caso no usa un XML de expediente: no se presenta una comparación XML vacía como prueba de modificación o preservación de un archivo aplicable.

Los perfiles existentes del radicador pueden tener valores distintos entre sí, como se observó en el caso anterior. Se registran los flags leídos sin cambiarlos ni forzar cuál perfil toma el login existente; la autorización efectiva de esta ejecución se comprueba en el JWT real y en el endpoint. No se fabricaron claims ni tokens y no se guardaron credenciales en las evidencias.

El primer intento de verificación independiente devolvió REAL_SQL_READ_FAILED, sin información suficiente para atribuir una causa concreta. La incidencia se conserva en [206](Evidencias/206-incidencia-primera-lectura-independiente-ra-noop.json). Se añadió al helper de tooling diagnóstico sanitizado de proceso/consulta disponible y se repitieron únicamente las lecturas; la nueva verificación 203 pasó. No se repitió el PATCH ni se modificaron los datos para resolver la incidencia. Las respuestas exitosas del lector conservan su comportamiento; no cambió C# productivo.

La API completa se inició temporalmente en Production local, con las fuentes y ensamblados comprobados. Las 20 fuentes de almacenamiento contrastadas conservan sus hashes. No hubo cambios C# productivos, DLL nuevas, escrituras SQL fuera del endpoint ni cambios persistidos de configuración en esta ejecución. El host temporal PID **24200** se detuvo después de la verificación; Factura permanece aplicada.

## Evidencias

- [200: preflight real SQL y auditorías](Evidencias/200-preflight-real-radicacion-misma-factura.json).
- [201: host Production](Evidencias/201-host-real-radicacion-misma-factura-arranque.json).
- [202: identidad, único PATCH, HTTP y lectura posterior](Evidencias/202-e2e-real-radicacion-misma-factura-resultado.json).
- [203: lectura independiente, auditorías y correlación](Evidencias/203-e2e-real-radicacion-misma-factura-verificacion.json).
- [204: host detenido tras verificar](Evidencias/204-host-real-radicacion-misma-factura-detenido.json).
- [206: incidencia del primer intento de lectura independiente](Evidencias/206-incidencia-primera-lectura-independiente-ra-noop.json).

El runner es Tools/e2e-agent/run-scrum500-real-radicacion-noop.cjs y el lector propio es src/scrum500RealRadicacionNoopCase.cjs. preflight y verify solo leen; execute requiere supervisión y un marcador exclusivo. Esta ejecución completa el componente de repetición sin cambio de REAL-RA-03; su negativo de permisos y los demás escenarios de 6.15 siguen pendientes, junto con la revisión del usuario. No se publica ni cierra SCRUM-500 con este resultado.

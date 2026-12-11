# Validación visible API por API con datos reales

Recorrido adicional solicitado por el usuario. Se ejecuta una API a la vez sobre la base local `docuarchi`, con login real del actor 141. Cada paso presenta petición sin credenciales, resultado esperado, HTTP y cuerpo reales, RequestId, lectura SQL independiente y resultado de las comprobaciones. Los informes con datos reales permanecen locales en `.tmp/scrum505-validacion-visible/`, fuera del versionado; no incluyen tokens ni contraseñas.

La matriz anterior de 16 APIs con escrituras aisladas permanece en [07-Matriz-E2E-Por-Api.md](07-Matriz-E2E-Por-Api.md). Su PASS no acredita este nuevo recorrido de escrituras en docuarchi ni un ambiente productivo remoto.

| Paso | API | Base | Resultado observado | Estado |
|---|---|---|---|---|
| 1 | R01 · GET /perfiles?Page=1&PageSize=5 | docuarchi | HTTP 200, cuatro perfiles y Total=4; Id/Codigo/Nombre/Descripcion/Activo coinciden con SELECT independiente; cero escrituras RBAC | PASS |
| Siguientes | Otras nueve consultas | docuarchi | Pendientes de ejecución individual y revisión visible | PENDIENTE |
| Escrituras | R12/R13/R14/R08/R09/R15 | docuarchi | Requieren autorización explícita y usuario destinatario de prueba; aún no ejecutadas en esta base | PENDIENTE |

Informe del paso 1: `.tmp/scrum505-validacion-visible/index.html`. Evidencia: `R01-respuesta.json`, `R01-comprobacion-sql.json` y `R01-resultado.json`. Los archivos `R01-total.sql` y `R01-pagina.sql` contienen una sola consulta cada uno. La comparación observa instantes próximos y no promete una instantánea común con un cliente SQL externo ante modificaciones concurrentes.

El recorrido de escritura propuesto usa un perfil exclusivo E2E, vacío e inactivo al crearlo, edición de sus metadatos, revisión de impacto, activación, asignación/revocación a un destinatario de prueba distinto del actor y desactivación final. Conservar su auditoría y comprobar los demás perfiles del destinatario. No usar un perfil operativo para activar/desactivar ni interpretar una prueba con perfil vacío como cobertura de permisos efectivos ganados/perdidos. Antes de cada confirmación, mostrar la intención y el estado revisado. No ejecutar estas operaciones mientras falten autorización y destinatario.

## Recorrido autorizado con el usuario 141

Autorización: «141 autorizado muestrame los resultados». Se ejecutaron 24 solicitudes, cubriendo las 16 APIs implementadas sobre docuarchi; actor y destinatario 141. Se conservan los informes anteriores como antecedentes. El resultado es `passed_with_scope_limits`: los casos ejecutados pasaron, pero R08 no acredita asignación exitosa a un tercero y R09 no acredita revocar un vínculo activo.

| API | HTTP | Resultado real |
|---|---|---|
| R12 Crear | 201 | Perfil exclusivo creado vacío e inactivo; fila y evento verificados |
| R13 Editar | 200 | Nombre y descripción persistidos |
| R14 Activar | 200 | Perfil exclusivo activo durante el recorrido, sin miembros ni permisos |
| R08 Asignar | 403 esperado | Autoasignación rechazada por RBAC_DELEGACION_NO_PERMITIDA; sin vínculo ni evento |
| R09 Revocar | 200 | No-op sobre vínculo ausente; no fabrica fila y conserva su evento |
| R15 Desactivar | 200 | Perfil exclusivo final inactivo |
| R01/R02/R03/R04/R05/R06/R07/R16/R17/R18 | 200 | Diez consultas reales; Total y claves ordenadas de página contrastados con SQL independiente |

Los cinco comandos aceptados se repitieron con la misma intención: replay conservó resultado/HTTP y no añadió eventos. El perfil `E2E_VISIBLE_505_347ECE7DED33` termina inactivo, sin concesiones ni vínculos. Permanecen cinco eventos (cuatro cambios y un no-op). Los hashes y conteos de perfiles, permisos, concesiones y membresías preexistentes coinciden antes/después, excluyendo exclusivamente el recurso de prueba.

Informe local actual: `.tmp/scrum505-validacion-visible/E2E_VISIBLE_505_347ECE7DED33/index.html`, enlazado desde `.tmp/scrum505-validacion-visible/index.html`. Cada resultado muestra petición, respuesta, fecha/correlación y SQL de contraste en archivos separados. [Resumen sin datos personales de las consultas](evidencias/validacion-visible-docuarchi.json).

Para completar R08/R09 con cambio real falta un destinatario distinto del actor 141 o un segundo administrador autorizado. No cambiar las guardas del producto ni aprovisionar un administrador adicional para sortear esa condición. No se ha ejecutado esa variante ni se declara aprobada por este recorrido.

## Error real de creaci?n

Se a?adi? una solicitud con el c?digo existente y nueva intenci?n: HTTP 409, RBAC_ESTADO_EN_CONFLICTO, errors[].UserMessage y meta.RequestId/Metadata con Stage=concurrencia, Operation=crear_perfil, TechnicalCode=NO_ADDITIONAL_CAUSE y detalle controlado. Sin perfil ni evento adicional, confirmado por SELECT antes/despu?s. El recorrido visible acumula 25 solicitudes. El detalle est? en R12-conflicto.html y R12-conflicto-real.json dentro del informe local. El JSON 201 anterior contiene errors=null por tratarse de ?xito.

Hallazgo de contrato documental: las acciones del controlador de gesti?n declaran expl?citamente solo el HTTP de ?xito mediante ProducesResponseType; faltan las declaraciones de errores aplicables para que Swagger describa el envelope existente. El comportamiento HTTP real de error s? se comprob?. Se registra una tarea pendiente para completar esas declaraciones y contrastar el OpenAPI generado, sin crear otro formato de errores.

## Registro nuevo conservado para revision directa

El usuario solicito crear un registro nuevo para revisarlo en la tabla. POST real con actor 141 sobre docuarchi: 201; perfil id=9, codigo PERFIL_REVISION_RBAC_20261210, nombre Perfil de revision RBAC, activo=0. SQL confirmo la fila, creado_por=141, sin permisos ni usuarios vinculados y evento de creacion id=6 con la misma correlacion. El registro queda conservado para revision; no se ejecutaron edicion/activacion ni otros pasos sobre este perfil. [Evidencia y SELECT](evidencias/registro-real-revision-perfil.json).

## Edicion posterior del registro 9

Por solicitud del usuario se ejecuto PATCH real del perfil PERFIL_REVISION_RBAC_20261210 con actor 141: HTTP 200, CambioAplicado=true. Nombre final: Perfil de revision RBAC editado. Descripcion final: Nombre y descripcion actualizados mediante la API de edicion de perfiles. Conserva codigo, estado inactivo y autoria/fecha de creacion; actualizado_por=141. SQL y GET posterior coinciden, evento nuevo id=7 y 13/13 comprobaciones aprobadas, sin cambios en relaciones ni otros perfiles. [Entrada, salida y estado](evidencias/edicion-real-revision-perfil.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/editar-perfil.html.

## Error real de edicion con NombreEsperado antiguo

Sobre el perfil 9 se envio el nombre esperado anterior a la edicion, conservando EstadoEsperado=inactivo y descripcion esperada vigente. Respuesta real 409, Code=RBAC_ESTADO_EN_CONFLICTO, Stage=concurrencia, Operation=comparar_metadatos. El perfil conserva sus valores y los dos eventos previos; 11 comprobaciones HTTP/SQL correctas. UserMessage sigue generico y TechnicalCode=NO_ADDITIONAL_CAUSE: se registra hallazgo pendiente para precisar la causa funcional y la accion de recarga. No declarar aprobada la calidad de ese mensaje solo porque se rechazo correctamente. [Entrada, salida y comprobaciones](evidencias/error-edicion-real-metadatos-obsoletos.json).

## Activacion posterior del registro 9

Por solicitud del usuario se reviso el impacto y se ejecuto POST /perfiles/PERFIL_REVISION_RBAC_20261210/activar con actor 141. Respuesta 200: CambioAplicado=true, inactivo a activo, cero usuarios afectados y sin requerir nuevo login por tratarse de un perfil vacio. SQL y GET posterior confirman activo=1, actualizado_por=141, mismo codigo/nombre/descripcion y creacion original; evento de activacion id=8 con la correlacion de la peticion. 14/14 comprobaciones correctas, sin cambios de relaciones u otros perfiles. El perfil se deja activo para revision, sin ejecutar otras operaciones. [Entrada, salida y comprobaciones](evidencias/activacion-real-revision-perfil.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/activar-perfil.html.

## Error real de activacion con revision anterior

Se repitio la intencion de activar el perfil 9 con EstadoEsperado=inactivo y la huella anterior, usando clave nueva; el perfil ya estaba activo. Respuesta 409, RBAC_ESTADO_EN_CONFLICTO, Stage=concurrencia, Operation=comparar_revision. SQL verifica fila identica, activo=1 y tres eventos antes/despues. 12 comprobaciones de contrato/conservacion correctas; el UserMessage y diagnostico siguen genericos y se registran como hallazgo, no como calidad de mensaje aprobada. Este caso combina estado y huella obsoletos y no acredita sus rechazos por separado. Una repeticion con la clave original seria replay y debe conservar el exito anterior. [Entrada, salida y SQL](evidencias/error-activacion-real-revision-obsoleta.json).

## Precision aplicada al error de activacion

Por instruccion del usuario se corrigio la causa de estado/impacto de R14. Se repitieron los dos casos por separado en el host actualizado sobre docuarchi: 409 con mensaje y codigo tecnico especificos, veinte comprobaciones correctas en total, perfil 9 activo y tres eventos sin cambios. [Respuestas nuevas](evidencias/errores-activacion-revision-precisos-reales.json); las respuestas genericas previas quedan como antecedentes, no como comportamiento actual de estas dos causas.

## Activar perfil ya activo y repetir la misma intencion

Por instruccion del usuario se ejecuto sobre el perfil 9 una revision vigente y una nueva activacion: HTTP 200, CambioAplicado=false, Reproducido=false, activo a activo. La fila completa conserva sus valores y actualizado_en; la nueva intencion registra el evento id=9 con cambio_aplicado=0, de tres a cuatro eventos del perfil. La repeticion con la misma clave y cuerpo devuelve 200, CambioAplicado=false, Reproducido=true y RequestId nuevo; mantiene cuatro eventos y la misma fila. 15/15 comprobaciones correctas, sin cambios de relaciones u otros perfiles. [Entradas, salidas y auditoria](evidencias/activacion-real-sin-cambio-replay.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/activar-noop-replay.html.

## Revocacion del vinculo ausente del 141 con el perfil 9

Por solicitud del usuario se consulto R06 exacto (Total=0) y el impacto de revocar: ausente a ausente. POST real con actor/destinatario 141 devolvio 200, CambioAplicado=false, Reproducido=false, cero afectados y sin requerir login. SQL/GET posterior confirman cero filas del vinculo, perfil 9 activo y sin cambios en su fila ni en otras asignaciones/permisos. Se confirma el evento no-op id=10, de cuatro a cinco eventos del perfil, con familia usuario_perfil, actor/destinatario 141 y cambio_aplicado=0. 14/14 comprobaciones correctas. Este caso no acredita la revocacion de un vinculo activo. [Entrada, salida y evidencia](evidencias/revocacion-real-vinculo-ausente.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/revocar-ausente.html.

## Asignacion y revocacion con cambio real al usuario 136

Autorizacion expresa posterior: "toma 136". Con actor 141, perfil 9 y destinatario 136 se reviso impacto antes de cada comando y se ejecutaron R08/R09 sobre docuarchi: ambos HTTP 200 y CambioAplicado=true. R08 acredito ausente a activo, asignado_por=141 y evento 11; R09 acredito activo a inactivo, revocado_por=141 y evento 12. La fila no se borra: conserva asignado_en=2026-12-10T22:18:15 y revocado_en=2026-12-10T22:18:17 (valores UTC observados). Los GET exactos y SQL independientes coinciden. 36/36 comprobaciones correctas; RequestId de R09: 0HNQN0PDVSOA5:00000006.

Esto completa los casos positivos que faltaban de R08/R09 en el recorrido real; las limitaciones anteriores se conservan como antecedentes de ejecucion. El perfil 9 permanece activo por el estado solicitado en los pasos previos; su vinculo con 136 termina inactivo. No se alteraron el usuario, los otros perfiles/asignaciones ni las concesiones. Al ser un perfil vacio, UsuariosAfectados=0 y RequiereNuevoLogin=false en ambos comandos; no acredita ganancia/perdida de permisos efectivos. No se probo replay de estas dos intenciones en esta ejecucion. [Entradas, salidas y comprobaciones](evidencias/asignacion-revocacion-real-136.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/asignar-revocar-136.html.

## Errores reales de revocacion del usuario 136

Se enviaron cuatro solicitudes reales al POST de revocacion del perfil 9/usuario 136 con actor 141 sobre docuarchi, host Production: 409 por EstadoEsperado=activo cuando el vinculo ya estaba inactivo, 409 por huella anterior con EstadoEsperado=inactivo vigente, 400 por omitir Idempotency-Key y 400 por Motivo vacio. Los dos conflictos tienen mensaje y causa tecnica especificos. Los dos 400 conservan el mensaje generico "Revise los parametros de la consulta." y TechnicalCode=NO_ADDITIONAL_CAUSE: se registra hallazgo de calidad pendiente, no aprobacion de precision.

71/71 comprobaciones de rechazo/contrato/conservacion correctas en la segunda ejecucion. Los siete eventos del perfil, la fila inactiva, fechas/autores, destinatario, permisos y otros perfiles/asignaciones permanecen iguales. Los RequestId finales son 0HNQN0PDVSOA7:00000003 a 00000006; el GET posterior confirma Total=1 y RelacionActiva=false. La primera ejecucion detecto una expectativa erronea del test (validar_comando frente a validar_intencion, confirmado en fuente); se conserva con su fallo y se repitieron los cuatro casos tras corregir solo el test, sin cambios de produccion. [Entradas, salidas y aserciones](evidencias/errores-revocacion-real-136.json), [primera ejecucion conservada](evidencias/errores-revocacion-real-136-primera-ejecucion.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/revocar-136-errores.html. Estos cuatro casos no agotan los errores posibles de R09 ni reemplazan las pruebas previas del fixture.

## Precision aplicada a clave y motivo de R09 (7.11)

Se actualizo la entrega local administrada, con compilacion Debug completa y host Production. Se repitieron siete errores sobre perfil 9/destinatario 136, responsable 141: dos conflictos 409 conservados y cinco validaciones 400 con mensaje/causa tecnica especificos (clave ausente/invalida y motivo vacio/largo/no representable). 129/129 comprobaciones correctas, siete eventos antes/despues y misma fila inactiva con fechas/autores originales. RequestId: 0HNQN22V63GBL:00000003 a 00000009. Las respuestas genericas anteriores siguen como antecedentes. No hay datos sensibles en respuestas ni valores privados de clave en evidencia publica.

La primera repeticion recibio el mensaje nuevo correcto, pero fallo una comparacion del script por tildes alteradas al generarlo; se conserva con su resultado fallido y se repitieron los siete casos tras corregir los literales/entrada Unicode del script, sin cambios de produccion durante esa correccion. [Respuestas nuevas y comprobaciones](evidencias/errores-revocacion-real-136-precisos.json), [primera repeticion conservada](evidencias/errores-revocacion-real-136-precision-primera-ejecucion.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/revocar-136-errores-precisos.html.

## Desactivacion real del perfil 9

Por instruccion del usuario se consulto R02 con OperacionImpacto=desactivar y se envio R15 para PERFIL_REVISION_RBAC_20261210 con responsable 141 sobre docuarchi. Respuesta real 200: CambioAplicado=true, EstadoAnterior=activo, EstadoActual=inactivo, Reproducido=false, UsuariosAfectados=0 y RequiereNuevoLogin=false. El perfil no tiene permisos, por lo que el resultado no acredita perdida de permisos efectivos. SQL y GET confirman activo=0; conserva nombre, descripcion, codigo y creacion, actualizado_por=141 y actualizado_en=2026-12-10T23:04:44 UTC. Evento nuevo 13, operacion desactivar y RequestId=0HNQN22V63GBM:00000003; ocho eventos finales del perfil con los siete anteriores intactos. 19/19 comprobaciones correctas. El vinculo del 136 queda inactivo sin reescribir fechas/autores; permisos y otros perfiles/asignaciones permanecen iguales. No se ejecuto replay ni nuevos errores en este paso. [Entrada, salida y comprobaciones](evidencias/desactivacion-real-revision-perfil.json). Informe local: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/desactivar-perfil.html.

## Nueva ejecucion de las diez consultas tras desactivar el perfil 9

Se ejecutaron diez GET reales con login del 141 sobre docuarchi: R01/R02/R03/R04/R05/R06/R07/R16/R17/R18, todos HTTP 200. 102/102 comprobaciones correctas. Cada pagina coincide con SELECT independiente en todos sus campos, total y orden; incluye contadores, estados, fechas/autores, DTOs anidados, origenes efectivos y claves exactas de eventos. R02 confirma perfil 9 inactivo; R05/R06 muestran el vinculo revocado del 136 y R16 sus ocho eventos de gestion. Las siete tablas RBAC observadas conservan conteo/hash antes/despues. Los SQL se guardan separados, una sentencia por archivo.

| API | Filas devueltas | Total HTTP y SQL |
|---|---:|---:|
| R01 | 5 | 6 |
| R02 | 1 | 1 |
| R03 | 5 | 17 |
| R04 | 5 | 8 |
| R05 | 1 | 1 |
| R06 | 1 | 1 |
| R07 | 5 | 17 |
| R16 | 8 | 8 |
| R17 | 5 | 17 |
| R18 | 1 | 1 |

[Resumen sin valores de login](evidencias/diez-consultas-reales-contraste-sql.json). Informe local con peticiones, respuestas completas, SQL y comparacion: .tmp/scrum505-validacion-visible/PERFIL_REVISION_RBAC_20261210/consultas-actuales/index.html. No se infiere ausencia de una pagina ni se confunde Total con filas devueltas. HTTP y SQL no comparten transaccion; la comprobacion refleja estos instantes y los filtros/paginas indicados. No equivale a todas las variantes de filtros ni a un despliegue remoto.

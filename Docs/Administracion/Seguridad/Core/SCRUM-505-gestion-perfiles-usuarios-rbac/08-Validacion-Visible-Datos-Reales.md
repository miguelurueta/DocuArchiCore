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

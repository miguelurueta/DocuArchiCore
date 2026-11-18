# Plan E2E real de SCRUM-494

API completa en Production, login/JWT real y MySQL local existente. Se reutilizan credenciales locales sin escribirlas en reportes. No Docker ni modificaciones de React. El preview no recibe confirmación de alta ni persiste documentos.

El oráculo de referencias parte del contrato del escritor entrante y de SQL independiente: documento por PK/plantilla/consecutivo e índice, externo desde Remit_Dest_Interno_id_Remit_Dest_Int e interno desde Destinatario_Externo_id_Dest_Ext. Se contrastan catálogos por ID y nombre documental como comprobación suplementaria; no se buscan personas por nombre.

Selección existente: documentos 1049, 1055 y 1051 (roles distintos y colisiones en un dominio), 1024 (colisión recíproca) y 957 (referencias no disponibles bajo el mapeo acreditado). Se ejecutan agrega/remplaza, autenticación ausente, validación, tipo inválido y origen inexistente. Antes/después se contrastan las filas seleccionadas y sus referencias de índice; el host propio debe detenerse y cerrar su puerto.

La búsqueda por lectura no encontró destinatarios internos inactivos ni IDs vacíos en estos candidatos. Esos límites no son PASS de E2E real: están cubiertos por pruebas controladas y quedan identificados para completar aceptación. No se crean fixtures, se reparan históricos ni se heredan autorizaciones de SCRUM-493. Otra tabla y saliente sin mapeo acreditado ya tienen aceptación HTTP real: documentos 379, 380 y 381 de la plantilla 69, `rad_gestionsaliente`, con índice general globalmente único y coincidente con la configuración. Seis casos agrega/remplaza aprobaron con sugerir/sin referencias; textos y asunto coinciden con SQL y las filas no cambiaron. [Evidencia](Evidencias/e2e-http-real-salientes.json). La búsqueda completa encontró 177 salientes indexados, incluidos estos históricos; los ocho recientes inspeccionados antes no tenían índice y no representaban toda la tabla. [Búsqueda ampliada](Evidencias/busqueda-ampliada-solo-lectura.json).

El puente de consumidor se ejecutó desde el arnés del coordinador con respuestas/metadata HTTP reales y fuentes React de lectura: diez casos aprobados, sin enviar un alta y separados de interacción visual.

Para interno inactivo e IDs cero se preparó el [alcance mínimo de dos filas](Plan-Fixture-Minimo.md). Continúa pendiente de autorización propia; no se ha ejecutado seed ni actualización.

## Resultado del alcance propio autorizado

Los casos pendientes de interno inactivo e IDs cero se ejecutaron con el alcance aprobado y pasaron en ambos modos. La [aceptación](Evidencias/aceptacion-e2e.json) y la [limpieza](Evidencias/limpieza-fixture-minimo.json) cierran ese faltante sin excluirlo ni modificar históricos. Las afirmaciones anteriores de pendiente describen la selección inicial y su búsqueda previa.

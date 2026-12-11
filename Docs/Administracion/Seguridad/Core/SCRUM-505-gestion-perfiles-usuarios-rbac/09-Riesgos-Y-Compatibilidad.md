# Riesgos y compatibilidad SCRUM-505

## Compatibilidad

Se conserva AppResponses, casing, HTTP y códigos públicos existentes. R02 añade revisión opcional en metadata y R06 un filtro exacto; sin ellos conservan el comportamiento previo. La huella de impacto es distinta de la huella durable de solicitud: el campo nullable se omite cuando null para preservar el soporte anterior. La creación devuelve 201 vacío/inactivo, incluso en replay; los otros comandos aceptados devuelven 200.

El inventario, fixtures HTTP Production y regresión de SCRUM-504 cubren los consumidores y serialización incluidos en este alcance. El consumo visual futuro se define en [frontend](06-Documento-Tecnico-Frontend.md); no hay aceptación React ejecutada. No se crean tablas/columnas ni se migra el conjunto de APIs históricas.

## Riesgos

Una huella o expectativa puede quedar obsoleta entre revisión y confirmación: el servidor rechaza 409 bajo transacción. La UI debe volver a leer/revisar antes de una intención diferente. Un perfil alternativo puede mantener acceso; UsuariosAfectados representa cambio efectivo, no cantidad de vínculos.

Una respuesta perdida no permite inferir rollback. Reintentar con otra clave puede crear otra intención; conservar clave/cuerpo originales hasta reconciliar. Un GET fallido después de un POST confirmado no deshace el comando. La revocación y RequiereNuevoLogin no invalidan automáticamente JWT anteriores.

Los permisos provisionados manualmente y su SQL conservan [evidencia visible](08-Validacion-Visible-Datos-Reales.md). Antes del cierre faltan SHA finales, reconstrucción y receipt de entrega local; antes de despliegue deben verificarse artefacto, configuración, secretos, SQL y humo del destino. Compilación o CI verde no acreditan ese despliegue.

## Rollback

En un comando nuevo, recurso y evento comparten unidad: un rechazo o fallo previo a confirmar revierte sus cambios. La incertidumbre de commit exige reconciliación; no se afirma que la unidad haya revertido cuando no se conoce la confirmación. No borrar eventos para simular reversión; una rectificación administrativa requiere una nueva operación autorizada y auditada.

Un rollback de versión debe revisar compatibilidad del conjunto de cinco repositorios y sus SHA; no mezclar binarios independientes ni deshacer datos de negocio automáticamente. Este documento no ejecuta un despliegue ni una reversión productiva. La desactivación conserva relaciones e historia; la propuesta de eliminación física fue retirada.

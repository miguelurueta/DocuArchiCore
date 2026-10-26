# Cambios técnicos implementados

## Contrato y arquitectura

Consulta `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=...`. DTOs con nombres JSON explícitos; envelope AppResponses sin cambiar el serializador general. Controller autorizado delega `IPreparacionRespuestaService`, que compone lecturas y política. La DI scoped y los filtros Swagger se registran en `GestionCorrespondenciaRespuestaServiceCollectionExtensions`, sin nuevos registros en Program.cs.

## Persistencia y reutilización

`PreparacionRespuestaRepository` usa DapperCrudEngine + QueryOptions, SELECTs parametrizados y nombres de plantilla únicamente del catálogo confiable del servidor. No contiene UPDATE ni llama al servicio de estructura con fallback escritor. Lee respuesta, identidad, plantilla/trámite, solicitudes, último firmante y contexto documental existente `RAD_GESTION_RESPUESTA`.

Las consultas existentes de correo, firmas autorizadas y tipos tienen sobrecargas con `DatabaseOperationDiagnostics`. Sus firmas originales conservan comportamiento; las nuevas capturan causa también ante resultado fallido sin excepción. Correo distingue `configuration_missing` de `empty`; los mensajes del proveedor nunca se copian a la respuesta nueva. Las consultas detalladas de firmas usan alias válido y parámetros sin puntos, compatibles con el motor actual.

## Política y referencia

Canal 0: centro obligatorio y correo opcional; canal 1: correo obligatorio y centro opcional. Se verificaron ambos valores en Development y las ramas legacy. Otros valores bloquean. Firma 1 obliga, 0/NULL no exige, otros valores bloquean; sin evidencia de permiso opcional no se habilita firma opcional. Correo certificado es independiente del PDF y del canal. EMAIL-SERVICE sigue no integrado.

La referencia `v1:<SHA256>` se calcula en .NET sobre contexto, política, solicitudes, correo, candidatos, selección, catálogo y huellas del contenido/documento/contexto del editor. Incluye contenido y fechas/versiones disponibles: cambiar HTML sin cambiar fecha también cambia la referencia. No se devuelve HTML ni se persiste operación; 06 deberá releer servidor. No se promete snapshot transaccional de las lecturas.

## Aprobación: límite verificado

El esquema de solicitudes inspeccionado no vincula decisión con documento/versión, y no se localizó una fuente verificable del requisito obligatorio de aprobación. Se devuelve `requerida:null` y `EVIDENCIA_NO_VERIFICADA`, o `PENDIENTE` si hay solicitud pendiente. Estado 4 se informa anulado aunque tenga fecha. No se incorporan permisos de firmas de una aprobación sin versión acreditada. Esta condición es visible y bloquea; no se inventó una tabla/configuración ni se declaró no requerida. `puedeConfirmar` siempre false en esta entrega.

# E2E reales con estados temporales autorizados — CONTABIL / 19263

Estado: **dos rechazos esperados ejecutados y verificados; restauración final PASS**. El usuario pidió expresamente cerrar temporalmente el expediente asociado al radicado y aplicar el estado de firma al documento para ejecutar esas pruebas. Esta autorización habilita únicamente la preparación temporal de esos estados de negocio; no altera el alcance de almacenamiento ni autoriza firmas criptográficas, cambios de esquema o permisos.

## Ejecuciones separadas

Documento **19263**, inventario **26393**, radicado **2600496700167**, gabinete CONTABIL y expediente **575**. Login real Gestión **141** / radicador **27**, permiso RA y destino DA acreditados. Cada caso envió un único PATCH al endpoint workflow-radicacion/19263 con Contexto=RADICACION, Tipo=entrante e IdTipologiaDocumental=44 (Factura). La selección ya coincidía: ambos rechazos demuestran que las restricciones se validan antes de devolver éxito por ausencia de cambio.

| Caso | Estado temporal antes del PATCH | Respuesta real | RequestId |
|---|---|---|---|
| REAL-COM-02-CIERRE-CONTROLADO | Expediente 575 cerrado (2), flags firma 0/0 | 409, TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE, 197 ms | 0HNQ9N7DQ8245:00000001 |
| REAL-COM-02-FLAG-FIRMA-CONTROLADO | Expediente abierto (1), flags firma 1/1 | 409, TIPDOC-UPD-DOCUMENT-SIGNED, 136 ms | 0HNQ9NI6NBQ3L:00000001 |

Primero se cambió solo ESTADO_EXPEDIENTE de 1 a 2 y se comprobó el rechazo de cierre. Tras la verificación independiente y detener su host, se restauró el expediente a 1. Después se activó ESTADO_FIRMA_DIGITAL de 0 a 1 tanto en CONTABIL/19263 como en registro_producion_documental/26393; se comprobó el rechazo de firma con el expediente abierto, se detuvo el segundo host y se restauraron ambos flags a 0. Activar los dos bloqueos a la vez habría ocultado el de expediente por el orden de validación.

El cierre se hizo sobre el expediente real compartido: la línea base encontró **713 inventarios vinculados, 641 índices SQL y 700 nodos XML**. No se creó ni reasignó un expediente para reducir artificialmente ese alcance. El estado 2 como cerrado se contrastó con el legado Class_ra_ver_version_documento.vb; el repositorio nuevo exige estado 1 para permitir la operación.

## Diagnóstico y persistencia

Ambas respuestas serializadas tienen success=false, data=null, errors[].Code/UserMessage, meta.RequestId y Metadata.Stage=restrictions. El cierre informa Operation=ResolverExpedientesDisponibles y detalle controlado «Un expediente asociado no tiene el estado disponible requerido.»; la firma informa Operation=ComprobarDocumentoSinFirmas y «Las fuentes verificadas indican una firma del archivo actual.». TechnicalCode es null en ambos casos, sin inventar una causa de proveedor. Cada RequestId coincide con el errorCode y el usuario 141 de su log. Las comprobaciones no encontraron secretos configurados evaluados, SQL crudo, stackTrace ni rutas absolutas en las respuestas; tokens y credenciales no se guardaron.

Las lecturas posteriores y los verificadores independientes confirman que cada PATCH conserva documento, inventario, índices, metadatos del expediente y todos los bytes del XML respecto de su propio estado temporal previo. No hubo nuevas auditorías funcionales de actualización de tipología. Factura 44 y su clasificación permanecen iguales. Los cambios de estado fueron preparación explícita de la prueba, fuera de la API de tipología; no se presentan como mutaciones realizadas por el PATCH ni como firmas auténticas.

## Restauración final

Una lectura independiente posterior a restaurar cotejó la línea base inicial completa: documento/inventario, contexto Workflow protegido, índices/expediente, firmas/versiones y auditorías de cambio. Se compararon además los hashes de **todas las filas** de los 713 inventarios y 641 índices del expediente, y el XML íntegro de 700 documentos. Todos los checks dieron PASS.

Estado final: **expediente 575 abierto (1), flags firma 0/0 y Factura 44 conservada**. Los hosts propios PID 23644 y 44536 están detenidos. Las 60 fuentes productivas y 20 fuentes de almacenamiento cotejadas mantienen sus hashes. No se modificó código productivo, configuración persistida, esquema, permisos, certificados, versiones ni contenido XML para preparar los casos.

**Alcance de firma:** se comprueba el rechazo por flags de firma digital activados de forma controlada sobre datos reales y con HTTP/SQL/XML reales. No acredita creación o validación de firma criptográfica ni la variante de certificado electrónico vigente con flags cero. La primera lectura de preparación se repitió tras corregir únicamente el generador local de hashes, antes de cualquier UPDATE o PATCH; no hubo reintentos de las mutaciones ni de las peticiones.

## Evidencias y herramientas

- [231: línea base, alcance compartido y estados originales](Evidencias/231-preparacion-estados-temporales-restricciones-autorizadas.json).
- [232: cierre temporal confirmado](Evidencias/232-cierre-temporal-autorizado-expediente-575.json).
- [233: preflight cerrado](Evidencias/233-preflight-real-expediente-cerrado.json), [234: host](Evidencias/234-host-real-expediente-cerrado-arranque.json), [235: HTTP y SQL/XML](Evidencias/235-e2e-real-expediente-cerrado-resultado.json), [236: verificación independiente](Evidencias/236-e2e-real-expediente-cerrado-verificacion.json), [237: host detenido](Evidencias/237-host-real-expediente-cerrado-detenido.json).
- [238: expediente restaurado](Evidencias/238-restauracion-estado-expediente-575.json), [239: flags de prueba activados](Evidencias/239-activacion-temporal-flags-firma-19263.json).
- [240: preflight firmado](Evidencias/240-preflight-real-documento-firmado.json), [241: host](Evidencias/241-host-real-documento-firmado-arranque.json), [242: HTTP y SQL/XML](Evidencias/242-e2e-real-documento-firmado-resultado.json), [243: verificación independiente](Evidencias/243-e2e-real-documento-firmado-verificacion.json), [244: host detenido](Evidencias/244-host-real-documento-firmado-detenido.json).
- [245: flags restaurados](Evidencias/245-restauracion-flags-firma-19263.json), [246: contraste final con la línea base](Evidencias/246-verificacion-restauracion-restricciones-temporales.json).

El agente aplicó las cuatro transiciones mediante set-scrum500-real-temporary-restriction.cjs y src/scrum500TemporaryRestrictionState.ps1: acciones fijas, identidad/estado esperado, comprobación InnoDB, transacción, fila única, commit confirmado y marcador sin reintento automático. Los scripts SQL [09](Sql/09-cerrar-temporalmente-expediente-575.sql), [10](Sql/10-restaurar-expediente-575.sql), [11](Sql/11-activar-flags-firma-prueba-19263.sql) y [12](Sql/12-restaurar-flags-firma-prueba-19263.sql) quedan como referencia revisable y alternativa manual; no deben repetirse después de estas ejecuciones.

Los runners específicos de expediente-cerrado y documento-firmado comparten src/scrum500RealControlledRestrictionCase.cjs y tienen marcadores independientes. Se actualiza la matriz REAL-COM-02 para Radicación con estos resultados y límites. Los demás escenarios, aceptación del usuario y gates ERR/DOC/LEG siguen abiertos; estos dos PASS no completan por sí solos 6.14/6.15 ni autorizan publicar o cerrar SCRUM-500.

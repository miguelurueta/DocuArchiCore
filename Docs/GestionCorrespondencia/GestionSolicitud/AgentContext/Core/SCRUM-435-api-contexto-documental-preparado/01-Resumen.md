# SCRUM-435: API de contexto documental preparado

El POST existente /api/GestionCorrespondencia/solicitudes/contexto-documental entrega texto OCR/Office común persistido, autorizado y limitado. El Controller consume el nuevo orquestador ConsultaContextoPreparadoSolicitudService; este llama al adaptador de SCRUM-434, que conserva la dependencia hacia el caso de uso de metadata de SCRUM-431. No hay ciclo DI.

Se preservan ruta, autorización, envelope AppResponses, códigos/HTTP existentes y agent-context-v1. Se añaden data.schemaVersion solicitud-document-context-v2, flags de salida, procedencia de archivo y cobertura exclusiva autorizada. El endpoint consulta persistencia y revalida ACL, inventario, revisión y versiones antes de entregar. No prepara extracción ni escribe proyecciones.

Código: tres archivos DTO, cuatro Services y dos Api; Core aporta pruebas, runner y documentación. Repository/Models/Abstractions no cambian. No se requiere SQL ni permiso nuevo. [Base técnica SCRUM-434](../SCRUM-434-adaptador-extraccion-contexto-solicitud/01-Resumen.md); contratos/contexto en SCRUM-431 e inventario/indexación de SCRUM-432/433 conservan su documentación propia.

Validación vigente: 229 aprobadas y una omitida en regresión; cinco E2E HTTP reales aprobadas. [Evidencia](07-Pruebas.md). El caso adicional empty y los controles documentales/arquitectónicos/CI finales se acreditan por separado; este documento no declara cerrado el SCRUM.

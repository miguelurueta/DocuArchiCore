# Inventario y cambios técnicos

| Área inspeccionada | Hallazgo | Acción |
|---|---|---|
| Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs | Ruta canónica, claims, failure=400; log con radicado | Conservar ruta/HTTP y proteger logging |
| Api/Program.cs | PropertyNamingPolicy=null | No renombrar DTOs previos; anotaciones explícitas solo en envelope nuevo |
| DTOs/.../ContextoHistorico/RespuestaHistoricalContextResponseDto.cs | Fuentes/DatosFaltantes y sin schemaVersion común | Añadir AgentContext opcional |
| Services/.../Consulta/RespuestaHistoricalContextService.cs | BuildFragmentId local, ParseFragments List<string> | Adaptar lectura compatible y procedencia comprobada |
| Services/.../DocumentProcessing/Persistence/IRespuestaHistoricalDocumentProcessingPersistenceService.cs | Persiste objetos FragmentId/Sequence/Text y metadata | Reutilizar IDs existentes; no reimplementar extractor |
| Services/.../Consulta/RespuestaHistoricalContextErrorResponseFactory.cs | upstreamErrors sin uso; sanitización parcial | Preservar causa y diagnóstico seguro con la infraestructura actual |
| Repository/.../IRespuestaHistoricalContextReadRepository.cs | DefaultAlias por conexión; detalle crudo de error | Verificar ámbito/base/autorización; propagar diagnóstico controlado |
| Models/.../RespuestaHistoricalDocumentReadModel.cs | No todos los punteros/versiones requeridos están expuestos | Ampliación interna aditiva con datos reales, sin fabricar campos |
| DocuArchiCore.Abstractions | Sesiones de seguridad, sin referencia DTO | Reutilizar sesiones; nuevos puertos en Services común |

Rutas completas y commits inspeccionados: Evidencias/inventario-refinamiento.json. Nuevas rutas: DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun; Models/Models/GestionCorrespondencia/AgentContext/Comun; Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun; Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun. Mantener namespaces reales ya presentes; confirmar estructura antes de crear clases.

## Diccionario verificado en MySQL 5.1.37 aislado

Tabla nueva candidata: ra_context_history_call_evidence. No hay equivalente de evidencia por consulta demostrado en las rutas inspeccionadas; los eventos existentes describen indexación, no garantizan una instantánea consultada. Confirmar esquema desplegado y reusar equivalente si aparece; este diccionario no autoriza ejecutar DDL.

| Columna | Tipo MySQL 5.1 | Contrato |
|---|---|---|
| id | BIGINT UNSIGNED AUTO_INCREMENT | PK interna |
| scope_key | VARCHAR(120), no nulo | Base estable resuelta en servidor |
| context_call_id | VARCHAR(36) ascii_bin, no nulo | UUID por consulta; no X-Request-Id |
| schema_version | VARCHAR(40), no nulo | agent-context-v1 |
| request_id | VARCHAR(120), no nulo | Correlación validada, sin datos personales; no clave de identidad |
| actor_id | INT, nullable | Auditoría cuando esté resuelto |
| reference_set_json | LONGTEXT, no nulo | Solo referencias opacas, versiones, hashes e indicadores; no texto ni filtros |
| payload_digest | CHAR(64) ascii_bin, no nulo | Hash de serialización canónica del manifiesto de referencias |
| truncated | TINYINT, no nulo | Cobertura observada al consultar |
| created_at / expires_at | DATETIME UTC, no nulo | Expiración derivada de configuración positiva obligatoria |

UNIQUE(scope_key,context_call_id), índice expires_at/id y PK id. InnoDB/utf8; no JSON nativo, procedimientos, DELIMITER ni alteración destructiva de índices anteriores. Cada lectura filtra ámbito y expiración, valida manifiesto y autorización actual. Límites del manifiesto acotados por límites ya aplicados al histórico; no guardar el body completo. Escribir antes de anunciar citas; transacción corta sin extracción ni acceso remoto. No crear copia autoritativa de texto ni tablas del generador.

## Implementación y decisiones comprobadas

La inspección de metadatos de la base configurada confirmó que la tabla nueva no existía y que las rutas/permisos documentales existen. No se aplicó DDL sobre esa base. La migración se ejecuta exclusivamente en las bases sintéticas propiedad del fixture. `context_call_id` usa VARCHAR(36): MySql.Data convierte CHAR(36) a Guid y rompe el mapeo string. La clave mantiene colación ascii_bin y validación UUID.

El manifiesto añade `DocumentContextId` como localizador interno del índice; no se publica al cliente. Su identidad documental pública sigue siendo el digest canónico de SCRUM-450, independiente del proveedor y del usuario. `reference_set_json` se hashea sobre sus bytes serializados, se conserva sin reserializar y se valida al resolver. No es un estándar externo de canonicalización JSON. Hasta 500 referencias y 1.000.000 de caracteres por manifiesto; exceder cobertura devuelve truncado/parcial o fallo controlado si no puede persistirse.

La autorización consulta `system1rut` y la existencia del documento en el gabinete validado; el usuario DocuArchi proviene de `IdUsuarioDa`, no de `usuarioid`. Se consulta primero el permiso del grupo y luego, si no existe, el del usuario. Cero, múltiples grupos o permisos duplicados no conceden acceso. La resolución repite autorización vigente.

El productor actual no garantiza los campos metadata `sourceVersion` y `extractionRef`. Sin ambos campos persistidos y fragmentos estructurados originales se devuelve partial/source_not_found; no se infiere versión del número de fila ni del job. Los datos de procedencia completa de aceptación son fixtures sintéticos expresos; no certifican integración de OCR ni un productor futuro.

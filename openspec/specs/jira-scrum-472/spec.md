# jira-scrum-472 Specification

## Purpose
TBD - created by archiving change scrum-472-formalizar-respuesta-inicio-formulario. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Contrato de preparación acordado
La API SHALL implementar los requisitos del contrato de preparación 01 / SCRUM-473, disponibles en `Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md`, con trazabilidad a SCRUM-472 y preservando consumidores existentes. DTO/OpenAPI SHALL concretarse mediante inventario de código/consumidores; la propuesta MUST NOT presentarse como endpoint existente.

#### Scenario: Fuente contractual disponible en el repositorio
- **WHEN** se refina la preparación usando la sección contractual de 01 y el inventario real
- **THEN** se concretan sus nombres, tipos, nulabilidad, casing y HTTP sin exigir al usuario un archivo externo ni la implementación completa de los demás contratos de SCRUM-473

### Requirement: RQ-02 Autorización por contexto
El servidor SHALL resolver actor y empresa/alias por claims confiables y comprobar permisos, área y pertenencia respuesta-radicado-tarea antes de exponer contexto, correo o firmantes.

#### Scenario: Identificador de otro contexto
- **WHEN** los IDs no pertenecen al contexto autorizado, aunque sean válidos por separado
- **THEN** se rechaza la lectura sin datos ajenos ni ejecución de consultas divulgables

### Requirement: RQ-03 Consulta sin efectos de negocio
Preparación SHALL ser una lectura sin actualizaciones, fallback de asociación de tarea, generación documental, firma, expediente, envío, operación durable o mutación Workflow. SHALL excluir listado y cantidad de adjuntos y no exigir expediente/PDF definitivo.

#### Scenario: Asociación de tarea ausente
- **WHEN** no hay una asociación consistente para el contexto solicitado
- **THEN** se informa ausencia o conflicto según contrato y no se invoca sincronización ni escritura

### Requirement: RQ-04 Ausencia distinguible de fallo
Las lecturas SHALL distinguir resultado vacío/configuración insuficiente de fallo técnico, incluso sin excepción, y preservar la causa disponible hasta HTTP sin degradación permisiva.

#### Scenario: Consulta de catálogo o firmas falla
- **WHEN** el proveedor retorna un resultado fallido sin lanzar excepción
- **THEN** se publica un fallo técnico seguro y no una lista vacía exitosa ni una política por defecto

### Requirement: RQ-05 Contexto y correo principal
El servidor SHALL resolver plantilla y destinatario, contexto real de respuesta/radicado/vencimiento y correo principal. Principal SHALL ser de solo lectura; ausente/inválido permite visualizar y bloquea elegibilidad electrónica futura. No SHALL inventar navegación ni permiso de corrección; copias no sustituyen principal.

#### Scenario: Corrección autorizada externa
- **WHEN** la gestión existente corrige el principal y se recarga preparación
- **THEN** se relee el valor del servidor y su referencia, sin persistir cambios desde este formulario

### Requirement: RQ-06 Aprobación previa visible
Preparación SHALL consultar solicitudes vigentes aplicables sin operationId, distinguir decisión/vigencia/documento y publicar motivos funcionales. Toda pendiente vigente bloquea; aprobación obligatoria sin evidencia positiva y vigente también bloquea. Fecha no nula no acredita aprobación. Los estados públicos SHALL provenir del contrato y su mapeo comprobado.

#### Scenario: Pendiente sin operación
- **WHEN** una solicitud vigente está pendiente aunque la aprobación fuera opcional
- **THEN** el formulario muestra el estado y bloqueo sin iniciar operación ni otorgar candidatos por ese solo estado

#### Scenario: Anulación, versiones y múltiples solicitudes
- **WHEN** existen decisión anulada con fecha, versión anterior, solicitudes múltiples o evidencia insuficiente
- **THEN** se evalúa la política verificada sin asumir aprobación, mayoría o unanimidad y se conserva un bloqueo controlado cuando no puede acreditarse elegibilidad

### Requirement: RQ-07 Firmantes autorizados
El servidor SHALL devolver candidatos con ID/nombre/cargo y selección justificada usando consultas existentes verificadas. Sin aprobación MUST NOT enviar 0 al orquestador que exige ID positivo. El candidato anterior requiere autorización vigente; certificado default no selecciona persona.

#### Scenario: Revocación o ambigüedad
- **WHEN** el candidato previo fue revocado o hay varios candidatos sin preferencia inequívoca
- **THEN** no se selecciona al revocado ni se elige arbitrariamente; se solicita elección o se informa bloqueo si no hay candidatos

### Requirement: RQ-08 Tipos activos
Preparación SHALL entregar tipos activos desde catálogo real, preservando distinción entre vacío y error de lectura. SHALL mantener separados tipo de respuesta, canal y estados de formalización.

#### Scenario: Catálogo vacío
- **WHEN** la consulta exitosa de tipos activos no devuelve opciones
- **THEN** se informa la condición y bloqueo funcional correspondiente, sin fabricar un ID

### Requirement: RQ-09 Política verificable de tres casillas
Un resolvedor sin efectos SHALL devolver inicial/aplicable/obligatoria/editable/razón para correo, firma del PDF y centro. Su matriz MUST identificar fuente/campo/valor y pruebas. Firma 1 obliga, 0/NULL no exige y otros valores invalidan; ausencia de obligación no concede firma opcional. Correo certificado no activa canal ni firma del PDF.

#### Scenario: Canal o política desconocida
- **WHEN** falta configuración indispensable, un valor no está mapeado o falla su consulta
- **THEN** no se habilitan opciones por defecto; se distingue bloqueo funcional de fallo técnico sin inventar equivalencias legacy

### Requirement: RQ-10 Referencia y confirmación futura
La preparación SHALL exponer la referencia verificable acordada en 01 para documento/política/aprobación, sin persistir 02 ni confiar en snapshot cliente. La confirmación SHALL permanecer deshabilitada en este corte; 06 releerá servidor y rechazará cambios relevantes.

#### Scenario: Preparación con requisitos satisfechos
- **WHEN** no hay bloqueos funcionales para los datos consultados
- **THEN** la primera entrega sigue sin confirmación operativa ni endpoint ficticio

### Requirement: RQ-11 Contrato de errores observable
La API nueva SHALL cumplir ERR-01..08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`: Code/UserMessage/message, requestId y diagnóstico disponible seguro en HTTP, preservación de causa, sanitización antes de truncar y logs correlacionados también en Production. Los consumidores existentes SHALL conservar semántica y estados mediante pruebas de compatibilidad.

#### Scenario: Causa sensible o desconocida en Production
- **WHEN** ocurre fallo con excepción o resultado fallido, causa conocida/desconocida y datos sensibles
- **THEN** respuesta serializada y logs correlacionados no exponen secretos/SQL/rutas/documentos ni inventan causa; el diagnóstico seguro no depende de Development

### Requirement: RQ-12 Evidencia y límites de aprobación
El cambio SHALL cumplir `openspec/context/OPSXJ_BACKEND_RULES.md` con DI modular según prompt específico, pruebas HTTP/repositorio/servicio/DI y documentación propia SCRUM. Revisión final SHALL registrar `architecture-review.json.apiErrorReview` con evidencia por requisito, hashes y commits. Build, Swagger o prompt-review por sí solos MUST NOT acreditar implementación.

#### Scenario: Verificación de la entrega
- **WHEN** se propone publicar
- **THEN** se comprueban ausencia de escrituras, aislamiento, correo, firmas, tipos, aprobación, matriz de política, referencia, compatibilidad y ERR-01..08 con comandos/resultados reales; se reconstruye el conjunto final y se conserva la trazabilidad histórica


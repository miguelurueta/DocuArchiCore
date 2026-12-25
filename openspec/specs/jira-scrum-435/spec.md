# jira-scrum-435 Specification

## Purpose
Definir la consulta HTTP autorizada de contexto documental preparado para solicitudes, con contrato aditivo v2, controles de salida, cobertura exclusiva, límites de contenido y diagnóstico sanitizado, reutilizando resultados OCR y Office persistidos sin iniciar extracción ni escribir proyecciones.
## Requirements
### Requirement: Endpoint preparado único
El sistema MUST integrar la ruta HTTP existente con el lector preparado sin ciclos DI, SQL en controller ni otro endpoint.

#### Scenario: Consulta autorizada preparada
- **WHEN** Se recibe un POST válido y autorizado
- **THEN** La respuesta incluye texto común vigente por la ruta existente y conserva el envelope transversal

### Requirement: Extensión compatible y versionada
El sistema MUST mantener campos/códigos/estados previos y agent-context-v1, añadiendo schemaVersion propia de solicitud y controles aditivos.

#### Scenario: Consumidor anterior
- **WHEN** El cliente omite los flags nuevos
- **THEN** El request previo continúa siendo válido y las colecciones nunca son null

### Requirement: Controles de salida
El sistema MUST omitir lectura textual y fragmentos cuando incluirFragmentos=false; summary no se inventa y URLs temporales nunca se retornan.

#### Scenario: Salida sin fragmentos
- **WHEN** El cliente solicita incluirFragmentos=false
- **THEN** No se llama al lector común de texto y fragments es vacío; incluirUrlsTemporales=true produce400

### Requirement: Cobertura autorizada exclusiva
El sistema MUST calcular nueve contadores de fuente exclusivos sobre el inventario autorizado, independientes del límite de documentos devueltos.

#### Scenario: Límite de salida
- **WHEN** Existen más documentos autorizados que maxDocuments
- **THEN** Los contadores cubren el inventario acreditado y documentsReturned/documentsWithFragments describen la salida limitada

### Requirement: Vigencia y seguridad
El sistema MUST revalidar ACL, inventario, revisión, asociaciones y versión antes de entregar texto.

#### Scenario: Carrera de revisión o permisos
- **WHEN** La revisión o autorización cambia durante la lectura
- **THEN** La salida se rechaza sin fragmentos obsoletos, preservando el código y diagnóstico seguro aplicables

### Requirement: Lectura sin preparación
El sistema MUST usar persistencia y lector común sin abrir originales ni crear OCR, jobs o proyecciones.

#### Scenario: Resultado ausente
- **WHEN** No existe preparación vigente
- **THEN** La respuesta es parcial con motivo controlado y no modifica tablas ni dispara trabajo

### Requirement: Contrato de errores HTTP
El sistema MUST cumplir ERR-01..08 y compatibilidad de errores existentes, con causa y correlación observables también en Production.

#### Scenario: Fallo con causa disponible
- **WHEN** Una consulta o lector falla con causa conocida o resultado fallido sin excepción
- **THEN** La respuesta HTTP conserva Code/UserMessage/message/status, publica diagnóstico controlado y no filtra secretos ni datos

### Requirement: E2E real reutilizada
El sistema MUST extender E2E existentes con login y datos reales, comparando HTTP con resultados comunes y tablas.

#### Scenario: Recorrido completo
- **WHEN** Se consulta un contexto real ready, partial o empty
- **THEN** Se conservan comandos, JSON reales y tablas antes/después sin confundir dobles con E2E

### Requirement: Normas y trazabilidad
La implementación MUST aplicar OPSXJ_BACKEND_RULES, DOC/LEG/ERR y documentación propia por SCRUM, con CI en repos de código.

#### Scenario: Validación final
- **WHEN** Se prepara publicación
- **THEN** Revisiones semánticas, contratos, E2E y CI tienen evidencia vigente y no se crea SQL innecesario


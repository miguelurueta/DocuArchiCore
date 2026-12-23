# jira-scrum-434 Specification

## Purpose
Definir la lectura autorizada y acotada de resultados OCR y Office preparados para el contexto documental de solicitudes, reutilizando las extracciones comunes y conservando pertenencia, concurrencia, sanitización y compatibilidad incremental.
## Requirements
### Requirement: Preparacion y lectura separadas
El sistema MUST separar la preparación de referencias de fondo de la lectura online; la lectura no puede invocar preparación, persistencia, polling ni creación de jobs.

#### Scenario: Lectura de referencias preparadas
- **WHEN** se consulta un contexto previamente indexado
- **THEN** se leen sus referencias y el texto común sin escrituras ni extracción

### Requirement: Resultado comun autorizado
El adaptador MUST reutilizar disponibilidad y resultados OCR/Office del núcleo con ámbito, gabinete y documento autorizados. No abrir originales, artefactos físicos ni recalcular hashes de contenido.

#### Scenario: OCR y Office por la misma ruta
- **WHEN** dos procesadores tienen resultados comunes vigentes
- **THEN** ambos se entregan por el mismo lector y no se resuelven bytes originales

### Requirement: Pertenencia de referencias
Cada fragmento MUST pertenecer al documento, archivo, extractionRef y sourceVersion vigentes; sus IDs deben conservarse exactamente.

#### Scenario: Fragmento ajeno o artefacto ausente
- **WHEN** la referencia no coincide con la extracción acreditada o falta el resultado
- **THEN** no se entrega texto inválido ni se presenta vacío como éxito

### Requirement: Revalidacion y concurrencia
El sistema MUST revalidar inventario, permisos, contextVersion y observaciones antes de entregar; una modificación concurrente rechaza referencias anteriores.

#### Scenario: Cambio durante la lectura
- **WHEN** cambia la versión, revisión, vínculo o permiso durante selección
- **THEN** se rechaza la entrega sin usar una versión histórica

### Requirement: Persistencia compartida
La preparación MUST usar el commit CAS y seguimiento de SCRUM-433; ra_contex_solic_document_fragment conserva referencias y no otra copia autoritativa de texto.

#### Scenario: Extraccion compartida por solicitudes
- **WHEN** dos solicitudes autorizadas referencian la misma extracción
- **THEN** se conservan IDs/versiones del núcleo sin nuevo job ni texto duplicado

### Requirement: Estados honestos
El adaptador MUST conservar estados controlados y cobertura parcial; empty requiere inventario autorizado completo sin documentos elegibles. No inventar summaries ni páginas.

#### Scenario: Ausencia y politica deshabilitada
- **WHEN** no existe resultado y la política excluye o pausa el documento
- **THEN** se devuelve estado y motivo explícitos, sin pending infinito ni extracción

### Requirement: Limites y sanitizacion
La salida MUST respetar presupuestos de documentos, fragmentos, caracteres y tokens estimados, sanitizar controles y cortar Unicode sin corromper referencias o caracteres.

#### Scenario: Presupuesto agotado
- **WHEN** el contenido supera un límite de salida
- **THEN** se entrega una salida limitada con truncamiento explícito y sin fabricar otro fragmentId

### Requirement: Compatibilidad incremental
La entrega MUST conservar los contratos HTTP/DTO actuales y preparar el consumo por SCRUM-435 sin controller nuevo. Las causas internas disponibles deben propagarse con diagnóstico controlado.

#### Scenario: Fallo de dependencia
- **WHEN** el núcleo retorna un fallo conocido o una excepción
- **THEN** se conserva su causa interna y no se expone texto técnico crudo

### Requirement: Pruebas y evidencia propias
La entrega MUST ejecutar build, pruebas focales/regresión y E2E real del recorrido habilitado, reutilizando runners existentes y conservando evidencia propia.

#### Scenario: Reutilizacion de E2E
- **WHEN** se extiende un escenario existente para el adaptador
- **THEN** se registran nuevas entradas/salidas, tablas y resultados; PASS antiguos o dobles no acreditan ejecución real

### Requirement: Normas de implementacion y documentacion
El cambio MUST aplicar openspec/context/OPSXJ_BACKEND_RULES.md, LEG-01..08, DOC-01..08, radiografia-v1 y ERR-01..08 con evidencias vigentes y traspasos explícitos.

#### Scenario: Cierre previo a publicación
- **WHEN** se revisan código, diagramas, errores y pruebas
- **THEN** se corrigen omisiones y validan localmente inventario, firmas y evidencias sin tareas documentales nuevas en CI


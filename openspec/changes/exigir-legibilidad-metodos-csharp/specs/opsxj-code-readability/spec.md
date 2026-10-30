## Purpose

Hacer verificables las reglas de nombres descriptivos en español y documentación útil de los métodos C# nuevos o modificados dentro del flujo OPSXJ.

## ADDED Requirements

### Requirement: RQ-06 Revisión textual de instrucciones LEG
El revisor de prompts SHALL exigir instrucciones LEG-01..08 cuando el objetivo implique crear o modificar funciones C# de producción, con hallazgos accionables y sin certificar el código implementado.

#### Scenario: Prompt incompleto para funciones CSharp
- **WHEN** el objetivo pide crear o modificar funciones C# y faltan instrucciones de nombres, XML, alcance, excepciones o evidencia semántica
- **THEN** prompt-review devuelve BLOCKER con el requisito faltante y exit 1

#### Scenario: Prompt conforme
- **WHEN** el prompt exige norma, nombres descriptivos en español, XML útil, alcance incremental, excepciones justificadas y revisión semántica por miembro/hash
- **THEN** no genera hallazgos LEG y conserva el esquema de reporte y controles existentes

#### Scenario: Menciones incidentales o alcance ambiguo
- **WHEN** solo se documentan ejemplos C# o se modifica frontend/tooling sin código C# de producción
- **THEN** no se imponen reglas LEG por referencias incidentales; el alcance C# contradictorio o insuficiente genera MAJOR para revisión manual

#### Scenario: Palabras clave y dispensas
- **WHEN** el prompt solo enumera términos, enlaza la norma o vuelve opcionales las obligaciones
- **THEN** esas menciones no satisfacen las instrucciones exigidas

### Requirement: RQ-01 Instrucciones consistentes de legibilidad
El flujo SHALL incluir la norma de nombres descriptivos en español y documentación XML en los artefactos nuevos y traspasos, sin sobrescribir refinamientos existentes.

#### Scenario: Nuevo cambio no interactivo
- **WHEN** se ejecuta orchestrate:new para un cambio nuevo
- **THEN** sus artefactos exigen verbo, objeto/finalidad, XML útil, validación del código y revisión semántica

#### Scenario: Reejecución con refinamientos
- **WHEN** ya existen artefactos editados por el usuario
- **THEN** se conservan sus contenidos sin imponer una migración general

### Requirement: RQ-02 Alcance por miembro afectado
La validación SHALL revisar métodos de producción nuevos o modificados, contratos de interfaz y constructores, incluidos primarios, en todos los repositorios de implementación declarados.

#### Scenario: Cambio en un método de archivo histórico
- **WHEN** un archivo contiene dos métodos históricos y solo se modifica uno
- **THEN** se exige cumplimiento al método modificado y se conserva el otro fuera del alcance

#### Scenario: Sobrecarga o constructor primario nuevo
- **WHEN** se agrega una sobrecarga, una firma de interfaz o un constructor primario
- **THEN** se inventaría de forma individual con sus parámetros reales

### Requirement: RQ-03 Documentación estructural y nombres genéricos
El validador SHALL rechazar XML ausente/malformado, summary o parámetros vacíos, parámetros que no correspondan a la firma, returns ausente cuando aplica, sufijo Async inconsistente y nombres genéricos conocidos sin excepción justificada.

#### Scenario: Parámetros de inyección en método incorrecto
- **WHEN** un método documenta repository aunque solo recibe request
- **THEN** se informa la discrepancia de parámetros

#### Scenario: XML con fecha pero sin explicación
- **WHEN** summary solo contiene fecha/autor o repite el identificador
- **THEN** se informa documentación insuficiente

### Requirement: RQ-04 Compatibilidad y evaluación semántica
La revisión SHALL registrar por miembro que nombre, documentación, errores y efectos describen el comportamiento en español; las excepciones de nombres SHALL justificar framework, dependencia o contrato compatible sin dispensar XML.

#### Scenario: Nombre impuesto por interfaz externa
- **WHEN** un miembro conserva un nombre genérico impuesto y aporta excepción justificada y XML completo
- **THEN** puede aprobarse sin renombrar el contrato

#### Scenario: Estructura válida sin revisión
- **WHEN** el código cumple las comprobaciones estructurales pero carece de revisión semántica
- **THEN** se permite obtener inventario pero no aprobar la publicación

### Requirement: RQ-05 Control de publicación vigente
Los cambios nuevos que adoptan la norma SHALL revalidar código y aceptación semántica antes de publicar según el modo arquitectónico existente; evidencia ausente, incompleta o desactualizada SHALL producir un diagnóstico sin publicar en modo required.

#### Scenario: Método editado después de revisión
- **WHEN** cambia el miembro después de registrar su hash
- **THEN** la publicación exige nueva revisión de ese miembro

#### Scenario: Cambio previo sin adopción
- **WHEN** un cambio existente no declara la nueva política
- **THEN** conserva los controles previos sin migración automática

#### Scenario: Compilación del host existente
- **WHEN** se evalúa el proyecto web del coordinador
- **THEN** los archivos de la utilidad de validación quedan fuera de sus entradas de compilación y publicación

#### Scenario: Repositorio o base inaccesible
- **WHEN** no puede inspeccionarse un repositorio declarado o determinarse su base
- **THEN** no se declara un resultado aprobado por omisión

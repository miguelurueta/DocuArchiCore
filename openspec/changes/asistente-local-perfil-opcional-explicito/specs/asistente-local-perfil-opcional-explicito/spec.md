## Purpose

Permitir preparar un menú y sus permisos de navegación con una elección explícita de no declarar perfiles, conservando las alternativas de crear o reutilizar y las plantillas importadas.

## ADDED Requirements

### Requirement: Omisión explícita predeterminada
El formulario SHALL mostrar No incluir perfil como elección inicial para plantillas sin perfiles, ocultar/deshabilitar código/nombre y permitir continuar/exportar sin declaración de perfil.

#### Scenario: Preparar solamente menú
- **WHEN** se carga OCR o Un módulo nuevo sin perfiles
- **THEN** la elección visible es No incluir perfil y JSON/diff/SQL no incluyen creación, asignación o cambio de perfiles.

### Requirement: Cambiar intención de perfil
Elegir ninguno SHALL retirar todas las declaraciones de perfil y la asignación de prueba pendiente de la propuesta, conservar menús/permisos y no modificar registros en DB. Crear/reutilizar SHALL mantener su validación existente y declaración mediante botón.

#### Scenario: Volver a ninguno tras incluir perfil
- **WHEN** se incluye perfil y después se elige No incluir perfil
- **THEN** la propuesta queda sin perfiles y el paquete omite DML de perfiles, sin revocar existentes.

### Requirement: Importación y ayuda coherentes
Importar SHALL preservar todos los perfiles del archivo y mostrar su modo/cantidad, sin omitirlos por el valor predeterminado del formulario. La ayuda SHALL explicar efecto local y diferencias entre selector y declaración.

#### Scenario: Importar varios perfiles
- **WHEN** se importa plantilla con perfiles definidos y requeridos
- **THEN** todos se conservan; solo una selección explícita de ninguno los retira.

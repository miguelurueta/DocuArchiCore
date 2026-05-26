# SCRUM-221 - Observabilidad Validacion Ownership Workflow Delete StorageEngine

## Objetivo
Definir señales de observabilidad para la validación de ownership WORKFLOW en el restriction pipeline de delete.

## Campos mínimos de log
- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- usuarioId
- login
- hasMasterDelete
- ownerResolved
- ownershipDecision
- durationMs

## Eventos esperados

### Information
- inicio de validación ownership WORKFLOW
- bypass por master delete
- ownership permitido por coincidencia owner/login

### Warning
- login claim vacío/no resuelto
- owner no encontrado en gabinete
- mismatch owner/login

### Error
- error de lookup de master delete
- error de lookup de owner en gabinete
- excepción no controlada dentro de la evaluación

## Troubleshooting rápido
1. Si bloquea por owner no encontrado: validar fila en gabinete (`ID`, `USER`).
2. Si bloquea por login vacío: validar claim `login` en token actual.
3. Si bloquea por mismatch: comparar normalizados `trim + upper`.
4. Si hay error técnico: revisar `defaultDbAlias`, regex de gabinete y permisos de acceso a tabla.

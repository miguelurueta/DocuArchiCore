# Modelo de requerimientos

- Actor: usuario autenticado con acceso al gestor documental.
- Precondición: JWT válido con `defaulalias`.
- Postcondición: se retorna un contrato normalizado sin XML ni contenido documental.
- Reglas: texto obligatorio, `limit` máximo 50, `offset` no negativo y módulos permitidos `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO`, `MIGRACION`.
- Fuera de alcance: creación, edición y eliminación de expedientes.
- Compatibilidad: se conserva el autocomplete existente de PlantillaRadicado.

## Objetivo
Consultar y validar expedientes sin mutarlos.
## Actores
Usuario autenticado y módulo consumidor.
## Precondiciones
JWT, claim de alias y expediente existente.
## Postcondiciones
Contrato normalizado o error sanitizado.
## Flujo
Autenticar, validar, consultar Repository y responder.
## Criterios de aceptación
Build, pruebas focales y E2E real en PASS.

## Matriz de reglas funcionales

| Regla | Entrada | Valores | Resultado |
|---|---|---|---|
| Texto de búsqueda | `texto` | string no vacío | Vacío retorna `EXPEDIENTE_SEARCH_TEXT_REQUIRED` sin consultar DB |
| Paginación | `limit`, `offset` | limit efectivo 1..50; offset >= 0 | Consulta limitada |
| Filtro activo | `soloActivos`, `incluirCerrados` | boolean | Se aplica la matriz documentada en el contrato |
| Identidad UI | `value` | string de `idExpediente` | Evita colisión de códigos repetidos |
| Módulo consumidor | `moduloOrigen` | `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO`, `MIGRACION` | Fuera de lista retorna `EXPEDIENTE_MODULE_INVALID` |
| Operación | `operacion` | `RELACIONAR_EXPEDIENTE` | Valor soportado/recomendado de esta fase |
| Contexto opcional | `idTipoTramite`, `idPlantilla` | ID positivo o null | Se transporta; hoy no altera la decisión |
| Selección | estado | 1 activo | Activo seleccionable; otro estado produce warning |
| Seguridad | JWT + `defaulalias` | resueltos por backend | El frontend no envía alias ni capacidades |

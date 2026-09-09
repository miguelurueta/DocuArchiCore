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

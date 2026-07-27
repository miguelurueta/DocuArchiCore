# Criterios De Aceptacion

- Existe el endpoint de estructura y requiere autenticacion.
- `idPlantilla <= 0` retorna `400` con codigo `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO`.
- `tipo` invalido retorna `400` con codigo `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO`.
- Falta de `defaulalias` retorna error catalogado y sanitizado.
- La respuesta exitosa incluye campos normalizados y no expone artefactos WebForms.
- Repository no acepta tabla, columna, SQL ni order by desde request.
- DI queda modular y `Program.cs` solo invoca el extension method.
- Build, pruebas focales, contract/DI tests, OpenSpec y E2E live quedan ejecutados o documentados con bloqueo tecnico concreto.


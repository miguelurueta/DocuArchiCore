# SCRUM-397 — Listado de ciclos de archivo

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Alcance verificado

Repositorios revisados: `DocuArchiCore` (documentación, tests y E2E), `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` y el legado `DocuArchiNet`. `MiApp.Models` fue inspeccionado y no requiere cambio.

La implementación agrega `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos`. El cliente aporta exclusivamente el identificador; el backend obtiene el alias empresarial autenticado, resuelve el tipo del instrumento y consulta los ciclos asociados a ese tipo.

La fuente real es `ra_de_tipos_ciclos_archivo`. Su columna `estado_ciclo_archivo` almacena el identificador del tipo de instrumento; no es un booleano de actividad. Por eso el DTO no expone `Activo`.

## Convención de diagramas

- `CODE:` identifica un tipo compilado que debe resolverse mediante reflexión.
- `EXT:` identifica un actor o sistema externo, excluido de resolución contra código.
- `CONCEPT:` identifica una decisión o resultado conceptual, excluido de resolución contra código.
- `CODE-REF:` declara una firma exacta y comprobable contra metadatos compilados.

La validación documental comprueba presencia, estructura Mermaid, propietario del método, parámetros, retorno y propiedades. No demuestra por sí sola fidelidad conductual total ni cobertura de todos los casos de uso.

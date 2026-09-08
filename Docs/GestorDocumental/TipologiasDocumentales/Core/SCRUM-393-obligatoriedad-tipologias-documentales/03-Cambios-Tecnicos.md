# Cambios tecnicos

| Repo | Ubicacion | Pieza | Responsabilidad | Entrada | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/TipologiasDocumentales/` | DTOs V2 | Contrato publico | reglas resueltas | objeto tipado camelCase | aditivo |
| MiApp.Repository | `Repositorio/GestorDocumental/TipologiasDocumentales/` | repository | Leer politica y banderas | tramite/direccion/alias | filas tipadas/bool | DapperCrud |
| MiApp.Services | `Service/GestorDocumental/TipologiasDocumentales/` | service V2 | Resolver, consolidar y observar | request/claims | AppResponses V2 | sin SQL |
| DocuArchi.Api | `Controllers/GestorDocumental/TipologiasDocumentales/` | GET | Seleccionar V1/V2 | query/JWT | IActionResult | misma ruta |
| DocuArchiCore | `tests/`, `Tools/e2e-agent/` | pruebas | Regresion y E2E real | fixtures locales | evidencia | local |

No cambia DI: las interfaces existentes ya están registradas en `GestorDocumentalServiceCollectionExtensions`. No hay registros directos nuevos en `Program.cs`.

Persistencia: `QueryOptions.Filters` parametriza el tipo de tramite; `RawSelect` solo contiene columnas conocidas. Se evitó `COALESCE` porque el parser de proyección del engine separa comas internas; null/ausencia se normaliza a false en C#, compatible con MySQL 5.1 y 8.

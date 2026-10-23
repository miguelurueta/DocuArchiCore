# Cambios técnicos

| Repositorio | Cambio |
|---|---|
| MiApp.DTOs | TomarRadicadoPendienteResponseDto.IdTareaWorkflow: long→long?; request ya nullable. |
| MiApp.Repository | Row y select con módulo; update nullable omite tarea en valores/reglas; causa técnica tipada; sobrecargas diagnósticas aditivas en seis consultas y registro Workflow; Cause=ex en catch del update base. |
| MiApp.Services | Ramas por módulo, reutilización antes de provisionar, hint ignorado, cardinalidad; fábrica/catálogo local y logs; RouteService propaga contexto diagnóstico. |
| DocuArchi.Api | Acción existente tomar: pertenencia403, normalización segura de claims/catch y OpenAPI; logger opcional compatible con constructores previos. |
| DocuArchiCore | Pruebas y runner live propios, documentación y trazabilidad OpenSpec. |
| Models/Abstractions | Sin código; row reside en Repository. |

Se conservan firmas anteriores de dependencias compartidas; delegan al mismo núcleo sin duplicar SQL. El contexto DatabaseOperationDiagnostics se usa sólo en servidor y no se adjunta al HTTP. La causa QueryResult.Cause permanece internal. La nueva sobrecarga de RouteService conserva su camino previo cuando no recibe contexto, comprobado por sus tests históricos.

Orden de integración: DTOs→Repository→Services→API→Core. Recompilar consumidores .NET por long?; no prometer compatibilidad binaria. Los checkouts de implementación son hermanos bajo .tmp/s416; no alteran repositorios originales de trabajo.

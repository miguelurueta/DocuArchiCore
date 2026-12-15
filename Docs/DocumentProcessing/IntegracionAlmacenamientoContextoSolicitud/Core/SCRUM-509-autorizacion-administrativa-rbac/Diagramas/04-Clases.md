# Clases del catálogo y metadatos OpenAPI

Atributos y operaciones reales. El filtro solo publica descripciones; las guardas de Services autorizan cada solicitud. Las otras clases y DTOs tienen vistas individuales en el visor y sus firmas completas en 04-Funciones.md.

```mermaid
classDiagram
  class code_Clase["PermisosAdministrativosProcesamientoAlmacenamiento [code]"]
  class code_Metadatos["StorageProcessingPermissionsOperationFilter [code]"]
  code_Clase : + string Configurar
  code_Clase : + string Consultar
  code_Clase : + string Operar
  code_Metadatos : + Apply(operation OpenApiOperation, context OperationFilterContext) void
  code_Metadatos : - ResolverPermisoAdministrativo(nombreMetodo string) string?
```

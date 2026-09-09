# Funciones

| Función | Parámetros | Retorno | Errores |
|---|---|---|---|
| `SearchAsync` | request, alias, requestId | página de expedientes | texto requerido, repository failed |
| `GetByIdAsync` | id, alias, requestId | detalle | id inválido, no encontrado |
| `ValidateAsync` | id, request, alias, requestId | decisión de selección | módulo inválido, no encontrado |
| `Capabilities` | requestId | capacidades backend | autenticación HTTP |
| Repository `SearchAsync` | texto, limit, offset, flags, alias | filas normalizadas | excepción técnica sanitizada por service |
| Repository `GetByIdAsync` | id, alias | detalle opcional | excepción técnica sanitizada por service |

## Detalle obligatorio
Ruta: archivos `ExpedienteService.cs`, `ExpedienteRepository.cs` y controllers del componente. Firma: las firmas públicas están en la tabla. Responsabilidad: separar HTTP, negocio y persistencia. Parametros: request, id, alias y requestId. Dependencias: IExpedienteRepository y DapperCrudEngine. Observabilidad: requestId, fase y código de error. Pruebas: `ExpedientesApiTests` y runner live SCRUM-394.
# Proyección para UI

`ExpedienteSearchResultDto.Id` y `Value` derivan de `IdExpediente`; `Label` combina código único y responsable cuando está disponible; `Disabled` es la negación de `Seleccionable`. `AppInputTags.addSelectedOption` entrega el `value` existente a `onAddTag` y la opción completa a `onSelectOption`.

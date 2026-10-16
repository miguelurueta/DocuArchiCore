# Casos de uso implementados

Convención: `[CODE]` identifica código compilado; `[EXTERNAL]` identifica cliente, JWT o MySQL; `[CONCEPT]` identifica una decisión explicativa.

UC-01 Preparar formulario: actor usuario autenticado con `gd.exp.registrar`; obtiene catálogos, instrumentos autorizados y defaults. Alternativas: 401, 403 de permiso/alcance, 500 de composición.

UC-02 Consultar catálogos archivísticos: actor autenticado; obtiene tipos, unidades, fondos o ciclos activos. Una lista vacía es 200.

UC-03 Consultar estructura: actor autenticado; organigramas y áreas quedan limitados por el alcance resuelto. ID inválido produce 400 y ampliación de alcance produce 403.

UC-04 Buscar responsable: actor autenticado; texto mínimo tres caracteres, límite servidor 20. Texto inválido produce 400.

Trazabilidad:

| Caso | Actor | Precondiciones | Endpoint | Controller | Servicio | Repositorio | Resultado |
|---|---|---|---|---|---|---|---|
| UC-01 | `[EXTERNAL]` Usuario creador | JWT y `gd.exp.registrar` | GET `/api/gestion-expedientes/create-model` | `[CODE]` GestionExpedientesCreateModelController.GetCreateModel | `[CODE]` IExpedienteCreateModelService.GetAsync | repositorios de catálogo + servicio de instrumentos | 200; 401; 403; 500 |
| UC-02 | `[EXTERNAL]` Usuario autenticado | JWT | GET `/api/gestion-expedientes/tipos-expediente`; `/api/archivo/*` | `[CODE]` controllers de expediente/archivo | `[CODE]` IExpedienteCatalogService | repositorios de tipos/archivo | 200 o 500 |
| UC-03 | `[EXTERNAL]` Usuario autenticado | JWT y alcance resoluble | GET `/api/estructura-organica/organigramas`; `/areas` | `[CODE]` EstructuraOrganicaController | `[CODE]` IExpedienteCatalogService | `[CODE]` IOrganizationalStructureCatalogRepository | 200; 400; 403; 500 |
| UC-04 | `[EXTERNAL]` Usuario autenticado | JWT, campo permitido y texto mínimo 2 | POST `/api/gestion-expedientes/campos/autocomplete` | `[CODE]` GestionExpedientesCreateModelController | `[CODE]` IExpedienteService | `[CODE]` IExpedienteRepository | 200; 400; 403; 500 |

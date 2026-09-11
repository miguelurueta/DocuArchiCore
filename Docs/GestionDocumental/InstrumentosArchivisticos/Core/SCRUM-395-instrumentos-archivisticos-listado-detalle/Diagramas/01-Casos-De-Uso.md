# Casos de uso implementados

Convención: `EXT:` identifica actores externos, `CODE:` símbolos resolubles en assemblies y `CONCEPT:` estados o resultados conceptuales. Solo `CODE:` se valida contra código.

```mermaid
flowchart LR
  EXT_MANAGER["EXT: Manager documental"] --> UC1["CONCEPT: Listar instrumentos globales"]
  EXT_MANAGER --> UC2["CONCEPT: Consultar detalle global"]
  EXT_RESTRICTED["EXT: Usuario restringido"] --> UC3["CONCEPT: Listar instrumentos del organigrama activo"]
  EXT_RESTRICTED --> UC4["CONCEPT: Consultar detalle autorizado"]
  UC1 --> CTRL["CODE: InstrumentosArchivisticosController"]
  UC2 --> CTRL
  UC3 --> CTRL
  UC4 --> CTRL
  CTRL --> SVC["CODE: IInstrumentoArchivisticoQueryService"]
```

## UC1 — Listar instrumentos como manager

- Actor: manager autenticado con `GA_MANAGER_GESTION`.
- Precondición: token válido y alias resoluble.
- Endpoint: `GET /api/instrumentos-archivisticos?soloActivos={bool}`.
- Flujo: `List` → `ListAsync` → `ResolveAsync`; la policy retorna `GLOBAL`; repository ejecuta `ListAsync(null, soloActivos, alias)`; service mapea y retorna lista.
- Alternativas/errores: fallo de scope 403; fallo de consulta 500.
- Resultado: `AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>>` con `scopeEfectivo=GLOBAL`.

## UC2 — Consultar detalle como manager

- Actor y precondición: iguales a UC1.
- Endpoint: `GET /api/instrumentos-archivisticos/{idInstrumento:int}`.
- Flujo: `GetById` → `GetByIdAsync`; valida ID, resuelve `GLOBAL`, consulta repository y mapea detalle.
- Alternativas/errores: ID ≤ 0 produce 400; inexistente produce 404; fallo de consulta produce 500.
- Resultado: `AppResponses<InstrumentoArchivisticoDetalleDto>`.

## UC3 — Listar como usuario restringido

- Actor: usuario autenticado sin permiso manager.
- Precondición: existe un organigrama activo accesible mediante el alias backend.
- Endpoint: el mismo de UC1; el cliente no envía organigrama.
- Flujo: la policy llama `GetActiveOrganigramaAsync(alias)` y el repository filtra por ese ID.
- Alternativas/errores: sin organigrama activo produce 403; fallo de datos produce 500.
- Resultado: lista limitada con `scopeEfectivo=ORGANIGRAMA`.

## UC4 — Consultar detalle restringido

- Actor y precondición: iguales a UC3.
- Endpoint: el mismo de UC2.
- Flujo: consulta la fila y compara `row.IdOrganigrama` con el scope resuelto.
- Alternativas/errores: ID inválido 400; inexistente o fuera del organigrama 404; scope no resuelto 403; fallo 500.
- Resultado: detalle únicamente cuando pertenece al organigrama activo.

Trazabilidad: controller en `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`; interfaces/service en `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/`.

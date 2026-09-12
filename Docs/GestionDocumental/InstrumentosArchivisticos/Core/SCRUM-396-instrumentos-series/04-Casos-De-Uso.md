# Casos de uso implementados

| Caso | Actor | Precondiciones | Flujo principal | Alternativas/errores | Resultado | Trazabilidad |
|---|---|---|---|---|---|---|
| Listar series como manager | Usuario autenticado con `GA_MANAGER_GESTION` | ID positivo; instrumento existente | Controller obtiene alias; policy determina `GLOBAL`; repository consulta por instrumento sin filtro de áreas | ID inválido 400; invisible 404; infraestructura 500 | 200 con todas las series o lista vacía | GET; `ListSeries`; `ListSeriesAsync`; `ResolveAsync` |
| Listar series como restringido | Usuario autenticado sin permiso manager | Organigrama activo y al menos un área válida | Policy resuelve usuario, organigrama y unión de áreas; repository filtra instrumento + conjunto de áreas | Sin áreas 403; instrumento fuera del organigrama 404; infraestructura 500 | 200 con series autorizadas o lista vacía | mismo endpoint; `GetActiveOrganigramaAsync`; `GetAuthorizedAreaIdsAsync`; `ListSeriesAsync` |
| Rechazar consulta anónima | Actor no autenticado | No aplica | Middleware `[Authorize]` corta antes de la acción | No aplica | 401/403 según configuración ASP.NET | Controller `[Authorize]` |

TRD y TVD no son casos con algoritmos diferentes: ambos atraviesan exactamente los dos flujos anteriores. No están implementados CRUD de series, permisos individuales de serie ni selección mediante `areaId` del cliente.

# Casos De Uso

```mermaid
flowchart TB
  Usuario["Usuario autenticado de radicacion"]
  Frontend["Frontend React\nAppTable Consulta Previa"]
  Api["DocuArchi.Api\nConsultaPreviaRadicadoController"]
  Servicio["MiApp.Services\nConsultaPreviaRadicadoQueryService"]
  Estructura["BE-01\nEstructura campos consultables"]
  Repository["MiApp.Repository\nConsultaPreviaRadicadoRepository"]
  Db[("Base de datos\nmetadata + radicados")]

  Usuario -->|"define filtros y pagina"| Frontend
  Frontend -->|"POST /api/radicacion/consulta-previa/query"| Api
  Api -->|"valida JWT, defaulalias, usuarioid"| Servicio
  Servicio -->|"obtiene whitelist por plantilla/tipo"| Estructura
  Estructura -->|"lee detalle_plantilla_radicado"| Db
  Servicio -->|"query normalizado"| Repository
  Repository -->|"QueryOptions parametrizado"| Db
  Repository -->|"rows + total"| Servicio
  Servicio -->|"AppResponses<DynamicUiTableDto>"| Api
  Api -->|"200/400/500"| Frontend
  Frontend -->|"render columns, rows, actions"| Usuario

  Frontend -. "prohibido: SQL, tabla, columna, where, orderBy fisico" .-> Servicio
  Servicio -. "rechaza campo no permitido/invisible" .-> Frontend
```


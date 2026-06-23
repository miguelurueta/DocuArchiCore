# Contratos API

SCRUM-288 no crea endpoints nuevos ni cambia el contrato JSON existente del contexto historico.

El endpoint consumidor existente debe conservar:

- `[ApiController]`
- `[Authorize]`
- `AppResponses<T>`
- Swagger/OpenAPI
- delegacion a service/use case
- cero SQL en controller
- cero acceso directo a repositorios desde controller

## Impacto

Los cambios agregan persistencia interna y registro DI. El contrato publico de tool-calling queda sin cambios.


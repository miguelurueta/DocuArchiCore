# Observabilidad

## Campos Disponibles

El contrato incluye:

- `meta.Status`
- `meta.RequestId`
- `meta.ResponseVersion`
- `errors[].Code`
- `errors[].UserMessage`

## Operacion

Nombre funcional: `GET-contador-pendientes-radicacion`.

## Datos Sensibles

No se registran ni retornan:

- JWT.
- Header `Authorization`.
- Passwords.
- Connection strings.
- SQL sensible.
- Contenido documental.

## Errores Sanitizados

Service y repository sanitizan mensajes que contengan:

- `SELECT`
- `password`
- `Bearer`
- Patrones de stack trace con ` at `

## Evidencia

E2E real produjo `requestId=0HNMRLS792Q8T:00000002`, suficiente para correlacion de soporte.

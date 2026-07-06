# Observabilidad

## Campos En Respuesta

- `meta.RequestId`
- `meta.Status`
- `meta.ResponseVersion`

## Meta Status

| Valor | Significado |
|---|---|
| ok | Consulta normal |
| multiple-active-warning | Hay mas de un activo estado 0; se retorna el mas reciente |
| ERROR | Error controlado |

## Sanitizacion

La respuesta publica no expone SQL, tokens, passwords, connection strings, stack traces ni contenido documental.

## Datos No Registrables

- JWT
- Authorization header
- Passwords
- Connection strings
- SQL sensible
- Contenido documental

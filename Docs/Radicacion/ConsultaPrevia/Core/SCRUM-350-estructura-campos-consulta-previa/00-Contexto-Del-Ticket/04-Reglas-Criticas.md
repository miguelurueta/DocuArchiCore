# Reglas Criticas

- Controller sin SQL y sin acceso directo a repositories.
- Service contiene reglas funcionales, normalizacion y mapping.
- Repository usa `DapperCrudEngine` + `QueryOptions` y parametros.
- Errores publicos pasan por catalogo, descriptor y factory.
- Respuestas con `AppResponses<T>`.
- `campos` y `opciones` deben ser arrays vacios, no null.
- No exponer SQL, rutas fisicas, connection strings, tokens, passwords, stack traces ni contenido documental.
- No exponer ids WebForms ni nombres de controles legacy.
- DI mediante `AddConsultaPreviaRadicado(builder.Configuration)`.


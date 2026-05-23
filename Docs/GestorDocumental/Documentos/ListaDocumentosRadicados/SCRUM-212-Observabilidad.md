# SCRUM-212 Observabilidad

## Logging Incorporado

En `ListaDocumentosRadicadoService`:

- `Information` al iniciar query con contexto funcional.
- `Warning` cuando la query es bloqueada por validacion.
- `Information` al finalizar query con cantidad de filas.
- `Error` cuando ocurre excepcion controlada.

## Campos Relevantes

- `usuarioid`
- `alias`
- `viewMode`
- `nombreGabinete`
- `campoRadicado`
- `radicado`
- `page`
- `pageSize`

## Uso Operativo

Permite diferenciar claramente:

- Bloqueos por validacion funcional.
- Ejecuciones autorizadas.
- Errores runtime.

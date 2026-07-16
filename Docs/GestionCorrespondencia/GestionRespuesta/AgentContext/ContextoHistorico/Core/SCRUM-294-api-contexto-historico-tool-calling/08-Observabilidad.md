# Observabilidad

El service registra:

- `requestId`
- `usuarioId`
- alias
- `contextStatus`
- `metaStatus`
- `errorCode`
- resumen seguro de filtros
- conteos de respuestas, documentos, fuentes y fragmentos
- truncamiento
- omision de fragmentos y resumen
- duracion en milisegundos

No se deben registrar tokens, passwords, connection strings, SQL sensible, paths fisicos, bytes, texto documental completo ni URLs temporales.

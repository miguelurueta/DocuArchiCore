# Cambios técnicos — entrega interna

Implementado en MiApp.Services: SolicitudDocumentalConsultaAdapter, su interfaz y el resultado interno ResultadoConsultaDocumentosSolicitud. Se conservan las dependencias existentes y se añade una clase con dos colaboradores, sin SQL ni paquetes nuevos. [Fuente y pruebas](Evidencias/Adaptador/README.md).

El adaptador valida entrada interna/paginación positiva, delega contexto RA/WF en el resolutor canónico y solo consulta el listado tras éxito con datos. Construye un DTO legacy nuevo con gabinete/campo/radicado resueltos, documentsOnly, filtros estructurados vacíos y paginación explícita. No invoca preparación ni lector físico.

Los resultados legacy y las causas originales quedan en memoria con JsonIgnore. Fallos o data null no se convierten en empty. La cancelación se propaga; el listado no admite token y su ejecución en vuelo no puede cancelarse mediante esta firma. El resultado interno no representa AppResponses de la futura API.

D-01, controller, request público, DI HTTP, cobertura/ACL pública y lectura preparada siguen pendientes. No se afirma que este adaptador autorice por sí solo todos los documentos del listado ni que sus totales se puedan publicar.

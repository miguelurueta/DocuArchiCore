# SCRUM-246 ? Worker de correo y adjuntos opcionales

El flujo implementado valida solicitudes autenticadas, resuelve remitente de empresa, persiste Outbox e idempotencia antes de publicar y procesa mensajes mediante Worker alojado en el host API. El consumidor usa lock/settlement manual; el procesador adquiere exclusi?n CAS y persiste el resultado antes de confirmar. DA es el destino configurado y WF puede admitirse expl?citamente como origen, conservando el contexto de adjuntos.

La operaci?n local manual de Worker y adjuntos comunes tiene evidencia en [40-Worker-DA-Manual-Verificado.md](40-Worker-DA-Manual-Verificado.md). No debe confundirse con despliegue permanente o habilitaci?n en otro servidor. La fuente documental por gabinete/tr?mite contin?a denegada por defecto; Certimail devuelve un bloqueo controlado y no est? integrado externamente.

ACS usa aceptaci?n inicial: ENVIADO no demuestra entrega, apertura ni certificaci?n. La respuesta HTTP conserva ENVIANDO tras publicar, mientras la persistencia intenta PUBLICADO. Las copias de adjuntos se conservan en volumen independiente, con .bin/.json, metadatos en tabla y manifiesto en Outbox; no existe borrado autom?tico de adjuntos persistidos.

## Documentación vigente

- [Esquema técnico adicional en texto con cajas y decisiones](Esquemas-Texto/01-Flujo-Tecnico-Email-Completo.txt), organizado en [Esquemas-Texto](Esquemas-Texto/README.md).

- [Arquitectura contrastada, alcance y l?mites](43-Revision-Arquitectura-Email.md).
- [Funciones y 17 casos de uso](04-Funciones.md).
- [Tablas, campos y consultas de persistencia](03-Persistencia-Email.md).
- [Contrato HTTP y reglas efectivas](05-Contratos-Api.md).
- [Inventario completo de Email y frontera Dapper](07-Inventario-Email-Completo.md).
- [Inventario compilado del subconjunto Worker](07-Inventario-Tecnico.md), conservado para compatibilidad con pruebas anteriores.
- [Diagramas: casos de uso](Diagramas/01-Casos-De-Uso.md), [consumo](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md), [clases](Diagramas/04-Clases.md), [mapa textual](Diagramas/05-Flujo-Tecnico.txt), [HTTP](Diagramas/06-Secuencia-HTTP.md), [adjuntos](Diagramas/07-Secuencia-Adjuntos.md), [recuperaci?n](Diagramas/08-Secuencia-Recuperacion.md) y [componentes](Diagramas/09-Componentes.md).
- [Prueba autom?tica, comandos, resultados y limitaciones](44-Prueba-Automatica-Documentacion.md).

Los documentos 06 a 42 conservan evidencia operacional e hist?rica de sus fechas; una afirmaci?n hist?rica de pendiente no invalida una verificaci?n posterior ni acredita por s? sola otro entorno. La composici?n local a?n debe publicarse y validarse sobre sus SHAs definitivos. La documentaci?n actual no marca merge, CI ni Jira Done como completados.

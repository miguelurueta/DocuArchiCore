# Jira

- Ticket: `SCRUM-391` — `CORRECION-CONSULTA-PREVIA`.
- Flujo base: `SCRUM-353` — copiar datos de un radicado en Consulta Previa.
- Alcance de la corrección: enriquecer de forma opcional los campos visibles
  `remitente` y `destinatario` con una referencia tipada que permita al cliente
  reconstruir la relación especial en el borrador destino.

El endpoint no cambia: `POST /api/radicacion/consulta-previa/copiar-datos`.

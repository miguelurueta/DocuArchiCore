# Alcance

Incluye:
- Endpoint `GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo=entrante|saliente`.
- Contrato `AppResponses<ConsultaPreviaRadicadoDetalleDto>`.
- Campos verticales visibles desde metadata de SCRUM-350 y whitelist de SCRUM-351.
- Errores catalogados y sanitizados.
- E2E real con radicado descubierto desde `rad_gestion`.

No incluye:
- Documentos del radicado.
- Copiar datos, anexar expediente o relacionar radicados.
- Migracion de GridView, HTML, WebForms o eventos JavaScript legacy.


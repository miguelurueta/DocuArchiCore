# Actualización as-built SCRUM-424

- API: `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries`.
- Contrato: valida serie dentro del instrumento/alcance y lista la tupla instrumento+serie+subserie activa y pública.
- Seguridad: serie ajena/no visible/fuera de alcance responde `404` contextual sin revelar existencia.
- E2E real: tupla `3+1+1` incluida; serie ajena `7` bajo instrumento `3` respondió `404` con `RequestId`.
- Frontend/riesgo: cambiar instrumento, área o serie limpia subserie; POST repite la tupla completa.

Flujo: `Cliente → Controller → Service(valida serie contextual) → Repository(subseries exactas) → 200/404`.

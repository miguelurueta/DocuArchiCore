# Actualización as-built SCRUM-424

- API: `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos`.
- Contrato: instrumento visible → tipo real → ciclos del tipo; sin IDs/nombres fijos.
- Seguridad: instrumento inexistente/no visible responde `404` sin exponer ciclos.
- E2E real: TRD y TVD devolvieron un ciclo exclusivamente de su tipo; inexistente respondió `404` con `RequestId`.
- Riesgo: `estado_ciclo_archivo` discrimina tipo, no es booleano activo.
- Frontend: cambiar instrumento limpia ciclo, serie y subserie.

Flujo: `Cliente → Controller → Service(instrumento/tipo) → Repository(ciclos por tipo) → 200/404`.

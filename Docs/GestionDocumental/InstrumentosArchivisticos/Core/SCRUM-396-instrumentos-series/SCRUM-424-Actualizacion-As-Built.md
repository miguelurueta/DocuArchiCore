# Actualización as-built SCRUM-424

- API: `GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}`.
- Contrato: filtra la tupla instrumento+área y estado público; cada item devuelve ambos IDs y `seleccionable`.
- Seguridad: área no autorizada se excluye/rechaza en backend.
- E2E real: IDs `[23,1,2]`; serie `3` del área `44` excluida; área inválida respondió `403/404`.
- Frontend/riesgo: cambiar área o instrumento invalida serie y subserie; no reutilizar listas obsoletas.

Flujo: `Cliente → Controller → Service(instrumento+área+scope) → Repository(MySQL) → lista/envelope`.

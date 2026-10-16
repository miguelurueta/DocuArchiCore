# Actualización as-built SCRUM-424

- API: `GET /api/instrumentos-archivisticos`.
- Contrato: se conserva el modo global; creación usa `soloActivos=true`, `organigramaId` y `areaId`, y exige instrumento activo con serie pública seleccionable en el área.
- Seguridad: el área pertenece al alcance efectivo; backend filtra.
- E2E real: IDs `[3,9]`; excluidos inactivo `4`, otro organigrama `5/8` y sin series del área `10`; global conservó 5.
- Pendiente: no hay dato real cuya única exclusión sea serie no pública; esa rama tiene prueba Repository, no E2E.
- Frontend: cambiar instrumento limpia ciclo, serie y subserie.

Flujo: `Cliente → Controller → Service(scope) → Repository(filtros relacionales) → lista/envelope`.

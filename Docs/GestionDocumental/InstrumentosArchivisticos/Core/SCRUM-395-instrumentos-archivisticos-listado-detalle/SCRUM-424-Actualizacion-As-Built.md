# Actualización as-built SCRUM-424

- API: `GET /api/instrumentos-archivisticos`.
- Contrato: se conserva el modo global; creación usa `soloActivos=true`, `organigramaId` y `areaId`, y exige instrumento activo con serie pública seleccionable en el área.
- Seguridad: el área pertenece al alcance efectivo; backend filtra.
- E2E real: IDs contextuales `[3,9]`; excluidos inactivo `4`, otro organigrama `5/8`, sin series del área `10` y fixture activo `11` con única serie no pública. El modo global conservó el fixture y devolvió 6 durante la prueba.
- Fixture: creado desde filas reales y esquema `INFORMATION_SCHEMA`; eliminado por ID+marcador en `finally`. Verificación final: serie `28`, instrumento `11`, `remainingRows: 0`.
- Frontend: cambiar instrumento limpia ciclo, serie y subserie.

Flujo: `Cliente → Controller → Service(scope) → Repository(filtros relacionales) → lista/envelope`.

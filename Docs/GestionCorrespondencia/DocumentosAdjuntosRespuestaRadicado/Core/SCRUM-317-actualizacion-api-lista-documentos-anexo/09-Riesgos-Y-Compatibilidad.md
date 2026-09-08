# Riesgos y compatibilidad

## Compatibilidad

- La ruta legacy se conserva.
- El DTO legacy no cambia sus campos existentes.
- La nueva ruta agrega contrato paginado para clientes modernos.

## Riesgos residuales

- La guarda de acceso disponible en este componente valida existencia/acceso base sobre `ra_respuesta_radicado`. No se encontro una regla historica especifica por usuario para anexos de respuesta; si negocio requiere ownership granular, debe agregarse una relacion explicita.
- `Radicado` y `Asunto` permanecen nulos/vacios en el listado canonico para evitar joins no confirmados.

## Mitigaciones

- Tests focales cubren contrato y QueryOptions.
- Sort usa allowlist.
- PageSize maximo 100 evita respuestas grandes.

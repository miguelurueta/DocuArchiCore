# Actualización as-built SCRUM-424

- APIs: `GET /api/gestion-expedientes/create-model` y `GET /api/estructura-organica/areas?organigramaId={id}`.
- Función: separar alcance autorizado del contexto inicial; el área de pertenencia solo es default si está activa, pertenece al organigrama y al alcance. Nunca se reemplaza por la primera permitida.
- Contrato: nueve defaults compatibles; sin `idResponsable`. Con `activo`, usar unicidad/configuración; sin `activo`, primer candidato compatible bajo orden estable.
- Seguridad: global lista áreas activas del organigrama; restringido intersecta área principal+permitidas con áreas activas del organigrama.
- E2E real: manager 6/6 áreas; restringido 1/1 y otro organigrama `403`; create-model restringido `200`, nueve defaults y `RequestId`.
- Riesgo: ante ambigüedad el default queda `null`, por integridad.
- Frontend: aplicar default solo dentro de su colección; cambiar organigrama limpia área, instrumento, ciclo, serie y subserie.

Flujo: `Cliente → Controller → Service(scope+contexto) → Repository(MySQL) → Service(defaults compatibles) → envelope`.

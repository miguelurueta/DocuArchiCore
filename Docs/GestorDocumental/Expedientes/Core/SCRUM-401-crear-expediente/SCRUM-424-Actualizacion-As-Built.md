# Actualización as-built SCRUM-424

- API: `POST /api/gestion-expedientes`.
- Función: barrera final que revalida organigrama, área+alcance, instrumento, ciclo, serie, subserie, tipo y unidad antes del consecutivo.
- Contrato: responsable textual opcional (`nombreResponsable`, `identificacionResponsable`); sin `idResponsable`. JWT identifica al creador en `ID_USUARIO_GESTION`.
- Respuestas: `201/400/403/404/422/500`, con envelope y `RequestId`.
- Transacción: `FOR UPDATE`, expediente, consecutivo, log e XML; rollback/compensación ante fallo.
- E2E real final: `625→626→627`, 2 expedientes, 2 logs, 2 XML; 400/404/422 sin fila ni consumo; fuera de alcance `403`; limpieza aprobada.
- Riesgo: el cliente puede enviar estado obsoleto; el POST nunca confía en listados previos.

Flujo: `Cliente → Controller → Service(validación total) → Repository(transacción) → XML → commit → 201`; error → rollback/compensación → envelope.

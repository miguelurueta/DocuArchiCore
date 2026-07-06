# SCRUM-317 - Actualizacion API lista documentos anexo

## Objetivo

Actualizar la API de anexos de respuesta radicada para conservar compatibilidad legacy y exponer un endpoint REST canonico paginado.

## Alcance

- Mantiene `GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado`.
- Agrega `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos`.
- Lista exclusivamente `ra_anexos_respuesta`.
- Valida `defaulalias`, `usuarioid` e `idRespuestaRadicado`.
- Usa `DapperCrudEngine` con `QueryOptions`.

## Datos reales de prueba

- Radicado de negocio: `2200466700018`.
- `ID_RESPUESTA_RADICADO` resuelto en `ra_respuesta_radicado`: `552`.
- Anexos reales en `ra_anexos_respuesta`: `2`.

## Repos impactados

- `DocuArchi.Api`: controllers y DI modular.
- `MiApp.DTOs`: contratos legacy y canonico.
- `MiApp.Services`: validacion, normalizacion y orquestacion.
- `MiApp.Repository`: consulta a `ra_anexos_respuesta`.
- `DocuArchiCore`: pruebas y documentacion.

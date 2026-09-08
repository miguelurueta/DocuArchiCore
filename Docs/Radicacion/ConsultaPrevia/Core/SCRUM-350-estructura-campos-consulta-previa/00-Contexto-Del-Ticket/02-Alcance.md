# Alcance

## Incluye

- Endpoint `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante|saliente`.
- Contrato `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.
- DTOs publicos, modelos internos, service, repository, error catalog/factory, controller y DI modular.
- Normalizacion de nombres legacy a nombres canonicos para React.
- Documentacion frontend y evidencia de pruebas.

## No Incluye

- Migrar `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*`, `FindControl`, `__doPostBack` ni validaciones JavaScript legacy.
- Recibir nombres de tablas, columnas, SQL, filtros libres u ordenamientos desde frontend.
- Crear tabla nueva.
- Implementar pantalla backend o consulta historica de radicados.


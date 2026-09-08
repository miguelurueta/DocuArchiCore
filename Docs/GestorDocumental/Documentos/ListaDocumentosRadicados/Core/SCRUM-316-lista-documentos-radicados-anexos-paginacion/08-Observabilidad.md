# Observabilidad

## Campos Registrados

El service registra:

- `usuarioid`
- `alias`
- `ViewMode`
- `NombreGabinete`
- `CampoRadicado`
- `Radicado`
- `DocumentRelationScope`
- `EnablePagination`
- `rowCount`
- `totalRecords`

## Datos Sensibles

No se registran:

- JWT o header `Authorization`
- Passwords
- Connection strings
- Contenido documental
- SQL sensible

## Riesgo Residual

El modulo aun no cuenta con catalogo/factory de errores especifico como `AlmacenamientoDocumental`. Se mantiene el patron existente de `AppResponses` y validaciones controladas para no ampliar deuda fuera del cambio.

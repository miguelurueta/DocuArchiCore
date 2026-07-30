# Observabilidad

## Campos Esperados

Las APIs de Consulta Previa deben conservar observabilidad minima con:

- `requestId`
- `usuarioId` cuando esta disponible
- `defaultDbAlias`
- `operationName` o fase funcional equivalente
- `errorCode`
- `metaStatus`
- `rowsCount` en consultas
- hash o valor controlado de radicado cuando aplique

## Datos Prohibidos

No se deben registrar:

- JWT
- header `Authorization`
- passwords
- connection strings
- SQL sensible
- rutas fisicas
- contenido documental
- payload completo con datos sensibles

## Garantia SCRUM-355

La prueba focal valida que los errores publicos se resuelven por catalogo/factory y que el product code moderno no contiene artefactos legacy que obliguen logging o estado WebForms.

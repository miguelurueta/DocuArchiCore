# Documento Tecnico Frontend

## Contrato

El frontend no cambia contrato. Debe seguir usando los nombres tecnicos existentes:

- `ASUNTO`
- `ANEXOS_COR`

## Formulario

El endpoint existente de estructura de radicacion sigue retornando la metadata del formulario. La propiedad `max_leng_campo` para `ASUNTO` y `ANEXOS_COR` ahora se alimenta desde la politica configurable backend.

## Validacion

La validacion backend usa la misma politica que construye el formulario. Si el frontend recibe `max_leng_campo = 60`, la validacion backend rechazara valores mayores a 60 para el campo gobernado, salvo que la configuracion funcional cambie y la longitud fisica permita ese nuevo limite.

## Ajustes Requeridos En React

No se requieren cambios de request, DTO, nombres de campos ni endpoints. El frontend solo debe respetar `max_leng_campo` como ya lo hace para los controles de radicacion.

## Riesgo Operativo

Si se cambia `MaxLength` en backend y el frontend mantiene metadata cacheada, puede mostrar temporalmente un limite anterior. La fuente de verdad sigue siendo backend.

En ambiente local, la metadata puede venir de `appsettings.Development.json`; por eso ese archivo debe mantenerse alineado con `appsettings.json` para pruebas manuales del frontend.

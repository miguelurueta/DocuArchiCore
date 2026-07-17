# Funciones

## IRadicacionCampoFijoPolicyService.Canonicalizar

- Parametro: `nombreCampo`.
- Retorno: nombre canonico del campo fijo.
- Ejemplos: `ASUNTO -> Asunto`, `ANEXOS_COR -> Anexos_Cor`.
- Error esperado: retorna cadena vacia si el nombre llega vacio.

## IRadicacionCampoFijoPolicyService.ResolverAlias

- Parametro: `nombreCampo`.
- Retorno: alias funcional para mensajes y metadata.
- Fallback: alias configurado, alias default, nombre canonico o nombre original.

## IRadicacionCampoFijoPolicyService.ResolverMaxLengthFuncional

- Parametro: `nombreCampo`.
- Retorno: longitud funcional configurada o default del campo.
- Retorno nulo: campo no gobernado por politica de campos fijos.

## IRadicacionCampoFijoPolicyService.ResolverMaxLengthOrDefault

- Parametros: `nombreCampo`, `defaultMaxLength`.
- Retorno: longitud funcional del campo o el default recibido.
- Uso actual: construccion del formulario en `PlantillaRadicacionL`.

## ValidaDimensionCamposService

Usa la politica para canonizar campos fijos y calcular la longitud efectiva contra la longitud fisica obtenida por el flujo existente.

## PlantillaRadicacionL

Usa la politica para que `ASUNTO` y `ANEXOS_COR` expongan `max_leng_campo` desde la misma fuente que la validacion backend.

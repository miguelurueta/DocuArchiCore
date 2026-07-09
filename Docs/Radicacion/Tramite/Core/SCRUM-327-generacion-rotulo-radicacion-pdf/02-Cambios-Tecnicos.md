# Cambios tecnicos

## Backend

- Se agrego `RotuloRadicacionController` en `DocuArchi.Api`.
- Se agrego `RotuloRadicacionService` en `MiApp.Services`.
- Se agrego `RotuloRadicacionPdfGenerator` con iText para PDF en memoria.
- Se agrego `RotuloRadicacionRepository` en `MiApp.Repository`.
- Se agrego `RadicacionDynamicIdentifierValidator` para validar nombres dinamicos de tabla/campo.
- Se agregaron DTOs y modelos especificos para el contrato del rotulo.
- Se registro DI en `RadicacionPendientesServiceCollectionExtensions`.

## Datos

El repositorio consulta:

- `ra_rad_estados_modulo_radicacion`
- `ra_registro_general_radicacion`
- `system_plantilla_radicado`
- `plantilla_impresion_radicacion`
- tabla dinamica resuelta desde `Nombre_Plantilla_Radicado`
- `Empresa_Radicacion_correspondencia` para el campo legacy `NOMBRE_EMPRESA`

Para el contrato por radicado/consecutivo, el orden de resolucion es:

1. Buscar en `ra_rad_estados_modulo_radicacion` por `consecutivo_radicado`.
2. Si no existe, buscar en `ra_registro_general_radicacion` por `Consecutivo_Rad`.
3. Resolver `id_Plantilla` desde `system_plantilla_radicado.Nombre_Plantilla_Radicado`.
4. Leer `plantilla_impresion_radicacion` y la tabla dinamica de la plantilla.

## Seguridad

- `idEstadoRadicado <= 0` se rechaza como validacion funcional.
- El radicado se filtra por usuario radicador resuelto desde el usuario autenticado.
- Los nombres dinamicos no provienen del cliente.
- Los identificadores dinamicos aceptan solo letras, numeros y `_`.
- Los valores SQL se envian mediante parametros o filtros de `QueryOptions`.

## Evidencia E2E real

La prueba real selecciono un radicado existente de la base configurada y genero un PDF valido. El contrato por radicado soporta radicados que no tengan fila en `ra_rad_estados_modulo_radicacion`, siempre que existan en `ra_registro_general_radicacion` con nombre de plantilla resoluble.

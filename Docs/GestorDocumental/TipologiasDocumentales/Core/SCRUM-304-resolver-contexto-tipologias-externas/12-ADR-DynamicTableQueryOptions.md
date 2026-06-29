# ADR - DynamicTableQueryOptions

## Estado

Propuesto para SCRUM-304.

## Contexto

El resolver necesita consultar tablas fisicas de workflow con nombre `dat_adic_tar{NombreRutaWorkflow}`. El sufijo depende de metadata/entrada funcional y no puede tratarse como parametro SQL ordinario.

El estandar del repo para acceso a datos nuevo o tocado es `DapperCrudEngine + QueryOptions`.

## Decision

Crear una pieza reutilizable llamada `DynamicTableQueryOptions` o equivalente que:

- Reciba nombre logico de ruta.
- Valide con `^[A-Za-z0-9_]+$`.
- Construya `dat_adic_tar{NombreRutaWorkflow}`.
- Valide columnas dinamicas con regex de identificador.
- Devuelva `QueryOptions` listo para `IDapperCrudEngine.GetAllAsync`.
- Rechace identificadores invalidos antes de construir SQL.

## Consecuencias

### Positivas

- Evita interpolacion local repetida.
- Mantiene el estandar `DapperCrudEngine + QueryOptions`.
- Facilita pruebas unitarias de seguridad.
- Reduce deuda tecnica frente a workflow dinamico.

### Negativas

- Requiere una abstraccion adicional.
- Puede necesitar extension si `QueryOptions` no soporta un caso legacy especifico.

## Reglas

- No se permite excepcion con Dapper directo.
- No se permite concatenar valores de usuario.
- Los nombres de columna de `configuracion_listado_ruta` deben validarse.
- Cualquier limitacion de `QueryOptions` debe resolverse dentro del patron.

## Pruebas obligatorias

- Tabla valida.
- Tabla invalida.
- Columna valida.
- Columna invalida.
- Rechazo de espacio, punto y coma, comillas, guion, slash, punto y comentarios SQL.

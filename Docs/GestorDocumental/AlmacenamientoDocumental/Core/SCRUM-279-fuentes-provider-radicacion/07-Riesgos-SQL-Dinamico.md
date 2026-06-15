# Riesgos SQL dinamico

## Riesgo

Los gabinetes pueden representar tablas fisicas dinamicas.

Un provider no debe recibir nombres de tabla arbitrarios desde request ni construir SQL directo.

## Controles implementados

`RadicacionDocumentoOrigenIndexRepository` aplica:

1. Nombre de gabinete requerido.
2. Patron permitido: `^[A-Za-z0-9_]+$`.
3. Consulta de metadata fisica con `IStorageGabineteMetadataRepository.GetPhysicalColumnsAsync`.
4. Verificacion de columna `ID`.
5. Seleccion exclusiva de columnas TRD permitidas.
6. Filtro parametrizado `ID = @ID` mediante `QueryOptions.Filters`.
7. Sin concatenacion de valores de usuario.

## Columnas permitidas

```text
ID_AREA
NOMBREAREA
ID_SERIE
NOMBRESERIE
ID_SUB_SERIE
NOMBRESUBSERIE
```

## Columnas ignoradas como autoridad

```text
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Estas columnas pueden existir en documento origen, pero no se retornan como TRD heredable ni se usan para modificar el tipo documental del seed.

## Criterio de fallo

Si la metadata no contiene `ID` o no contiene ninguna columna TRD permitida, el repository retorna:

```text
Status = TechnicalError
ErrorCode = RADICACION_DOCUMENTO_ORIGEN_METADATA_INVALID
```

No ejecuta lectura dinamica contra la tabla origen.


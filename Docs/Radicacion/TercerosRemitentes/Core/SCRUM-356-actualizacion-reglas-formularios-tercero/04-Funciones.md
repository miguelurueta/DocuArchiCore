# Funciones

## TercerosPlantillaValidacionService.MapCampo

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `TerceroCampoFormularioDto MapCampo(CAMPOS_PLANTILLA_VALIDACION_PQR campo, string campoPrimaryKey, IDictionary<string, object?> valores)`
Responsabilidad: mapear metadata de campo y valor actual a contrato publico de formulario.
Parametros: `campo`, `campoPrimaryKey`, `valores`.
Retorno: `TerceroCampoFormularioDto`.
Errores: no genera errores; recibe metadata ya validada por el flujo.
Dependencias: `ResolveMaxLength`, `ResolveControl`.
Observabilidad: conserva la trazabilidad del flujo superior por `requestId`, `idScript`, `modo` y error funcional si aplica; la funcion no emite logs propios.
Pruebas: `ObtenerFormularioAsync_MetadataReglas_RetornaMaxLengthYValidaCapitalText`.

## TercerosPlantillaValidacionService.ResolveMaxLength

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
Firma: `int? ResolveMaxLength(string? tipoCampo)`
Responsabilidad: obtener longitud maxima textual desde `Tipo_Campo`.
Parametros: `tipoCampo`.
Retorno: `int?`; longitud para `VARCHAR(n)`, `CHAR(n)`, `NVARCHAR(n)`, o `null`.
Errores: no lanza; retorna `null` para tipos sin longitud textual confiable.
Dependencias: `Regex`.
Observabilidad: no emite logs; su salida queda validada indirectamente en la respuesta del formulario y en la evidencia E2E.
Pruebas: `ObtenerFormularioAsync_MetadataReglas_RetornaMaxLengthYValidaCapitalText`.

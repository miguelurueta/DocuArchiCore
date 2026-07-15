# Funciones

## SolicitaDatosActividadInicioFlujoAsync

Nombre: `SolicitaDatosActividadInicioFlujoAsync`

Ruta: `MiApp.Repository/Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs`

Repo: `MiApp.Repository`

Namespace: `MiApp.Repository.Repositorio.Workflow.Flujo`

Clase: `SolicitaDatosActividadInicioFlujoRepository`

Firma:

```csharp
Task<AppResponses<SolicitaDatosActividadInicioFlujo>> SolicitaDatosActividadInicioFlujoAsync(
    int idFlujoTrabajo,
    string defaultDbAlias)
```

Responsabilidad:

Consulta la actividad de inicio configurada para un flujo workflow.

Parametros:

- `idFlujoTrabajo`: debe ser mayor que cero.
- `defaultDbAlias`: debe venir informado y se envia trimmeado a `QueryOptions.DefaultAlias`.

Retorno:

- `success=true`, `message="YES"` y fila encontrada cuando existe registro.
- `success=true`, `message="Sin resultados"` y objeto con ceros cuando no existe registro.
- `success=false` ante validacion o error controlado.

Errores/excepciones:

- `IdFlujoTrabajo requerido`.
- `DefaultDbAlias requerido`.
- Error retornado por `DapperCrudEngine`.
- Excepcion capturada y devuelta como `AppResponses`.

Validaciones:

- `idFlujoTrabajo > 0`.
- `defaultDbAlias` no vacio.

Dependencias:

- `IDapperCrudEngine`.
- `QueryOptions`.

Observabilidad:

No se agrega observabilidad nueva en este fix. Se mantiene el comportamiento existente.

Pruebas que la cubren:

- `SolicitaDatosActividadInicioFlujoAsync_DebeUsarRawSelectParaCoalesceUsuarioWorkflow`.
- Pruebas existentes de validacion, sin resultados y resultado exitoso.

Notas de compatibilidad:

El cambio es interno al repository. No cambia contrato publico ni modelo.

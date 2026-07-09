# Pruebas

## Estrategia

Pruebas focales de contrato sobre repository, service y controllers existentes.

## Casos

| Capa | Caso | Validacion |
|---|---|---|
| Repository | Proyeccion de columna | `RawSelect` contiene `nombre_archivo` y `AS NombreArchivo`. |
| Repository | Resultado mapeado | `result.data.Single().NombreArchivo == "a.pdf"`. |
| Service | Deduplicacion | Mantiene `NombreArchivo` despues de eliminar duplicados. |
| Controller legacy | `OkObjectResult` | Payload conserva `NombreArchivo`. |
| Controller legacy | Serializacion JSON | JSON contiene `"NombreArchivo"`. |
| Controller canonico | Items paginados | `Items[0].NombreArchivo` se conserva. |

## Comandos

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~SolicitaDocumentosAdjuntosRespuestaRadicado|FullyQualifiedName~DocumentosAdjuntosRespuestaController"
```

```powershell
dotnet build DocuArchiCore.sln
```

## E2E real

No se ejecuta una prueba E2E con base real para este fix porque no modifica comportamiento de persistencia ni endpoint binario; el alcance se cubre con pruebas de contrato que validan la proyeccion requerida. Si se habilita ambiente con credenciales reales, la verificacion manual minima es consultar un `idRespuestaRadicado` con filas en `ra_anexos_respuesta` y confirmar que `data[].NombreArchivo` coincide con `nombre_archivo`.


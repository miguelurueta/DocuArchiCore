# SCRUM-303 - Riesgos y compatibilidad

## Compatibilidad legacy

El legacy podia devolver `ID_TIPO_DOCUMENTAL_CHEQUEO` para rutas asociadas a listas de chequeo. SCRUM-303 cambia esa superficie publica para carga documental:

```text
Id publico = tipo_doc_series.Id_Tipo_Doc_Series
Descripcion = tipo_doc_series.Descripcion_Documento
```

`ID_TIPO_DOCUMENTAL_CHEQUEO` queda fuera del contrato porque identifica la fila de aplicabilidad en lista de chequeo, no la tipologia documental que se debe asociar al archivo.

## Riesgos de contrato

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Frontend legacy espera `ID_TIPO_DOCUMENTAL_CHEQUEO` | Alto | Documento frontend exige `data[].id` canonico |
| Contextos legacy en slug | Medio | Service rechaza contextos no canonicos |
| `MIGRACION` con serie y subserie | Medio | Se prioriza subserie y se documenta |
| Error repository retorna 400 desde controller | Medio | Catalogo conserva HTTP 500; mejora futura puede mapear status |

## Riesgos de datos

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| `expediente_archivo` no tiene TRD | Empty | Service retorna lista vacia controlada |
| Tipologias duplicadas por joins | Bajo | Deduplicacion por `Id` |
| Tipologias sin `Id` valido | Bajo | Filtro `Id > 0` |
| Transversales mal parametrizadas | Medio | Precedencia SQL explicita y pruebas por inspeccion |

## Riesgos multi-repo

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| PRs satelite se mergean en orden incorrecto | Alto | PR plan define secuencia DTOs -> Repository -> Services -> API -> Core |
| `DocuArchi.Api` compila sin satelites actualizados | Alto | Validacion `full_reconstruct` en PR final |
| DI no disponible en runtime | Medio | Test DI valida registros scoped |

## Riesgos de seguridad

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Alias faltante | Medio | Controller valida `defaulalias` |
| SQL/logs expuestos | Alto | Sanitizacion y logs sin SQL sensible |
| Acceso anonimo | Alto | `[Authorize]` |

## Riesgos de persistencia

Se usa Dapper directo en vez de `DapperCrudEngine + QueryOptions`.

Justificacion:

- La condicion TRD necesita expresar `(condicion_principal) OR tipo_doc_trasversal = 1`.
- La legibilidad y seguridad de SQL parametrizado directo es mayor que forzar un builder si no representa agrupacion logica clara.

Mitigaciones:

- No hay concatenacion de valores de usuario.
- La unica interpolacion es nombre de columna interno controlado por booleano.
- Prueba estatica verifica `tds.Id_Tipo_Doc_Series AS Id`.
- Prueba estatica verifica que no exista `ID_TIPO_DOCUMENTAL_CHEQUEO AS Id`.

### Actualizacion SCRUM-304

La excepcion anterior pertenece al alcance historico de SCRUM-303. Para SCRUM-304, cualquier consulta nueva o ruta modificada en tipologias debe usar `DapperCrudEngine + QueryOptions`.

Si `SolicitaListaTipologiasDocumentalesRepository` se toca para resolver contexto externo, la parte tocada debe migrarse al estandar. No se permite ampliar el patron de Dapper directo ni crear un segundo repository con SQL ad hoc para evitar el estandar.

La tabla dinamica `dat_adic_tar{NombreRutaWorkflow}` debe construirse mediante helper central con whitelist estricta. La ausencia de ese helper es deuda tecnica bloqueante para SCRUM-304.

## Fuera de alcance

- Crear pantalla nueva.
- Migrar consumidores legacy.
- Crear dataset E2E real.
- Cambiar configuracion Swagger global.
- Cambiar modelo `ResponseDropdownDto`.
- Crear modelos de persistencia nuevos.

## Mejoras futuras

- Mapear status HTTP desde `TipologiasDocumentalesErrorResponseFactory.ResolveHttpStatus`.
- Agregar E2E con dataset controlado en `Tools/e2e-agent/`.
- Agregar prueba de Swagger/OpenAPI renderizado si el pipeline lo soporta.
- Evaluar soporte de agrupacion `OR` en `QueryOptions` para retirar excepcion Dapper directo.

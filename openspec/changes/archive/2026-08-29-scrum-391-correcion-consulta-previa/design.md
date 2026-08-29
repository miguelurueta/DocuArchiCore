## Context

- Jira issue key: SCRUM-391
- Jira summary: CORRECION-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-391
- Baseline: `POST /api/radicacion/consulta-previa/copiar-datos` de SCRUM-353.

## Evidence Reviewed

- `PROMPT-BE-00`, `PROMPT-BE-03`, `PROMPT-BE-05` y `PROMPT-BE-08` de
  Consulta Previa, mas el OpenSpec archivado de SCRUM-353.
- `ConsultaPreviaRadicadoActionService.BuildCampoMapping` conserva el texto y
  no tiene una referencia tipada.
- En la configuracion real de la plantilla 67, los campos tecnicos no se
  publican como campos de plantilla. La tabla `rad_gestion` si tiene
  `Remitente_Cor`, `Destinatario_Cor`,
  `Destinatario_Externo_id_Dest_Ext` y
  `Remit_Dest_Interno_id_Remit_Dest_Int`.
- La consulta agregada de solo lectura encontro ambos IDs en las radicaciones
  entrantes y salientes de la plantilla 67. Por ello se valida cada par por
  tipo y no se deriva de etiquetas o valores visibles.

## Decisions

### D-01: Mantener la frontera HTTP

No se crea endpoint ni se modifica el controller. El controller actual ya
aplica `[Authorize]`, claims, `requestId`, `CancellationToken`, `AppResponses`
y OpenAPI; el cambio es aditivo en el DTO de respuesta.

### D-02: Lista blanca centralizada

Se habilitan, para el mismo `tipoDestino` (`entrante` o `saliente`), solo los
siguientes pares internos:

| Rol/campo visible | Tipo | Campo tecnico origen y destino | Validacion |
|---|---|---|---|
| `remitente` | `tercero_externo` | `Destinatario_Externo_id_Dest_Ext` | ID positivo y existente en `destinatario_externo`. |
| `destinatario` | `remitente_interno` | `Remit_Dest_Interno_id_Remit_Dest_Int` | ID positivo, existente y `Estado_Usuario = 1`. |

La lista no se recibe del cliente. Copias entre tipos distintos no se habilitan:
el contrato actual no recibe `tipoOrigen` y SCRUM-353 carga el origen con
`tipoDestino`.

### D-03: Resolver internamente sin ampliar detalle

`ConsultaPreviaRadicadoActionRepository` agrega lecturas parametrizadas de los
dos IDs tecnicos desde el radicado origen y de existencia de tercero externo.
`ConsultaPreviaRadicadoActionService` reutiliza `IRemitDestInternoR` para el
usuario interno activo. El endpoint de detalle de SCRUM-352 conserva su payload
publico y no expone columnas ocultas.

### D-04: Seguridad y compatibilidad

`referencia` se omite, nunca es `null`, cuando el par no esta permitido, el ID
no es positivo, el tercero no existe o el usuario interno no esta activo.
`camposDestinoActuales` solo conserva su uso de sobrescritura y no participa en
la resolucion. Ningun log registra texto visible ni IDs; solo conteos, tipo,
resultado y `requestId`. No se ejecutan escrituras ni transacciones.

## Flow

```text
POST copiar-datos
  -> Controller: auth, claims, requestId
  -> ConsultaPreviaRadicadoService
  -> ConsultaPreviaRadicadoActionService
  -> detalle visible origen + estructura destino
  -> ActionRepository: IDs tecnicos origen / tercero externo
  -> IRemitDestInternoR: usuario interno activo
  -> lista blanca y mapeo
  -> AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>
```

## Impact

- DTO publico: `MiApp.DTOs/.../ConsultaPreviaRadicadoDtos.cs`.
- Modelos internos: `MiApp.Models/.../ConsultaPreviaRadicadoModels.cs`.
- Persistencia de lectura: `MiApp.Repository/.../ConsultaPreviaRadicadoActionRepository.cs`.
- Caso de uso: `MiApp.Services/.../ConsultaPreviaRadicadoActionService.cs`.
- Coordinador: pruebas, E2E y documentacion existente de SCRUM-353.
- No hay cambio requerido en `DocuArchi.Api` ni en DI: las dependencias ya
  estan registradas.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/554

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelo interno disponible |
| 2 | MiApp.DTOs | implementation | repo_build | none | DTO aditivo disponible |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | lecturas `QueryOptions` disponibles |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | reglas y validaciones resueltas |
| 5 | DocuArchiCore | final_integration | full_reconstruct | satélites 1 a 4 | documentación, E2E y trazabilidad |

## Validación inmutable de la integración final

La integración final mantiene su propio `build-manifest.json`. El manifiesto
fija el snapshot funcional del coordinador, las cabeceras `main` ya fusionadas
de los cuatro satélites y los repositorios sin cambio. No se reutiliza un
manifiesto archivado de otro SCRUM: este no representa las versiones ni el
`NuGet.config` de la integración actual. El pipeline materializa únicamente
esas siete cabeceras y conserva `--locked-mode`; no se relajan locks ni fuentes
de paquetes para resolver errores de CI.

# FE 09 - Extraccion documental operativa por respuesta, rango y fuentes estables

## Contexto

La API operativa existente de Contexto Historico permite ejecutar extraccion documental de forma acotada. Esta capacidad no pertenece a las consultas administrativas puras: es una accion mutable primaria y debe vivir en un tab propio `Extraccion`.

Referencia tecnica existente:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-297-agente-resp-context-history-extraccion-operativa/05-Contratos-Api.md
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-297-agente-resp-context-history-extraccion-operativa/06-Documento-Tecnico-Frontend.md
```

## Objetivo

Implementar en el modulo `Administrador > Contexto Historico` una UI primaria para extraccion documental. Esta capacidad debe tener tab propio, no quedar como boton aislado ni como bloque secundario dentro de `Operaciones`.

La UI debe permitir:

- consultar estado documental;
- ejecutar extraccion por una respuesta puntual;
- ejecutar extraccion por rango de `idRespuestaRadicado`;
- ejecutar extraccion por lista de `stableSourceIds`;
- ejecutar primero en `dryRun`;
- mostrar resultado con `operationId`, `requestId` y conteos;
- refrescar estado despues de ejecutar;
- permitir reintento de fallidos acotado cuando aplique.

## Ruta UI

```text
/dashboard/administrador/contexto-historico
Tab primario: Extraccion
```

`Operaciones` debe quedar para seguimiento, historico, consulta de corridas y detalle de eventos; `Extraccion` debe ser la entrada principal para ejecutar.

## Permisos

La UI debe requerir permiso operativo:

```text
ADM_CTX_HIST_OPERAR
```

Si el usuario solo tiene `ADM_CTX_HIST_CONSULTA`, puede ver estado y operaciones, pero no debe ver botones activos para ejecutar extraccion, `force` ni reintentos.

## Endpoints

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
```

## Request por respuesta

```json
{
  "idRespuestaRadicado": 615,
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "maxFileBytes": 10485760,
  "maxExtractedChars": 120000,
  "fragmentMaxChars": 2000,
  "maxFragments": 80,
  "dryRun": false,
  "force": false,
  "reason": "Extraccion controlada respuesta 615"
}
```

## Request por rango

```json
{
  "desdeIdRespuestaRadicado": 600,
  "hastaIdRespuestaRadicado": 700,
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "dryRun": true,
  "force": false,
  "reason": "Dry run extraccion controlada rango 600-700"
}
```

## Request por stableSourceIds

```json
{
  "stableSourceIds": [
    "historico:principal:615:CORRESPO:9705",
    "historico:anexo:615:109:CORRESPO:9739"
  ],
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "dryRun": false,
  "force": false,
  "reason": "Extraccion controlada por stableSourceIds"
}
```

## Validaciones UI

- Debe existir una seleccion: `idRespuestaRadicado`, rango o `stableSourceIds`.
- Si se usa rango, `hastaIdRespuestaRadicado >= desdeIdRespuestaRadicado`.
- `maxDocumentos` y `batchSize` deben estar entre `1` y `20`.
- `force=true` exige `reason`.
- Recomendar `dryRun=true` cuando el rango sea nuevo.
- Si se especifican `stableSourceIds`, informar que backend prioriza esa lista sobre otros filtros.
- No permitir ejecuciones masivas sin filtros.

## Respuesta esperada

Mostrar:

- `requestId`;
- `operationId`;
- `status`;
- `dryRun`;
- `force`;
- `requested`;
- `processed`;
- `ready`;
- `pendingOcr`;
- `unsupported`;
- `failed`;
- `skipped`;
- `fragmentCount`;
- `warnings`.

## Seguridad

No renderizar:

- texto documental completo;
- fragmentos completos;
- bytes/base64;
- paths fisicos;
- URLs temporales;
- tokens;
- connection strings;
- SQL.

## Componentes sugeridos

```text
components/ContextoHistoricoExtraccionPanel.tsx
components/ContextoHistoricoExtraccionForm.tsx
components/ContextoHistoricoExtraccionResultado.tsx
components/ContextoHistoricoExtraccionValidaciones.tsx
hooks/useContextoHistoricoExtraccion.ts
services/contextoHistoricoExtraccion.service.ts
types/contextoHistoricoExtraccion.types.ts
adapters/contextoHistoricoExtraccionAdapter.ts
```

## Layout esperado del tab Extraccion

El tab debe sentirse como una funcion principal:

- encabezado propio con estado de permiso y endpoint operativo;
- selector de modalidad: respuesta puntual, rango, `stableSourceIds`;
- formulario completo de parametros;
- panel de validaciones y riesgos antes de ejecutar;
- boton de dry run destacado;
- boton de ejecucion real separado y protegido;
- resumen de ultima corrida;
- tabla de resultado por item;
- acceso a seguimiento en tab `Operaciones` usando `operationId`.

## Testing

Vitest:

- valida modo por respuesta;
- valida modo por rango;
- valida modo por `stableSourceIds`;
- bloquea rango invalido;
- bloquea `force=true` sin `reason`;
- serializa `dryRun`, `maxDocumentos`, `batchSize` y `estados`;
- deshabilita ejecucion sin `ADM_CTX_HIST_OPERAR`;
- sanitiza mensajes y warnings.

Playwright:

- usuario consulta ve estado pero no ejecuta;
- usuario administrador ejecuta dry run por rango;
- usuario administrador ejecuta extraccion por respuesta;
- resultado muestra `operationId` y `requestId`;
- DOM no contiene contenido documental, rutas fisicas, SQL, tokens ni connection strings.

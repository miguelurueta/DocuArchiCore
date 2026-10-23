# FE 09 - Extraccion documental operativa por respuesta, rango y fuentes estables

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Depende del contrato implementado y publicado por SCRUM-443; no consumir automáticamente el contrato síncrono de SCRUM-297. Mantener selección/dryRun/force, adaptar aceptación y conteos parciales/terminales. Implementar seguimiento acotado/cancelable y reanudable por operación autorizada; no prometer HTTP 202/ruta de seguimiento aún no definidos. Ante timeout consultar estado y no reenviar ciegamente. No habilitar botón hasta demostrar permisos operativos y compatibilidad.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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
- seguir la operación aceptada hasta estado terminal con consultas acotadas, sin bloquear el servidor;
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
gcor.ctxhist.index.operar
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

## Contrato anterior de referencia: no asumir respuesta terminal al aceptar

Los campos siguientes pertenecen a la referencia anterior. Mostrar solo los publicados por 443, diferenciando aceptación, progreso y resultado terminal; no rellenar ausentes con cero:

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
- deshabilita ejecucion sin `gcor.ctxhist.index.operar`;
- sanitiza mensajes y warnings.

Playwright:

- usuario consulta ve estado pero no ejecuta;
- usuario administrador ejecuta dry run por rango;
- usuario administrador ejecuta extraccion por respuesta;
- resultado muestra `operationId` y `requestId`;
- DOM no contiene contenido documental, rutas fisicas, SQL, tokens ni connection strings.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

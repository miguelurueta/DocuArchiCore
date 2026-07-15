# FE 03 - Operaciones, documentos, fragmentos y eventos de Contexto Historico

## Contexto

Las consultas administrativas deben reemplazar diagnostico manual por SQL directo. El frontend debe permitir navegar desde operacion hasta documentos, fragmentos y eventos usando APIs administrativas sanitizadas.

## Objetivo

Implementar tabs:

- `Operaciones`;
- `Documentos`;
- `Fragmentos` como panel de detalle;
- `Eventos`.

## Componentes Esperados

```text
components/ContextoHistoricoOperacionesTab.tsx
components/ContextoHistoricoDocumentosTab.tsx
components/ContextoHistoricoDocumentoDetalle.tsx
components/ContextoHistoricoFragmentosPanel.tsx
components/ContextoHistoricoEventosTab.tsx
hooks/useContextoHistoricoOperaciones.ts
hooks/useContextoHistoricoDocumentos.ts
hooks/useContextoHistoricoEventos.ts
services/contextoHistoricoOperaciones.service.ts
types/contextoHistoricoOperaciones.types.ts
adapters/contextoHistoricoOperacionesAdapter.ts
```

## Endpoints de Referencia

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/operaciones
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/operaciones/{operationId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/documentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/documentos/{documentContextId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/documentos/{documentContextId}/fragmentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/eventos
```

## UI

Usar `AppTable` o `AppTreeTable` segun corresponda.

Operaciones:

- columnas: `operationId`, tipo, estado, inicio, fin, procesados, fallidos, dryRun, force;
- filtros: estado, tipo, fechas, `operationId`;
- accion: ver detalle.

Documentos:

- columnas: `documentContextId`, `idRespuestaRadicado`, `stableSourceId`, estado, processorType, fragmentos, updatedAt;
- filtros: estado, processorType, `idRespuestaRadicado`, `stableSourceId`;
- accion: ver detalle y fragmentos.

Fragmentos:

- mostrar secuencia, hash, longitud, preview truncado si el permiso lo permite;
- nunca mostrar texto completo por defecto.

Eventos:

- columnas: fecha, tipo, estado, operationId, errorCode, sanitizedMessage.

## Reglas de Seguridad

No renderizar:

- contenido documental completo;
- paths fisicos;
- URLs temporales;
- bytes/base64;
- tokens;
- connection strings;
- SQL.

El preview de fragmento debe estar truncado y condicionado a permiso si el backend lo exige.

## Estados

- lista vacia;
- detalle no encontrado;
- forbidden;
- pagina fuera de rango;
- error parcial;
- datos truncados.

## Testing

Vitest:

- services por endpoint;
- adapters de paginacion;
- filtros serializados correctamente;
- no se renderiza `fragmentText` completo;
- eventos sanitizados.

Playwright:

- abrir operaciones;
- filtrar por operationId;
- entrar a documentos;
- abrir detalle;
- verificar fragmentos truncados;
- verificar eventos;
- escanear DOM contra palabras prohibidas: `Bearer`, `connectionString`, `C:\`, `SELECT `.

# FE 03 - Operaciones, documentos, fragmentos y eventos de Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Usar rutas exactas /admin/consultas de BE-02/04. Conservar IDs reales, versión y ámbito autorizados; distinguir operación histórica de job compartido. Separar metadatos de fragmentos de preview con autorización adicional. No inventar fragmentos ni disparar OCR desde detalle.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones/{operationId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}/fragmentos
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/eventos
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

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

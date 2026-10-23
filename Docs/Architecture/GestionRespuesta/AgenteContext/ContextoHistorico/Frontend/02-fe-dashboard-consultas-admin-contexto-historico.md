# FE 02 - Dashboard de consultas administrativas de Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Usar prefijo /admin/consultas para resumen/integridad/fallidos. Cada tarjeta respeta permiso propio y distingue carga/vacío/no autorizado/pendiente/fallo. No sumar backlog compartido como si fuera exclusivo del histórico.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

## Contexto

El backend propone APIs administrativas de consulta para Contexto Historico en los prompts `01` a `08`. El front debe ofrecer una consola operativa para soporte y administradores, sin ejecutar mutaciones desde esta fase.

## Objetivo

Implementar la vista `Resumen` del modulo:

```text
/dashboard/administrador/contexto-historico
```

con indicadores administrativos de consulta, salud e integridad.

## Archivos Esperados

```text
src/modules/administrador/contextoHistorico/pages/AdministradorContextoHistoricoPage.tsx
src/modules/administrador/contextoHistorico/components/ContextoHistoricoResumen.tsx
src/modules/administrador/contextoHistorico/services/contextoHistoricoAdmin.service.ts
src/modules/administrador/contextoHistorico/hooks/useContextoHistoricoResumen.ts
src/modules/administrador/contextoHistorico/types/contextoHistoricoAdmin.types.ts
src/modules/administrador/contextoHistorico/adapters/contextoHistoricoAdminResponseAdapter.ts
```

## Endpoints de Referencia

Consumir cuando existan:

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/resumen
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/integridad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/fallidos
```

No usar SQL desde frontend.

## UI Esperada

Vista densa y administrativa:

- tarjetas compactas de totales;
- estado de indexacion;
- documentos listos, pendientes, fallidos, omitidos;
- operaciones recientes;
- errores recientes sanitizados;
- alertas de integridad;
- tiempo de ultima actualizacion;
- boton iconico de refrescar;
- filtros principales: rango fecha, `operationId`, `idRespuestaRadicado`, estado.

Usar `AppToolbar` para acciones y filtros compactos si aplica.

## Contratos Front

Crear tipos tolerantes a `camelCase` y `PascalCase` si el backend aun esta estabilizando:

```ts
type ContextoHistoricoAdminResumen = {
  requestId: string;
  totalOperaciones: number;
  totalDocumentos: number;
  documentosPendientes: number;
  documentosListos: number;
  documentosFallidos: number;
  totalEventos: number;
  totalArtefactos: number;
  totalHallazgosIntegridad: number;
  updatedAt?: string;
};
```

Normalizar `AppResponses<T>` en adapter, no en componentes.

## Reglas

- El service solo hace HTTP con `clienteApi`.
- El hook administra loading/error/refetch.
- El adapter normaliza respuesta y defaults.
- El componente solo renderiza.
- No imprimir payloads completos en consola.
- No renderizar contenido documental.
- No mostrar paths fisicos.

## Estados UI

Cubrir:

- loading;
- empty;
- success;
- partial;
- error funcional;
- forbidden;
- stale data.

## Testing

Vitest:

- adapter normaliza `AppResponses<T>`;
- service llama endpoint esperado;
- hook expone loading/error/data;
- componente renderiza totales y estados;
- forbidden muestra mensaje accionable.

Playwright:

- login administrador;
- abrir modulo;
- ver resumen;
- refrescar;
- validar que no aparece SQL, token, path fisico ni contenido documental.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

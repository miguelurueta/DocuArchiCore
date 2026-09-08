# FE 02 - Dashboard de consultas administrativas de Contexto Historico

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
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/resumen
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/integridad
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/fallidos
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

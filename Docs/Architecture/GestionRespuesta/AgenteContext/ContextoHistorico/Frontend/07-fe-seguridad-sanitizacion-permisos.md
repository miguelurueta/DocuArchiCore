# FE 07 - Seguridad, sanitizacion y permisos del modulo Administrador

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Aplicar matriz común con hasPermissionClaim/useAuth existentes. Para operaciones exigir gcor.ctxhist.index.* real del endpoint; ADM_CTX_HIST_OPERAR no es alias. Nuevas consultas usan ADM_ emitidos por BE-16. Probar login real, navegación directa, 403, cambio de ámbito y limpieza/cancelación de consultas. Normalizador de errores aditivo y local al consumidor salvo infraestructura compartida ya compatible.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

## Contexto

El modulo Administrador expone informacion sensible de operacion, configuracion y auditoria. El frontend debe fallar cerrado, ocultar acciones no autorizadas y no renderizar datos sensibles.

## Objetivo

Definir e implementar guardas frontend para permisos, sanitizacion, errores y navegacion directa.

## Claims Esperados

```text
ADM_MENU_VER
ADM_CTX_HIST_CONSULTA
ADM_CTX_HIST_CONFIG
ADM_CTX_HIST_AUDITORIA
ADM_CTX_HIST_DIAGNOSTICO
ADM_CTX_HIST_PREVIEW
ADM_CTX_HIST_OPERAR
```

## Reglas de Acceso

- `ADM_MENU_VER`: permite ver raiz Administrador.
- `ADM_CTX_HIST_CONSULTA`: permite entrar a Contexto Historico admin.
- `ADM_CTX_HIST_CONFIG`: permite ver tab Configuracion.
- `ADM_CTX_HIST_AUDITORIA`: permite ver tab Auditoria.
- `ADM_CTX_HIST_OPERAR`: reservado para futuras acciones mutables.

El menu no es seguridad suficiente. La ruta debe validar claims.

## Archivos Esperados

```text
src/modules/administrador/contextoHistorico/auth/contextoHistoricoAdminClaims.ts
src/modules/administrador/contextoHistorico/hooks/useContextoHistoricoAdminPermissions.ts
src/modules/administrador/contextoHistorico/components/ForbiddenAdminState.tsx
src/modules/administrador/contextoHistorico/utils/sanitizeAdminValue.ts
src/modules/administrador/contextoHistorico/tests/contextoHistoricoAdminPermissions.test.ts
src/modules/administrador/contextoHistorico/tests/sanitizeAdminValue.test.ts
```

## Sanitizacion

Bloquear o enmascarar valores que contengan:

- `Bearer `;
- `Authorization`;
- `password`;
- `token`;
- `connectionString`;
- `Server=`;
- `User Id=`;
- `C:\`;
- `/var/`;
- `/etc/`;
- `SELECT `;
- `INSERT `;
- `UPDATE `;
- `DELETE `;
- base64 largo;
- contenido documental completo.

## Errores

Normalizar errores de `AppResponses<T>`:

- 400: filtros invalidos;
- 401: sesion expirada;
- 403: sin permisos;
- 404: detalle no encontrado;
- 409: conflicto operativo;
- 500: error no esperado.

Mostrar `UserMessage` si existe. No mostrar `Message` tecnico si contiene datos sensibles.

## UI

- Si falta permiso de ruta: mostrar estado bloqueado, no tabs vacias.
- Si falta permiso de tab: ocultar tab o mostrar bloqueado segun decision UX.
- Si backend retorna 403: limpiar data anterior y mostrar mensaje.
- No conservar payload sensible en estado despues de error.

## Testing

Vitest:

- permisos por claim;
- ocultamiento de tabs;
- sanitizacion de strings;
- errores 403;
- no render de datos prohibidos.

Playwright:

- usuario sin permiso no ve modulo;
- usuario con consulta no ve configuracion/auditoria si no tiene claims;
- usuario admin ve tabs permitidas;
- escaneo DOM por patrones sensibles.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

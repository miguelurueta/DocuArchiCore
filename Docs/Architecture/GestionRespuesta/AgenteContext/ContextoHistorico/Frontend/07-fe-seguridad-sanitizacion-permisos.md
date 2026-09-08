# FE 07 - Seguridad, sanitizacion y permisos del modulo Administrador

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

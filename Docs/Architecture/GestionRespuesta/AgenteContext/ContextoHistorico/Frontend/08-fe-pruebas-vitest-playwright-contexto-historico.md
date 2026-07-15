# FE 08 - Pruebas Vitest y Playwright del modulo Administrador Contexto Historico

## Contexto

El modulo Administrador Contexto Historico debe validarse con unit tests, integration tests y Playwright, respetando el stack del repo React.

## Objetivo

Crear la estrategia de pruebas frontend para las vistas administrativas, seguridad y sanitizacion.

## Comandos Esperados

```powershell
npm run build
npm run test
npm run test:e2e
```

Si se ejecutan pruebas focales:

```powershell
npm run test -- src/modules/administrador/contextoHistorico
npm run test:e2e -- playwright/administrador/contextoHistorico.spec.ts
```

## Unit Tests

Cubrir:

- services con `clienteApi`;
- adapters `AppResponses<T>`;
- normalizacion `camelCase`/`PascalCase`;
- sanitizacion;
- permisos;
- tabs visibles por claim;
- estados loading/empty/error/forbidden;
- filtros y paginacion.

## Integration Tests

Cubrir:

- pagina shell con `AppTabs`;
- resumen;
- operaciones;
- documentos;
- fallidos;
- integridad;
- artefactos;
- configuracion;
- auditoria;
- errores 403 y 500.

## Playwright

Crear:

```text
playwright/administrador/contextoHistorico.admin.spec.ts
```

Flujos:

1. Login usuario sin permisos:
   - no ve modulo `Administrador`;
   - navegacion directa bloqueada.

2. Login usuario administrador:
   - ve `Administrador > Contexto Historico`;
   - abre shell;
   - ve tabs principales.

3. Consultas:
   - carga resumen;
   - filtra operaciones;
   - abre detalle documento;
   - revisa fallidos/integridad/artefactos.

4. Configuracion:
   - abre OCR;
   - abre Office;
   - abre Workers;
   - abre Storage;
   - valida valores sanitizados.

5. Auditoria:
   - busca operationId;
   - abre snapshot;
   - ve drift.

## Escaneo de Seguridad

Cada test E2E debe escanear DOM visible y payloads interceptados cuando aplique para asegurar ausencia de:

```text
Bearer 
Authorization
password
token
connectionString
Server=
User Id=
C:\
/var/
/etc/
SELECT 
INSERT 
UPDATE 
DELETE 
fragmentText completo
base64 extenso
```

## Datos de Prueba

Usar variables:

```text
E2E_BASE_URL=http://localhost:5173
E2E_USER_ADMIN=...
E2E_PASSWORD_ADMIN=...
E2E_USER_NO_ADMIN=...
E2E_PASSWORD_NO_ADMIN=...
E2E_CTX_HIST_OPERATION_ID=...
E2E_CTX_HIST_ID_RESPUESTA_RADICADO=...
```

No imprimir credenciales ni tokens.

## Criterios de Aceptacion

- Build pasa.
- Unit tests pasan.
- Playwright pasa o queda justificacion formal.
- Usuarios sin permiso no ven modulo.
- Usuarios admin ven modulo.
- No hay datos sensibles renderizados.
- Rutas protegidas funcionan.
- App no rompe dashboard, menu ni gestion correspondencia.

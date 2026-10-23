# FE 01 - Arquitectura del modulo Administrador para Contexto Historico

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Separar componentes históricos y vistas de servicios compartidos. Reutilizar auth/services/router del repo React; no crear store de configuración OCR independiente. Mantener frontend desacoplado del motor y esperar contratos publicados de BE-02/16, 443 y 453 según vista.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

## Contexto Arquitectonico

El repo frontend objetivo es:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore.react
```

Stack identificado:

- React 19;
- Vite;
- TypeScript;
- React Router 7;
- Axios mediante `src/api/Clienteaxios.ts`;
- React Query;
- Ant Design, MUI y AG Grid;
- Vitest;
- Playwright.

El dashboard carga el menu desde:

```text
POST /api/Menu/inicioMenu
```

El menu se transforma y renderiza en:

```text
src/modules/dashboard/services/menuService.ts
src/modules/dashboard/hooks/useMenuItems.ts
src/modules/dashboard/utils/buildMenuTree.ts
src/modules/dashboard/components/Sidebar.tsx
src/modules/dashboard/components/CardComponent.tsx
```

Las rutas React viven en:

```text
src/app/routes/routes.tsx
```

## Objetivo

Crear el modulo frontend `Administrador` como superficie escalable para funcionalidades administrativas, iniciando con Contexto Historico.

No ubicar estas pantallas dentro de `gestionCorrespondencia`, porque el modulo debe crecer con administracion de usuarios, permisos, menu, configuracion, auditoria, OCR, Office, workers, storage y politicas.

## Precondicion Backend

Debe existir el backend del prompt:

```text
16-admin-menu-permisos-modulo-administrador-contexto-historico.md
```

El backend debe devolver por `/api/Menu/inicioMenu` los nodos:

```text
Administrador
  Contexto Historico
```

sin cambiar el contrato actual `RawMenuItem[]`.

## Estructura Esperada

Crear:

```text
src/modules/administrador/
  layout/
  pages/
  routes/
  components/
  hooks/
  services/
  adapters/
  types/
  tests/

src/modules/administrador/contextoHistorico/
  pages/
  components/
  hooks/
  services/
  adapters/
  types/
  tests/
```

## Rutas

Agregar en `src/app/routes/routes.tsx` bajo `/dashboard`:

```text
/dashboard/administrador
/dashboard/administrador/contexto-historico
```

La ruta debe estar protegida por claims administrativos.

Claims esperados:

```text
ADM_MENU_VER
ADM_CTX_HIST_CONSULTA
```

## Componentes Base

Reutilizar:

- `AppTabs`;
- `AppTable`;
- `AppTreeTable`;
- `AppTableQueryWrapper`;
- `AppToolbar`;
- `clienteApi`;
- `RutaProtegida` / `Autorizado`;
- hooks y adapters existentes de AppTable cuando aplique.

## Pantalla Inicial

La pagina `AdministradorContextoHistoricoPage` debe ser un shell operativo, no landing.

Debe mostrar tabs:

- `Resumen`;
- `Operaciones`;
- `Documentos`;
- `Fallidos`;
- `Integridad`;
- `Artefactos`;
- `Configuracion`;
- `Auditoria`.

## Restricciones

No usar:

- `antd/Table`;
- datos mock hardcodeados;
- stores paralelos;
- rutas sin claims;
- acceso directo a localStorage para permisos;
- contenido documental completo;
- paths fisicos;
- SQL;
- tokens;
- connection strings.

## Testing

Crear pruebas Vitest para:

- render de ruta protegida;
- tabs principales;
- bloqueo sin claims;
- servicio base con `clienteApi`;
- adapters de `AppResponses<T>`;
- ausencia de mocks persistentes.

Crear Playwright smoke:

- usuario sin permiso no ve modulo;
- usuario administrador ve `Administrador > Contexto Historico`;
- carga shell inicial sin errores.

## Entregable

Reportar:

- archivos creados;
- rutas;
- componentes;
- hooks/services/types;
- pruebas;
- dependencias backend pendientes.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

# FE 01 - Arquitectura del modulo Administrador para Contexto Historico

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

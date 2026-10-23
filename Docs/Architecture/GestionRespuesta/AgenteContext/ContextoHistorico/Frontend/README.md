# Frontend - Administrador Contexto Historico

Esta carpeta consolida el handoff arquitectonico para crear la interfaz administrativa de Contexto Historico en el repo frontend:

```text
D:\imagenesda\React\DocuArchiCore.react
```

## Estado actual

La exploracion frontend identifico que el dashboard no descubre modulos por carpetas. El menu se carga desde backend con:

```text
POST /api/Menu/inicioMenu
```

El front espera un arreglo compatible con `RawMenuItem[]` y construye el arbol con:

```text
src/modules/dashboard/services/menuService.ts
src/modules/dashboard/hooks/useMenuItems.ts
src/modules/dashboard/utils/buildMenuTree.ts
src/modules/dashboard/components/Sidebar.tsx
src/modules/dashboard/components/CardComponent.tsx
```

Las rutas React se declaran en:

```text
src/app/routes/routes.tsx
```

## Decision arquitectonica

Crear un modulo frontend nuevo:

```text
src/modules/administrador/
```

Y dentro:

```text
src/modules/administrador/contextoHistorico/
```

Ruta sugerida:

```text
/dashboard/administrador/contexto-historico
```

No se recomienda ubicar estas pantallas dentro de `gestionCorrespondencia`, porque el modulo `Administrador` debe crecer con nuevas funciones administrativas: usuarios, permisos, menu, configuracion, OCR, workers, auditoria, storage y politicas.

## Precondicion backend

Antes de crear prompts FE definitivos, debe cerrarse el prompt backend de menu/permisos:

```text
Prompts/16-admin-menu-permisos-modulo-administrador-contexto-historico.md
```

Ese prompt debe implementar sin breaking change:

- perfil `ADMINISTRADOR`;
- permisos administrativos;
- relacion usuario-perfil;
- relacion perfil-permiso;
- relacion menu-permiso;
- registros de menu `Administrador > Contexto Historico`;
- ajuste interno compatible de `/api/Menu/inicioMenu`;
- claims/permisos para proteger rutas y APIs.

## Regla de compatibilidad menu

No romper el contrato actual de `/api/Menu/inicioMenu`.

El endpoint debe seguir devolviendo el mismo shape esperado por el front:

```text
IdMenuPrincipal
NombreModulo
ValueNode
UrlNode
VisibleNode
IdPadre
Orden
Icono
AcesoDirecto
TIpoModulo
```

La seguridad debe agregarse por filtrado interno:

- nodo sin permisos asociados: se comporta como hoy;
- nodo con permisos asociados: solo se devuelve si el usuario tiene permiso;
- padres se conservan si tienen hijos visibles.

## Modulo de menu recomendado

Nodo raiz:

```text
NombreModulo = Administrador
UrlNode = ""
TIpoModulo = ADM
IdPadre = 0
VisibleNode = 1
AcesoDirecto = 0
Icono = fa-solid fa-shield-halved
```

Nodo hijo:

```text
NombreModulo = Contexto Historico
UrlNode = /dashboard/administrador/contexto-historico
TIpoModulo = ADM
IdPadre = <id Administrador>
VisibleNode = 1
AcesoDirecto = 1
Icono = fa-solid fa-clock-rotate-left
```

Permisos iniciales:

```text
ADM_MENU_VER
ADM_CTX_HIST_CONSULTA
ADM_CTX_HIST_CONFIG
ADM_CTX_HIST_AUDITORIA
ADM_CTX_HIST_OPERAR
```

## Patron frontend a respetar

El modulo React debe seguir la estructura ya usada por el repo:

```text
src/modules/administrador/contextoHistorico/
  adapters/
  components/
  hooks/
  pages/
  routes/
  services/
  tests/
  types/
```

Usar:

- `clienteApi`;
- `AppTabs`;
- `AppTable`;
- `AppTreeTable`;
- `AppTableQueryWrapper`;
- `AppToolbar`;
- `RutaProtegida` / `Autorizado`;
- Vitest para unit/integration;
- Playwright para flujos reales.

Evitar:

- `antd/Table`;
- datos mock hardcodeados;
- stores paralelos;
- rutas sin claims;
- contenido documental completo;
- paths fisicos;
- tokens;
- connection strings;
- SQL visible.

## Prompts de interfaz

## Prototipo HTML

Referencia navegable para el equipo frontend:

```text
prototipo-admin-contexto-historico.html
```

El archivo recrea el modulo `Administrador > Contexto Historico` como shell visual autonomo: sidebar, ruta, toolbar, filtros, tabs, tablas, detalle lateral, roles de prueba, configuracion, auditoria, fallidos, integridad y artefactos. No consume APIs reales ni contiene credenciales.

Prompts de interfaz:

```text
01-fe-arquitectura-modulo-administrador-contexto-historico.md
02-fe-dashboard-consultas-admin-contexto-historico.md
03-fe-operaciones-documentos-fragmentos-eventos.md
04-fe-fallidos-integridad-artefactos.md
05-fe-configuracion-ocr-office-workers-storage.md
06-fe-auditoria-snapshots-drift.md
07-fe-seguridad-sanitizacion-permisos.md
08-fe-pruebas-vitest-playwright-contexto-historico.md
09-fe-extraccion-documental-operativa-rangos.md
```

Estos prompts asumen que el backend implementa primero el prompt:

```text
../Prompts/16-admin-menu-permisos-modulo-administrador-contexto-historico.md
```

## Actualización de integración — 2026-10-23

Leer [contrato común](../Contrato-Administracion-Historica-Nucleo-OCR.md) y [FE-10 política OCR por gabinete](10-fe-politica-ocr-por-gabinete.md). Son 10 prompts frontend. FE-02/03/04 usan /admin/consultas. FE-05 permanece de solo lectura; FE-09 requiere contrato asíncrono de SCRUM-443 y permiso operativo real gcor.ctxhist.index.operar. FE-10 depende de SCRUM-450/453; no inventar endpoints ni permisos. ADM_CTX_HIST_OPERAR permanece reservado y no concede operaciones existentes. No interpretar el prototipo como evidencia runtime.

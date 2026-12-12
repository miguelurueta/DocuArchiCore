# Alcance y decisiones

## Objetivo

Guardar de forma durable las preferencias personales del sidebar: color y patrón decorativo como una sola unidad. La configuración pertenece al usuario de Gestión y se recupera después de recargar, renovar sesión, cerrar sesión o entrar desde otro equipo. Navegar entre módulos conserva la apariencia; la navegación no genera escrituras.

El frontend representa degradados, contraste, imágenes y adaptación móvil. El backend guarda identificadores del catálogo. No recibe CSS, HTML, SVG, imágenes ni URLs para persistir.

## Catálogos

| Campo | Valores exactos |
|---|---|
| `sidebarColor` | `blue`, `violet`, `lightBlue`, `sky`, `white`, `gray` |
| `sidebarPattern` | `none`, `school`, `technology`, `documents`, `geometry`, `nature` |

Son sensibles a mayúsculas. Las 36 combinaciones son válidas. Predeterminados: `blue` y `none`. Los identificadores se mantienen como contrato versionado; no se proponen tablas ni endpoints de catálogo en esta entrega.

## Casos funcionales propuestos

| Caso | Precondición y flujo principal | Alternativas y resultado |
|---|---|---|
| UC-01 Consultar | Identidad y ámbito válidos; resolver propietario; consultar su fila | Sin fila: defaults, revisión 0, fecha null, sin INSERT. Fallo técnico: error |
| UC-02 Guardar | DTO válido y revisión vigente; persistir color y patrón atómicamente; confirmar commit | Primera escritura: revisión 1. Cambio real: incrementar. Mismos valores: conservar revisión/fechas |
| UC-03 Resolver conflicto | Otro guardado modificó la revisión | 409 sin cambios; conservar borrador en frontend; GET y decisión del usuario |
| UC-04 Restablecer | Enviar defaults con revisión conocida mediante PUT | Modificación si cambia el par; conserva `created_at`. Sin cambio: conserva también `updated_at` |
| UC-05 Cambiar sesión | Cerrar o cambiar cuenta | Limpiar estado visual y descartar respuestas tardías; conservar la fila durable |
| UC-06 Recuperar respuesta perdida | PUT pudo confirmar, pero el cliente no recibió respuesta | GET para reconciliar valores/revisión; no repetir automáticamente un PUT con revisión reemplazada |

Estos casos describen la capacidad propuesta. No se vinculan a métodos nuevos porque todavía no existen; los mecanismos actuales relevantes se identifican en el documento de evidencia.

## Acuerdos de nomenclatura y alcance

1. Prefijo aprobado: `ra_usuario_preferencia_`.
2. Única tabla nueva inicial: `ra_usuario_preferencia_sidebar`.
3. Tabla de usuarios existente: `remit_dest_interno`; se reutiliza.
4. Una fila por usuario canónico de Gestión, con independencia del módulo desde el que se acceda.
5. Fechas internas: `created_at` y `updated_at`, ambas UTC y generadas por el servidor.
6. Rutas propuestas: GET y PUT `/api/account/me/preferencias/sidebar`.
7. Grupo Swagger propuesto: `Cuenta.Preferencias`.

La cuenta canónica es local a la base de Gestión autorizada. No se ha demostrado una identidad global entre instalaciones. La empresa valida la pertenencia del usuario; no se añade una segunda dimensión organizativa ni se duplican preferencias por módulo en esta entrega.

## Evolución

| Ejemplo futuro | Tabla orientativa | Ruta orientativa con GET y PUT |
|---|---|---|
| Notificaciones | `ra_usuario_preferencia_notificacion` | `/api/account/me/preferencias/notificaciones` |
| Accesibilidad | `ra_usuario_preferencia_accesibilidad` | `/api/account/me/preferencias/accesibilidad` |
| Visualización | `ra_usuario_preferencia_visualizacion` | `/api/account/me/preferencias/visualizacion` |

Son ejemplos, no tablas ni APIs autorizadas para construir ahora. Cada familia tendría campos tipados, revisión y fechas independientes. Un cambio de notificaciones no debería invalidar la revisión de sidebar. Preferencias futuras por empresa o módulo necesitarían diseñar explícitamente otra clave/ámbito.

## Fuera del alcance inicial

Tema global, tipografía, notificaciones, administración de preferencias ajenas, sincronización en vivo entre equipos, historial completo, DELETE, endpoint de reset, tablas de catálogo, reparación de identidades históricas y cambios de rutas existentes. No se introduce un subsistema de Idempotency-Key como requisito implícito.

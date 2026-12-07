# Maqueta de administración RBAC

Prototipo de interacción construido con React y los componentes reales del checkout
`D:/imagenesda/React/DocuArchiCore.react`. La salida es un
[HTML autónomo](maqueta-rbac.html): abrir directamente en el navegador, sin instalar
dependencias, iniciar sesión ni levantar el frontend.

Antecedentes: [plan de tres entregas RBAC](../SCRUM-PENDIENTE-plan-implementacion-rbac/PLAN-DE-PROMPTS.md)
y [exploración del backend y consumidores](../SCRUM-PENDIENTE-plan-implementacion-rbac/EXPLORACION-EXHAUSTIVA-RBAC.md).
Es una carpeta propia de diseño, con SCRUM pendiente; no se mezclan sus evidencias con
la aceptación del backend ni se atribuye una implementación de producción.

## Recorridos

1. Elegir un perfil y consultar sus permisos, usuarios y actividad.
2. Crear un perfil vacío e inactivo; revisar sus relaciones antes de activarlo.
3. Editar nombre y descripción conservando el código. Activar/desactivar mostrando impacto.
4. Asignar o revocar un permiso del perfil. Exigir motivo y confirmación del alcance.
5. Asignar una persona al perfil o retirar únicamente ese vínculo.
6. Consultar perfiles y permisos efectivos de una persona, con los perfiles de origen.
7. Consultar el catálogo de permisos y el historial de eventos, incluido su detalle.

La barra superior permite probar solo consulta, acceso denegado, servicio indisponible,
carga, vacío y conflicto al confirmar. «Reiniciar» recupera los datos ficticios.
Las modificaciones existen solo en memoria de esta página y se descartan al recargar.

## Reutilización real del frontend

No se copian implementaciones de componentes. El generador importa su código y CSS desde
el checkout indicado y lo integra en el HTML. Las fuentes y hashes efectivos están en
[construccion.json](evidencias/construccion.json). Los siguientes caminos son relativos
al repositorio React:

| Componente | Fuente | Uso |
|---|---|---|
| Sidebar | `src/modules/dashboard/components/Sidebar.tsx` | Navegación existente con un árbol ficticio de cuatro destinos RBAC. |
| AppToolbar | `src/app/Components/UI/AppToolbar/AppToolbar.tsx` | Breadcrumbs, título y creación del perfil. |
| AppTabs | `src/app/Components/UI/AppTabs/AppTabs.tsx` | Permisos, miembros, actividad y consulta por persona. |
| AppTable | `src/app/Components/UI/AppTable/AppTable.tsx` | Tabla con orden/paginación local y tarjetas responsivas. |
| AppButton | `src/app/Components/UI/AppButton/AppButton.tsx` | Acciones visibles y confirmaciones. |
| AppModal | `src/app/Components/UI/AppModal/AppModal.tsx` | Diálogos con foco contenido y retorno al origen. |
| AppInputSearch | `src/app/Components/UI/AppInputSearch/AppInputSearch.tsx` | Búsqueda local de perfiles, permisos y eventos. |
| AppInputSelect | `src/app/Components/UI/AppInputSelect/AppInputSelect.tsx` | Filtros y selección de persona/perfil. |
| AppInput | `src/app/Components/UI/AppInput/AppInput.tsx` | Metadatos del perfil. |
| AppCheckbox | `src/app/Components/UI/AppCheckbox/AppCheckbox.tsx` | Confirmación explícita de revisión del cambio. |

Se reutilizan también Ant Design, sus iconos y los proveedores React Router/React Query.
El motivo usa `Input.TextArea` de Ant Design; no se crea otro control genérico.
El generador incorpora logos y fuentes como data URLs y adapta únicamente para el
empaquetado los selectores `:global` agrupados del sidebar. No modifica fuentes del frontend.

Los ajustes CSS pertenecen al contenedor de esta maqueta: ancho completo de pestañas,
scroll/alto del panel en una página de gestión, densidad, composición y responsive.
La tabla usa su contrato de acciones `client_event` en tarjetas; ninguna acción usa `api_call`.
La identidad y la navegación de la maqueta no usan el login ni el layout con hooks de red.

## Decisiones de UX

- Directorio de perfiles junto al detalle en escritorio; apilado en móvil.
- Diferenciar estado del perfil, relación asignada y permiso efectivo. Un perfil inactivo
  conserva sus relaciones y no concede acceso.
- No usar checkboxes como asignaciones que se guardan silenciosamente ni ofrecer concesiones masivas.
- Cada cambio revisa una relación, exige motivo y muestra quién puede verse afectado.
- Revocar un perfil no equivale a retirar todos los permisos de una persona. El fixture
  de Ana Demo tiene dos perfiles que conceden OCR para mostrar esa diferencia.
- Conservar el código del perfil y los eventos. No hay borrado físico de perfiles, usuarios o permisos.
- Vacío, error y acceso denegado tienen presentaciones separadas.
- Los estados y controles de consulta se muestran según la capacidad simulada. En producción
  la API debe autorizar cada operación con autoridad vigente; la UI no es una frontera de seguridad.

## Correspondencia con las APIs propuestas

| Interacción | Rutas del plan |
|---|---|
| Directorio, detalle y catálogo | R01, R02, R03 |
| Permisos y miembros del perfil | R04, R05 |
| Perfiles de persona y permisos efectivos con origen | R06, R07 |
| Asignar/revocar usuario–perfil | R08, R09 |
| Asignar/revocar permiso–perfil | R10, R11 |
| Crear/editar/activar/desactivar perfil | R12, R13, R14, R15 |
| Historial y detalle visible de un evento ya consultado | R16; el detalle usa la fila local, no otra API inventada. |

## Límites e integración futura

- Datos ficticios y filtros/paginación locales. No se consulta ni modifica ninguna base de datos.
- Las capacidades del escenario se simulan: no hay JWT real, políticas de delegación resueltas,
  validación de autoridad, concurrencia ni transacciones productivas.
- Los códigos de permisos de negocio son referencias del catálogo inspeccionado; el fixture
  no prueba que estén provisionados en un ambiente.
- Crear inactivo, longitudes del motivo y el texto de confirmación son decisiones de diseño
  del prototipo. El prompt 01 debe formalizar los contratos antes de integrarlas.
- La selección de personas usa cuatro opciones ficticias. Las 16 rutas no incluyen búsqueda
  de usuarios; definir/reutilizar un contrato autorizado antes de conectar este selector.
- Las rutas del sidebar son propuestas para la maqueta, no rutas React productivas registradas.
- No se altera un token ya emitido ni se promete que un nuevo login retire un permiso
  que sigue siendo concedido por otro perfil.
- No se modifica el checkout React. La incorporación productiva tendrá su propio SCRUM,
  contratos, pruebas y documentación, reutilizando estos controles.

## Construcción y comprobación

Desde la raíz del coordinador, con las dependencias existentes del frontend:

```powershell
node Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-maqueta-frontend-rbac/generar-maqueta.mjs
node Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-maqueta-frontend-rbac/verificar-maqueta.mjs
```

Para otro checkout definir `RBAC_FRONTEND_ROOT`. El generador verifica TypeScript estricto,
empaqueta sin CDN y registra hashes. La comprobación Playwright revisa interacciones,
estado/foco, cinco anchos y ausencia de peticiones HTTP; genera capturas y resultados locales.
No sustituye el build completo del frontend, auditoría completa de accesibilidad ni pruebas de APIs.

ERR-01..08 no se acredita como implementación: no se crea ni cambia un contrato HTTP real.
LEG-01..08 no aplica a este artefacto sin cambios C#. La trazabilidad documental identifica
fuentes reales y límites; no se emite PASS de validación semántica C#/DOC por una maqueta.

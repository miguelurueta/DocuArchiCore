# Política de visibilidad en la ayuda de menús

Actualización documental local, SCRUM pendiente de asignación. Se incorpora al [manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html) la sección `politica-visibilidad`: once reglas, cada una con ejemplo y orientación para configurar, más dos límites detectados en la auditoría local. Enlace visible desde Definición y desde el índice del manual. No altera reglas, consultas, contratos o autorizaciones del backend.

Antecedentes: [ayuda visible](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md), [ubicaciones del destino](../SCRUM-PENDIENTE-selector-padre-destino/README.md) y [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md). Las revisiones anteriores son históricas, no una aprobación vigente de este texto.

## Alcance e inventario

Repositorio DocuArchiCore. Fuentes editadas: Tools/administracion-local/ayuda-perfiles.html (sección/índice/nota de ampliación), plantillas.js (enlace literal en la IIFE principal; sin cambios de lógica/firma) y README de herramienta. No hay métodos/clases/funciones/contratos nuevos. Contexto: código actual de MenuL, repositorio/servicio RBAC, claims del usuario, inicio Gestor/Workflow, controlador, repositorio de menú y buildMenuTree de React, identificados y hasheados en la auditoría adjunta.

ERR-01..08 y LEG C# no aplican: solo ayuda/documentación y enlace de consumidor, sin cambios de contrato/manejo HTTP/API ni métodos C# productivos. Revisión documental manual de contenido, enlaces, ejemplos y correspondencia con fuente auditada; no se adopta ni se certifica Roslyn/DOC política v1. Los diagramas técnicos y los inventarios de implementación permanecen en los antecedentes; este incremento no introduce flujo técnico ni requiere nuevas vistas. Un PASS de sintaxis o un texto no certifica seguridad del backend o de las APIs.

## Correspondencia de reglas y fuente

| Regla del manual | Fuente contrastada | Ejemplo y límite de la afirmación |
|---|---|---|
| 1. Cada pantalla y su permiso | MenuL.ApplyDeclarativeMenuPermissionsAsync; ResolveMenuPermissionsAsync | Consulta frente a Reportes; opciones administrativas que llegan al filtro |
| 2. Varios permisos OR | required.Any(permissionSet.Contains) | Consultar reportes o Administrar reportes; basta uno |
| 3. Sin herencia del padre | hasPermission y eliminación independiente de hojas | Ver grupo Contratos no habilita Consulta/Reportes |
| 4. Hijo conserva padres | hasVisibleChild y poda repetida | Consulta autorizada conserva Administrador/Contratos si son candidatos visibles de una jerarquía válida |
| 5. Padre no es requisito adicional | Misma conservación, caso de dos ancestros protegidos | No añadir permisos de padres solo para obtener la ruta; revisar alcance de permisos compartidos |
| 6. Padre autorizado puede quedar vacío | !hasPermission && !hasVisibleChild | Ver grupo Contratos conserva el grupo aunque sus hojas se oculten |
| 7. Hoja administrativa sin relación oculta | Rama administrativa sin ProtectedMenuId ni hijos | Crear menú y permiso sin relacionarlos no habilita la hoja; distinto de contenedor estructural |
| 8. Perfiles activos y token | ResolveEffectivePermissionsAsync, AdministracionClaimsProvider, CurrentUserService.Permisos | Perfil inactivo no aporta permisos al resolver; token anterior puede conservar derechos anteriores |
| 9. VisibleNode=0 | candidates = menu.Where(VisibleNode != 0) | Ocultar Reportes lo excluye; no se promete ocultación de descendientes al ocultar solo el padre |
| 10. Fuente no disponible | SourceAvailable=false elimina ADM | Fallo de resolución menú–permiso oculta administración, no equivale a borrar DB |
| 11. Navegación y operaciones | Alcance del filtro de menú y frontera de autorización | Exportar puede exigir otro permiso; la guía exige comprobarlo, no certifica las APIs de negocio |

Se corrige la nota previa del ejemplo de ampliación: no presentar permisos propios de todos los padres como obligatorios para llegar a un hijo autorizado. Se mantiene la distinción entre ubicación y concesión de permisos.

## Límites conservados y ejemplos

- Padre oculto: al excluirse antes de la poda puede dejar hijo autorizado huérfano. buildMenuTree promueve a raíz nodos cuyo padre no está en la respuesta. Ejemplo de Administrador/Contratos oculto con Consulta autorizada; requiere revisión de configuración.
- Ciclo: grupos A y B con padres mutuos pueden sostenerse por hasVisibleChild sin permisos. El asistente comprueba ciclos al preparar propuestas; el filtro no corrige por sí mismo datos corruptos ya existentes.

No se modifican esos comportamientos con esta actualización. No se afirma que existan ciclos o huérfanos en la DB real. El texto se limita al filtro administrativo local auditado; los módulos que cargan otros menús/claims no se declaran equivalentes ni se acredita binario desplegado.

## Verificación y evidencia

`node .tmp/verificar-politica-manual.mjs`: comprobación documental temporal de once artículos con ejemplo, ancla desde formulario por HTTP, lectura file offline, ancho320 sin desbordamiento, oscuro, impresión y cero errores JS. Sin nueva suite permanente para contenido estático. `node Tools/administracion-local/tests/ayuda-perfiles-navegador.mjs`: seis regresiones de ayuda/formulario/transporte existente, sin DB real ni SQL aplicado.

La auditoría anterior compiló MenuL.cs actual y ejecutó diez pruebas de observación, incluidas tres existentes y siete sondeos. Sus fuentes, pruebas y binarios de dependencia se verifican por SHA256 sin cambios para reutilizar el resultado; no se declara nueva ejecución ni PASS de seguridad. Dos casos reproducen límites conocidos, no comportamientos aprobados.

[Revisión actual](evidencias/revision-local.json), [verificación del manual](evidencias/verificacion-manual.json), [auditoría backend](evidencias/auditoria-backend.json), [resultado TRX](evidencias/auditoria-backend.trx). La evidencia es local, sin publicación/CI, y conserva el alcance aislado del sondeo. Ningún archivo de DB o configuración privada se modificó.

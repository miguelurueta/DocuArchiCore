# Guía consolidada de usuario, perfil, permisos y nodos

Actualización documental local con SCRUM pendiente de asignación. El [manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html) comienza con `guia-relaciones`, un ejemplo único de principio a fin. El índice y la etapa Definición del formulario enlazan directamente a esa sección.

Antecedentes: [política con once ejemplos](../SCRUM-PENDIENTE-politica-visibilidad-menu/README.md), [ayuda visible](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md) y [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md). Se mantienen sus evidencias históricas; la revisión de esta consolidación está en esta carpeta.

## Contenido para el usuario

1. Diferencia entre persona, perfil, permiso y nodo; padre y submenú son nodos distintos.
2. Ubicación del árbol Contratos100 → Consulta101 / Reportes102.
3. Catálogo ilustrativo de permisos20/30 y diferencia entre número interno y código para el formulario.
4. Relaciones directas nodo–permiso: 100→20, 101→20 y 102→30. El permiso20 autoriza dos nodos por dos asociaciones expresas, sin herencia.
5. Perfil Consulta contiene20; Consulta y reportes contiene20+30.
6. Usuario Ana tiene perfil Consulta; Luis tiene Consulta y reportes. Crear perfil y asignarlo son pasos distintos.
7. Cadenas completas y menús visibles para ambos; caso de solo Reportes30 con padres conservados. Detalle opcional de las cuatro tablas/relaciones.
8. Correspondencia con el constructor, alcance de Incluir perfil, ausencia de selector individual por permiso, uso de definición avanzada/plantillas por alcance, efecto de No incluir perfil y acceso ya concedido por otros perfiles.

Se declara que nombres/números son ficticios y no deben copiarse como registros. El ejemplo se centra en los permisos de Contratos; Administrador existe y se conserva para el recorrido autorizado según las reglas auditadas. No constituye una plantilla SQL lista para desplegar.

Los ejemplos de las once reglas se identifican como situaciones independientes para no confundirlos con la configuración única de esta guía. La política y los límites de padres ocultos/ciclos permanecen visibles y no se declaran corregidos.

## Alcance técnico y revisión

Repositorio DocuArchiCore. Fuentes editadas: Tools/administracion-local/ayuda-perfiles.html (sección/índice/contexto de ejemplos), plantillas.js (enlace literal dentro de la IIFE existente) y README. Sin funciones, clases, firmas, parámetros, DTOs, rutas ni contratos nuevos o modificados; sin efectos de ejecución nuevos. Las tablas HTML con data-* sirven para comprobar coherencia documental, no alteran el filtro ni envían datos.

Contexto: auditoría existente de MenuL, repositorio/servicio RBAC, claims/token, entrada Gestor/Workflow, controlador/repositorio de menú y buildMenuTree; pruebas y binarios de dependencia identificados por hashes. Además, lectura de portableAgregarPerfil.onclick: incorpora d.permisos.map, razón para no enseñar selección granular inexistente. La guía distingue relaciones conceptuales del constructor y del proceso de asignación productiva separado.

ERR-01..08 no aplican: ayuda/documentación y enlace de consumidor, sin cambio de contrato o manejo de errores API. LEG C# no aplica; ningún método productivo C# tocado. Revisión manual incremental de contenido/enlaces/ejemplos/presentación y correspondencia con fuentes; sin adopción ni certificación Roslyn/DOC política v1. Diagramas de relaciones se presentan al usuario en texto; no hay nuevo flujo técnico que requiera nuevas vistas canónicas.

## Verificación y límites

`node .tmp/verificar-guia-relaciones.mjs`: revisión documental temporal, sin nueva suite permanente para contenido. Abre el enlace desde el formulario por HTTP, lee tablas HTML y comprueba que sus relaciones sean coherentes: Ana autoriza directamente nodos100/101, Luis100/101/102; revisa padres101/102→100 y ocho pasos. Comprueba manual file offline, ancho320, oscuro, impresión y errores JS. Este cálculo sobre tablas del manual no es ejecución del filtro backend ni E2E de permisos.

`node Tools/administracion-local/tests/ayuda-perfiles-navegador.mjs`: seis regresiones de ayuda/formulario/transporte existente con snapshot sintético. No DB real ni SQL aplicado. Auditoría previa de diez casos reutilizada tras comprobar hashes de fuentes/pruebas/binarios/resultados idénticos; dos casos documentan límites observados, sin declarar aprobación de seguridad o nueva ejecución.

[Revisión con hashes](evidencias/revision-local.json), [verificación de guía](evidencias/verificacion-guia.json), [regresión de ayuda](evidencias/regresion-ayuda.json) y [auditoría antecedente](evidencias/auditoria-backend.json). No se modifican backend, datos, SQL, configuración, CI o permisos. Sin commit/merge/publicación.

# Tablas que intervienen en el ejemplo administrativo

Actualización documental local con SCRUM pendiente de asignación. El [manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html) incorpora el noveno paso de la guía: `guia-tablas-afectadas`, con siete tablas, ejemplos y condiciones de cambio. También identifica las tablas en los pasos de nodos, catálogo de permisos, perfiles e identidades. El índice enlaza directamente al apartado nuevo.

Antecedentes: [guía de relaciones](../SCRUM-PENDIENTE-guia-relaciones-rbac/README.md), [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md), [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md). Sus evidencias anteriores se conservan como históricas. La guía pasa de ocho a nueve pasos sin modificar las relaciones ilustradas de Ana/Luis.

## Tablas y semántica contrastadas

| Tabla | Papel | Condición documentada |
|---|---|---|
| ra_menu_principal | Nodos e IdPadre | Nuevos se insertan, equivalentes se conservan; orden solo expreso |
| adm_permiso | Catálogo | Permisos nuevos faltantes; existentes compatibles se conservan |
| adm_menu_permiso | Nodo–permiso | Vínculos faltantes, conservando equivalentes |
| adm_perfil | Catálogo de perfiles | Perfil declarado nuevo faltante; reutilizado se conserva |
| adm_perfil_permiso | Perfil–permiso | Vínculos faltantes de perfiles declarados; reutilizar puede agregar permisos |
| adm_usuario_perfil | Usuario–perfil | Asignación individual de prueba expresa, conexión habilitada; insertar/reactivar cuando corresponde |
| remit_dest_interno | Identidades existentes | Solo consulta/validación, sin INSERT/UPDATE de usuarios |

La matriz de elecciones distingue No incluir perfil, crear/conservar, reutilizar y asignación local de prueba. Habla de posibles modificaciones de registros en el paquete; no afirma que siempre se escriban todas las tablas ni que generar archivos aplique DML. Se aclara ensayo ROLLBACK/aplicación revisada, consultas de comprobación y ausencia de creación/alteración de tablas.

## Alcance e inventario

Repositorio DocuArchiCore. Fuentes editadas: Tools/administracion-local/ayuda-perfiles.html y README de herramienta. HTML estático, sin métodos, clases, funciones, contratos, DTOs o rutas nuevas/modificadas. Datos data-tabla/data-uso/data-caso permiten comprobar la correspondencia del documento, no participan en la generación SQL.

Contexto contrastado: Obtener-RegistrosPlan y Crear-SqlEnsayoRbac en src/PaquetesSql.ps1; Crear-ModeloDespliegueRbac, Comprobar-AsignacionPruebaRbac y Obtener-CapacidadAsignacionPrueba en src/DesplieguesRbac.ps1; consulta de identidades existente. El registro de tablas posibles se extrajo de la fuente real: seis destinos DML, ninguno remit_dest_interno. Backend/API principal/C#/DB/CI quedan fuera del cambio.

ERR-01..08 y LEG C# no aplican: documentación de comportamiento existente, sin modificación de API/errores ni métodos productivos C#. Revisión manual incremental de contenido, registros/condiciones y enlaces, sin adoptar ni certificar Roslyn/DOC política v1. No aparece flujo técnico nuevo que requiera otros diagramas; relaciones técnicas se conservan en los antecedentes.

## Verificación

`node .tmp/verificar-tablas-ayuda.mjs`: revisión documental temporal basada en el recorrido previo, sin nueva suite permanente. Comprueba siete tablas, clasificación 3 navegación/2 perfil/1 asignación/1 consulta, seis destinos DML coincidentes con PaquetesSql, matriz de cuatro elecciones y ausencia de perfiles en la fila No incluir perfil; mantiene coherencia de nueve pasos y relaciones Ana/Luis. Comprueba lectura HTTP/file offline, móvil320, oscuro, impresión y cero errores JS. No aplica SQL ni consulta DB real; el análisis de tablas del manual no es E2E de backend.

`node Tools/administracion-local/tests/ayuda-perfiles-navegador.mjs`: seis regresiones actuales de ayuda/formulario/transporte, con snapshot sintético. Auditoría previa del filtro reutilizada solo tras verificar hashes de fuentes/pruebas/binarios/resultados idénticos; no se declara nueva ejecución ni aprobación de seguridad. La política y sus límites previos permanecen documentados.

[Revisión con hashes](evidencias/revision-local.json), [verificación de tablas](evidencias/verificacion-tablas.json), [regresión de ayuda](evidencias/regresion-ayuda.json). Sin DB real, SQL aplicado, cambios de configuración/CI, commit, merge o publicación.

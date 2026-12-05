# Integridad de las tablas administrativas y orden de escritura

Actualización documental local, SCRUM pendiente de asignación. El [manual HTML](../../../../../Tools/administracion-local/ayuda-perfiles.html) incorpora `guia-integridad` y `guia-orden-escritura`, enlazadas desde el índice. Antecedentes: [tablas del ejemplo](../SCRUM-PENDIENTE-tablas-ejemplo-administracion/README.md), [guía de relaciones](../SCRUM-PENDIENTE-guia-relaciones-rbac/README.md) y [prevalidación separada](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md). Se conservan evidencias históricas y el alcance de cada incremento.

## Correspondencia con la base consultada

Lectura autorizada de metadatos de la conexión ya configurada, 03/12/2026, usando el proveedor existente. Solo SELECT de information_schema.KEY_COLUMN_USAGE y REFERENTIAL_CONSTRAINTS; sin registros de negocio, DML/DDL o scripts del paquete. La evidencia conserva nombres de tablas/columnas/restricciones, sin servidor/base/credenciales/usuarios. No certifica otros destinos ni cambios de esquema posteriores.

Resultado: siete tablas, diez columnas de PK y catorce FK físicas, todas con RESTRICT al borrar/actualizar claves referenciadas. El SVG inline muestra siete entidades y seis relaciones funcionales con flecha FK→PK. Las ocho FK de auditoría se incluyen en tabla separada para evitar cruces ilegibles. PK compuestas en usuario–perfil, perfil–permiso y menú–permiso. Creador/asignador/revocador se diferencia del destinatario.

IdPadre no tiene FK física en la base consultada: se representa con línea discontinua hacia IdMenuPrincipal de la misma tabla. La aplicación valida jerarquía/ciclos; el dibujo no declara una restricción inexistente. Las FK no certifican permisos/estados activos. Los límites del filtro de menú se conservan en la política, sin declarar corrección.

## Orden de escritura contrastado

Obtener-RegistrosPlan en Tools/administracion-local/src/PaquetesSql.ps1 compone registros en este orden; Crear-SqlEnsayoRbac los recorre omitiendo conservar:

1. adm_permiso.
2. adm_perfil, si se declararon perfiles nuevos faltantes.
3. ra_menu_principal, con padres antes que hijos por Ordenar-NodosDespliegueRbac.
4. adm_menu_permiso.
5. adm_perfil_permiso, si se declararon perfiles.
6. adm_usuario_perfil, solo asignación de prueba solicitada y habilitada.
7. ra_menu_principal.Orden, solo reordenamientos expresos.

El segundo registro condicional de adm_usuario_perfil en la fuente corresponde a conservar una relación previa, no otra etapa DML. Usuarios/responsable y padres externos deben existir; el asistente no inserta remit_dest_interno. Sin perfiles, recorrido mínimo permisos→nodos→vínculos de menú, omitiendo registros equivalentes.

00 inicia transacción y valida; 02 exige mismo contexto de plan/conexión, ejecuta intención, limpia variables y termina en ROLLBACK de ensayo. Aplicación DBA revisada con COMMIT requiere repetir 00+02 completos en la misma conexión y detenerse ante error. 03 consulta después. No se promete atomicidad si el cliente ignora errores/confirmaciones ni exclusión de toda escritura concurrente.

## Alcance e inventario

Fuentes editadas DocuArchiCore: Tools/administracion-local/ayuda-perfiles.html (SVG inline accesible, leyenda/tablas/flujo/CSS para móvil/print) y README. Sin funciones/clases/métodos/contratos nuevos o modificados. Contexto: PaquetesSql, DesplieguesRbac, ConsultasRbac y DDL base Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql. El DDL es referencia histórica; el dibujo físico se contrasta con los metadatos realmente leídos, sin inferir tipos/constraints de otros destinos.

Inventario de vistas: diagrama-integridad-rbac (SVG, siete g[data-entidad], seis path.er-fk y un path.er-logica), tabla integridad-fk-auditoria (cinco filas que representan ocho FK), lista orden-escritura-rbac (siete etapas). No se añaden recursos de servidor ni dependencias/CDN. SVG inline conserva apertura file/offline y CSP existente; tablas textuales ofrecen alternativa. En móvil el diagrama desplaza dentro de una región con tabindex/teclado, sin desbordamiento de página; en impresión se ajusta al ancho.

ERR-01..08 no aplican: documentación/visualización estática, sin contrato/manejo de errores API. LEG C# no aplica, sin métodos productivos C# tocados. Revisión documental manual de contenido/diagramas/orden/metadata y hashes; sin adopción/certificación Roslyn/DOC política v1. Las dos vistas agregadas corresponden a lo solicitado; no hay flujo técnico nuevo de implementación que exija otras vistas canónicas. La lectura temporal PS no es código productivo.

## Verificación

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/leer-integridad-rbac.ps1`: metadata real por SELECT, resultado sanitizado y recursos liberados. No cambios de estructura, datos o configuración privada.

`node .tmp/verificar-integridad-orden.mjs`: revisión documental temporal, sin suite permanente nueva. Compara siete entidades/columnas PK, seis flechas funcionales más ocho FK de auditoría contra metadata; confirma IdPadre lógico y RESTRICT. Compara siete etapas con orden real de registros en fuente, colapsando repetición condicional consecutiva de asignación. Verifica enlace HTTP desde formulario, file offline, móvil320, desplazamiento con teclado, oscuro, impresión y cero errores JS. No ejecuta scripts SQL ni prueba DML en DB.

`node Tools/administracion-local/tests/ayuda-perfiles-navegador.mjs`: seis regresiones actuales con snapshot sintético, sin DB real ni SQL aplicado. Las capturas se inspeccionan visualmente; código/metadata/reportes con hashes en [revisión local](evidencias/revision-local.json). [Metadatos reales](evidencias/metadatos-integridad-real.json) y [verificación del diagrama/orden](evidencias/verificacion-diagrama-orden.json).

Sin backend, C#, nuevos esquemas, APIs, CI, commits, merge o publicación. Se documenta integridad observada, no se crea ni repara ninguna FK.

## Context

Se implementa la prioridad confirmada en Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/03-Alcance-Menus-Y-Asignacion.md: menús/opciones reutilizables y asignación opcional exclusivamente de prueba. La API productiva BE-04 se ejecutará después con su propio ticket. Este diseño sustituye el formato inicial rígido de un menú y un perfil; los análisis previos se conservan como antecedentes y no como alcance adicional obligatorio.

## Goals / Non-Goals

Entregar un catálogo portable, motor por datos, preparación contra destino y SQL revisable, dentro de Tools/administracion-local, excluido de build/publish de la API. No implementar BE-04, un servicio central, escritura SQL por HTTP, un historial de despliegues en DB ni un reconciliador de versiones que sobrescriba cambios locales. La primera versión crea o reutiliza equivalentes y bloquea discrepancias: módulo.version identifica contenido, no promete actualizar instalaciones automáticamente.

## Decisions

### D-01 — Catálogo de menús por datos

Plantilla -> validación/normalización -> destino y auditoría -> plan con diff -> SQL e informe -> ejecución externa DBA -> verificación. Autoría y exportación de plantilla no requieren DB ni personas. OCR será un archivo de catálogo servido por ruta fija, no una rama nueva de negocio en el motor. Los cuatro recorridos previos pueden conservarse como herramienta de prueba/consulta, con asignación restringida por servidor.

### D-02 — Contrato v1 extensible y cerrado

Raíz JSON: version=1, modulo={codigo,version,nombre}, menus, permisos, perfiles, enlacesMenu, ordenExistente. Todos obligatorios; las colecciones pueden estar vacías salvo menus. modulo.version tiene formato X.Y.Z, código de módulo estable y nombre. Límites operativos configurados en contrato: 1..100 menús, 0..100 permisos, 0..20 perfiles, 0..200 enlaces, 0..100 órdenes; cuerpo HTTP completo máximo 64 KiB y profundidad 12. Límites son de protección, no presuponen dos nodos OCR ni un único perfil. Publicar JSON Schema offline y exigir además validación de negocio/duplicados, sin descargar referencias externas.

Menú: valueNode, padreValueNode, nombre, tipo, ruta, icono, orden, tooltip, valueCard. Los veinte campos físicos restantes derivan del constructor común; no son SQL libre. Permiso: {modo:requerir,codigo} o {modo:definir,codigo,nombre,descripcion,modulo}. Perfil: {modo:requerir,codigo,permisos:[códigos]} o {modo:definir,codigo,nombre,descripcion,permisos:[códigos]}. Enlace: {valueNode,permisoCodigo}; orden: {valueNode,orden}. Un perfil requerir con permisos vacíos solo exige existencia y no cambia relaciones; definir puede crear un perfil vacío. perfiles=[] permite preparar únicamente navegación/permisos, sin DML sobre perfiles ni usuarios. Referencias del catálogo por código, orden canónico ordinal, SHA256 de definición. Identidades, reservas, conexión, DSN, fechas y snapshot no se transportan. Rechazar campos desconocidos, claves JSON duplicadas incluso por mayúsculas, códigos/relaciones duplicados, ciclos y rutas ambiguas.

### D-03 — Destino y asignación opcional de prueba

POST /local/despliegues/planes recibe exactamente {connectionId,plantilla,operadorGestionId,motivo,asignacion,reservas}. asignacion=null por defecto; si existe: {perfilCodigo,usuarioGestionId,reactivar}. Reservas=[{valueNode,id,referencia}]. Responsable y motivo obligatorios al preparar SQL, no al autorar. Solo actores resueltos en destino. No inventar usuario 0 ni hacer un SELECT por null.

purpose de conexión=test/deployment, ausencia=deployment. Test requiere además host loopback y aislamiento dedicado. Solo test admite asignación; rechazar fuera de test en crear y exportar, incluidas rutas históricas. UI deriva capacidad de conexión, sin pregunta de ambiente ni bandera autorizante en HTTP. No modificar las conexiones privadas del usuario para autohabilitarse. Una configuración local root no implica propósito test.

### D-04 — Equivalencia e impacto

definir crea ausente o reutiliza exactamente equivalente activo; requerir exige existente activo y preserva metadata. No reactivar permisos/perfiles/relaciones inactivos. Perfil definido con permisos activos adicionales es conflicto; perfil requerido muestra extras y exige revisión explícita. Contar todos los miembros activos impactados, muestra máximo 200; también sin destinatario. Con varios perfiles mostrar impacto por perfil y unión de usuarios. No conceder autorización de APIs al crear navegación.

Raíz ADM-PR-00, permiso ADM_MENU_VER y asociación base son prerrequisito, no se inventan. Árbol base existente: Contexto Histórico, Terceros/Índice de homonimia; catálogo OCR agrega Procesamiento documental/OCR y declara órdenes. Cada menú propuesto debe llegar a raíz administrativa, sin ciclos, padres pantalla ni códigos/rutas duplicados. Conservar esquema/charset y textos, sin truncado silencioso.

IDs de menú nuevos requieren reservas DBA por destino; ausencia deja borrador no exportable, nunca MAX+1. Existente equivalente reutiliza ID real y rechaza reserva innecesaria. No se introduce un asignador global sin inventario de escritores legacy. Las reservas son parte del plan, no del catálogo.

### D-05 — Núcleo y proyecciones compartidas

ConfiguracionRbac.ps1 contiene constructores/validadores comunes extraídos de PlanRbac; PlantillasRbac.ps1 valida y normaliza; DesplieguesRbac.ps1 construye modelo general. modelo.profiles admite cero o varios perfiles, assignment/user null explícitos. Reutilizar PaquetesSql/InformesHtml/Obtener-PlanPublico soportando ambos modelos. Árbol público aplica orderChanges antes de mostrar. Mantener nombres españoles y ayuda útil; no hay C# nuevo ni código en repos hermanos.

### D-06 — Plan y paquete de destino

Sesión, revisión, TTL 15 min, fingerprint de solicitud normalizada y snapshot real. Releer actores/catálogos antes de exportar y devolver 409 ante diferencias. Conservar guards de DB/versión/esquema/filas, publicación atómica y cuatro archivos actuales, ensayo con ROLLBACK, replay y descargas privadas. Informes/manifiesto añaden hash/módulo/alcance y asignación no-solicitada. No se ejecuta SQL desde el asistente. Por prudencia esta entrega conserva snapshot completo y tope de 20.000 filas: se documenta como límite operativo, no se promete escalabilidad ilimitada. Selección de hasta 1.000 destinos configurados; cada plan es independiente y no hay transacción entre destinos.

### D-07 — HTTP y UI

Rutas nuevas: POST /local/plantillas/validaciones {plantilla} ->200 {plantillaNormalizada,plantillaHash,advertencias}; POST /local/despliegues/planes ->201 plan público. GET /local/catalogo/administracion-ocr sirve solo el JSON incluido; GET /plantillas.js sirve solo el módulo UI fijo. No rutas/path/SQL elegidos por HTTP. Mantener sesión, CSRF, host/origen loopback, tamaño, errores y logs existentes. Las descargas JSON se hacen en navegador tras validación, y se revalidan al importar/preparar. Validar duplicados antes de ConvertFrom-Json tanto en HTTP como en archivo importado enviado como texto acotado.

Entrada principal Plantillas reutilizables: catálogo OCR, constructor visual de nodo personalizado acumulable e importación/exportación JSON; colección de perfiles opcional mediante definición avanzada validada. Conservar estilo terminal/ayudas, revisión y archivos existentes, teclado y 320 px. Catálogo puede descargarse sin conexiones disponibles; preparación de destino exige conexión y responsable. Cambio local queda como herramienta adicional de prueba/consulta, asignación bloqueada por servidor fuera de test.

### D-08 — Pruebas y documentación

Aplicar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md ERR-01..08 a rutas locales: causas, sanitización antes de truncar, correlación HTTP/logs, Production y compatibilidad real. Cada ERR requiere código/prueba/resultado vigente en architecture-review.json, no solo OpenSpec. Pruebas de componentes, dos bases Docker con IDs diferentes, ambos alcances de asignación, reservas, equivalencias, perfil compartido, stale snapshot y navegador. Reutilizar regresión previa adaptando fixtures a propósito test explícito; no escribir en bases reales.

Documentación propia en Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/, manual, contrato por endpoint, inventario de firmas reales, diagramas, casos y evidencias; enlazar documentación original sin mezclar evidencias. DOC revisión manual PS/HTML/JS, sin certificación Roslyn ficticia. LEG C# no aplicable; revisar nombres/ayuda/semántica de PS/JS. No cambios a CI ni publicación/merge por esta implementación.

## Risks / Trade-offs

Snapshot completo puede bloquear exportación por actividad ajena; conservar seguridad y regenerar plan. ID reservado es responsabilidad DBA y limita automatización; no sustituirlo por una heurística. El catálogo versión 1 no aplica upgrades de campos existentes: bloquea discrepancias. APIs productivas y evolución de historial/asignador pertenecen a tickets posteriores. Esta entrega completa menús portables sin introducir esas dependencias.

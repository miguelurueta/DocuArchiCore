# Cambios técnicos por repositorio — SCRUM-508

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | DTOs/Account/Preferencias/Sidebar | DTO/convertidor | Binding JSON estricto y respuesta pública | Tres campos exactos | Par/revisión/UTC | Aditivo |
| MiApp.Models | Models/Account/Preferencias/Sidebar | Modelos internos | Identidad mínima y estado transaccional | Consulta acreditada | Preferencia/resultado interno | Aditivo |
| MiApp.Repository | Repositorio/Account/Preferencias/Sidebar | Repository | Vínculo directo y persistencia con revisión | Propietario/alias servidor | Fila confirmada o rechazo | Tabla nueva |
| MiApp.Services | Service/Account/Preferencias/Sidebar y Service/Mapping | Service/caso de uso | Propietario, catálogos, errores y mapping | Principal/solicitud | AppResponses | Aditivo |
| DocuArchi.Api | Controllers e Infrastructure/Account/Preferencias/Sidebar | Controller, frontera y DI | GET/PUT, binding, autorización y Swagger | HTTP/JWT | JSON/estado/no-store | Dos operaciones |
| DocuArchiCore | Docs/Account/Preferencias/Sidebar y openspec/changes | Coordinación | SQL, documentación y revisión integrada | Fuentes/evidencias | Unidad verificable | SCRUM-508 |


DTOs incorpora solicitud con JsonConverter propio y respuesta de cuatro nombres JSON explícitos. Models separa identidad mínima, fila y resultado interno. Services acredita al propietario, valida 36 combinaciones y traduce resultados con AutoMapper y catálogo de errores cerrado. Repository reutiliza DbConnectionFactoryImpl, IDapperCrudEngine, QueryOptions e IDapperCrudTransactionalEngine.

PUT abre una conexión y transacción ReadCommitted. Bloquea remit_dest_interno con FOR UPDATE, revalida empresa/estado/vigencia, lee preferencia, compara revisión antes del contenido, escribe el par y relee valores/fechas antes del commit. El bloqueo del padre cubre también primera creación sin fila hija. No hay reintentos ciegos ni sustitución del contexto desde query/body. Deadlock y timeout técnicos no equivalen a un conflicto funcional de revisión.

Una fila por usuario_gestion_id INT UNSIGNED, con PK/FK RESTRICT y códigos ascii_bin. La revisión positiva y catálogos se validan en aplicación; no se depende de CHECK de MySQL 5.1. Las fechas DATETIME son UTC generado en backend y truncado a segundos; dos cambios pueden compartir fecha y siempre se ordenan por revisión. La operación sin cambios preserva ambas fechas.

Instalación y reversión: [SQL versionado](Sql/001-crear-preferencia-sidebar.sql) y [procedimiento](Sql/README.md). El script no se ejecuta al arrancar. Revertir aplicación conserva tabla y filas. No hay DROP ni borrado de preferencias durante consulta, renovación o cierre de sesión. No existe un endpoint logout nuevo en esta capacidad; las pruebas cierran cliente/sesión y reconstruyen host sobre la misma persistencia.

API conserva [ApiController]/[Authorize], agrega filtro exclusivo para transporte y decora el descriptor efectivo previo de autorización. Program.cs solo añade AgregarPreferenciasUsuarioSidebar. Los filtros Swagger se registran desde la extensión y describen Cuenta.Preferencias en v1 y cross-cutting, conservando selección y esquemas históricos.

Observabilidad: cada error registra requestId, stage, operation, errorCode, metaStatus, durationMs y propietario cuando fue acreditado. Solo se publican clasificaciones y textos permitidos, sin ex.Message o SQL. Resultados fallidos conservan Cause en memoria; rollback y liberación conservan fallos secundarios y el estado de confirmación. Production mantiene el diagnóstico seguro en meta.Metadata.

Fixtures MySQL 5.1 acreditados con autorización explícita y limpieza confirmada. Entrega development y reconstrucción candidata aprobadas. Límites: pendientes entrega final, siete SHA integrados, reconstrucción remota final, publicación y cierre. Las referencias DLL del contrato documental son locales y deben regenerarse en el checkout que publique.

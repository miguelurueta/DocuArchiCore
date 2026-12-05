# Perfiles independientes y mantenimiento de permisos

Extensión del asistente existente, implementada dentro de `Tools/administracion-local/`. Misma ventana, iniciador, listener, sesión, conexiones, revisión, paquetes y verificación. [Tareas 9–12 del OpenSpec](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). No agrega una aplicación ni modifica DocuArchi.Api/React.

En **Área de trabajo → Perfiles y permisos**, consultar el destino y elegir crear perfil o mantener uno existente. Crear admite cero permisos. Cada permiso del catálogo puede conservarse, agregarse, quitarse o reactivarse según su estado; no se crean permisos nuevos, menús o asignaciones de usuarios. Se revisan miembros compartidos, concesiones por otros perfiles y confirmaciones antes de generar SQL.

**Dependencia operativa:** los cambios reales de relación requieren `adm_rbac_evento` compatible. El [DDL propuesto existente](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/Sql/02-auditoria-permisos-perfil.sql) se revisa y provisiona manualmente por el DBA. Este incremento no lo instala ni lo mezcla con transacciones DML. Si falta/incompatible, se puede consultar/revisar pero el mantenimiento no se exporta. Un perfil vacío solo necesita su auditoría de creación. Las APIs productivas BE-04 permanecen pendientes en su alcance independiente.

| Documento | Contenido |
|---|---|
| [Contratos](05-Contratos-Locales.md) | Dos operaciones HTTP integradas y garantías de SQL/auditoría |
| [Inventario y revisión](04-Funciones.md) | Miembros PS/JS nuevos/modificados y semántica contrastada |
| [Casos y diagramas](02-Casos-Y-Diagramas.md) | Casos, cuatro vistas y secuencia de cada ruta |
| [Pruebas y límites](05-Pruebas.md) | Comandos, alcance y límites de evidencia |
| [Aceptación Docker/HTTP/navegador](evidencias/aceptacion-perfiles.json) | Datos reales de dos bases sintéticas con cuenta SELECT separada |
| [Componentes](evidencias/componentes-perfiles.json) | Transiciones, impacto y propagación de causa |
| [Errores HTTP Production](evidencias/errores-http-production.json) | Causas controladas en harness, respuestas y logs |
| [Revisión local vigente](evidencias/revision-local.json) | Fuentes, documentos y resultados ligados a SHA256 |

Antecedentes: [asistente original](../SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md), [plantillas](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md), [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md) y [prevalidación separada](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md). Sus evidencias conservan su significado histórico; no certifican este código nuevo.

Los archivos siguen siendo privados del operador. Ejecutar 00 y 02 del mismo paquete en la misma conexión, cliente con parada al primer error y ROLLBACK por defecto. Aplicar solo una copia revisada con COMMIT final repitiendo ambos pasos; verificar desde otra conexión. La marca/snapshot no es autenticación de producto ni locking contra otro DBA; mantener una ventana sin cambios administrativos concurrentes.

Las pruebas no modifican bases de aplicación ni acreditan MySQL 5.1, login de producto o pantalla/API OCR. Los JWT emitidos no se invalidan automáticamente. La tabla nueva es una dependencia propuesta, no una tabla instalada verificada en el destino del usuario. Sin C#, cambios de CI, commits ni despliegues.

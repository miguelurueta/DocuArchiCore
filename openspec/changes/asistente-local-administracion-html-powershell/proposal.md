## Why

Configurar perfiles, permisos, asignaciones y nuevos nodos administrativos exige
conocer varias tablas y revisar SQL manualmente. La exploración y el prototipo
ya muestran el recorrido; falta una herramienta local que consulte el estado
real, explique el cambio y prepare un paquete revisable sin exigir React ni Node
al operador ni ejecutar modificaciones en la base.

## What Changes

Ampliación aprobada el 4 de diciembre de 2026: extender la misma aplicación de `Tools/administracion-local/` con Perfiles y permisos. Crear perfiles sin menús, seleccionar permisos ADM existentes y agregar, retirar o reactivar relaciones explícitas. Reutilizar sesión, conexiones, planes, revisión, SQL e informes; no crear otra aplicación ni implementar BE-04 productivo. Los cambios de relación requieren auditoría persistente compatible provisionada manualmente; no se ejecutan escrituras desde el asistente. Alcance detallado: `specs/admin-assistant-independent-profiles/spec.md` y tareas 9–12.

- Crear `Tools/administracion-local/` con una interfaz HTML/CSS/JavaScript puro y
  un iniciador PowerShell que sirva exclusivamente en loopback.
- Mantener la herramienta fuera de la compilación y publicación de la API:
  sin ProjectReference, registro en la solución, DI ni dependencia de bin/obj
  productivos; excluir su carpeta de los elementos MSBuild del proyecto raíz.
- Seleccionar conexiones preconfiguradas; mostrar servidor/base autorizados y
  resolver usuarios, perfiles, permisos y catálogo mediante consultas fijas de
  solo lectura. Las credenciales permanecen fuera del navegador y del repositorio.
- Guiar cuatro recorridos: menú/perfil/asignación OCR, nuevo nodo administrativo
  personalizado, asignación de un perfil existente y verificación sin cambios.
- Planificar relaciones y detectar duplicados, diferencias, revocaciones e impacto
  sobre perfiles compartidos. Ofrecer perfil nuevo o reutilización explícita.
- Generar SQL completo de ensayo con `ROLLBACK` y aplicación definitiva con `COMMIT`, consultas de verificación,
  manifiesto y reporte HTML autónomo; el DBA revisa y ejecuta manualmente.
- Contratar y probar los endpoints HTTP locales con diagnóstico sanitizado y
  correlación conforme a ERR-01..08, aunque no sean APIs del producto desplegado.
- Conservar el SQL base y la evidencia histórica; documentar la implementación
  nueva en su propia carpeta SCRUM, todavía sin número asignado.

## Capabilities

### New Capabilities

- `admin-assistant-independent-profiles`: extensión integrada para perfiles sin menús y mantenimiento explícito/auditado de permisos existentes.
- `admin-assistant-profile-permission-browser`: extensión UX aprobada sobre perfiles: catálogo por páginas SQL, vistas por estado, filtros y acciones por lote hasta100 con pendientes/deshacer; tareas13 y D-11.
- `admin-assistant-sql-execution-modes`: dos alternativas SQL sin edición manual, seis archivos y transporte aditivo con validación/auditoría existentes; tareas15 y D-13.
- `admin-assistant-profile-picker`: selector consultado de candidatos para definir/reutilizar perfiles en plantillas, con búsqueda/copia de textos y equivalencia revalidada en destino; tareas16 y D-14.

- `admin-assistant-local-runtime`: inicio local, dependencias, sesión del operador,
  límites HTTP y diagnóstico observable.
- `admin-assistant-rbac-planning`: lecturas permitidas, validación del esquema,
  identidad y planificación coherente del menú y sus relaciones RBAC.
- `admin-assistant-sql-packages`: generación y verificación de paquetes SQL/HTML
  ligados al estado consultado, con aplicación exclusivamente manual.
- `admin-assistant-html-workflow`: asistente íntegramente web, árbol, formularios,
  revisión y seguimiento posterior a la aplicación del DBA.

### Modified Capabilities

Ninguna. No se cambian requisitos ni contratos del menú, login o APIs storage.

## Impact

- **Repositorio afectado:** DocuArchiCore, exclusivamente tooling local, sus
  pruebas y documentación, más exclusión acotada en `DocuArchiCore.csproj` para
  evitar inclusión por globs del SDK Web. No code changes in executor repositories.
- **Repositorios de contexto, sin edición:** MiApp.Repository, MiApp.Services,
  MiApp.Models, DocuArchi.Api y el checkout React inspeccionado. No hay cambio
  multirrepositorio ni hace falta regenerar su contexto por estas lecturas.
- **Dependencias:** PowerShell del operador y proveedor MySQL compatible ya
  provisionado. El repositorio utiliza `MySql.Data`; no se presupone
  `MySqlConnector`, PowerShell 7, un SDK .NET o descargas automáticas.
- **Exclusiones:** no CRUD RBAC remoto, no ejecución de DDL/DML desde la herramienta,
  no creación de usuarios, no cambios de permisos legacy, no invalidación de JWT,
  no implementación de pantallas React y no cambios de CI.
- **Trazabilidad:** antecedentes SCRUM-361/362/363/364 y SCRUM-453 son referencias,
  no identificadores del trabajo nuevo. Documentación prevista:
  `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/`;
  sustituir PENDIENTE cuando exista un SCRUM real sin inventarlo ni modificar Jira.
- **Normas:** `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`,
  `REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` y `REGLA-LEGIBILIDAD-METODOS.md`.
  `openspec/context/OPSXJ_BACKEND_RULES.md` es contexto de las APIs de producto;
  este cambio no altera controllers, DI ni repositorios productivos.

## Correccion aprobada: SQL autonomo — D-16

El5-dic-2026 el usuario solicita corregir el encadenamiento de todas las salidas SQL. Se agrega `admin-assistant-autonomous-sql`: archivos independientes, configuracion de personas por archivo, transaccion/revalidacion dentro de02, diagnostico00 cerrado y comprobaciones identificables, sin UNION de todas las columnas ni IF global. Sustituye el protocolo previo para paquetes nuevos, conserva contratos HTTP y no ejecuta SQL en bases reales. Evidencia/documentacion propias en SCRUM-PENDIENTE-sql-autonomo.

## Correccion D-17: tamano del SQL

Se compactan comprobaciones de esquema por tabla y acumulacion de fallos sin quitar guardas ni autonomia. Se agrega admin-assistant-compact-sql (RQ-49..51, tareas19), con evidencia propia SCRUM-PENDIENTE-sql-compacto. No cambia API/DDL/CI ni se aplica DML en bases reales.

## D-18: collations y comprobaciones completas

Se corrige1270 del cliente5.1 y la habilitacion incorrecta si se continua tras error de validacion: operandos binarios antes de concatenar y conteo de comprobaciones completadas. RQ-52..54/tareas20; evidencia propia SCRUM-PENDIENTE-sql-collations. Solo SET/SELECT en base real; DML en Docker. Sin contrato HTTP/C#/CI nuevos.

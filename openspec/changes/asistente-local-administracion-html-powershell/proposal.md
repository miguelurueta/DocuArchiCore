## Why

Configurar perfiles, permisos, asignaciones y nuevos nodos administrativos exige
conocer varias tablas y revisar SQL manualmente. La exploración y el prototipo
ya muestran el recorrido; falta una herramienta local que consulte el estado
real, explique el cambio y prepare un paquete revisable sin exigir React ni Node
al operador ni ejecutar modificaciones en la base.

## What Changes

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
- Generar SQL completo de ensayo con `ROLLBACK`, consultas de verificación,
  manifiesto y reporte HTML autónomo; el DBA revisa y ejecuta manualmente.
- Contratar y probar los endpoints HTTP locales con diagnóstico sanitizado y
  correlación conforme a ERR-01..08, aunque no sean APIs del producto desplegado.
- Conservar el SQL base y la evidencia histórica; documentar la implementación
  nueva en su propia carpeta SCRUM, todavía sin número asignado.

## Capabilities

### New Capabilities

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

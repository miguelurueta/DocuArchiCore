# Pruebas y límites

Comandos ejecutables desde el repositorio:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/perfiles-componentes.ps1
node Tools/administracion-local/tests/perfiles-aceptacion.mjs
node Tools/administracion-local/tests/errores-perfiles-http.mjs
```

Componentes: perfil vacío, retiro/reactivación, conservación, expectativa, ausencia, falta de auditoría, reservados/inactivos, duplicados, impacto251/muestra200, alcance relevante y causa primaria con fallo secundario de cierre. Datos sintéticos, sin DB.

Aceptación integrada: PowerShell5.1, MySql.Data aprobado por hash/versión, HttpListener y dos bases Docker MySQL5.7 con IDs diferentes. Cuenta SELECT para la aplicación y conexión DBA externa para ejecutar paquetes. Comprueba perfil vacío, falta/incompatibilidad de auditoría, catálogo de más de200, retiro con retención por otro perfil, correlación evento/HTTP, replay/paquete antiguo/planes concurrentes, referencias locales de dos destinos, stale snapshot/actividad ajena, rollback por fallo de evento, errores y navegador integrado con paquete/cambios/confirmaciones/320px. No copia credenciales de la aplicación; el contenedor propio se elimina al finalizar.

Errores HTTP: dos rutas nuevas y cuatro causas por ruta (conocida, desconocida extensa/sensible, resultado fallido sin excepción y fallo secundario), inyectadas solo en harness QA. HTTP real en Production comprueba envelope, causa controlada o desconocida sin inventarla, sanitización previa a cualquier exposición, requestId header/cuerpo/log y conteo de secundarios. Se complementa con validaciones/lecturas/SQL reales del fixture. No se interpreta una simulación de proveedor como un incidente de producción resuelto.

Regresiones: definición coherente10, perfil opcional8, ayuda6, selector de ubicación10, bloqueo SQL8 y errores portables8. Se verifica también sintaxis PS/JS y exclusión SDK con `ComputeFilesToPublish`/NoBuild, sin compilar o desplegar la API. El helper SDK acepta ASISTENTE_QA_EVIDENCIA solo como ubicación de reporte QA; no cambia el producto.

Evidencia actual y hashes de código/pruebas/documentos se registran en revision-local.json y architecture-review.json. Revisar reportes, no solo esta lista. Sin bases reales, MySQL5.1 ejecutado, login/API de negocio o E2E de pantallas React. Auditoría del destino del usuario queda a cargo del DBA y no fue instalada por estas pruebas. No CI ni publicación.

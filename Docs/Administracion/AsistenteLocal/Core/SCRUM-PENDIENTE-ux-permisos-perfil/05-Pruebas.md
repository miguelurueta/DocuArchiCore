# Verificación del incremento UX

```powershell
node Tools/administracion-local/tests/permisos-ux-aceptacion.mjs
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/catalogo-perfil-componentes.ps1 -Salida Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil/evidencias/componentes-catalogo.json
$env:ASISTENTE_QA_UX_PERMISOS='1'
$env:ASISTENTE_QA_EVIDENCIA=Join-Path (Get-Location) 'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil/evidencias'
node Tools/administracion-local/tests/errores-perfiles-http.mjs
```

Aceptación reutiliza la suite previa y agrega casos de SQL paginado, conteos/módulos/estados, búsqueda con acentos/caracteres literales, contrato cerrado/compatibilidad,100/101, tabla/vistas, checkbox sin mutación, acciones por página, conservación de Map, pendientes/deshacer, cancelación de descarte, revisión/reactivación/paquete, límite local atómico, teclado, sticky y320px. Bases MySQL5.7 Docker propias, cuenta SELECT distinta de DBA, proveedor real aprobado, PowerShell5.1/HttpListener/Chromium. No toca bases de aplicación.

Componentes usa la función real de catálogo con timeout primario y fallos secundarios de ambos cierres inyectados solo en QA; también valida antes de conectar. Errores Production observa tres rutas por cuatro escenarios (conocido, desconocido extenso/sensible, resultado fallido sin excepción y fallo secundario): contrato serializado, causa segura/null, sanitización, RequestId header/cuerpo/log y metadatos seguros. No sustituye lecturas/SQL reales del fixture ni acredita incidentes productivos.

Regresión adicional: ayuda de perfiles y perfil opcional; teclado/manual; SDK NoBuild/ComputeFilesToPublish; sintaxis PowerShell/JavaScript y OpenSpec estricto. Los resultados vigentes y hashes exactos se conservan en evidencias/revision-local.json y architecture-review.json. Los reportes previos se preservan como históricos, sin afirmar que certifiquen esta versión.

DOC-01..08 orienta contraste manual de fuentes/inventario/casos/contrato y cinco diagramas (cuatro vistas y secuencia). No hay Roslyn aplicable a PS/JS/SQL ni C# nuevo: LEG no aplica. Las pruebas no acreditan MySQL5.1, JWT/login/React/OCR ni producción. El DBA mantiene la provisión de auditoría y una ventana sin cambios concurrentes. Sin CI/publicación/merge.

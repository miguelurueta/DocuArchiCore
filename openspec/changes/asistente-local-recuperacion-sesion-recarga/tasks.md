## 1. Corrección

- [x] 1.1 [M] Implementar recuperación cerrada por cookie/Origin y cookie aislada por puerto. Área: ServidorLocal.ps1. Origen: D-01/D-02, RQ-01/RQ-02. Verificación: bootstrap/replay, recuperación, rechazo de mezclas y aislamiento.
- [x] 1.2 [S] Recuperar y esperar sesión al recargar la UI. Área: asistente.html, plantillas.js. Origen: D-03, RQ-01/RQ-03. Verificación: F5 y descarga real sin fragmento ni Web Storage.

## 2. Verificación y entrega

- [x] 2.1 [M] Probar HTTP Production y navegador con dos instancias, cookies, expiración, CSRF y origen. Área: tests/recuperacion-sesion.mjs. Origen: D-04, RQ-01..03. Verificación: resultados reales sin DB y señuelos privados ausentes de logs.
- [x] 2.2 [M] Documentar contratos, diagramas, miembros y evidencia ERR vigente en carpeta propia. Área: Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-recuperacion-sesion-local/. Origen: D-04, RQ-03. Verificación: enlaces/hash, compatibilidad de causas HTTP y diagnóstico; LEG C# no aplicable explícito.
- [x] 2.3 [S] Iniciar versión corregida para el operador y comprobar recursos actualizados. Área: iniciador local. Origen: D-02/D-03, RQ-01. Verificación: instancia nueva abierta, sin modificar datos ni configuración de DB.

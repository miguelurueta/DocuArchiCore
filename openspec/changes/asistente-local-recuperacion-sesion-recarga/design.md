## Context

Incidente observado en grabación local del usuario, sin copiar fotogramas a evidencia versionada. Antecedente: ../asistente-local-plantillas-portables-rbac/. HTML elimina location.hash después del primer inicio; csrf/sesionLista viven en memoria del documento. La cookie HttpOnly y el estado de servidor permanecen hasta 30 minutos de inactividad. El nombre anterior compartido asistente_local permite que dos puertos del mismo host sobrescriban la cookie.

## Goals / Non-Goals

Recuperar una sesión activa al recargar, sin recrearla ni consumir otro secreto; evitar interferencia entre instancias. No restaurar formularios no guardados, persistir tokens en Web Storage, habilitar sesiones anónimas, extender vencimientos de sesiones ya expiradas ni cambiar asignaciones de usuarios.

## Decisions

### D-01 Recuperación cerrada

POST /local/session acepta exactamente uno de los cuerpos: {secretoInicio:string} para bootstrap, o {reanudar:true} para recuperación. Se rechazan mezclas, valores falsos/no booleanos y campos desconocidos. Ambas ramas requieren Origin/Host exactos y JSON acotado. La recuperación autentica la cookie mediante Obtener-SesionAsistente y devuelve el mismo csrfToken/expiresInSeconds existentes, sin rotar el token ni invalidar otras pestañas de la misma instancia. No requiere CSRF porque precisamente lo recupera, pero no se habilita desde otros orígenes ni sin cookie válida. Bootstrap conserva un uso/120s y su replay 401.

### D-02 Cookie por instancia

Obtener-NombreCookieSesionAsistente deriva asistente_local_<puerto> de Estado.origin autorizado. Lectura, alta y renovación usan el mismo nombre y HttpOnly/SameSite=Strict/Path=/, Max-Age=1800. No fallback a cookie compartida antigua. Reiniciar el servidor sigue exigiendo un enlace de arranque nuevo porque su estado está en memoria; no se persisten sesiones ni secretos.

### D-03 Inicialización del navegador

Con fragmento: bootstrap normal y eliminación inmediata del fragmento del historial. Sin fragmento: recuperar por cookie mediante POST {reanudar:true}. Compartir una promesa de inicialización y esperar su resultado al validar/descargar. Ante cookie ausente/vencida o proceso reiniciado, mostrar mensaje de reinicio del asistente; no simular conexión lista ni aceptar operación protegida. CSRF queda solo en memoria JS.

### D-04 Compatibilidad y evidencia

Mantener códigos, estados, message y envelope de las operaciones existentes. Las cookies se leen desde Set-Cookie, sin valor hardcodeado en consumidores. Aplicar ERR-01..08 a este cambio de frontera HTTP: causas controladas, no datos privados en errores/logs, correlación requestId y diagnóstico Production. Prueba real con dos servidores e instancias de navegador, sin MySQL: recargar, descargar, cookie/CSRF estables, tokens de otra instancia rechazados, Origin/CSRF/cookie incorrectos rechazados, expiración sin resurrección. Reusar ocho casos de causas de rutas de plantillas para compatibilidad de transporte.

LEG C# no aplicable; revisar nombres, ayuda y semántica PS/JS. DOC manual con contratos/diagramas/inventario de miembros afectados y hashes vigentes; sin declarar certificación Roslyn ni modificar evidencias históricas del asistente anterior.

## Risks / Trade-offs

Cambiar el nombre de cookie requiere arrancar una instancia nueva; una instancia antigua conserva su código en memoria. No migrar cookies entre procesos. La recuperación por Origin exacto mantiene el bloqueo a peticiones desde otros puertos, aunque sean del mismo sitio. El formulario vuelve a la definición inicial tras F5; esta corrección recupera autenticación, no cambios no guardados.

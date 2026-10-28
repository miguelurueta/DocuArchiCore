# Cambios técnicos documentados

Revisión documental de la implementación existente; no agrega endpoints ni cambia lógica. Fuentes y límites en [01-Resumen](01-Resumen.md), firmas y dependencias en [07-Inventario-Tecnico](07-Inventario-Tecnico.md).

Se corrigen claims emp/defaulalias, remitente por empresa, precedencia exacta de MapStatus, diferencias entre validación HTTP y de servicio, persistencia previa a publicación, actualización ENVIANDO, metadata de recuperación, propagación de cancelación y observabilidad realmente presente. Se sustituye un diagrama ajeno de instrumentos archivísticos y se establece un contrato explícito para siete archivos de diagramas.

La nueva prueba usa metadatos compilados, AST Roslyn y parser Mermaid. CI instala dependencias bloqueadas por package-lock y valida la documentación del head contra las dependencias reconstruidas. No se alteran registros DI, DTOs, SQL ni reglas del despacho.

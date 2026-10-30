# Consumidor React — SCRUM-485

Fuente de contexto: `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts`. El frontend conserva la construcción del request de Radicación y la selección del destinatario del trámite. No se añaden campos de usuario propietario, grupo, actividad ni alias autoritativos.

El backend mantiene el destinatario del request canónico y resuelve al propietario desde la autenticación. Cambiar de destinatario no debe cambiar al propietario inicial. El frontend sigue recibiendo AppResponses y sus errores; los campos diagnósticos son aditivos en las ramas nuevas y visibles en Network también en Production. No se promete un mensaje de Console ni un componente de visualización que no se haya implementado.

No se implementan cambios React en SCRUM-485. Las pruebas HTTP verifican serialización y estabilidad de las ramas intactas; no se presentan como pruebas de ejecución del navegador. El E2E real de alta debe registrar sus precondiciones y resultado por separado.

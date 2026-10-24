# Corrección del permiso de creación de sprint en jira-batch

Fecha: 2026-10-24. Corrección focal sin ticket de implementación asignado; carpeta propia provisional, sin inventar un SCRUM. Al asignarlo, conservar referencias históricas y trasladar/enlazar esta evidencia bajo su identificador.

Antecedente: [implementación de opsxj:jira-batch](../../../../../openspec/changes/archive/2026-10-23-opsxj-jira-batch/implementation.md). No modifica los prompts publicados ni crea una API ASP.NET.

## Problema y cambio

La planificación de un sprint nuevo consultaba MANAGE_SPRINTS en GET /rest/api/3/mypermissions. Jira devolvió HTTP 400 antes de publicar. La consulta real de GET /rest/api/3/permissions identificó MANAGE_SPRINTS_PERMISSION (Administrar sprints). El adaptador ahora consulta y comprueba esa clave; conserva rechazo cuando el permiso no está concedido y no omite autorización.

Archivos: Tools/jira-open/jira-batch-repository.cjs y Tools/jira-open/test-jira-batch.cjs. No cambia CLI, descripción, identidad de prompts, manejo de credenciales, journal ni contrato de errores de herramientas.

## Evidencia

Ejecutado localmente: node --test Tools/jira-open/test-jira-batch.cjs. Resultado: 38 pruebas, 38 aprobadas, cero fallos. La regresión verifica clave exacta de Jira Cloud, caso concedido, denegado y preflight de solo lectura.

Evidencia operativa: creado sprint futuro 1889 GESTION-RESPUESTA-CORE-BE y publicados SCRUM-473 a SCRUM-483 mediante plan/apply/verify; once verificaciones sin diferencias. Ver [inventario con planes, hashes y tickets](../../../GestionRespuesta/Respuestas/Core/Implementacion/Inventario-Jira-Backend-Core-20261024.md). Los archivos de journal locales se conservan para recuperación y actualización. No se atribuye a la suite simulada la evidencia del proveedor real.

No se requiere migración ni configuración adicional. Revertir el cambio de clave restablecería el error HTTP 400 para creación de sprints; no revierte tickets/sprints creados. Publicación con [skip ci] por instrucción del usuario, sin ejecutar workflows remotos.

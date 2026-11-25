# SCRUM-500: transporte del plan de validación

El run 45553558354 completó reconstrucción, build, suite OPSXJ, Node y documentación. El gate Linux no inició su shell: el plan completo codificado en una variable de entorno superó el límite por argumento de Linux (Argument list too long). No se atribuye PASS a ese run global.

El detector publica el JSON completo como artifact del mismo run. El gate descarga el archivo y exige su presencia; conserva el evaluador, identidad de unidad, SHA, digest, perfiles, resultados y comprobación remota existentes. No trunca rutas ni permite un merge sin evidencia compatible. El transporte del workflow reutilizable Windows conserva su contrato previo.

La regresión de test-validation-gate.ps1 ejecuta el gate nativo con un fixture mayor a 128 KiB y 1.500 rutas: acepta evidencia compatible, preserva todas las rutas y rechaza un digest alterado. La comprobación real de los pasos upload/download corresponde al siguiente run GitHub; no se atribuye a la prueba local.

Alcance: workflow coordinador y prueba del gate; sin C# de producción, cambios HTTP, almacenamiento o datos reales. LEG/ERR no aplican al ajuste de transporte. DOC: la documentación funcional de [SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/39-Preparacion-Integracion-De-Commits.md) conserva su evidencia por hashes; este documento identifica el incidente y los límites del ajuste de tooling, sin nuevos símbolos C# ni diagramas de módulo.

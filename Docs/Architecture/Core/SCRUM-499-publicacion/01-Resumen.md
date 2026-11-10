# SCRUM-499 — preparación documental de publicación

Complementa la [implementación de continuidad](../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/01-Resumen.md), sin cambiar comportamiento productivo, CI ni la clasificación de repositorios.

El gate documental solo resolvía repositorios de implementación, aunque el contrato de Preparación documenta DTOs existentes sin diff. `local-documentation.json.contextRepositories` permite declarar ese contexto explícitamente con nombre, motivo y commit SHA exacto. Debe coincidir con una única fila `traceability_only` de sync.md y con un checkout limpio en ese commit. Se rechazan omisión de declaración, SHA distinto, cambios locales, duplicados y motivo ausente. No se crean ramas, commits, PRs ni worktrees para el contexto.

Se conservan el inventario, diagramas y controles DOC del módulo: las fuentes de contexto se siguen inspeccionando y hasheando. LEG/ERR de producción mantienen su evidencia; este ajuste afecta PowerShell de tooling, sin métodos C# productivos nuevos. Los cambios API preexistentes se resguardan temporalmente antes del gate y se restauran al finalizar, para inspeccionar y publicar solo los commits de SCRUM-499.

Prueba focal: `node --test Tools/documentation-tests/test-local-gate.mjs`; Git y gate reales, runner Node simulado para comprobar fronteras. La validación real de la documentación del módulo y las pruebas de comportamiento conservan evidencia separada. No se certifica comportamiento del producto por el PASS de este test.

# Refinamiento de SCRUM-491

Se reemplaza el scaffolding ae28d0c1 por alcance contrastado con código: 12 decisiones, 12 requisitos, 29 escenarios y 47 tareas atómicas. La inspección estática comprende 18 fuentes; no se ejecutaron API, consultas SQL ni E2E.

Completadas únicamente 1.1/1.2/1.3/1.5: baseline, contrato de SCRUM-496, impacto/dependencias coherentes e inventario E2E. Las 43 tareas restantes incluyen implementación, pruebas, documentación y entrega. La validación de refinamiento no equivale a aprobación arquitectónica de implementación.

Models, Repository, Services y API requieren código; DTOs queda en trazabilidad. El estado y sync se contrastaron mediante funciones nativas de opsxj sin ejecutar publish ni rehacer el diseño. Secuencia aditiva Models → Repository → Services → API → Core. El PR coordinador existente es #774.

Evidencia del inventario y decisión de adopción: Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/Evidencias/inventario-e2e.json. Los 50 runners detectados para Radicación y los 12 candidatos relacionados no se ejecutaron ni certifican el resolvedor nuevo.

El inicio dejó workspace guard WARN, 655 advertencias y cero errores. Este refinamiento no elimina ni aprueba esas advertencias de baseline; las que afecten a la implementación deberán resolverse antes de publicación. La validación DOC de cierre queda pendiente de código/contratos/diagramas reales.

Preferencias conservadas: pruebas en MySQL local autorizado, sin Docker ni reparación de datos compartidos; publicación con -MeasurePublish cuando esté autorizada y existan gates vigentes. El incidente del PDF grande queda fuera de SCRUM-491.

Comandos/resultados y hashes: refinement-validation.json. No se crea architecture-review.json con PASS ficticio.

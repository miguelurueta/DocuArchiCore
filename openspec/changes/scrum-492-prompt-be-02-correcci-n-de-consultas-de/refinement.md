# Refinamiento de SCRUM-492

Estado: planificación contrastada con código; no se implementó producto ni se ejecutaron API, SQL, autenticación o E2E en esta etapa.

Se reemplazó el scaffolding del CLI por 12 decisiones, 12 requisitos propios, cinco modificaciones de requisitos canónicos de SCRUM-352/406 y 49 tareas atómicas: cuatro comprobaciones estáticas completas y 45 pendientes. Complejidad: 11 S, 38 M y ninguna L. Las modificaciones de specs corrigen la fuente documental y describen el casing real, sin reescribir la evidencia histórica.

La revisión focal estática registró 30 fuentes backend/tests/runners y tres React. Los cinco merges base de SCRUM-491 son ancestros del origin/main observado. Models/Repository/Services/API requieren código y Core concentra pruebas, E2E, documentación y coordinación; DTOs queda en trazabilidad. El grafo Models → Repository → Services → API → Core se contrastó con funciones nativas del CLI y se proyectó a sync.md, sin publicar implementación ni alterar Jira.

Los ocho runners candidatos del inventario no se ejecutaron. El descubrimiento de escenarios de Query/Detalle/SCRUM-406 repite rad_gestion y modalidad como dirección, por lo que el plan requiere corregir sus selectores y oráculos. La aceptación exige API completa Production, JWT real, base local autorizada, contraste SQL independiente y resultados revisables por operación, sin Docker ni escrituras sobre datos históricos. Un caso obligatorio no disponible impide declarar cierre completo. La exclusión E2E concedida para SCRUM-491 no aplica a SCRUM-492.

El límite público detalle/copiar de 60 y la capacidad interna de 120 se distinguen explícitamente: no se cambia contrato por inferencia ni se truncan identidades. La tarea 1.7 acredita longitudes reales y exige resolver cualquier discrepancia observada antes de implementar/aceptar. La compatibilidad previa del mapper React se identifica como trabajo FE-03; se conserva el JSON PascalCase del backend. La prueba desde copiar no certifica identidades especiales BE-04.

Antes de implementar: preparar checkouts y recibo development del baseline, levantar datos autorizados y capturar HTTP base; luego ejecutar las tareas en orden y renovar el checkpoint con la unidad implementada antes de E2E. No hay architecture-review con PASS anticipado. La aprobación ERR/LEG/DOC y la revisión ligada a commits reales permanecen pendientes.

Comandos/resultados/hashes y límites: refinement-validation.json y refinement-source-review.json. El guard inicial del CLI quedó WARN; no se borra ni aprueba su baseline por validar este plan. El PR coordinador es #776 y Jira continúa En revisión.

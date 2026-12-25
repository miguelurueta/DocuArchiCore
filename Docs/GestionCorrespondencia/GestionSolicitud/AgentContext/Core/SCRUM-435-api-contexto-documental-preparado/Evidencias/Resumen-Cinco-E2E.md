# Cinco E2E reales SCRUM-435

Corrida: scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6. API local Production, login normal y datos reales existentes de MySQL DocuArchi. Sin mocks, JWT sintético, DDL ni nueva extracción.

| Escenario | Resultado | Documentos | Fragmentos | Caracteres | Estado | Jobs nuevos |
|---|---|---|---|---|---|---|
| office | PASS | 1 | 1 | 2717 | ready | 0 |
| ocr-multipagina | PASS | 2 | 5 | 10906 | ready | 0 |
| multiarchivo | PASS | 2 | 4 | 1051 | partial | 0 |
| office-fallido | PASS | 1 | 0 | 0 | failed | 0 |
| resultado-ausente-excluido | PASS | 2 | 0 | 0 | partial | 0 |

El estado documental failed/partial no implica fallo de prueba: se contrasta el estado esperado con persistencia y HTTP. La lectura HTTP conserva las tablas observadas sin cambios. El frame del indexador existente sí actualiza sus proyecciones; las capturas antes/después se conservan por separado.

[Resultado original de la corrida](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/resultado.json) y [entradas/salidas HTTP reales](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/intercambios-http.json). [Detalle y tablas por caso](Resumen-Cinco-E2E.json). Las copias publicables ocultan texto documental; los originales íntegros están en la ruta privada indicada en el JSON.

Comprobación adicional empty aprobada por Workflow9/tarea1142: HTTP200,inventario completo y cero documentos. El403 previo por Radicación se conserva como intento distinto; no se ampliaron permisos.

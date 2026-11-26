# SCRUM-503 — Actualización del prompt frontend según lo implementado

Se actualizó [P-FE](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md) por instrucción del usuario. La [copia anterior y su hash](Refinamiento-Historico/2026-11-26-antes-actualizar-prompt-frontend/manifest.json) conservan la propuesta previa sin atribuirle implementación.

El prompt vigente consume el contrato SCRUM-503: cinco entradas directas, negociación ausente/1/2, payloads planos, contexto independiente de CanDelete, cinco resolutores y lectura de Consulta. Retira la exigencia anterior de matrices de capacidades, grupos/hijos avanzados, permisos/maestros nuevos del listado y módulos de firma/versiones/reemplazo completos hasta transporte como si el backend hubiera entregado esos contratos.

Se contrastaron las fuentes frontend actuales sin modificarlas: tipos, queryPlan y datasource del workbench. El queryPlan exige radicado antes de discriminar el origen y debe adaptarse a PR/DA/MIG; el datasource requiere despacho explícito para las entradas nuevas. El prompt identifica estos puntos, reutiliza clientes/puertos existentes y conserva handlers/guards actuales de eliminación y apertura.

Tipología mantiene el GET y PATCH estricto SCRUM-500 WF/RA, con adaptación de referencias, null explícito, no-op y reconciliación por contexto. Los destinos pendientes se identifican sin URLs, certificados, historial o éxito inventados. H03 continúa como dependencia propia del ejecutor PDF. Gestión de Respuesta Workflow no se presenta como soporte independiente de GESTION_CORRESPONDENCIA.

Los errores preservan HTTP, Code/UserMessage/requestId y diagnóstico seguro según ERR-01..08 en el consumidor. Se declara tipo frontend y se distingue esa responsabilidad de la propagación/sanitización backend ya probada. Las referencias de arquitectura C# son contexto de solo lectura; no añaden trabajo de backend o CI.

La verificación frontend exige pruebas focales del consumidor y E2E reales de navegador supervisadas, con datos/efectos acordados antes de mutar. Las 55 comprobaciones reales de listado/descriptores y las 158 pruebas aisladas del backend no se atribuyen a React ni autorizan ejecutar acciones sobre sus fixtures.

El comando interno `prompt-review` finalizó PASS, con cero bloqueantes y cero hallazgos mayores/menores, y una recomendación informativa de revisión manual. La revisión manual contrastó el contenido con contratos, código y límites de 025/029. Se verificaron enlaces locales y copia histórica; detalles/hashes en [033](Evidencias/033-actualizacion-prompt-frontend.json). Ese control textual no certifica implementación o E2E frontend.

No se modificaron React, C# productivo, API, permisos, datos o almacenamiento. Las evidencias nuevas pertenecen a SCRUM-503. Publicación/merge y las tareas FE se mantienen separados de esta actualización documental.

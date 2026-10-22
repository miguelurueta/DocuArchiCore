# SCRUM-429 — detalle completo de expediente

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

- [Resumen](01-Resumen.md)
- [Modelo De Requerimientos](02-Modelo-De-Requerimientos.md)
- [Cambios Tecnicos](03-Cambios-Tecnicos.md)
- [Funciones](04-Funciones.md)
- [Contratos Api](05-Contratos-Api.md)
- [Documento Tecnico Frontend](06-Documento-Tecnico-Frontend.md)
- [Pruebas](07-Pruebas.md)
- [Observabilidad](08-Observabilidad.md)
- [Riesgos Y Compatibilidad](09-Riesgos-Y-Compatibilidad.md)
- [Catalogo De Codigos De Error](10-Catalogo-De-Codigos-De-Error.md)

- [Casos De Uso](Diagramas/01-Casos-De-Uso.md)
- [Secuencia](Diagramas/02-Secuencia.md)
- [Estados](Diagramas/03-Estados.md)
- [Clases](Diagramas/04-Clases.md)

[Exploración histórica](evidencias/refinamiento/) · [Evidencias de ejecución](evidencias/implementacion/) · [Revisión arquitectónica](../../../../../openspec/changes/archive/2026-10-22-scrum-429-expediente-actualizar-detalle/architecture-review.json) (evidencia ejecutada; integración pendiente).

Documentos previos del componente: [Consulta SCRUM-394](../SCRUM-394-seleccion-consulta-expediente/01-Resumen.md) y [Edición SCRUM-402](../SCRUM-402-editar-expediente/05-Contratos-Api.md). Sus resultados históricos no se reescriben ni se presentan como pruebas de este cambio.

## Integración remota verificada

Repository #210, Services #321, API #248 y Core #723 están mergeados con CI aprobado. Core merge: fccf12a4bd7616b70a24b25a90c4c16053702727; workflow: 39807898872, success para HEAD 2f8e5d90ec984110c19e16a80a1c915c91ea638b. Evidencia: [ci-final.json](evidencias/implementacion/ci-final.json).

207 pruebas .NET, 12 escenarios E2E de lectura y regresión real SCRUM-427 (11 escenarios, 84 requests, nueve registros Docker) más SCRUM-394 aprobados. No se certifica navegador ni despliegue. Origen de negocio conservado.

Traspaso al archivo nativo preparado y verificado. Estado Jira al preparar este informe: En revisión. El cierre posterior requiere confirmación del PR de archivo y de Jira; este párrafo no anticipa su resultado.

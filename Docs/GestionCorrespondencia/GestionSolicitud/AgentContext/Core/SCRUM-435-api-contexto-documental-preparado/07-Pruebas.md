# Pruebas SCRUM-435

## Checkpoint previo a E2E

Regresión local real ejecutada:228 aprobadas,0 fallidas,1 omitida (guarda de integración MySQL genérica; no se declara aprobada). Incluye HTTP Production con TestServer y repositorios doblados, contrato, errores, lector preparado y persistencia. Estas pruebas no son la E2E sobre datos reales.

Resultado local: .tmp/scrum435-pruebas/scrum435-regresion-pre-e2e.trx y .tmp/scrum435-regresion-pre-e2e.log. El checkout administrado de Api usa un mapeo local de ProjectReference para compilar las mismas dependencias reales; los proyectos productivos no cambian. Se conserva el intento inicial fallido por referencias hermanas ausentes, así como fallos de las pruebas corregidos: doble de identidad sensible a mayúsculas, secuencia agotada por revalidación y pérdida de RESULTADO_55 sin excepción.

## E2E existente seleccionada

Inventario ejecutado antes de implementar: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope solicitud --format json. El inventario genérico no enumera todos los runners por convención; se inspeccionaron también los runners431/433/434 y las pruebas.NET relacionadas.

Se extiende Tools/e2e-agent/run-scrum434-existing-results.cjs con --scrum435 y Tools/e2e-agent/src/scrum435PreparedHttpChecks.cjs. Reutiliza login normal, MySQL/DocuArchi local, fixtures y frame433/434 reales. El modo435 añadirá comparación del JSON HTTP con el texto verificado por el oráculo SQL, controles, errores, OpenAPI y tablas antes/después. No se ha ejecutado aún en este checkpoint; un dry-run solo valida el plan y no es evidencia de E2E.

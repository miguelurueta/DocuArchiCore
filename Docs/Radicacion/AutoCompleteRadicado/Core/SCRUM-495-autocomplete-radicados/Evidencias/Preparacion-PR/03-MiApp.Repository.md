# feat(scrum-495): consultar sugerencias por plantilla y consecutivo

Añade una lectura documental propia por lote sobre la tabla acreditada de la plantilla seleccionada. La consulta parametriza la coincidencia literal, filtra la plantilla antes del límite y mantiene orden, identidad, contexto y cancelación; las contradicciones del lote se devuelven como fallo explícito.

Validación local: 67/67 pruebas focales aprobadas el 19 de noviembre; 225 regresiones históricas con sus fuentes/evidencias conservadas. E2E real de 30 casos de entrada/salida aprobada en un único contexto. Build completo local y Swagger aprobados sobre siete repositorios; diagnóstico general con advertencias registradas. CI remoto pendiente.

Dependencias de integración: MiApp.DTOs, MiApp.Models. Commit inspeccionado en MiApp.Repository: `f269a239da51ebbe8afa57e8e7b7f983cf513884`; base local de comparación: `6a2e4341a71dab8ceccaeaaed4c4b40dac1cc230`. Checkout de implementación limpio; HEAD coincide con el manifiesto revisado.

Estado de este texto: borrador local para revisión; no se ha creado ni actualizado un PR remoto con él. La aceptación sigue parcial por falta del segundo contexto real autorizado en 8.5/BE-02 y de completar 8.8; la revisión arquitectónica global permanece pendiente. Deben satisfacerse esos requisitos antes de publicar.

Las normas del coordinador se transportan expresamente a este repositorio:

- [AGENTS del coordinador](https://github.com/miguelurueta/DocuArchiCore/blob/63d6e8f1a4153ec062edffd54efe6b4b950f8a87/AGENTS.md).
- [LEG-01 a LEG-08](https://github.com/miguelurueta/DocuArchiCore/blob/63d6e8f1a4153ec062edffd54efe6b4b950f8a87/Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md).
- [ERR-01 a ERR-08](https://github.com/miguelurueta/DocuArchiCore/blob/63d6e8f1a4153ec062edffd54efe6b4b950f8a87/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md).
- [DOC-01 a DOC-08](https://github.com/miguelurueta/DocuArchiCore/blob/63d6e8f1a4153ec062edffd54efe6b4b950f8a87/Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md).

Aplicar LEG a métodos nuevos/modificados, interfaces y constructores, con XML útil y revisión semántica por miembro/hash; revisar los nombres de tipos por separado. Para esta API nueva, verificar ERR-01..08 con código y pruebas ejecutadas de HTTP serializado, causas conocidas/desconocidas, sanitización, correlación, Production y compatibilidad. La evidencia se registra por requisito en `openspec/changes/scrum-495-prompt-be-05-api-nueva-de-autocomplete-c/architecture-review.json.apiErrorReview`, con los commits inspeccionados. DOC valida estructura y consistencia local; su PASS y prompt-review no certifican aceptación funcional completa.

Evidencia local del coordinador, todavía sin referencia pública para estos resultados nuevos:

- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/continuidad-20261119.json`: pruebas controladas, LEG y comprobación de hashes ERR.
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/reconstruccion-swagger-20261119.json`: solución completa, Swagger, cierre de host y fuentes entregadas.
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/e2e-real-entrada-salida.json`: recorrido real de 30 casos en un contexto.
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/matriz-aceptacion-actualizada.json`: alcance BE/FE y pendiente BE-02.

Al publicar, vincular estos archivos al commit coordinador que efectivamente los contenga y renovar revisión/validación si cambian sus fuentes. Este borrador no autoriza omitir checks, modificar React o crear datos, ni ejecutar despliegues. El orden compatible y la entrega final siguen el plan de orquestación.

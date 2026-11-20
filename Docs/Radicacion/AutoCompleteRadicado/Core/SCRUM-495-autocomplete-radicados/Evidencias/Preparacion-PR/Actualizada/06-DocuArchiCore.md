# feat(scrum-495): integrar autocomplete documental y su evidencia

Coordina la nueva búsqueda de radicados por consecutivo con contratos, pruebas HTTP Production/repositorio/DI y documentación técnica propia de SCRUM-495. Registra compatibilidad con detalle, E2E real de entrada/salida y reconstrucción local; conserva separados los antecedentes y resultados históricos.

Validación local: 67/67 pruebas focales aprobadas el 19 de noviembre; 225 regresiones históricas con sus fuentes/evidencias conservadas. E2E real de 30 casos de entrada/salida y cinco casos de cambio autenticado A→B→A aprobados; actores correlacionados 141→140→140→141, snapshots iguales y host/puerto cerrados. Build completo local y Swagger aprobados sobre siete repositorios; diagnóstico general con advertencias registradas. CI remoto pendiente.

Dependencias de integración: MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api. Commit inspeccionado en DocuArchiCore: `e4936f6fa8b9a951448ab6d25cf514dd9da385eb`; base local de comparación: `63d6e8f1a4153ec062edffd54efe6b4b950f8a87`. La implementación E2E está guardada en 04ec57462d255620a10d219238fb4ad1d6e12af9; evidencia final y revisión se incorporan en checkpoints posteriores antes de actualizar #785.

Estado de este texto: borrador local para revisión; no se ha creado ni actualizado un PR remoto con él. Las tareas 8.5/BE-02 y 8.8 están completas. La revisión arquitectónica y los controles ligados al checkpoint final deben aprobarse antes de publicar. El cambio de usuario conserva la misma empresa/módulo/alias y no incorpora filtros por propietario.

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
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/matriz-aceptacion-actualizada.json`: trazabilidad BE/FE según frontera, incluido BE-02 aprobado.

Al publicar, vincular estos archivos al commit coordinador que efectivamente los contenga y renovar revisión/validación si cambian sus fuentes. Este borrador no autoriza omitir checks, modificar React o crear datos, ni ejecutar despliegues. El orden compatible y la entrega final siguen el plan de orquestación.

Evidencia posterior de cierre de aceptación:

- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/contexto-real-8.5.json` (SHA256 `637ca46d55a372843fba6ab1a134ed7f3dccc61171957df15febc0b5cd29c17c`).
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/aceptacion-e2e.json` (SHA256 `a94849ee84a2783f46d815aa372ddec6d5a33665e9eac7e121bea1b29a518987`).
- `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/perfil-b-e2e-8.5.json` (SHA256 `0668b3d973d93082f8c095509e71f19a0f3ac405f8efd52d30fd3776fccc4815`).

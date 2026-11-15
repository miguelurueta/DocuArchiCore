## Why

Consulta Previa consulta rad_gestion aunque la plantilla configure otra tabla y usa Tipo_radicado_plantilla como dirección. Esto puede excluir anexos/relacionados, consultar una fuente equivocada y producir diferencias entre resultados, detalle y sugerencias. SCRUM-491 ya entregó la resolución documental compartida; falta adoptarla en los consumidores reales.

## What Changes

- Resolver tabla por plantilla explícita y dirección por configuración acreditada, sin usar modalidad ni TipoRadicado interna/externa como dirección.
- Aplicar la misma fuente y predicados a resultados/COUNT; conservar búsqueda, whitelist, filtros, sort y paginación.
- Contrastar identidad persistida antes del detalle, incluso sin query previo y con plantilla histórica inactiva.
- Corregir valores distintos de autocomplete de campos manteniendo catálogo, proveedores, límites y contrato existentes.
- Incorporar la ampliación autorizada para Tipo de Población y Tipo de Recepción: estructura select/opciones desde el catálogo existente, nombres canónicos acreditados y filtro equals compatible con IDs/textos históricos sin escribir datos.
- Preservar causa interna y proyectar diagnóstico seguro/correlacionado en las operaciones afectadas, con pruebas HTTP Production y compatibilidad.
- Exigir E2E real con API completa, JWT y MySQL local, contraste SQL independiente y evidencia revisable; adaptar runners que repiten el supuesto incorrecto.

## Capabilities

### New Capabilities

- `jira-scrum-492`: Consulta Previa sobre la fuente documental acreditada, identidad contrastada, errores compatibles y aceptación real de esta adopción.

### Modified Capabilities

- `jira-scrum-406`: sustituir tabla fija/modalidad como dirección en RQ-05, conservando autorización de campos y contrato de sugerencias.
- `jira-scrum-352`: ajustar detalle, consulta segura y E2E a identidad/tabla resueltas y documentar el JSON PascalCase realmente serializado, sin cambiar runtime para satisfacer el casing histórico de la spec.

## Impact

- MiApp.Models: contexto documental interno aditivo en modelos de consulta; sin DDL ni DTOs públicos nuevos.
- MiApp.Repository: query/COUNT, detalle y valores distintos; preservar causa de las lecturas afectadas.
- MiApp.Services: adopción del resolvedor, dirección, detalle, proveedores y adaptación de errores/diagnóstico.
- DocuArchi.Api: frontera HTTP y composición modular afectadas; conservar rutas, autorización y política JSON.
- DocuArchiCore: pruebas, E2E, documentación propia y OpenSpec.
- MiApp.DTOs, DocuArchiCore.Abstractions y React: contexto/compatibilidad, sin cambios de producto previstos ni PRs vacíos.

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-492. Fuentes: jira-source.md y Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-02-consultas-consulta-previa.md; antecedente Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/.

Aplicar openspec/context/multi-repo-context.md, regenerado desde catálogo/Git, y openspec/context/OPSXJ_BACKEND_RULES.md. Aplican AGENTS.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). La carpeta técnica propia es Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/.

Fuera: endpoint nuevo de autocomplete de radicados BE-05, escrituras de anexar/relacionar, identidades especiales al copiar BE-04, cambios React FE-03, reparación histórica, selector operativo, PDF grande y despliegue IIS.

Entrega frontend por instrucción del usuario: implementación React descartada dentro de SCRUM-492; FE-06 publicado y mergeado como prompt independiente mediante PR #777. No representa aceptación de navegador. Los casos backend reales pendientes no cambian.

Aceptación ajustada por autorización expresa del usuario: subcaso E2E histórico inactivo excluido del cierre y registrado como no ejecutado. Se conservan las E2E reales del alcance operativo, el código histórico compatible y los gates de calidad/publicación.

## Why

**Alcance corregido por el usuario: solo backend.** React es referencia de diagnóstico; sus cambios y pruebas quedan fuera de SCRUM-427. Los cambios React realizados durante la ampliación fueron retirados. Las menciones a implementación frontend más abajo son antecedentes y no autorizan ejecutarla.

SCRUM-427 corrige una columna inexistente en el lookup compartido de creacion y edicion de expedientes. NOMBRE_SUB_SERIE debe ser Nombre_Subserie.

Ampliación autorizada: corregir también el mapeo de nombre, tema y asunto. El formulario captura los tres, pero omite tema/asunto del request; el backend copia el nombre a ambas columnas y genera CODIGO_UNICO incondicionalmente.

## What Changes

- Corregir exclusivamente la proyeccion Nombre_Subserie AS Name.
- Verificar con Dapper y MySQL real aislado, filtros y ausencia de subserie.
- Validar consumidores con pruebas existentes y registrar E2E autorizados por separado.
- En creación, usar nombreExpediente en CODIGO_UNICO cuando esté informado; autogenerarlo solo cuando falte o esté vacío. Permitir nombres repetidos y validar máximo 70 caracteres sin truncamiento.
- Transportar temaExpediente y asuntoExpediente desde los controles existentes hasta sus respectivas columnas, sin copiarlos del nombre.

## Capabilities

### New Capabilities
- jira-scrum-427: resolucion compatible del nombre de subserie en expedientes.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-427
- Repository: una proyeccion SQL; Core: pruebas, docs y seguimiento.
- La ampliación requiere revisar DTOs, Services, Repository y el frontend real `D:/imagenesda/React/DocuArchiCore.react/src`; API participa en la verificación del contrato. Models y DI solo cambiarán si el diseño concreto lo exige. Sin migración de esquema.
- La composición inicial de PR y la matriz operativa corresponden al fix de subserie; deben reconciliarse antes de implementar/publicar la ampliación, sin confundir el frontend React con DocuArchiCore.Web.
- Diagnóstico ampliado: Docs/GestorDocumental/Expedientes/Core/SCRUM-427-correccion-subserie-expediente/02-Nombre-Tema-Asunto.md.
- Referencias: openspec/context/multi-repo-context.md, openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- Observabilidad de PROMPT-16 fuera del alcance.

## Ampliación QA autorizada (2026-10-20)

Preparar en Core, dentro del mismo SCRUM-427, un E2E real backend encadenado registro → consulta → edición del mismo ID → consulta. Reutilizar Tools/e2e-agent y comprobar todos los campos del contrato vigente y preservación de todas las columnas. Separar implementación/pruebas del runner de ejecución sobre ambiente autorizado; React permanece fuera de alcance.

## Alcance final para publicación

D-09 implementado en DTOs, Services y Repository: validaciones, nombre opcional al crear y renombrable al editar, presencia JSON para conservar omitidos, descripciones y solicitante independientes; contadores de solo lectura. Core contiene pruebas y evidencia: 137 pruebas .NET, 13 pruebas del oráculo y E2E real aprobado con IDs 630–638. La matriz y composición vigentes están reconciliadas en sync.md y design.md. React y observabilidad PROMPT-16 están excluidos.

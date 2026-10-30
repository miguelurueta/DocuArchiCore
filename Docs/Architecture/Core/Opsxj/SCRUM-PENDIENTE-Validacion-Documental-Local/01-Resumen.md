# Validación documental local de OPSXJ

Identificador SCRUM pendiente de asociación; esta carpeta es propia del cambio y no corresponde a SCRUM-452, ya archivado. No se creó ticket ni se publicó una PR. Al asignar identificador, renombrar y actualizar enlaces conservando evidencia.

OpenSpec: [validacion-documental-local-opsxj](../../../../../openspec/changes/validacion-documental-local-opsxj/proposal.md). Norma: [DOC-01 a DOC-08](../../REGLA-VALIDACION-DOCUMENTAL-LOCAL.md).

El flujo sigue construyendo documentación como antes. Se agrega una tarea y validación local al cierre: compara símbolos Roslyn, diagramas Mermaid, inventario y casos; reporta omisiones y discrepancias antes de publicar. Un PASS vigente por hashes evita repetir el análisis. CI y la lógica de aplicación permanecen intactos.

Antecedentes reutilizados y conservados:

- [Pruebas y parser Mermaid existentes](../../../../../Tools/documentation-tests/validate-diagrams.mjs).
- [Inspector semántico documental SCRUM-472](../../../../../tests/TramiteDiasVencimiento.Tests/Scrum472DocumentationContractTests.cs).
- [Validación arquitectónica OPSXJ SCRUM-275](../SCRUM-275-validacion-opsx-code/01-Resumen.md).
- [Control LEG de métodos](../SCRUM-PENDIENTE-Legibilidad-Metodos/01-Resumen.md).

El ejemplo contractual de esta carpeta revisa únicamente el inspector C# `Tools/documentation-tests/source-contract/Program.cs`, dentro de DocuArchiCore. Node y PowerShell coordinan la validación y tienen pruebas específicas; no forman parte del inventario Roslyn de este ejemplo. No se declara cobertura documental de módulos funcionales históricos, SCRUM-452 ni repos hermanos.

No hay endpoints HTTP en este componente: autorización, DTOs HTTP y contratos de error API son No aplica. Sus registros internos de solicitud/resultado sí aparecen en el inventario. ERR-01..08 no aplican a la implementación de tooling.

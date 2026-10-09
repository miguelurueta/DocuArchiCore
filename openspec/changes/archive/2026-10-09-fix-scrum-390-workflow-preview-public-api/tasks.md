## 1. Publicación en DocuArchi.Api

- [x] 1.1 Crear `WorkflowTransitionPreviewController` en el namespace y assembly de `DocuArchi.Api`, conservando contrato, mapeos, cancelación y ausencia de lógica de negocio/SQL.
- [x] 1.2 Registrar los cinco contratos preview en `DocuArchi.Api.AddWorkflowTerminar` y reutilizar `ICurrentUserService` y el dialecto configurado por `DbEngine`.

## 2. Retiro del host duplicado

- [x] 2.1 Eliminar el controller y la extensión DI exclusiva de preview de `DocuArchiCore`.
- [x] 2.2 Retirar de `DocuArchiCore/Program.cs` la composición preview sin alterar otros módulos.

## 3. Pruebas

- [x] 3.1 Actualizar `WorkflowPreviewContractTests` para namespace API, assembly, atributos, firma, mapeos, cancelación y `requestId` seguro.
- [x] 3.2 Actualizar pruebas DI para exigir `DbEngine`, comprobar el grafo preview y reutilización de dialectos MySQL/SQL Server.
- [x] 3.3 Añadir evidencia automatizada o local verificable de Swagger, 401 sin autenticación y ausencia del controller compilado en Core.
- [x] 3.4 Conservar y ejecutar pruebas de servicio y repositorios existentes.

## 4. Documentación y trazabilidad

- [x] 4.1 Actualizar documentación técnica SCRUM-390 para identificar `DocuArchi.Api` como host público único y retirar referencias a proxy/Core.
- [x] 4.2 Actualizar diagramas, marcadores CODE y `diagram-contract.json`; ajustar la prueba estructural al nuevo assembly.
- [x] 4.3 Validar contexto multi-repo y OpenSpec en modo estricto.

## 5. Verificación

- [x] 5.1 Construir `DocuArchi.Api` y confirmar que el controller solo existe en ese assembly.
- [x] 5.2 Ejecutar `WorkflowPreviewContractTests`, `WorkflowPreviewServiceTests`, repositorios y pruebas DI de WorkflowTerminar.
- [x] 5.3 Registrar comandos, resultados reales, archivos modificados y riesgos pendientes en la documentación de pruebas.

# Esquemas técnicos en texto

Espacio adicional para flujos con cajas, flechas, decisiones y salidas, separado de `../Diagramas`. No reemplaza ni modifica los nueve diagramas existentes.

Archivo principal: [01-Flujo-Tecnico-Email-Completo.txt](01-Flujo-Tecnico-Email-Completo.txt). Abrir como UTF-8 con fuente monoespaciada y sin ajuste automático de línea para conservar las cajas. Las firmas completas de trazabilidad pueden superar el ancho del dibujo.

Contiene Cliente → Controller → Service → Repository → Respuesta; preparación interna de adjuntos, Worker, proveedor, settlement, recuperación y salud. Las decisiones corresponden al código: no se agrega una bifurcación manager/restringido inexistente en Email. Una salida terminal no continúa por la flecha hacia la caja siguiente.

`contrato.json` vincula 51 firmas con el inventario semántico y 36 códigos con MapStatus. `AdditionalTextSchemeHasCurrentSignaturesAndActualHttpMappings` compara firmas/propietarios/archivos y ejecuta el mapeo HTTP compilado con resultados simulados, sin enviar correos ni consultar DB. Comprueba también el auxiliar real de claims. Los 401 directos y la cancelación se describen aparte.

Al terminar cambios de implementación, revisar TXT y contrato contra el código, actualizar las ramas y firmas después de revisión y ejecutar:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter "FullyQualifiedName~DocumentationDiagramsContractTests"
```

El filtro ya forma parte del gate documental de CI. La correspondencia estructural no demuestra por sí sola exhaustividad conductual. La publicación y ejecución remota siguen separadas.

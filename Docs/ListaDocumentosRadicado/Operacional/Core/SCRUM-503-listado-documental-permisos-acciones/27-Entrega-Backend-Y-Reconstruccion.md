# SCRUM-503 — Entrega backend y reconstrucción local

El backend y el paquete de integración frontend se publicaron mediante el flujo interno. Los cinco repositorios satélite se fusionaron en orden de dependencia. Esta página registra la entrega; el estado remoto del coordinador y el archivo/Jira se verifican después por la orquestación, sin atribuirlos anticipadamente a estas pruebas.

| Repositorio | PR | Estado al registrar la entrega |
|---|---|---|
| MiApp.DTOs | [208](https://github.com/miguelurueta/MiApp.DTOs/pull/208) | Fusionado. |
| MiApp.Models | [149](https://github.com/miguelurueta/MiApp.Models/pull/149) | Fusionado. |
| MiApp.Repository | [233](https://github.com/miguelurueta/MiApp.Repository/pull/233) | Fusionado. |
| MiApp.Services | [343](https://github.com/miguelurueta/MiApp.Services/pull/343) | Fusionado. |
| DocuArchi.Api | [269](https://github.com/miguelurueta/DocuArchi.Api/pull/269) | Fusionado. |
| DocuArchiCore | [796](https://github.com/miguelurueta/DocuArchiCore/pull/796) | Paquete publicado; integración final y archivo se verifican por el flujo. |

Se solicitó omitir CI y workflows. Actions se desactivó durante las operaciones remotas; al restaurarlo GitHub registró automáticamente el run `45848152113` del coordinador. Dos jobs fallaron antes de iniciar por el límite de facturación y tres se omitieron; los cinco tienen cero pasos ejecutados. No se declara PASS de CI ni ausencia de registros de workflow. Para las operaciones restantes se mantienen desactivados Actions y los workflows individuales, con su configuración original guardada para restaurarla al finalizar. Cada ventana pública de fusión terminó con el repositorio privado. Las dos configuraciones privadas preexistentes de API se preservaron byte a byte y no se incluyeron en la publicación. [Evidencia de fuentes/estado remoto y anotaciones de GitHub](Evidencias/035-publicacion-satelites-sin-ci.json). Los valores de estado `merged` o `success` de reconciliación no representan un PASS de CI.

El publicador inicial abrió un PR DTOs duplicado tras la fusión con squash de 208; se cerró 209 sin fusionarlo, se restituyó la referencia 208 y se continuó mediante el estado persistido. Las fusiones siguientes conservaron historia mediante merge. No se cambió implementación para resolver esa incidencia operativa.

## Validaciones diferenciadas

| Evidencia | Resultado y alcance |
|---|---|
| 025 | 158 pruebas aisladas PASS; incluye HTTP TestServer Production y MySQL desechable. |
| 029 / [resultados reales](24-Resultados-E2E-Reales.md) | 55 comprobaciones reales backend PASS: listado/descriptores/OpenAPI, con JWT y bases existentes, sin ejecutar opciones. |
| 032 | Cuatro pruebas documentales SCRUM-405 PASS; enlaces y JSON de sus guías reconciliados. |
| 033 | Prompt frontend revisado: PASS textual, cero hallazgos bloqueantes/mayores/menores; no certifica React. |
| [035, reconstrucción](Evidencias/035-reconstruccion-local-manifiesto.json) | PASS nativo `MANIFEST_INTEGRATION`: siete commits fijados, restore y compilación Release con salida 0, sin errores. API diferida por ese plan; tiene evidencia propia 029. |

La reconstrucción utilizó la instantánea funcional Core `315323d96c8bc9deeb8d668650ee28ba11ea857e` y los cinco commits de fusión más Abstractions fijados en el manifiesto. Los archivos productivos revisados en los satélites no presentan diferencias frente a sus commits de revisión. El reporte registra SHA256 del resultado nativo local y digest del manifiesto; no equivale a ejecutar nuevamente las 55 comprobaciones o el navegador.

## Paquete frontend entregado

Consumir [contrato 05](05-Contratos-Api.md), [referencias 18](18-Contrato-Referencias-Y-Traspaso-Resolutores.md), [guía 06](06-Documento-Tecnico-Frontend.md), [handlers 22](22-Prompt-Integracion-Frontend.md) y [P-FE actualizado](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md). La [documentación original SCRUM-405](../SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md) está reconciliada y conserva una copia histórica.

Cinco opciones directas y contexto v2 por origen; cada ejecutor valida su operación. Mantener el PATCH estricto WF/RA y no ampliar escritores por disponer de resolutores. Firma, versiones y reemplazo siguen con sus contratos/validaciones de módulo y pendientes identificados. No se implementó React, no se certificó una E2E independiente GESTION_CORRESPONDENCIA y no se modificó almacenamiento. H03 de reemplazo conserva su alcance propio.

Vigencia final: [comparación de árboles y procedencia de las evidencias](Evidencias/036-vigencia-evidencias-finales.json). La [validación documental local 036](Evidencias/036-validacion-documental-local.json) pasó con 446 símbolos, cuatro diagramas, cuatro casos y cero hallazgos. La revisión de procedencia no representa una ejecución adicional de las pruebas.

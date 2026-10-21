# Instrucciones del coordinador

Al redactar o revisar prompts de APIs nuevas o cambios explícitos al contrato/manejo de errores, leer y aplicar [ERR-01 a ERR-08](Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Declarar la aplicabilidad y exigir evidencia de compatibilidad y pruebas; `prompt-review` solo valida instrucciones textuales.

Estas instrucciones cubren este repositorio. No se heredan en DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository ni MiApp.Models; al coordinar cambios allí, incluir el enlace en el prompt de traspaso. No ordenar una migración general de APIs existentes.

Al construir APIs, aplicar ERR-01 a ERR-08 durante diseño, implementación y pruebas. Antes de implementar, identificar contrato, consumidores y puntos donde se pierde la causa. Reutilizar mecanismos existentes. Antes de aprobar, inspeccionar código y ejecutar pruebas de respuesta HTTP serializada, propagación de causa, sanitización, correlación y Production; para contratos existentes verificar compatibilidad. Registrar evidencia por requisito en `architecture-review.json.apiErrorReview` según la norma. No declarar cumplimiento por un PASS de prompt-review, una compilación o una lista de campos. En traspasos a repos hermanos incluir estas obligaciones, rutas de evidencia y commits revisados.

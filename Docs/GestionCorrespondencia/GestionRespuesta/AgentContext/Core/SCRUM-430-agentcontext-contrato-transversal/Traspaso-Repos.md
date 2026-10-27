# Traspaso de implementación por repositorio

Este documento acompaña a cada repo hermano: AGENTS del coordinador no se hereda. Norma obligatoria: Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md, ERR-01..ERR-08, y diseño activo SCRUM-430. Leer instrucciones del repo destino y confirmar rutas/esquema antes de crear código. Los commits inspeccionados están en Evidencias/inventario-refinamiento.json; revalidarlos al empezar, no asumir que el checkout siga igual.

Models: registros internos/identidad bajo Models/GestionCorrespondencia/AgentContext/Comun. DTOs: contratos públicos bajo DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun, extensión opcional histórica. Repository: persistencia y lectura con DapperCrudEngine/QueryOptions. Services: casos de uso, adaptación/resolución/autorización y catálogo/fábrica existentes. Api: frontera HTTP existente y DI modular, nunca SQL directo ni un controller sustituto. Abstractions: reutilizar sesiones; no crear dependencia pública innecesaria.

Antes de aprobar productores de errores, preservar causa principal incluso en resultados fallidos sin excepción y distinguir compensaciones, sanitizar antes de truncar y proteger logs/HTTP. No publicar ex.Message crudo, SQL, rutas, secretos, stacks o datos personales. Mantener Code/UserMessage/message/status y correlación requestId; diagnóstico seguro disponible en Production. Ejecutar HTTP serializado/compatibilidad y registrar ocho entradas apiErrorReview con explicación, código/prueba/resultado/hashes/comando real. No declarar cumplimiento por prompt-review/build/listas de campos.

Evidencias nuevas: carpeta técnica SCRUM-430/Evidencias/. Revisión final: openspec/changes/scrum-430-agente-redactor-respuesta-integracion/architecture-review.json, ligada a commits revisados de todos los repos. Ningún estado passed se presupone por este traspaso. No construir agente, proveedores completos ni activar OCR por implementar los contratos.

## Commits de implementación verificados

| Repositorio | Commit |
|---|---|
| MiApp.Models | `970d3a2edeb5946c0136e9443199af6928461723` |
| MiApp.DTOs | `373868c8d92629c67238296a0bacb7cfc364f2a6` |
| MiApp.Repository | `474760db66dad750a098ba4b4a33506c8f70f7d1` |
| MiApp.Services | `16beeeac8e07177d7a13926d6591c05bd8aaeb98` |
| DocuArchi.Api | `09a85c36e17d092633fca30c45d27803629e5adc` |

Resultados reales: [runtime-validation.json](Evidencias/runtime-validation.json). Norma aplicable a los cinco repos: [ERR-01 a ERR-08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). El archivo local DocuArchi.Api.csproj.user permanece fuera de los commits.

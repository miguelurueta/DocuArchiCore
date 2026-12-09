# Obligaciones de traspaso SCRUM-504

Normas obligatorias: `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` ERR-01..08, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` LEG-01..08 y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` DOC-01..08. Aplicarlas al diseño, código y pruebas; conservar causa, diagnóstico público controlado en Production, correlación y compatibilidad. Registrar evidencia real por requisito en architecture-review.json.apiErrorReview y revisión semántica por miembro/hash en codeReadabilityReview. Nombres C# nuevos/modificados en español y XML útil con parámetros/retornos reales; excepciones de compatibilidad justificadas. Sin renombrado histórico general. Documentación propia por SCRUM contrastada con código, símbolos, firmas, cuatro diagramas y casos. Los repos hermanos deben recibir estos enlaces explícitos, porque AGENTS del coordinador no se hereda. Un PASS de prompt-review, inventario o build no acredita comportamiento.

Rutas/contratos: ver design.md del cambio. Toda implementación permanece en su repositorio canónico y rama del ticket. Preservar cambios ajenos de configuración. No copiar funcionalidades de login/claims/menú ni registrar DI individualmente en Program.cs.

## Entrega a SCRUM-505 y SCRUM-506

SCRUM-505 debe reutilizar las ocho consultas, políticas de lectura, resolución de contexto y unidad transaccional para gestionar perfiles y vínculos de usuarios. SCRUM-506 debe reutilizar la misma autoridad vigente, serialización, idempotencia y auditoría para asignar/revocar permisos del perfil. Los callbacks futuros deben comprobar transición y delegación dentro de la transacción; no duplicar login, emisor de claims, menú ni esquema común. Esta entrega no aprueba las futuras APIs de escritura.

Commits locales revisados de las fuentes compartidas:

| Repositorio | Commit |
|---|---|
| DocuArchi.Api | `74ea3f5960e52ca66fc9b5d81bf58bdc6c0defd0` |
| MiApp.DTOs | `ab402b97f5f9e2be99c20811d6ecf9ec7e904a19` |
| MiApp.Models | `9f3cb95c979ab7df027876176290f6877630dc38` |
| MiApp.Repository | `301601d4f64db252d897fa45927640c161c9abd0` |
| MiApp.Services | `105362a27f446f12b2b6a639b3a652aa9ba08425` |

Contratos: [API](05-Contratos-Api.md), [funciones](04-Funciones.md), [pruebas](05-Pruebas.md). Evidencia por norma y hash en `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/architecture-review.json`: `apiErrorReview`, `codeReadabilityReview` y revisión documental local. La compatibilidad del proveedor con MySQL 5.1 pasó doce casos de integración. La matriz real pasó tres logins y 71 pasos; el usuario negativo conserva cero perfiles y su vigencia se amplió de forma acotada hasta 2026-12-09. Ver 11-Ejecucion-E2E-Real.md.

Ajuste posterior del fixture de integraci?n aislado (solo pruebas): DocuArchi.Api `255e5d6e64a765224b336bf0340447b559bae11d`. Permite conexi?n privada restringida a localhost y bases `scrum504_fixture` o `scrum504_fixture_<12 hex>`; rechaza docuarchi. Se ejecutaron doce casos contra MySQL 5.1 sin omisiones.

## Ampliación backend vigente

D-13..D-17/RQ-18..RQ-22 y tareas 74.1–78.1 implementan dos GET, conteos, descripciones e identidad exacta. [Contrato y evidencia](13-Ampliacion-Consultas-Backend.md). Cero cambios React; preservar comandos de SCRUM-505/506. Aplicar explícitamente ERR-01..08, LEG-01..08 y DOC-01..08 con los enlaces normativos del contrato y evidencia actual. Los HEAD canónicos revisados constan en evidencia OpenSpec contexto-ampliacion-backend.json; las modificaciones de esta ampliación siguen locales sin commit ni publicación. Manifiesto de fuentes revisadas: evidencia ampliacion-fuentes.json.

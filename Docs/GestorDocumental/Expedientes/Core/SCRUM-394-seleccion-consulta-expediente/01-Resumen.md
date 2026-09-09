# SCRUM-394 — Selección y consulta de expediente

API reutilizable para buscar, consultar y validar la selección de expedientes existentes. No crea ni edita expedientes. Impacta DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository, pruebas, E2E y documentación.

La ruta pública base es `/api/gestion-expedientes`; el componente canónico es `GestorDocumental/Expedientes` y permanece independiente de Radicación.

## Objetivo
Permitir selección segura y reutilizable de expedientes existentes.

## Endpoints y responsabilidad

| Método | Ruta | Responsabilidad |
|---|---|---|
| POST | `/api/gestion-expedientes/search` | Buscar por texto con paginación defensiva y contrato para controles |
| GET | `/api/gestion-expedientes/{idExpediente}` | Obtener detalle normalizado sin contenido documental |
| POST | `/api/gestion-expedientes/{idExpediente}/validar-seleccion` | Revalidar módulo, existencia y estado antes de relacionar |
| GET | `/api/gestion-expedientes/capabilities` | Consultar capacidades resueltas por backend |

Documentos clave: `04-Funciones.md` contiene el inventario completo; `05-Contratos-Api.md` define requests, responses, valores permitidos y ejemplos; `06-Documento-Tecnico-Frontend.md` explica la integración; `Diagramas/` describe el flujo completo.

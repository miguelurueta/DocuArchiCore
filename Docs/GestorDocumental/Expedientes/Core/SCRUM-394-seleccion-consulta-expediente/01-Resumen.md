# SCRUM-394 — Selección y consulta de expediente

API reutilizable para buscar, consultar y validar la selección de expedientes existentes. No crea ni edita expedientes. Impacta DocuArchi.Api, MiApp.DTOs, MiApp.Services, MiApp.Repository, pruebas, E2E y documentación.

La ruta pública base es `/api/gestion-expedientes`; el componente canónico es `GestorDocumental/Expedientes` y permanece independiente de Radicación.

## Objetivo
Permitir selección segura y reutilizable de expedientes existentes.

## Endpoints
Search, detalle, validar-seleccion y capabilities bajo la ruta base indicada.

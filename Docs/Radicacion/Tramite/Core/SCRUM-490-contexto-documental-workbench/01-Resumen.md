# SCRUM-490 — Contexto documental de las tres entradas

Estado: backend y E2E verificados; los cuatro PRs funcionales están integrados con CI aprobado. [Entrega y límites](10-Entrega-Backend-Y-Publicacion.md); integración final de Core por el flujo oficial.

Se corrige la identidad del trámite que reciben alta, toma de pendiente y recuperación del asignado. La clasificación `tipo_tramite` no identifica el registro de configuración tipológica. La dirección documental pertenece al estado persistido y no al tipo Nuevo/Anexo/Relacionado ni a la clasificación.

Fuentes previas: [exploración y prompt](../../../../Architecture/Radicacion/Core/ContextoDocumentalWorkbench/01-BE-contexto-canonico-tres-entradas.md), [SCRUM-319](../../../../../openspec/changes/archive/2026-07-06-scrum-319-api-estado-radicado-activo-contexto), [SCRUM-485](../SCRUM-485-correccion-propietario-inicial-workflow/01-Resumen.md), [SCRUM-409](../../../../../openspec/changes/archive/2026-09-26-scrum-409-fix-contexto-pendiente-radicacion), y [SCRUM-487](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/01-Resumen.md).

## Alcance inspeccionado

MiApp.Repository: lecturas de estado activo/toma, alta transaccional y builder de Q08. MiApp.Services: mapeo de las tres entradas y manejo de diagnósticos. MiApp.DTOs: respuestas del alta y contexto compartido. DocuArchi.Api: catch inesperado del alta y logger de frontera como delta acotado; controladores restantes y composición como contexto. MiApp.Models: proyección existente como contexto. React y legado: sólo lectura.

Los clones aislados están en `.tmp/scrum490-workspaces/`; los checkouts hermanos originales contienen trabajo previo que no pertenece a SCRUM-490. Sus estados iniciales se conservaron en `preparacion.json`. No crear PRs vacíos para dependencias de contexto.

## Consumidores y compatibilidad

Se inspeccionaron `useRegistrarRadicacion.ts`, `useTomarRadicadoPendiente.ts`, `radicacionPendientes.service.ts` y `CapDocument.tsx` en `D:/imagenesda/React/DocuArchiCore.react`. Los normalizadores reconocen ContextoDocumental/IdTipoTramite/TipoPlantillaTramite. Existen fallbacks que mezclan TipoPlantillaId con IdTipoTramite; su corrección pertenece a FE-01 y no acredita aceptación UI desde este cambio.

El legado `Class_tipo_doc_entrante.retorna_id_tipo_tramite_radicado` devuelve `id_Tipo_Doc_Entrante` por plantilla/descripción. Tipologías V2 filtra la FK concreta entrante o saliente según dirección. No se cambia ese endpoint ni su catálogo.

Modalidades backend 2/3: contexto RADICACION desde Q08 confirmado. Modalidad 1: continuidad por Workflow ya existente, sin exigir contexto RADICACION ni inventar estado. Se preserva el manejo previo de fallo parcial tras el commit.

Resultados y límites: [pruebas y evidencias](05-Pruebas.md). Fuentes/commits: [manifiesto](Evidencias/fuentes-y-checkouts.json).

E2E operativa autorizada: [resultado y respuestas HTTP reales](07-E2E-Operativa-Real.md), radicado 2600456700139 y documento CORRESPO/10061 conservados.

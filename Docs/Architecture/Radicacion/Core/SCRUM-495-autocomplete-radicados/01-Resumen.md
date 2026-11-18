# SCRUM-495 — Autocomplete de radicados

Implementación local de `POST /api/radicacion/radicados/autocomplete`, de sólo lectura autenticada e independiente de los filtros de Consulta Previa. Reutiliza la resolución SCRUM-491 y el selector operativo SCRUM-496; conserva detalle/alta/acciones existentes. Busca contiene literal dentro de la plantilla seleccionada y devuelve identidad documental, contexto y hasMore.

Estado: código compilado y pruebas controladas ejecutadas; aceptación real/documental completa y publicación del conjunto deben verificarse con las evidencias vigentes. La marca saliente local requiere resolución autorizada antes del caso exitoso real; no se han reparado datos automáticamente.

[Antecedente BE-05](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md), [contrato original](../AutocompleteRadicadosYDetalleDocumental/Exploracion/02-Contrato-Autocomplete-Radicados.md), [resolución SCRUM-491](../SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md), [inventario](04-Funciones.md), [pruebas](05-Pruebas.md), [contrato efectivo](05-Contratos-Api.md), [traspaso](Traspaso-Implementacion.md). Antecedentes de compatibilidad: SCRUM-492/493/494, sin reescribir su evidencia histórica.

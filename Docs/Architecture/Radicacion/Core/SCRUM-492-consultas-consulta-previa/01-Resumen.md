# Consulta Previa — SCRUM-492

Listado, detalle y autocomplete adoptan la resolución de tabla/identidad de [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md). El listado ya no interpreta modalidad como dirección ni fuerza RAD_GESTION para una plantilla saliente. El detalle puede abrirse directamente por identidad persistida.

Tipo de Población y Tipo de Recepción se publican como desplegables desde el catálogo existente. Sus filtros agrupan IDs/textos históricos equivalentes y mantienen filas/COUNT del mismo alcance. No se reparan datos ni se cambian rutas o DTOs públicos.

[Cambios](02-Cambios-Tecnicos.md), [contratos](05-Contratos-Api.md), [inventario](04-Funciones.md), [casos](02-Modelo-De-Requerimientos.md), [diagramas](Diagramas/01-Casos-De-Uso.md), [pruebas](05-Pruebas.md) y [resultados reales de selección](07-Resultados-Seleccion.md).

Estado: API real de selecciones aprobada con 23 solicitudes/33 comprobaciones. React queda fuera de esta implementación: el experimento fue revertido por instrucción del usuario y la corrección se documentó en un [prompt frontend separado](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md). No hay aceptación frontend vigente por aquella prueba; las pruebas reales del alcance operativo están aceptadas con la exclusión expresa del histórico inactivo. La revisión global se registra en su evidencia propia.

Integración de repos hermanos: [PRs, CI y equivalencia de fuentes](Evidencias/integracion-satelites.json). El manifiesto final fija los cuatro commits mergeados; la validación remota de Core y la entrega final conservan sus resultados propios.

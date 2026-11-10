# Pruebas

La regresión previa reprodujo la asignación al actor del alta. Tras corregirla, ResponsabilidadDeRespuesta_UsaDestinatarioYConservaAutorEnAuditoria verifica actores distintos/coincidentes y conservación de Q07. AltaDeRespuesta_GuardaResponsableComoPropietarioYAutorEnAuditoria ejecuta el INSERT real de RegistrarRadicacionEntranteRepository en un esquema MySQL temporal propio y consulta columnas físicas: responsable=33, propietario=33, área=12 y autor=10 en auditoría. El fixture existente limpia su esquema en DisposeAsync. Es integración de persistencia, no E2E de navegador ni POST HTTP de alta.

Resultados, comando, fuentes y hashes: Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/09-Pruebas-Alta.json. La integración Docker modificada permanece omitida si su infraestructura no está disponible. No se usaron radicados del incidente para escribir.

La E2E HTTP adicional aprobada está en [evidencia 14](../../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/14-E2E-Desde-Alta-Real.json): alta A para B con auditoría A, entrega gestionada y GET de B, rechazos, repetición y replay; cinco escenarios Production. El radicado 269002900100001 es sintético y sus bases propias quedaron eliminadas.

Validación manual posterior: el usuario confirmó 2600456700156 desde radicación y envío a Gestión, todo OK. [Evidencia atribuida al usuario](../../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/17-Validacion-Manual-Usuario.json); sin reejecución ni reparación por el asistente.

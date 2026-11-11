# Integración frontend existente

Este SCRUM cambia la elegibilidad backend y conserva React. Reutiliza el recorrido documentado en [SCRUM-250 frontend](../../../Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md).

Se inspeccionó `src/modules/almacenamientoDocumental/services/almacenamientoDocumentalUpload.service.ts` del checkout React como contexto estático (hash en evidencia 03). El mapper convierte `request.anexoRespuesta` a `AnexoRespuesta` con IdRespuestaRadicado, NombreArchivo, TipoAdjunto y Observacion. El validador de respuesta acepta los nombres de bloque Pascal/camel y exige Created=true cuando ese bloque existe.

El cliente conserva login y upload init/chunks/status/complete antes del POST final. No debe formalizar la respuesta, alterar sus estados ni omitir AnexoRespuesta para superar el rechazo. Un HTTP 200 no se presenta como éxito sin el envelope y los datos requeridos por el consumidor.

El estado de pantalla «Registrando documento» indica una fase de cliente, no confirma commit, relación ni archivo físico. Las [E2E ejecutadas](Evidencias/07-E2E-Reales-Fase6.json) prueban backend y persistencia real de fixtures. La revisión de React fue estática; la UI y el incidente original no se ejecutaron en estas pruebas.

El campo funcional meta.RequestId se distingue del identificador HTTP de ASP.NET y del TraceId. No registrar tokens, rutas físicas completas ni contenido documental en evidencia o mensajes.

# Consumidor React

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

Se ejecutaron las funciones reales actuales `adaptExpedienteDetalleResponse` de `src/modules/gestionExpedientes/adapters/expediente.adapter.ts` y `createFunctionalGestionExpedientesError` de `utils/gestionExpedientesError.ts`, compiladas en memoria con esbuild contra siete respuestas HTTP capturadas. [Resultados y SHA de las fuentes](evidencias/implementacion/react-compatibility.json).

El adaptador acepta estadoPublico=0, tipo RA correcto, versión presente/ausente y referencias/fechas null (las representa como propiedades opcionales ausentes). Metadata no altera código, mensaje del usuario ni referencia. No hay cambio React necesario para aceptar el GET corregido.

Limitación real del consumidor: hoy ignora temaExpediente, asuntoExpediente, observacionExpediente, nombreSolicitante, identificacionSolicitante, paginasDigitalizadas y documentosElectronicos en este adaptador. Backend los entrega correctamente, pero esta implementación no agrega su visualización ni demuestra conservación desde un formulario. Edit-model sigue siendo el endpoint del formulario de edición y conserva sus protecciones.

No se modificaron archivos React ni se ejecutó navegador. Esta prueba acredita compatibilidad de funciones consumidoras, no E2E visual.

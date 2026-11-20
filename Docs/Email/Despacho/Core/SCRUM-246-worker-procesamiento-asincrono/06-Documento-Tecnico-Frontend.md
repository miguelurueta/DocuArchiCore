# Documento técnico frontend

No hay frontend ni endpoints nuevos en esta etapa del Worker. El frontend conserva el contrato de [SCRUM-244](../SCRUM-244-controlador-correo/06-Documento-Tecnico-Frontend.md) y las referencias opcionales de [adjuntos](02-Contratos-Adjuntos.md).

La respuesta de encolado no confirma recepción del mensaje. Los estados ENVIANDO y ENVIO_INCIERTO requieren tratamiento backend y conciliación; no se inventa una pantalla, webhook ni consulta nueva para mostrarlos. La conexión documental por trámite permanece diferida y no se activa desde una bandera del cliente.

# Alcance

## Extension SCRUM-391

Se habilitan solamente `remitente → tercero_externo` y `destinatario → remitente_interno`, para el mismo tipo de radicación y cuando el campo visible está mapeado en la plantilla destino. No se agregan endpoints, no se modifica el detalle y no se habilitan pares configurables desde el cliente.

Incluye:

- Endpoint `POST /api/radicacion/consulta-previa/copiar-datos`.
- DTOs publicos para request, response, campos copiables y campos no mapeados.
- Modelos internos para comando, resultado y campos.
- Servicio de accion en `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/`.
- Integracion con fachada `IConsultaPreviaRadicadoService`.
- Registro DI modular en `AddConsultaPreviaRadicado`.
- Catalogo de errores funcionales `CONSULTA_PREVIA_COPIAR_*`.
- Pruebas focales .NET y E2E real con datos de `rad_gestion`.

Fuera de alcance:

- Crear o persistir un nuevo radicado.
- Actualizar formularios desde backend.
- Insertar, actualizar o eliminar datos de radicacion.
- Migrar `Button_*`, `Hidden_*`, `FindControl`, `UpdatePanel`, `__doPostBack` o HTML WebForms.
- Crear nuevas consultas SQL en repository para este ticket; se reutilizan BE-01 estructura y BE-03 detalle.


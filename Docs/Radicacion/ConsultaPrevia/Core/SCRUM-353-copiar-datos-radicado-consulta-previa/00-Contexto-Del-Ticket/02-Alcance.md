# Alcance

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


# Alcance

## Incluye

- Contratos DTO para anexar expediente y relacionar radicados.
- Controller bajo `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia`.
- Fachada `IConsultaPreviaRadicadoService`.
- Servicio de acciones bajo `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones`.
- Repository transaccional bajo `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones`.
- Claims RA modernos y metadata de permisos.
- E2E live contra API y MySQL reales.

## No Incluye

- Migrar `CheckBox_*`, `Button_*`, `Hidden_*`, `FindControl`, `UpdatePanel`, `__doPostBack` ni contratos HTML legacy.
- Borrar documentos o expedientes.
- Aceptar SQL, tablas, columnas, alias o filtros enviados por frontend.
- Soporte persistente para radicación temporal sin radicado destino; se rechaza como destino invalido hasta que exista una tabla moderna soportada.


# Metadata

- Ticket: SCRUM-242 (referencia funcional SCRUMCORE-EMAIL-03).
- Cambio OpenSpec: scrum-242-logica-servicio-orquestador-email-servic.
- PR coordinador existente: https://github.com/miguelurueta/DocuArchiCore/pull/583.
- Ramas satelite locales: scrum-242-despacho-correo en MiApp.Services, MiApp.Repository y DocuArchi.Api.
- Estado: cambios locales, pruebas focales aprobadas, integracion de broker/publicacion pendientes; MySQL validado.
- Dependencias: EMAIL-01 reutilizado; extension atomica de EMAIL-02 incluida localmente; EMAIL-05 pendiente, interfaz compartida preparada.
- Evidencia: Evidencias/scrum242.trx y 05-Pruebas.md.
- Version de contratos: AppResponses y EmailQueueMessageV1 existentes, sin duplicarlos.

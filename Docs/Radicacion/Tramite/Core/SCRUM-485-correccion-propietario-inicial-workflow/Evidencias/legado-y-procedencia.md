# Legado y procedencia revisados — SCRUM-485

Repositorio legacy de solo lectura: D:/imagenesda/DocuachiNet/DocuArchiNet.

| Tramo | Archivo y símbolo | Observación |
|---|---|---|
| Contexto de login | Defaul/ClassGestorSesion.vb, FinalizeLogin, desde línea 2404 | Recibe LegacyLoginFinalizationContext y toma NormalizedLogin; para GESTOR DOCUMENTAL consulta las relaciones por ese login |
| Gestión → Workflow | Gestion/ClassGestionDocumental.vb, SolicitaDatosUsuarioGestionLogin, desde línea 801 | Lee remit_dest_interno por login y devuelve Relacion_Workflow_login/Relacion_Workflow, además de la relación radicador |
| Inicio de sesión Workflow | Defaul/ClassGestorSesion.vb, alrededor de línea 2732; workflow/InicioWorkflow.vb, InicializaSesionModuloWorkflow, desde 180 | Entrega el login Workflow relacionado al inicializador |
| Identidad, grupo y ruta | workflow/InicioWorkflow.vb, SolicitaIdUsuarIdRutaGrupoWorkflow, desde 524 | Lee la cuenta por login y carga Id_Usuario_Workflow, Id_Ruta_Workflow e Id_Grupo_Workflow de sesión |
| Grupo → actividad | workflow/Classselecciotarea.vb, Determina_Tipo_Actividad_Usuario, desde 339 | Verifica usuario/grupo y obtiene la actividad mediante Solicita_id_actividad_usuario_workflow |
| Preparación simplificada | RadicadorSimplificado/Class_ra_radicacion_simplificada.vb, Inicializa_cliente_workflow_radicacion_simple, alrededor de 850–879 | Obtiene la actividad del grupo del usuario y la deja en Id_actividad_Workflow de sesión |
| Registro inicial | radicador/Class_ra_rad_estados_modulo_radicacion.vb, Asignar_radicado, líneas 1475–1482 | Registra con actividad/usuario de sesión; no toma esos dos argumentos del destinatario |

Este recorrido respalda la separación de identidad inicial y destinatario. No constituye una auditoría completa de la autenticación legacy, no captura JWT del alta histórica ni certifica el binario que creó la tarea 1071. No se copian Session, WebForms ni SQL concatenado al cambio moderno.

La evidencia ejecutable moderna se conserva en pruebas-finales-sanitizadas.json. Los commits finales de Services/Repository y hashes revisados figuran en architecture-review.json; el E2E externo permanece pendiente hasta identificar entorno y procedencia del binario.

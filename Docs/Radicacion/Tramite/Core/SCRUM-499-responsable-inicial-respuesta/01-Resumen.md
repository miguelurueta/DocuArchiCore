# SCRUM-499 — responsable inicial de la respuesta

Regla explícita del usuario: ID_REMIT_DEST_INT es la referencia de responsabilidad operativa. En el alta, id_usuario_gestion_propietario se inicializa con el mismo destinatario validado. El autor del alta continúa en la auditoría Q07.

Antecedente del componente: [SCRUM-485](../SCRUM-485-correccion-propietario-inicial-workflow/01-Resumen.md). Corrección de lectura y evidencia anterior del mismo ticket: [SCRUM-499 Gestión/Preparación](../../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/01-Resumen.md). La regla nueva de inicializar ambos campos con B es una decisión explícita posterior al contraste del legado; no se presenta como copia literal de su INSERT, que omitía el propietario.

La corrección afecta el builder de nuevas altas; no ejecuta reparación de filas históricas. La integración MySQL prueba el INSERT productivo y Q07 en un esquema propio. El recorrido E2E completo desde POST de alta hasta Preparación pasó en Production con MySQL real propio y limpieza acreditada. Evidencia 14 en la carpeta Gestión/Preparación. El usuario confirmó después el recorrido manual con radicado 2600456700156 desde radicación y envío a Gestión, todo OK; evidencia 17 de Gestión/Preparación. Los PASS anteriores conservan su alcance y la petición fallida histórica no se presenta como correlacionada.

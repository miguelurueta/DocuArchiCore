# Contrato de copia de datos

POST /api/radicacion/consulta-previa/copiar-datos, autenticado. Contexto por claims defaulalias/usuarioid positivo; no admite alias o tablas del cliente. Request existente: RadicadoOrigen, IdPlantillaOrigen, IdPlantillaDestino, TipoDestino, Modo (agrega/remplaza), CamposDestinoActuales. Conserva restricción de tipo compatible.

Respuesta AppResponses: success, message, data, errors y meta. Data conserva RadicadoOrigen/plantillas/tipo/modo, Campos, CamposNoMapeados, RequiereConfirmacionSobrescritura y RequestId. Cada campo conserva nombres de origen/destino/canónico, etiqueta, valor, estrategia y aviso de sobrescritura; Referencia es opcional y se omite cuando es nula.

| Rol | Tipo | NombreCampoIdDestino lógico | Id |
|---|---|---|---|
| remitente | tercero_externo | Destinatario_Externo_id_Dest_Ext | Externo acreditado del documento |
| destinatario | remitente_interno | Remit_Dest_Interno_id_Remit_Dest_Int | Interno activo acreditado del documento |

Estas claves no nombran necesariamente la columna física del origen. Una referencia ausente/inactiva/corrupta/no acreditada o con nombre contradictorio conserva el valor como sugerir y omite Referencia; no aplica automáticamente texto con un ID anterior. Campos ordinarios mantienen copiar. Un fallo técnico devuelve error y no éxito parcial.

HTTP mantiene 200, validación 400, autenticación 401, origen ausente 404, sin campos compatibles 409 y fallo técnico 500. La matriz ejecutada observó 200/400/401/404 y la regresión conserva 409/500. Errores conservan Code/UserMessage y message técnico del catálogo. Meta.Metadata contiene Stage, Operation=consulta-previa.copiar-datos, TechnicalCode y TechnicalDetail controlados, junto a RequestId normalizado. No se serializan causas, SQL o mensajes del proveedor.

La metadata de captura pertenece a GET /api/PlantillaRadicado/listaPlantilla. NombreCampoDestino del preview no se usa como sustituto de esa lista: el puente debe suministrar al adaptador los campos reales de la captura.

Los otros seis endpoints del controller compartido se conservan; su inventario, casos y configuración global deben contrastarse en DOC final antes de publicar. Este documento no acredita esa validación por sí solo.

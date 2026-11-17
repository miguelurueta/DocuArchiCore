# Cambios técnicos de SCRUM-494

Antecedentes y mapeo: [resumen](01-Resumen.md) y [matriz](02-Matriz-Referencias.md). No cambia el escritor del alta ni se reparan registros históricos.

Models añade exclusivamente contexto interno de copia: identidad resuelta, alias, PK/plantilla/consecutivo, texto documental, nombre externo consultado por ID y estado de acreditación del mapeo. No se agregan propiedades a los DTO públicos.

Repository reutiliza el resolvedor compartido de SCRUM-491 y proyecta una fila mediante PK/plantilla/consecutivo, en tabla acreditada. LIMIT 2 permite rechazar cardinalidad incompatible. No fija rad_gestion ni confunde modalidad con dirección. Para entrante lee externo desde Remit_Dest_Interno_id_Remit_Dest_Int e interno desde Destinatario_Externo_id_Dest_Ext; saliente no recibe IDs inferidos. El catálogo externo se consulta por ID para contrastar nombre. Success=false y excepciones conservan Cause en DatabaseOperationDiagnostics, incluso si es nula. El motor legado no permite cancelar una consulta ya iniciada: se observa el token antes y después.

Service compara identidad y valores contra el detalle anterior. Las claves públicas siguen siendo las lógicas del formulario. Se parte de sugerir sin Referencia y sólo se pasa a copiar con ID positivo representable, dominio/estado válidos y coherencia suplementaria de nombre. Si cambió el nombre del catálogo o contradice el texto, conserva sugerencia; no busca ni cambia otro ID por nombre. Reutiliza la sobrecarga diagnóstica existente de IRemitDestInternoR. Los campos ordinarios mantienen el mapeo previo; la confirmación se calcula sobre campos que sí se aplican.

Controller conserva POST, DTO, autorización y resolución HTTP. Normaliza correlación, valida actor positivo y usa la proyección scoped de copia. La fábrica mantiene el catálogo, message y UserMessage, con metadata técnica controlada y causas/secundarios sólo en memoria. No modifica FromDescriptor global ni las fábricas de cuatro lecturas o anexo/relación. El logger no recibe contenido documental ni excepciones crudas; su fallo no transforma éxito en error.

La composición modular existente resolvió las capacidades sin nuevos registros en Program.cs. React, DTOs públicos y Abstractions no recibieron cambios de implementación.

[Fuentes y commits](Evidencias/fuentes-implementacion.json), [163 pruebas](Evidencias/pruebas-controladas.json), [LEG de 19 miembros](Evidencias/validacion-legibilidad.json) y [HTTP real](Evidencias/e2e-http-real.json). La revisión DOC estructural local se registra con fuentes finales; la aceptación arquitectónica completa sigue pendiente por casos reales sin candidato.

Los fallos inesperados de frontera usan Stage=preparation; las lecturas fallidas conservan lookup y los rechazos controlados validation. La revisión no atribuye una consulta SQL a un fallo previo de claims.

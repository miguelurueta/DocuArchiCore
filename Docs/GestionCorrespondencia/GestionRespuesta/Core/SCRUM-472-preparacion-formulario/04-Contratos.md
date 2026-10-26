# Contratos y compatibilidad

Contrato público: [05-Contratos-Api.md](05-Contratos-Api.md). Contratos internos nuevos son interfaces de lectura/política bajo `Core/Preparacion` en los repos responsables. No se acepta alias, empresa, actor, plantilla o destinatario autoritativos desde React.

Se conserva la API `/api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea`, sus firmas y consumidor React. Las firmas originales de correo/firmas/tipos mantienen su comportamiento; las nuevas sobrecargas diagnósticas son las que usa preparación. Se ejecuta regresión de estructura, tipos y firmas orquestadas; el correo se contrasta también con lectura real de configuración ausente (legacy empty frente a detailed configuration_missing).

AppResponses conserva `success`, `message`, `data`, `meta`, `errors`; meta.RequestId y errores Code/UserMessage mantienen casing existente. Los nuevos DTO usan JsonPropertyName explícitos en camelCase, sin modificar opciones globales. No se normalizan estados históricos ni se atribuye un enum universal a ESTADO_RESPUESTA.

La referencia no es un permiso ni un snapshot cliente confiable. No activa 06 ni operaciones 02–05. No se agregan endpoints ficticios de confirmación. La integración React corresponde al corte 11A.

Revisión documental posterior: el consumidor React legacy fue inspeccionado en el commit indicado en [06-Documento-Tecnico-Frontend.md](06-Documento-Tecnico-Frontend.md); no se encontró consumo de `/preparacion` en ese checkout. Las regresiones mencionadas arriba son evidencias históricas, sin nueva ejecución funcional en esta revisión. Firmas, DTOs y fronteras actuales están en [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md); pruebas documentales y límites en [08-Validacion-Documentacion.md](08-Validacion-Documentacion.md).

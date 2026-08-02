# Riesgos Y Compatibilidad

## Compatibilidad

El cambio debe ser compatible hacia atras:

- payload parcial sigue funcionando
- payload completo sigue funcionando
- contrato de respuesta no cambia salvo codigos funcionales ya existentes

## Riesgos

- Comparacion incorrecta por diferencias de formato puede marcar campos como modificados sin cambio real.
- Reglas compuestas pueden evaluarse con datos incompletos si no se fusionan valores actuales.
- Omitir reglas por confiar en frontend puede abrir falsos negativos.
- Ejecutar reglas de todos los campos puede mantener falsos positivos.
- Bug confirmado: editar `id_dest_ext=7` con `IDENTIFICACION=8920022106` sin cambio responde `409 TERCEROS_DUPLICIDAD_DETECTADA`.
- Bug confirmado: editar parcialmente solo `Municipio` o `CORREO_ELECTRONICO` responde `400 TERCEROS_EDITAR_REQUIRED_FIELD` por requeridos ya persistidos.
- La forma cruda del frontend con `modal/tercero/campos` no es el contrato backend directo y puede generar `400 TERCEROS_CREAR_VALIDATION` si no se mapea a `{ IdScript, Campos }`.

## Mitigaciones

- Comparar contra base de datos.
- Usar normalizacion consistente por metadata/tipo.
- Evaluar reglas por interseccion con campos participantes.
- Usar valores efectivos completos para reglas compuestas.
- Validar campos requeridos contra valores efectivos completos, no contra el subconjunto enviado en el payload parcial.
- Excluir el registro actual.
- Agregar E2E real de regresion para municipio-only, correo-only y payload completo con campos de regla sin cambio.
- Documentar y validar el mapper frontend: `ubicacion.pais/departamento/municipio` debe convertirse a `Pais/Departemento/Municipio` antes de llamar al backend.

## Rollback

Si la implementacion causa regresion, revertir el cambio de servicio/motor de reglas y conservar documentacion para reanalisis. No requiere cambio de datos si no se modifica persistencia.

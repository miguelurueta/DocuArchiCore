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

## Mitigaciones

- Comparar contra base de datos.
- Usar normalizacion consistente por metadata/tipo.
- Evaluar reglas por interseccion con campos participantes.
- Usar valores efectivos completos para reglas compuestas.
- Excluir el registro actual.

## Rollback

Si la implementacion causa regresion, revertir el cambio de servicio/motor de reglas y conservar documentacion para reanalisis. No requiere cambio de datos si no se modifica persistencia.


# Paridad legacy

La exploracion legacy encontro que la decision no nace del frontend. El flujo viejo consulta `tipo_doc_entrante.util_tipo_modulo_envio` para determinar el tipo de envio del tramite.

Referencia funcional legacy:

```sql
SELECT util_tipo_modulo_envio
FROM tipo_doc_entrante
WHERE id_Tipo_Doc_Entrante = @id_tipo_tramite
```

Semantica documentada:

- `1`: modulo workflow.
- `2`: modulo simplificado y modulo radicacion.
- `3`: solo soporte documental sin gestion.

Condicion equivalente:

```vb
tipo_envio_tramite = 2 Or tipo_envio_tramite = 3
```

Por paridad, el backend moderno debe obedecer `util_tipo_modulo_envio`. El parametro del frontend `tipoModuloRadicacion` no debe sobreescribir la configuracion persistida del tramite.

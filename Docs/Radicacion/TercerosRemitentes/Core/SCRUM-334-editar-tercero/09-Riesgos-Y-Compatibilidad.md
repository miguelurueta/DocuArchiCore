# Riesgos Y Compatibilidad

Compatibilidad:
- Se agrega endpoint `PUT`; no cambia el contrato de `POST /formulario` ni `POST /terceros`.
- `CrearAsync` mantiene contrato publico, pero ahora usa el pipeline compartido de validacion.
- La respuesta de editar usa el mismo `TerceroOperacionResponseDto` de crear.

Riesgos residuales:
- E2E live ya confirmo update dinamico en tabla de plantilla con `idScript=794`, plantilla `destinatario_externo`, primary key `id_dest_ext`, persistencia verificada y limpieza del registro creado.
- `UpdateDynamicWithValidationAsync` excluye duplicados usando filtros actuales; la cobertura unitaria valida que el filtro primary key viaja en `QueryOptions`.
- La API local estaba en ejecucion durante pruebas y bloqueo salida normal de build; se uso `OutDir` temporal como mitigacion.

Rollback:
- Revertir endpoint `PUT`, DTO `TerceroActualizarRequestDto`, `ActualizarAsync`, `ActualizarRegistroAsync` y pruebas asociadas.

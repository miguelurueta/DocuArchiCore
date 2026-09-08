# Riesgos Y Compatibilidad

Compatibilidad:
- Se agrega endpoint `PUT`; no cambia el contrato de `POST /formulario` ni `POST /terceros`.
- `CrearAsync` mantiene contrato publico, pero ahora usa el pipeline compartido de validacion.
- La respuesta de editar usa el mismo `TerceroOperacionResponseDto` de crear.
- El frontend legacy o React puede enviar payload completo; el backend tolera campos sin cambios.
- Clientes nuevos pueden enviar payload parcial; el backend completa validacion con la fila actual.

Riesgos residuales:
- E2E live ya confirmo update dinamico en tabla de plantilla con `idScript=794`, plantilla `destinatario_externo`, primary key `id_dest_ext`, persistencia verificada y limpieza del registro creado.
- `UpdateDynamicWithValidationAsync` excluye duplicados usando filtros actuales; la cobertura unitaria valida que el filtro primary key viaja en `QueryOptions`.
- La API local estaba en ejecucion durante pruebas y bloqueo salida normal de build; se uso `OutDir` temporal como mitigacion.
- La evaluacion de duplicidad/homonimia depende de que `camposModificados` use comparacion equivalente a la persistencia. Si normalizacion de tipos cambia, se deben ampliar pruebas focales.
- La confirmacion de homonimia queda atada a los candidatos detectados en la evaluacion actual. Si los datos cambian entre revision y confirmacion, el backend puede devolver `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
- Cambios de sufijo juridico sobre el mismo registro, por ejemplo `EMSA` a `EMSA S.A.S`, no necesariamente generan revision si no existe otro candidato distinto. Si negocio requiere auditoria de ese caso, debe agregarse una regla especifica distinta a homonimia entre terceros.

Rollback:
- Revertir endpoint `PUT`, DTO `TerceroActualizarRequestDto`, `ActualizarAsync`, `ActualizarRegistroAsync` y pruebas asociadas.

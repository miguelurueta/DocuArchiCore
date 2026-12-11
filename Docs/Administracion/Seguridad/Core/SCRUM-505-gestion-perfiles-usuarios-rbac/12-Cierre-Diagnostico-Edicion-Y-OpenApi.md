# Cierre del diagnostico de edicion y contrato OpenAPI

El error real de R13 por valores esperados obsoletos devolvia un mensaje generico. Se conserva HTTP 409, message/errors[].Code=RBAC_ESTADO_EN_CONFLICTO, Stage=concurrencia y Operation=comparar_metadatos. La fabrica existente precisa exclusivamente ese contexto sin causa de dependencia y sin confirmacion incierta:

- TechnicalCode: RBAC_METADATOS_ESPERADOS_DESACTUALIZADOS.
- UserMessage: Los datos esperados de nombre o descripcion no coinciden con el perfil actual. Vuelva a cargarlo y revise los cambios antes de guardar.
- TechnicalDetail identifica NombreEsperado o DescripcionEsperada discrepante, sin copiar valores privados, y confirma que no se modifico el perfil ni se registro el comando.

Los textos HTTP conservan tildes. No se atribuye una causa temporal o un operador que el sistema no conoce. Nombre/descripcion se comparan ordinalmente y NULL no equivale a cadena vacia. Contexto distinto o causa de dependencia conserva fallback; commit no confirmado conserva 503 y reconciliacion. No cambia request/response DTO ni se agregan consultas, SQL o columnas productivas. No hay eliminacion fisica.

Las seis acciones documentan los errores aplicables mediante ProducesResponseType con AppResponses<object>. Crear conserva 201 y declara 400/401/403/409/500/503; las otras cinco conservan 200 y agregan 404 a esos estados. El documento OpenAPI generado se inspecciona en prueba: seis rutas, esquemas JSON de respuesta, envelope existente y ausencia de DELETE. No se deduce un status runtime solo del atributo; las pruebas HTTP existentes acreditan los comportamientos observables.

Validacion: 206/206 correctas, cero omitidas, 16/16 APIs TCP con login real y fixture MySQL eliminado. Ocho casos nuevos: seis contextos de metadatos/causa/commit Production, una prueba del OpenAPI generado y una integracion MySQL con tres conflictos separados mas no-op/replay valido. Se observan correlacion respuesta/logs, sanitizacion y persistencia. El primer intento tuvo 205/206 por una consulta de comprobacion CONCAT devuelta como bytes en MySQL 5.1; se cambio solo la prueba a columnas tipadas y se conservo su resultado local. El runner recoge ahora stderr/exit code/TRX sin abortar por un mensaje de xUnit antes de cerrar la base.

La repeticion visible sobre docuarchi con el host primario actualizado en Production obtuvo tres 409: nombre obsoleto, descripcion esperada NULL incorrecta y nombre con mayusculas distintas. Pasaron 36 comprobaciones; perfil 9, vinculo 136 y ocho eventos se conservaron. Evidencia: [errores de edicion precisos](evidencias/errores-edicion-metadatos-precisos-reales.json). Aplican ERR-01..08, LEG-01..08 y DOC-01..08 enlazados en TRASPASO-REPOS.md. Evidencia vigente por requisito, por miembro/hash y commits en architecture-review.json; la aprobacion del cierre requiere completar sus gates y validacion final integrada.

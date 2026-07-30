# Reglas Criticas

- `confirmar=false` o ausente no persiste y retorna operación validada con confirmación requerida.
- `confirmar=true` persiste con transacción.
- `agrega` evita duplicados; si ya existe la relación retorna `duplicadoEvitado=true`.
- `remplaza` actualiza la relación previa del mismo hijo en la tabla de relación.
- Anexar expediente toma el expediente vigente del radicado origen.
- No se borran documentos ni expedientes.
- Los errores públicos no deben exponer SQL, rutas físicas, connection strings ni secretos.
- Los permisos se validan en backend con claims RA; `ra.radicado.editar` queda como equivalencia compatible.


# Documento tecnico frontend

No se publica endpoint ni DTO HTTP en este incremento. El consumo frontend queda fuera de alcance hasta que se implemente el caso de uso administrativo; entonces debera consumir `AppResponses<T>`, resolver `defaulalias` exclusivamente desde el JWT y no enviar alias desde la interfaz.

Los codigos internos disponibles son permisos `ADM_<DOMINIO>_<CAPACIDAD>` activos. No exponen datos de usuario, SQL ni detalles de conexion.

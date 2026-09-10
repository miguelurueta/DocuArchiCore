# Seguridad

- `[Authorize]` y validación de claims existentes permanecen obligatorios.
- El POST no considera `NombreGabinete`, `CampoRadicado`, `Radicado` o `SourceModule` como autorización.
- Se revalida la pertenencia radicado→gabinete antes de consultar.
- Se rechaza un gabinete manipulado antes de acceder al repositorio de documentos.
- CONSULTA no habilita agregar, editar, firmar, reemplazar ni eliminar; `CanDelete=false`.
- Los identificadores dinámicos provienen de metadata y patrones confiables.
- Logs/respuestas no contienen SQL, credenciales, tokens ni cadenas de conexión.


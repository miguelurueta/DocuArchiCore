# SCRUM-390 — Riesgos y compatibilidad

## Rollback

Revertir coordinadamente el controller/DI de `DocuArchi.Api` y la retirada en Core restaura el estado anterior sin tocar datos. No hay migraciones ni escrituras que revertir.

- Autenticación: el endpoint usa el esquema JWT y el orden `UseAuthentication`/`UseAuthorization` ya configurados por `DocuArchi.Api`; una solicitud sin credenciales termina en 401 antes del servicio.
- Despliegue: sólo `DocuArchi.Api` publica el endpoint. No existe proxy ni controller equivalente ejecutable en `DocuArchiCore`.
- Identidad: se exige una fila única y valores positivos; datos ambiguos producen 409.
- Tabla dinámica: `DAT_ADIC_TAR{RouteName}` se deriva de metadato persistido y pasa por allowlist de identificador; no proviene del HTTP.
- Cancelación: `IDapperCrudEngine.GetAllAsync` no recibe token en su firma; el repositorio lo comprueba antes y después de la lectura, por lo que no puede cancelar el comando SQL ya iniciado.
- Consistencia: son lecturas separadas sin snapshot transaccional; un cambio concurrente puede volver obsoleto el preview. El POST implementado relee y bloquea la tarea y rechaza cuando `StateId != tokenVersion`, sin escritura parcial.
- Compatibilidad: SCRUM-419 cambia de forma intencional el response `tokenVersion` de string hexadecimal a JSON number `Int64`. Los consumidores deben desplegarse coordinadamente; no existe unión de tipos ni compatibilidad temporal con hashes.

La corrección de host no modifica las consultas ni reglas ya cubiertas por el E2E live de SCRUM-390. La validación focal de esta corrección comprueba build, Swagger, 401, assembly único, DI y contratos; no se ejecuta contra producción.

SCRUM-417 agrega un consumidor interno de estas lecturas. Conserva el riesgo de obsolescencia del
preview: el POST futuro debe revalidar autorización, tarea, relación y token. La política no trata
el GET como autorización de ejecución y no escribe estado Workflow ni Radicación.

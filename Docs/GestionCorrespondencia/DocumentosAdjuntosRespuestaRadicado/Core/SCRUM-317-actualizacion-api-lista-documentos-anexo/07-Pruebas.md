# Pruebas

## Ejecutadas

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado: correcto, 1 warning existente de paquete.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "DocumentosAdjuntosRespuesta|SolicitaDocumentosAdjuntosRespuestaRadicado"
```

Resultado: 13 pruebas correctas.

## Cobertura focal

- Claim `defaulalias` faltante.
- Claim `usuarioid` no numerico.
- Ruta legacy exitosa.
- Ruta canonica exitosa.
- Respuesta `403` por acceso denegado.
- Normalizacion de pagina, pageSize y sort.
- Repository usa `ra_anexos_respuesta`, filtro por respuesta, limit, offset y sort.

## E2E

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target gestion-correspondencia
```

Resultado: `needs_input`; el agente descubrio la ruta `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos` y solicito `idRespuestaRadicado`.

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target gestion-correspondencia
```

Dato usado inicialmente: `idRespuestaRadicado=2200466700018` en `config.local.json` de forma temporal durante la ejecucion.

Resultado: login OK, contrato `AppResponses` valido, endpoint ejecutado con ruta `/api/gestion-correspondencia/respuestas/2200466700018/documentos-adjuntos`, respuesta HTTP `403`. Ese intento queda como evidencia de dato tecnico incorrecto: `2200466700018` es radicado de negocio, no `ID_RESPUESTA_RADICADO`.

Reportes:

- `Tools/e2e-agent/reports/api-e2e-auto-20260705T052231Z-gestion-correspondencia/api-e2e-auto-20260705T052231Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-auto-20260705T052342Z-gestion-correspondencia/api-e2e-auto-20260705T052342Z.summary.json`

## E2E real con dato corregido

Contexto tomado de pruebas reales previas:

- Base URL: `http://localhost:5000`.
- Login real via `Tools/e2e-agent/config.local.json`.
- Claims reales usados por el token local: `defaulalias=DA`, `usuarioid=141`.
- Radicado de negocio solicitado: `2200466700018`.

Validacion de fuente de verdad:

```sql
SELECT rr.ID_RESPUESTA_RADICADO, rr.RADICADO, COUNT(ar.id_anexo_respuesta) AS anexos
FROM ra_respuesta_radicado rr
LEFT JOIN ra_anexos_respuesta ar
  ON ar.ra_respuesta_radicado_ID_RESPUESTA_RADICADO = rr.ID_RESPUESTA_RADICADO
WHERE rr.RADICADO = '2200466700018'
GROUP BY rr.ID_RESPUESTA_RADICADO, rr.RADICADO;
```

Resultado real: `RADICADO=2200466700018` corresponde a `ID_RESPUESTA_RADICADO=552` y tiene `2` anexos.

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target "respuestas/{idRespuestaRadicado}/documentos-adjuntos"
```

Resultado: `passed`, 1 paso planificado, 0 inputs faltantes.

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target "respuestas/{idRespuestaRadicado}/documentos-adjuntos" --input-file "Tools\e2e-agent\reports\api-e2e-auto-20260705T054423Z-respuestas-idrespuestaradicado-documentos-adjuntos\api-e2e-auto-20260705T054423Z.inputs.json"
```

Resultado: `passed`; login real OK, token presente, endpoint ejecutado con ruta `/api/gestion-correspondencia/respuestas/552/documentos-adjuntos`, HTTP `200`, contrato `AppResponses` valido, 0 warnings, 0 failures.

Verificacion directa de body con el mismo login E2E:

- `success=true`
- `meta.Status=success`
- `IdRespuestaRadicado=552`
- `TotalRecords=2`
- `Items=2`
- primer item: `IdAnexoRespuesta=168`, `IdImagen=9989`, `Gabinete=CORRESPO`

Reportes:

- `Tools/e2e-agent/reports/api-e2e-auto-20260705T054423Z-respuestas-idrespuestaradicado-documentos-adjuntos/api-e2e-auto-20260705T054423Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-auto-20260705T054430Z-respuestas-idrespuestaradicado-documentos-adjuntos/api-e2e-auto-20260705T054430Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-auto-20260705T060701Z-respuestas-idrespuestaradicado-documentos-adjuntos/api-e2e-auto-20260705T060701Z.summary.json`

Nota operativa local: al ejecutar la API como DLL para E2E se desactivo el provider `Logging:EventLog` solo en variables de entorno del proceso de prueba, porque Windows EventLog rechazaba escritura para el usuario local y cerraba conexiones durante login. Esto no cambia codigo ni configuracion versionada.

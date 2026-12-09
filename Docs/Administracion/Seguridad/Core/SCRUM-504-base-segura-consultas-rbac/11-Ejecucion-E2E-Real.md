# Ejecución real de SCRUM-504

El backend arrancó en Production desde los repositorios canónicos después de `opsxj:orchestrate:local-delivery -- SCRUM-504 -Stage development -NonInteractive`. La entrega compiló la solución y conservó las modificaciones ajenas de configuración. Se guardaron commits locales; no se hizo push, merge remoto ni cambios a CI.

| Verificación | Resultado | Evidencia |
|---|---|---|
| Administrador, lector, ocho rutas, contratos, menú, paginación y unión de perfiles | 71 pasos correctos con tres identidades; sin fallos | [Login real completo](evidencias/e2e-login-real-completo.json) |
| Token ausente e inválido en ocho rutas | 16 casos correctos; envelope seguro en Production | [HTTP 401](evidencias/http-401-ocho-rutas-real.json) |
| JWT previo y permiso vigente | 200 antes, 403 tras retirar el permiso, JWT nuevo sin claim, 200 al restaurarlo | [Transición restaurada](evidencias/jwt-previo-revocacion-real.json) |
| Integración del backend sobre MySQL 5.1.37-community | 12/12 correctas, sin omisiones, en base sintética exclusiva eliminada | [Proveedor real](evidencias/integracion-mysql51-real.json) |

Las doce pruebas de integración son una nueva ejecución de casos ya incluidos en los 65 casos únicos previos; no suman doce pruebas únicas adicionales. Comprueban consultas reales, ocho rutas HTTP con servicio/repositorio, unión de orígenes, autoridad vigente, propagación de causa, rollback de mutación ante fallo del evento, idempotencia global, replay y concurrencia.

El tercer usuario, 136, tenía acceso vencido desde 2026-12-06 y produjo el fallo histórico conservado en e2e-login-real-parcial.json. Después de proponer una ampliación hasta 2026-12-09, el usuario indicó «continua». Se aplicó únicamente ese cambio de vigencia y se verificó su persistencia desde otra conexión. Conserva cero asignaciones RBAC y su contraseña. Su login real pasó; las ocho consultas devolvieron 403, y el menú Administrador permaneció oculto. [Cambio de vigencia](evidencias/vigencia-identidad-negativa.json).

La transición temporal del lector modificó únicamente el enlace ADM_RBAC_CONSULTAR de E2E_RBAC_CONSULTA_A creado en este ticket. La restauración se ejecutó en finally y se comprobó con HTTP y login nuevo. El administrador y el usuario negativo conservaron sus asignaciones.

Para repetir el recorrido completo con las identidades vigentes y el host dedicado activo:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum504 -- --config config.scrum504.local.json
```

El runner no instala esquema ni cambia vigencias. Las credenciales, tokens, logs privados y perfil del host permanecen fuera de Git. Las evidencias públicas contienen resultados y códigos controlados. La matriz de lectura está completa. El cierre documental vigente se acredita por separado en architecture-review.json; estas pruebas no aprueban las APIs futuras de SCRUM-505/506.

La entrada E2E de node:test también se ejecutó: una prueba correcta, cero fallos y cero omitidas; comprobó tres perfiles, unión exacta, orígenes completos y los 16 casos 401. Repite los mismos 71 pasos de la matriz; no representa 71 casos funcionales adicionales.

```powershell
$env:RUN_SCRUM504_RBAC_LIVE_E2E='1'
$env:E2E_CONFIG=(Resolve-Path Tools/e2e-agent/config.scrum504.local.json).Path
node --test Tools/e2e-agent/test/scrum504RbacConsultas.live.e2e.test.js
```

La nota `sourcePendingNotes` del runner se conserva tal como fue emitida: el runner de lectura no ejecuta revocaciones. Ese caso quedó cubierto por la evidencia externa `jwt-previo-revocacion-real.json`, con restauración comprobada; no queda un pendiente de aceptación por esa nota.

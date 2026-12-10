# Matriz E2E real por API — SCRUM-505

16/16 APIs correctas, 64 solicitudes HTTP TCP al ejecutable real en Production, sin reemplazar autenticación, middleware, servicios, repositorios, fábrica de conexión ni DapperCrudEngine. El JWT se obtuvo por el login real del usuario 141 en el host configurado; no se fabricaron tokens. Las denegaciones usan el login real del usuario 136 sin capacidades y solicitudes sin token.

Las operaciones RBAC se ejecutan en una base MySQL 5.1.37-community sintética con nonce y propietario. La persona destinataria 142 y los datos de autoridad de esa base son de fixture. Las conexiones del host aislado apuntan al fixture; no se ejecutan comandos RBAC ni aprovisionamiento en docuarchi. Login y menú reales se verifican además mediante la matriz reutilizada independiente (71 pasos + 4 comprobaciones, tres identidades).

El perfil creado permanece vacío: el impacto efectivo esperado de este recorrido es cero. Los casos con permisos efectivos ganados/perdidos, vías alternativas, concurrencia y más de PageSize permanecen en las 116 pruebas de backend, aprobadas en la misma ejecución. No atribuir esos casos al recorrido TCP de perfil vacío.

Base de rutas: `/api/administracion/seguridad/rbac`.

| API | Objetivo | Método y ruta | Comprobación real | Resultado |
|---|---|---|---|---|
| R01 | Listar perfiles | `GET /perfiles` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R02 | Consultar detalle y revisión del impacto | `GET /perfiles/{perfilCodigo}` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R03 | Listar permisos | `GET /permisos` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R04 | Consultar permisos asignados al perfil | `GET /perfiles/{perfilCodigo}/permisos` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R05 | Consultar usuarios vinculados al perfil | `GET /perfiles/{perfilCodigo}/usuarios` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R06 | Consultar perfiles del usuario y vínculo exacto | `GET /usuarios/142/perfiles?PerfilCodigo={perfilCodigo}` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R07 | Consultar permisos efectivos del usuario | `GET /usuarios/142/permisos-efectivos` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R08 | Asignar perfil al usuario | `POST /usuarios/142/perfiles/{perfilCodigo}/asignar` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R09 | Revocar perfil del usuario | `POST /usuarios/142/perfiles/{perfilCodigo}/revocar` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R12 | Crear perfil vacío e inactivo | `POST /perfiles` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R13 | Editar metadatos del perfil | `PATCH /perfiles/{perfilCodigo}` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R14 | Activar perfil | `POST /perfiles/{perfilCodigo}/activar` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R15 | Desactivar perfil | `POST /perfiles/{perfilCodigo}/desactivar` | Cambio, lectura posterior, replay, 403 sin capacidad y 401 sin token; evento único verificado por SQL | PASS |
| R16 | Consultar auditoría | `GET /auditoria?PerfilCodigo={perfilCodigo}` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R17 | Consultar catálogo contextual de permisos | `GET /perfiles/{perfilCodigo}/catalogo-permisos` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |
| R18 | Buscar usuarios para selección | `GET /usuarios` | 200 con contrato; 403 sin capacidad y 401 sin token | PASS |

Los seis comandos confirman los estados esperados. Crear devuelve 201, los demás 200 y el replay conserva el HTTP original. Editar reemplaza nombre/descripción, activar/desactivar cambian el perfil, asignar/revocar cambian únicamente el vínculo. Se observa cada cambio con GET antes de continuar. La consulta de auditoría devuelve seis eventos.

La lectura SQL independiente confirma un evento por clave de cada comando (no por replay), actor 141, estados, HTTP original y resultado durable; también perfil final inactivo/editado, vínculo revocado con autoría/fechas, seis eventos totales y conservación del acceso por los demás perfiles. El host se detuvo y el fixture se eliminó con propietario verificado.

## Ejecución reutilizable

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum505-rbac-mysql.ps1 -PrivateConfigPath <conexion-local-privada> -RealLoginConfigPath <configuracion-e2e-privada> -HostPrivateConfigPath <configuracion-host-privada> -NoBuild
```

Sin `-NoBuild` el runner compila el proyecto de pruebas y sus referencias en el directorio dedicado. Si se usa `-NoBuild`, la compilación debe corresponder a las fuentes revisadas. Los dos parámetros de login/host se proporcionan juntos. El runner ejecuta primero las 116 pruebas; cualquier fallo, omisión, API faltante o limpieza fallida impide PASS. La configuración debe provenir del entorno local, nunca del repositorio. Los tokens solo se conservan en memoria y los informes no incluyen claves de idempotencia, cuerpos, contraseñas ni conexiones.

## Evidencias y límites

- [Resultados HTTP por API y correlaciones](evidencias/e2e-http-por-api.json).
- [Regresión con tres logins reales](evidencias/regresion-login-real.json).
- [Suite backend y hashes de fuentes](evidencias/resultados-pruebas.json).
- Runner: `Tools/e2e-agent/run-scrum505-rbac-http.cjs`, reutilizando auth/httpClient y validación de envelope existentes.

No ejecuta navegador React ni acredita despliegue productivo, rendimiento, fallos físicos del servidor ni SQL aplicado en un ambiente destino. R10/R11 son futuras APIs de SCRUM-506 y no forman parte de las 16 rutas implementadas.

## Ejecucion posterior: precision de error de creacion

La correccion del mensaje de codigo existente conserva el recorrido 16/16 APIs y 64 solicitudes, y agrega cuatro casos: suite actual 120/120 sin omisiones. El runner exige al menos 120 casos. Los conteos 116 de la descripcion inicial corresponden a la ejecucion anterior conservada como antecedente. El contrato y las pruebas nuevas se describen en 09-Precision-Error-Crear-Perfil.md.

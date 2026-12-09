# Suite E2E de consultas RBAC SCRUM-504

La suite reutiliza `Tools/e2e-agent`: login y extracción de JWT, perfiles locales, cliente HTTP, esquema/runner de escenarios y reportes JSON/HTML. No cambia el backend ni instala tablas, perfiles o permisos. Los únicos POST son el login existente y la lectura de menú autenticado.

Estado local posterior: [tres perfiles preparados con identidades existentes y bootstrap canónico](10-Perfiles-E2E-Preparados.md). Se usa `config.scrum504.local.json` para conservar los perfiles ajenos de `config.local.json`; la guarda de provisión detiene el login hasta completar el destino.

## Archivos y responsabilidades

| Archivo bajo Tools/e2e-agent | Responsabilidad |
|---|---|
| `scenarios/scrum-504-rbac-administrador.scenario.json` | Ocho GET permitidos, parámetros inválidos 400, recursos inexistentes 404 y menú. |
| `scenarios/scrum-504-rbac-consulta.scenario.json` | Siete GET permitidos, auditoría 403 y menú. |
| `scenarios/scrum-504-rbac-sin-capacidades.scenario.json` | Ocho GET denegados, permisos enviados por query/header sin efecto y menú. |
| `src/scrum504RbacE2e.js` | Contrastar identidad/ámbito, permisos ADM exactos, proyecciones, paginación, unión/orígenes y 16 comprobaciones de autenticación. Consume el runner declarativo existente. |
| `run-scrum504-rbac.cjs` | Comando del ticket: modo seco por defecto o ejecución real explícita, con reportes del agente existente. |
| `test/scrum504RbacConsultas.live.e2e.test.js` | Entrada `node:test` para el recorrido real, deshabilitada por defecto. |
| `test/scrum504RbacConsultas.test.js` | Pruebas locales del runner y sus oráculos, incluida integración con HTTP real hacia un servidor doble. No equivalen a aceptación del backend. |
| `examples/scrum504-rbac.config.example.json` | Ejemplo sin secretos reales; IDs, módulo, alias y fixture son ilustrativos y se deben contrastar con el destino. |

## Fixture y configuración

Usar un destino de pruebas preparado y estable. La API debe contener SCRUM-504 y tener configurado `Administracion:Rbac:Ambitos` para la identidad de Gestión utilizada. El ejemplo no acredita que módulo 7, nombre Gestión o los IDs ilustrativos existan en un destino real.

Reutilizar `config.local.json` ignorado por git, incorporando `authProfiles` y la sección `scrum504Rbac` del ejemplo. Mantener las credenciales en las variables locales referenciadas: `E2E_RBAC_ADMIN_USER/PASSWORD`, `E2E_RBAC_READ_USER/PASSWORD` y `E2E_RBAC_DENIED_USER/PASSWORD`. El runner conserva el login URL/tokenPath del agente; no fabrica ni modifica JWT.

Configurar tres identidades distintas y sus conjuntos completos de permisos ADM esperados. El administrador necesita `ADM_RBAC_CONSULTAR` y `ADM_RBAC_AUDITORIA_CONSULTAR`; el lector consulta sin auditoría; el tercero carece de ambas capacidades. Otros permisos ADM se declaran expresamente: la comparación de conjuntos rechaza permisos adicionales, faltantes y duplicados. `uid=usuarioid`, empresa, módulo, nombre y alias deben coincidir con lo esperado; arrays en claims escalares y cualquier `pur` se rechazan antes del negocio de esa identidad.

El destinatario del fixture debe tener al menos dos perfiles activos y un permiso ADM compartido entre ellos. Declarar sus códigos y un permiso de origen múltiple. El catálogo debe permitir comprobar una segunda página. Los códigos/IDs inexistentes deben estar realmente ausentes; el runner no los reserva ni borra registros para producir un 404.

La paginación se verifica con tamaño 1: total estable, ausencia de duplicados, conteo de filas completo y página posterior vacía que conserva Total. Se calculan los permisos esperados desde R06 y R04: persona, perfil y relaciones activos, y permiso ADM activo. Se exige igualdad con R07 y con todos los perfiles de origen. `maxPaginas` acota el recorrido (defecto 30, configurable 2..100); superar el límite falla la prueba, no produce un PASS parcial.

El menú se contrasta con el nodo exacto `ADM-PR-00` y `VisibleNode=1`, conforme al DTO existente; no se deduce visibilidad por encontrar la palabra administrador en cualquier texto. Configurar `menuAdministradorVisible` por identidad según el fixture.

## Comandos

Desde la raíz del coordinador, validar escenarios sin configuración ni llamadas de red:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum504:dry
```

Ejecutar las pruebas locales del runner:

```powershell
npm.cmd --prefix Tools/e2e-agent run test:scrum504
```

Ejecutar el recorrido con login real una vez completada la configuración local del destino:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum504 -- --config config.scrum504.local.json
```

El `--prefix` ejecuta el script dentro de `Tools/e2e-agent`; allí se resuelve ese path relativo. Alternativamente, usar la entrada de test existente:

```powershell
$env:RUN_SCRUM504_RBAC_LIVE_E2E='1'
$env:E2E_CONFIG=(Resolve-Path Tools/e2e-agent/config.scrum504.local.json).Path
node --test Tools/e2e-agent/test/scrum504RbacConsultas.live.e2e.test.js
```

`E2E_CONFIG` permite indicar otro archivo para la entrada `node:test`. El comando real termina con código 1 si falla una comprobación y 2 ante un problema de configuración/reporte. Los escenarios también se pueden inspeccionar con `scenario:dry`; ejecutarlos sueltos no incluye todas las aserciones adicionales del comando de matriz.

## Evidencia y límites

La ejecución real escribe reportes con el `reporter` existente en `Tools/e2e-agent/reports/`, ignorado por git. Conserva estados, pasos, correlaciones, conteos, verificaciones y códigos de fallo controlados. No conserva JWT, credenciales, muestras de fichas, IDs resueltos en paths ni cuerpos de errores del proveedor. La configuración completa no se escribe al reporte.

La propiedad `outcome=passed` acredita la matriz de lectura ejecutada, no una transición de concesiones. La revocación con JWT previo se ejecutó posteriormente mediante un control externo acotado y restaurado, con evidencia separada en [ejecución real](11-Ejecucion-E2E-Real.md): este runner no modifica asignaciones ni crea endpoints de SCRUM-505/506. La integración MySQL del backend cubre esa lógica por separado. Las pruebas locales del runner y el modo seco tampoco sustituyen login real, base real o navegación React.

El estado de construcción, las pruebas ejecutadas y sus hashes se conservan en `evidencias/construccion-e2e-scrum504.json`; la aceptación E2E viva no se marca aprobada sin ejecutar el destino correspondiente.

La matriz real pasó los 71 pasos y la entrada node:test pasó sin omisiones; ver [evidencia actual](11-Ejecucion-E2E-Real.md).

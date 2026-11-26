# SCRUM-503 — Verificación del listado y menú de cinco opciones

Estado vigente 029: [55 comprobaciones reales correctas](24-Resultados-E2E-Reales.md), sobre Kestrel y bases existentes, sin ejecución de opciones. OpenAPI, autenticación, cinco orígenes, aislamiento, menú, descriptores y alias histórico verificados. Los apartados siguientes conservan la evolución y resultados aislados previos; la evidencia 029 reemplaza sus pendientes de API/OpenAPI/E2E backend. Navegador/handlers y publicación siguen separados.

Estado: plan corregido por [instrucción del usuario y video](14-Ajuste-Menu-Cinco-Opciones.md). Evidencia 021 conserva el primer bloque. [023](Evidencias/023-implementacion-http-production-mysql.json) registra la batería ampliada: 89 correctas, cero fallos y una omitida preexistente; incluye HTTP serializado en TestServer Production con dobles explícitos. Después se sustituyó esa prueba omitida por integración real MySQL aislada: una correcta, cero fallos y cero omitidas. No se volvió a ejecutar toda la batería tras ese cambio exclusivo del test. API desplegada y E2E supervisadas permanecen pendientes. Las consultas históricas 009/015/016 fueron metadatos; las columnas aprobadas existen, sin acreditar autorización runtime. 018/019 son checkpoints anteriores al ajuste y 020 documenta esta corrección estática.

## Reutilización conservada

[08-Inventario-E2E-Reutilizable.md](08-Inventario-E2E-Reutilizable.md) conserva inventarios 002/003/007 y fuentes 008. Reutilizar runners SCRUM-392/405/407 y casos de integración tipología SCRUM-500 donde corresponda, con datos/casos expresamente acordados. No ejecutar automáticamente pruebas históricas ni reutilizar sus PASS.

El Fact vacío/Skip de ListaDocumentosRadicadosRepositoryIntegrationTests.cs fue sustituido por una prueba con MySQL 8.0.36 desechable y DapperCrudEngine real. Verifica filas/total con dos radicados del mismo gabinete, casing/alias de relación, paginación, ámbitos de anexos y un filtro permitido de presentación. No accede a la base del sistema ni acredita aún PR/DA/MIG.

Corrección de cobertura según [17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md): la prueba del resolutor de Producción utilizará el contexto con expediente del módulo de origen. Se retira el caso supuesto de consulta válida de PR sin expediente. El listado se verifica por datos/referencias, aislamiento, compatibilidad y menú; no se incorporan pruebas nuevas de políticas de expediente/niveles/acciones que corresponden a los módulos. Esta corrección documental no ejecuta nuevos tests ni altera los resultados 021/023.

## Bloque de referencias ejecutado

[025](Evidencias/025-resolutores-referencias-pruebas.json) conserva 158 pruebas correctas, cero fallos y cero omitidas, con archivos/hashes y TRX. Los tres resolutores nuevos y el servicio de contexto son reales en el host HTTP Production; identidad WF no invocada y guard de eliminación son dobles explícitos. Los casos de fallos/forma usan motor estricto; el caso HTTP+MySQL usa DapperCrudEngine real y contenedor MySQL 8.0.36 desechable. Se comprueban seis recorridos HTTP PR/DA/MIG×operacional/Consulta, clave compuesta PR ambigua, contradicción MIG/gabinete, ID unsigned máximo, predicado interno no enlazable desde JSON, filtros ID no sustituibles y gabinete sin ENLASE/otras columnas opcionales. Producción usa expediente 575 sintético.

El mismo contenedor provoca un error MySQL 1146 controlado; ambas fachadas conservan HTTP/código/mensaje propios y publican diagnóstico seguro/correlacionado sin SQL o nombres de tabla. El resultado interno conserva causa/cadena con JsonIgnore. Se verifica la compatibilidad del modo WF de Consulta y los cinco resolutores únicos en scopes reales.

El primer intento falló por la dependencia WF ausente del host y una expectativa antigua de dos resolutores; las correcciones del test están identificadas. Dos tests ajenos de contexto Workbench con conexión privada no configurada se omitieron en ese primer filtro amplio y se excluyeron expresamente del filtro final. No se utilizaron conexiones locales privadas, datos de negocio ni API desplegada. E2E supervisadas, OpenAPI y revisión final permanecen pendientes.

## Matriz vigente pendiente

| Caso | Resultado exigido | Tarea |
|---|---|---|
| Aislamiento | Filtros/casing/aliases no cambian relación confiable; filas y total concuerdan en dos radicados del gabinete. | 4.8, 6.6/6.9 |
| Contexto | ID/gabinete/origen y referencias aplicables conservados aunque CanDelete=false. PR/DA/MIG acreditan fuentes propias y alias histórico sigue compatible. | 4.9–4.13, 6.3/6.9 |
| Menú | Cinco textos exactos y orden del video, MenuActions planas/documento_menu; sin Ver documento, grupo avanzado ni restaurar/eliminar versión. | 4.21, 6.3/6.10 |
| Contrato mínimo | No DocumentActions ni estados/permisos/propietarios/maestros adicionales; UserClaims no se amplía. CanDelete/guard existente compatible. | 6.3/6.10 |
| Versiones/configuración | Ausente/1 y 2 compatibles; no soportada produce error de validación compatible; tabla/solo filas/vacío mantienen forma y contexto. | 4.7, 6.3 |
| Despacho FE | Cada entrada llega a su módulo, sin fallback genérico para las nuevas; módulo deniega/autoriza por su política, no por datos del listado. | FE-03/06/07, tarea 5.3 |
| Tipología | Catálogo/PATCH exactos, respuesta persistida/no-op/null/error y contexto originador. La prueba no amplía GR/otros módulos. | 6.11, FE-04 |
| Eliminar | Integración DELETE y política vigentes intactas; CanDelete no condiciona otras opciones. DELETE real adicional solo sobre datos acordados. | 6.12 |
| Lectura pura | Listar no invoca módulos ejecutores ni preparadores/SQL-XML/archivo/auditoría de escritura. | 6.17 |
| Errores | HTTP/Code/message compatibles, causa disponible sanitizada, requestId/correlación y Production según ERR-01..08. | 6.13, 7.3 |
| E2E | Supervisión, entorno/commits, datos permitidos, esperado/obtenido, efectos y PASS/FAIL/pendiente propios. | 6.7/6.14 |

Las validaciones internas de firma/versiones/reemplazo pertenecen a sus módulos. Este listado debe probar que no las sustituye ni concede autoridad por el menú. No se exige ejecutar/restaurar/eliminar versiones desde el listado para certificar sus cinco entradas. Si se conecta una operación real, su módulo conserva autorización/validación y evidencia propia.

Las tareas y [criterios activos](13-Plan-Tareas-Y-Aceptacion.md) reemplazan la matriz anterior preservada con hashes en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json. Ninguna validación estática se declara build/contract test/E2E ni PASS ERR/LEG/DOC de implementación.

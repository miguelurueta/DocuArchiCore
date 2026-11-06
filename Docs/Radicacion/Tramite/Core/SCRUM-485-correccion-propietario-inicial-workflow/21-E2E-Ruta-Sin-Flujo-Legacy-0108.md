# SCRUM-485 — E2E de ruta sin flujo frente al legado 0108

Fecha: 2026-11-03. Caso de la matriz 19.4 autorizado por el usuario, con referencia registrada en el módulo viejo y parámetros visibles en `prueba-ruta.png`. Continúa la [E2E con flujo](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). No modifica código productivo, configuraciones ni documentos históricos; reutiliza las fuentes y binarios previamente verificados de SCRUM-485.

## Configuración comprobada y entrada

| Dato | Valor comprobado |
|---|---|
| Referencia legacy | 2600466700108, tarea 1099 |
| Trámite | 296 — FACTURA SERVICIOS PUBLICOS |
| Plantilla / modalidad backend | 67 / util_tipo_modulo_envio=2 |
| Ruta / flujo configurado | 9 / ID_WF_FLUJOS_TRABAJO nulo |
| Requiere respuesta / módulo de respuesta | 0 / 0 |
| Fecha documental / vencimiento / folios | 2023-04-25 / 2026-11-06 / 2 |
| Estado Workflow de referencia | Actividad 91, propietario 137, flujo 0, nodo 0, marcador 1 |

La entrada moderna se construyó desde la captura actual de 0108 y se contrastó con los campos visibles de la imagen: trámite, fechas, folios, anexos, asunto, población y medio de recepción. Se enviaron el trámite 296 y flujo vacío/0; no se reutilizó el flujo 22 de la prueba anterior. Se conservaron las diferencias modernas declaradas de TipoRadicado obligatorio y PLACA dinámica del fixture anterior, independiente de interna/externa.

La consulta inicial no encontró otro activo del mismo radicador y plantilla. Esta ejecución no envió 0107 a pendiente ni modificó estados anteriores para liberar el contexto; no atribuye los cambios anteriores de esos documentos a este arnés.

## Ejecución y comparación

```powershell
node Tools/e2e-agent/run-scrum485-route.cjs --live --current-test-db
```

Se ejecutó la API completa en Production, con login real y las bases DA/WF actuales del equipo. El arnés verifica hashes de 14 fuentes productivas y coincidencia de los ensamblados de API, hermanos y pruebas. Los HEAD registrados son bases de procedencia; las correcciones locales no se presentan como commits publicados. No se utiliza Docker ni se reconstruyen fuentes intactas para este caso.

| Resultado | Valor observado |
|---|---|
| Radicado moderno conservado | 2600466700109, id_Radicado 1002 |
| Estado DA / tarea Workflow | 283 / 1100 |
| POST registrar-entrante | HTTP 200, success=true |
| GET transiciones de tarea | HTTP 200, success=true |
| Comprobaciones | 23 aprobadas, 0 fallidas |
| Ruta / flujo / nodo | 9 / 0 / 0 |
| Actividad / propietario / marcador / recuperación | 91 / 137 / 1 / 0 |
| Estado DA y vínculos | Estado 0, vínculo confirmado con tarea 1100 |
| Plantilla / registro general | Flag_Flow=7 / Flag_Flow=0 |
| Respuesta / auditoría de respuesta | Cero registros en ambos, conforme a requiere_respuesta=0 |
| Referencia legacy | Ocho grupos sin cambios entre captura inicial y final |

Se contrastaron ocho grupos: RAD_GESTION, ra_registro_general_radicacion, ra_respuesta_radicado, ra_rad_estados_modulo_radicacion, ra_log_respuesta_radicado, INICIO_TAREAS_WORKFLOW, ESTADOS_TAREA_WORKFLOW y DAT_ADIC_TARCONTABILIDADCCV. Ambos tienen cardinalidades 1/1/0/1/0/1/1/1 y se compararon 100 columnas presentes. Fechas y demás datos documentales equivalentes se comprobaron contra la entrada y la referencia, diferenciando los nuevos identificadores, fechas operativas, estado activo frente a referencia pendiente y selección moderna.

## Diferencia adicional revisada: cero frente a NULL

El reporte original conserva estado `passed_checks_with_differences`: aprobar las 23 comprobaciones no demuestra igualdad literal de todas las columnas.

| Tabla y campo | Legacy 0108 | Moderno 0109 | Diagnóstico comprobado |
|---|---|---|---|
| RAD_GESTION.id_tipo_flujo_workflow | 0 | NULL | RegistroPlantillaBuilder.ResolveQ03Values convierte un flujo no positivo a nullable y, si no hay valor alternativo en Campos, inserta NULL. |

Fuentes revisadas:

- MiApp.Repository, `Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs`: resolución de tipoFlujo y escritura de la columna.
- MiApp.Services, `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`: ausencia de flujo consumida con `?? 0` para registrar la tarea por ruta.
- MiApp.Repository, `Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs`: lectura de flujo desde la configuración del trámite con COALESCE a cero.
- DocuArchiNet, `radicador/Class_plantillas_radicacion.vb`, Retorna_id_flujo_trabajo_radicado y lectura de la estructura documental: IsNull produce cero.
- DocuArchiNet, `radicador/ClassRadicador.vb`, Solicita_id_flujo_plantilla_radicado: IsNull también produce cero; se localizaron consumidores en WebFormConsultaRadicacion.aspx.vb.

La consulta moderna de conectores funcionó y las tablas Workflow conservaron los ceros. En las lecturas legacy inspeccionadas, NULL se normaliza a cero. **No se demostró un fallo funcional causado por esta diferencia, ni se certifican por ello todos los consumidores legacy.** Se conserva como diferencia de representación a decidir si se exige paridad literal; no se corrigió el builder ni se reparó 0109 durante esta prueba. El análisis es por inspección de código y HTTP moderno, no una ejecución de la interfaz legacy sobre 0109.

## Límites y evidencias

El radicado 0109 queda activo y conservado para revisión. No se ejecutó el POST de terminación; el envío inicial con marcador 1 sigue dependiendo de SCRUM-487. Este caso amplía la matriz tipo_tramite=1 sin declarar todos los trámites cubiertos. No hubo publicación ni merge.

Evidencias propias: `Evidencias/e2e-real-ruta-0108-vs-0109-2026-11-03.json` conserva el reporte original; `Evidencias/analisis-ruta-0108-vs-0109-2026-11-03.json` registra la clasificación posterior de NULL frente a cero y las fuentes contrastadas. Las capturas completas y el payload con datos documentales permanecen privados bajo .tmp.

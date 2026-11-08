# SCRUM-490 — Resultado operativo y salida real de API

Ejecución finalizada el 2026-11-07T19:53:08.659Z. Un test operativo aprobado, 48 comprobaciones aprobadas, ninguna fallida. Los 13 requests funcionales respondieron HTTP 200. Autenticación real y API completa en Production con los commits de SCRUM-490 contra las bases locales operativas DA/WF; no se usaron servicios simulados ni esquemas sintéticos para este ciclo. No acredita ejecución UI React.

El usuario autorizó explícitamente: «autorizado pero debes de damrme el resultado real y la salida real de la api». La cuenta de gestión 141, radicador 27, no tenía activo antes de crear el fixture. Plantilla 67/RAD_GESTION; trámite 3/TUTELAS, modalidad backend 2 y clasificación 1. Se reutilizaron identificadores/catálogos válidos del fixture previo como entrada, con asunto UUID y nombre de remitente sintéticos propios. No se alteraron esos catálogos ni datos de terceros.

## Respuestas HTTP realmente capturadas

Cada enlace abre el cuerpo recibido sin reformatear ni sustituir sus valores; los metadatos HTTP y SHA256 están al lado. El paquete excluye JWT, credenciales y configuración privada; no se alteraron estos cuerpos para publicarlos como evidencia.

| Operación | HTTP | Resultado observado | Cuerpo JSON real |
|---|---:|---|---|
| POST registrar-entrante | 200 | Radicado 2600456700139; IdRadicado 1032; IdEstadoRadicado 311; tarea 1124 | [Alta](Evidencias/E2E/alta-body.json) |
| GET estado-activo tras alta | 200 | Mismo radicado/estado y clave concreta 3 | [Activo inicial](Evidencias/E2E/activo-tras-alta-body.json) |
| GET Tipologías V2, trámite 3 | 200 | Catálogo TUTELAS; incluye Tutela 69 obligatoria y única | [Catálogo](Evidencias/E2E/catalogo-preflight-body.json) |
| GET gabinete por radicado | 200 | CORRESPO; IdGabinete 15; tarea 1124 | [Gabinete](Evidencias/E2E/gabinete-real-body.json) |
| POST almacenamiento | 200 | IdAlmacen 10061; inventario 23326; DIG00010061.pdf; log Workflow insertado | [Documento almacenado](Evidencias/E2E/almacenar-documento-body.json) |
| POST enviar-pendiente | 200 | Estado 0 → 1 del estado 311 | [Envío](Evidencias/E2E/enviar-pendiente-body.json) |
| GET estado-activo tras envío | 200 | Sin activo de Radicación | [Sin activo](Evidencias/E2E/activo-tras-envio-body.json) |
| POST tomar pendiente | 200 | Estado 1 → 0; misma tarea 1124, sin crear otra | [Toma](Evidencias/E2E/tomar-pendiente-body.json) |
| GET estado-activo recuperado | 200 | Estado 311/radicado 1032; tarea 1124; contexto concreto 3 | [Recuperación](Evidencias/E2E/activo-recuperado-body.json) |

Los cuatro requests restantes corresponden a init/chunk/status/complete del upload temporal: todos HTTP 200, con cuerpos exactos en Evidencias/E2E. La subida declaró y verificó SHA256 del PDF sintético propio; no se ejecutó una descarga posterior del archivo final. [PDF enviado](Evidencias/E2E/SCRUM490-documento-propio.pdf).

Fragmento exacto de ContextoDocumental del alta:

```json
{
  "IdGabinete": 0,
  "NombreGabinete": "CORRESPO",
  "IdTipoTramite": 3,
  "TipoPlantillaTramite": "RADICACION ENTRANTE",
  "NombreTramite": "TUTELAS",
  "UtilEstadoPendienteRad": true,
  "IdRutaWorkflow": 9,
  "IdRutaWorkflowConfigurada": 9
}
```

En la toma, IdRutaWorkflow del contexto es null e IdRutaWorkflowConfigurada es 9: esa operación no suplanta una ruta no resuelta con la configurada. Al recuperar el activo, la ruta efectiva vuelve a estar acreditada en 9. La configuración del trámite conserva IdGabinete=0; la API específica de gabinete resuelve 15/CORRESPO. Se conservan ambos hechos; la prueba no modificó esa configuración ni inventó un ID positivo.

## Comprobación en BD y registros conservados

El reporte contiene lecturas reales antes/después: una fila propia en RAD_GESTION y un único estado de Radicación, misma FK de trámite 3 y dirección persistida 1. La fecha documental 2026-11-07 permanece igual; la tarea 1124 sigue siendo única. CORRESPO contiene ID 10061 con una página y el inventario 23326 lo relaciona con el radicado 2600456700139 y la tipología 69. El almacenamiento confirma log Workflow en ruta 9/tarea 1124. El estado final es 0 y los registros quedan conservados por autorización, sin repetir el alta ni liberar activos ajenos.

[Resultado completo de 48 comprobaciones y lecturas](Evidencias/E2E/resultado-real.json). [Comando, commits, fuentes, hashes e incidencias previas](Evidencias/E2E/ejecucion-y-fuentes.json). Se registraron un fallo de permisos del logger en el sandbox y un fallo del arnés por charset antes de cualquier alta; no se presentan como PASS ni como rechazos funcionales del ciclo final.

La E2E operativa requerida quedó ejecutada. Al registrar esta evidencia inicial estaba pendiente reconciliar el bootstrap, y todavía no se había publicado la implementación. Ese estado es histórico: [la entrega posterior](10-Entrega-Backend-Y-Publicacion.md) acredita los cuatro PRs funcionales integrados, sin reatribuir las capturas anteriores a commits nuevos.

# Exploracion frontend - Administracion minima del indice de homonimia

## Contexto

BE-15 reemplaza la busqueda generica limitada a 1000 registros por un indice de homonimia
empresarial basado en valores normalizados. El mantenimiento en linea pertenece exclusivamente
al backend y debe integrarse con crear, actualizar, eliminar/desactivar y reactivar terceros.

Los registros historicos requieren un backfill inicial. Para evitar operaciones manuales por SQL
se propone una superficie administrativa minima inspirada en el patron de
`Administrador > Contexto Historico`, conservando la separacion entre interfaz, API y proceso
backend.

## Decision arquitectonica

Crear un submodulo frontend independiente:

```text
Administrador
└── Terceros
    └── Indice de homonimia
```

Ruta sugerida:

```text
/dashboard/administrador/terceros/homonimia
```

El frontend funciona como consola operativa. Puede consultar estado, solicitar diagnostico,
iniciar backfill y consultar o reanudar una ejecucion. No lee tablas, no normaliza nombres y no
construye filas del indice.

### Decision confirmada de producto

La administracion del indice se realizara mediante una interfaz HTML/React. No se adopta una
CLI como interfaz principal para el operador. Las herramientas de consola pueden conservarse
como contingencia tecnica o mecanismo de despliegue, pero el flujo administrativo aceptado es:

```text
React
  ├── consulta estado
  ├── solicita diagnostico
  ├── inicia backfill
  ├── consulta progreso
  └── solicita reanudacion
          ↓
Backend API
          ↓
Servicio/worker de backfill
          ↓
Repositorios e indice
```

Esta decision obliga a implementar contratos API administrativos. Los endpoints CRUD normales
de terceros no sustituyen esta superficie porque su responsabilidad es mantener automaticamente
el indice durante crear, actualizar, eliminar/desactivar y reactivar, no administrar el cargue
historico.

## Alcance minimo

| Capacidad | Frontend | Backend API | Criterio de aceptacion |
|---|---|---|---|
| Consultar estado | Mostrar elegibles, indexados, pendientes y ultima ejecucion | `GET /api/Radicacion/terceros/homonimia/admin/estado` | Conteos backend, respuesta sanitizada y `requestId` |
| Diagnosticar | Seleccionar plantilla/regla y ejecutar `Diagnosticar` | `POST /api/Radicacion/terceros/homonimia/admin/diagnosticar` | No modifica datos y devuelve pendientes e inconsistencias criticas |
| Iniciar backfill | Solicitar confirmacion y razon | `POST /api/Radicacion/terceros/homonimia/admin/backfill` | Devuelve `idEjecucion`; no recibe normalizados ni nombres fisicos |
| Consultar progreso | Mostrar estado, procesados, errores y checkpoint resumido | `GET /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}` | El estado persiste al recargar o cerrar el navegador |
| Reanudar | Habilitar solo para una ejecucion reanudable | `POST /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}/reanudar` | Continua desde el ultimo checkpoint sin duplicar filas |
| Verificar resultado | Ejecutar nuevamente el diagnostico | Reutiliza `POST /diagnosticar` | Cero faltantes y cero inconsistencias criticas |

## Fuera del alcance inicial

- CRUD de reglas de homonimia.
- Edicion manual de `ra_tercero_homonimia_indice`.
- Calculo o visualizacion de `valor_normalizado` en frontend.
- Activacion/desactivacion de lectura indexada desde la UI.
- Reconstruccion forzada o reparacion individual de filas.
- Programacion periodica de backfills.
- Configuracion de concurrencia, transacciones o `batchSize` desde frontend.
- Auditoria avanzada y metricas historicas.
- Exposicion de SQL, tablas fisicas o columnas dinamicas.

La activacion inicial de lectura indexada permanece como paso controlado de despliegue hasta que
exista una necesidad comprobada de administrarla desde la UI.

## Responsabilidades por capa

| Capa | Responsabilidad | No debe hacer |
|---|---|---|
| Frontend | Capturar alcance funcional, solicitar acciones y presentar estado | Normalizar, consultar BD, controlar lotes o decidir consistencia |
| Controller API | Autorizar, validar DTO, obtener `requestId` y delegar | Ejecutar SQL, normalizar o procesar backfill |
| Servicio administrativo | Validar estado y crear/reanudar ejecuciones | Confiar en nombres fisicos enviados por el cliente |
| Servicio de backfill | Leer lotes, normalizar y mantener checkpoints | Depender de que el navegador permanezca abierto |
| Normalizador compartido | Aplicar la misma regla en lookup, escritura y backfill | Duplicar algoritmos por componente |
| Repositorio del indice | Ejecutar lookup, `upsert` y desactivacion | Construir respuestas HTTP |
| Repositorio de operaciones | Persistir estado, checkpoint y conteos | Contener reglas de autorizacion |

## Estructura frontend minima

```text
src/modules/administrador/terceros/homonimia/
  pages/
    HomonimiaAdminPage.tsx
  components/
    HomonimiaEstado.tsx
    HomonimiaBackfillForm.tsx
    HomonimiaOperacionProgreso.tsx
  hooks/
    useHomonimiaAdmin.ts
  services/
    homonimiaAdmin.service.ts
  types/
    homonimiaAdmin.types.ts
  tests/
    HomonimiaAdminPage.test.tsx
```

La primera version se resuelve en una pagina con tres bloques:

```text
Indice de homonimia

[Estado]
Elegibles: 25 480
Indexados: 24 000
Pendientes: 1 480

[Accion]
Plantilla: Terceros remitentes
Regla: HOMONIMIA_NOMBRE_EMPRESARIAL
Razon: Carga inicial
[Diagnosticar] [Iniciar backfill]

[Ultima ejecucion]
Estado: EN_PROCESO
Procesados: 10 000 / 25 480
Errores: 0
```

No se requieren tabs, dashboard avanzado ni CRUD para la primera entrega.

## Backend minimo requerido

```text
Controllers/Radicacion/PlantillaValidacion/Homonimia/
  TercerosHomonimiaAdminController.cs

Services/Service/Radicacion/PlantillaValidacion/Homonimia/
  ITercerosHomonimiaAdminService.cs
  TercerosHomonimiaAdminService.cs
  ITercerosHomonimiaBackfillService.cs
  TercerosHomonimiaBackfillService.cs
  ITercerosHomonimiaNormalizador.cs
  TercerosHomonimiaNormalizador.cs

Repository/Repositorio/Radicador/PlantillaValidacion/Homonimia/
  ITercerosHomonimiaIndiceRepository.cs
  TercerosHomonimiaIndiceRepository.cs
  ITercerosHomonimiaOperacionRepository.cs
  TercerosHomonimiaOperacionRepository.cs
```

Si el backfill supera el tiempo seguro de una peticion HTTP, se debe agregar un worker backend.
El endpoint crea la ejecucion y retorna; el worker procesa lotes y actualiza el checkpoint. El
estado operativo nunca depende del estado React.

### Ejecucion independiente del navegador

Cerrar, recargar o perder la conexion del navegador no puede cancelar ni perder la operacion:

```text
React inicia backfill
        ↓
API registra estado PENDIENTE y retorna idEjecucion
        ↓
Worker backend procesa y persiste checkpoints
        ↓
React puede cerrarse
        ↓
Al regresar consulta idEjecucion y recupera el estado persistido
```

No se acepta mantener el progreso unicamente en memoria del controller, del worker o del estado
React. La ejecucion y el checkpoint deben persistirse antes de responder que el backfill fue
aceptado.

## Contratos API minimos

Estos cinco endpoints operativos son obligatorios. Para reproducir la tabla de operaciones
recientes del mockup se agrega un sexto endpoint de consulta paginada BE-23:

| Metodo | Endpoint | Uso desde React |
|---|---|---|
| `GET` | `/api/Radicacion/terceros/homonimia/admin/estado` | Cargar resumen y ultima ejecucion |
| `POST` | `/api/Radicacion/terceros/homonimia/admin/diagnosticar` | Ejecutar diagnostico previo o final |
| `POST` | `/api/Radicacion/terceros/homonimia/admin/backfill` | Crear e iniciar la carga historica |
| `GET` | `/api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}` | Consultar progreso persistido |
| `POST` | `/api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}/reanudar` | Reanudar un fallo recuperable |
| `GET` | `/api/Radicacion/terceros/homonimia/admin/operaciones` | Listar operaciones recientes con paginacion, filtros y orden server-side |

BE-15 contempla el backfill interno, pero no define por si solo esta superficie HTTP completa.
FE-15 corresponde al flujo de candidatos del CRUD normal y tampoco cubre la consola
administrativa.

### Estado

```http
GET /api/Radicacion/terceros/homonimia/admin/estado
```

```json
{
  "success": true,
  "data": {
    "elegibles": 25480,
    "indexados": 24000,
    "pendientes": 1480,
    "estado": "BACKFILL_EN_PROCESO",
    "ultimaEjecucionId": "hom-bf-001"
  },
  "meta": {
    "requestId": "req-001",
    "status": "TERCEROS_HOMONIMIA_ESTADO_OK"
  }
}
```

### Diagnostico

```http
POST /api/Radicacion/terceros/homonimia/admin/diagnosticar
```

```json
{
  "idPlantillaValidacion": 12,
  "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL"
}
```

El diagnostico es de solo lectura y devuelve elegibles, indexados, faltantes e inconsistencias
criticas.

### Iniciar backfill

```http
POST /api/Radicacion/terceros/homonimia/admin/backfill
```

```json
{
  "idPlantillaValidacion": 12,
  "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "reason": "Carga inicial del indice"
}
```

Respuesta:

```json
{
  "success": true,
  "data": {
    "idEjecucion": "hom-bf-001",
    "estado": "PENDIENTE"
  },
  "meta": {
    "requestId": "req-002",
    "status": "TERCEROS_HOMONIMIA_BACKFILL_ACEPTADO"
  }
}
```

El frontend no envia tabla, columna, valor normalizado, SQL, connection string, checkpoint,
ultimo id procesado, transaccion ni nivel de aislamiento.

### Progreso

```http
GET /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}
```

Retorna estado, total estimado, procesados, insertados, actualizados, inactivados, errores y
checkpoint resumido.

### Reanudar

```http
POST /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}/reanudar
```

Solo se permite cuando backend determine `FALLIDA_REANUDABLE`. El frontend no calcula ni
modifica el checkpoint.

## Persistencia minima adicional

Ademas de `ra_tercero_homonimia_indice`, se requiere:

```text
ra_tercero_homonimia_operacion
```

Campos minimos:

```text
id_ejecucion
id_plantilla_validacion
codigo_regla
estado
ultimo_id_procesado
total_estimado
procesados
insertados
actualizados
inactivados
errores
reason
usuario_id
request_id
fecha_inicio
fecha_actualizacion
fecha_fin
```

No se requieren inicialmente tablas separadas de lotes, eventos o auditoria avanzada. La
operacion conserva el checkpoint y los conteos necesarios.

## Estados minimos

| Estado | Significado | Comportamiento frontend |
|---|---|---|
| `PENDIENTE` | Ejecucion creada | Mostrar esperando inicio |
| `EN_PROCESO` | Backend procesa lotes | Consultar progreso con polling acotado |
| `COMPLETADA` | Finalizo sin errores criticos | Habilitar diagnostico final |
| `COMPLETADA_CON_ADVERTENCIAS` | Finalizo con diferencias no criticas | Mostrar advertencias |
| `FALLIDA_REANUDABLE` | Existe checkpoint valido | Habilitar `Reanudar` |
| `FALLIDA_NO_REANUDABLE` | Requiere intervencion tecnica | Bloquear reanudacion y mostrar `UserMessage` |

## Permisos minimos

| Permiso | Endpoints y acciones |
|---|---|
| `ADM_TERCEROS_HOMONIMIA_CONSULTA` | Estado, diagnostico y progreso |
| `ADM_TERCEROS_HOMONIMIA_OPERAR` | Iniciar y reanudar backfill |

El menu y la ruta protegida no sustituyen la autorizacion del controller. Los endpoints mantienen
`[Authorize]`, validan claims reales y retornan `AppResponses<T>` con `requestId`, codigo
funcional y `UserMessage` sanitizado.

## Flujo minimo

```text
1. Administrador abre la pagina.
2. Frontend consulta estado.
3. Administrador ejecuta diagnostico.
4. Backend reporta pendientes e inconsistencias.
5. Administrador confirma una razon e inicia backfill.
6. Backend procesa por lotes y persiste checkpoint.
7. Frontend consulta progreso por idEjecucion.
8. Si falla y es reanudable, solicita reanudacion.
9. Al completar, ejecuta nuevamente el diagnostico.
10. Cero faltantes y cero inconsistencias criticas permiten aceptar el cargue.
```

## Pruebas minimas

### Frontend

- usuario sin permiso no accede ni ejecuta;
- estados loading, vacio, error y exito;
- diagnostico no dispara backfill;
- backfill exige `reason`;
- request no contiene tablas, columnas ni valores normalizados;
- progreso se recupera despues de recargar;
- `Reanudar` solo aparece para `FALLIDA_REANUDABLE`;
- errores muestran `UserMessage` y `requestId` sin datos sensibles.

### Backend

- permisos diferenciados de consulta y operacion;
- diagnostico no modifica tercero, indice ni operacion;
- una sola ejecucion activa por plantilla/regla;
- paginacion por clave y `upsert` idempotente;
- checkpoint avanza solo despues del commit;
- fallo permite reanudar sin duplicar filas;
- normalizador compartido por lookup, mantenimiento y backfill;
- resultado final coincide con la tabla real;
- respuestas y logs no exponen SQL, `ex.Message`, rutas ni secretos.

## Criterios de aceptacion

- Existe una pagina con estado, accion y progreso.
- Existen los cinco endpoints operativos y el listado paginado BE-23 requerido por el mockup.
- Frontend solo envia ids funcionales, codigo de regla y razon.
- Backfill se ejecuta completamente en backend.
- Ejecucion y checkpoint sobreviven al cierre del navegador.
- Una regla/plantilla no admite dos backfills activos simultaneamente.
- Reintentar no duplica filas del indice.
- Diagnostico final reporta cero faltantes y cero inconsistencias criticas.
- Crear, actualizar, eliminar/desactivar y reactivar mantienen el indice sin depender del modulo administrativo.
- Build, pruebas focales y E2E quedan en PASS o con bloqueo formal documentado.

## Prompts adicionales requeridos

La decision React debe materializarse en un prompt backend por API, un prompt frontend y una
ampliacion de pruebas:

| Prompt | Responsabilidad |
|---|---|
| `PROMPT-BE-18-ADMIN-INICIAR-BACKFILL-HOMONIMIA-TERCERO.md` | `POST /backfill`, ejecucion persistente, worker, checkpoint, exclusion concurrente y permiso operar |
| `PROMPT-BE-19-ADMIN-CONSULTAR-OPERACION-HOMONIMIA-TERCERO.md` | `GET /operaciones/{idEjecucion}`, progreso persistido y reanudabilidad decidida por backend |
| `PROMPT-BE-20-ADMIN-REANUDAR-BACKFILL-HOMONIMIA-TERCERO.md` | `POST /operaciones/{idEjecucion}/reanudar`, idempotencia, checkpoint y concurrencia |
| `PROMPT-BE-21-ADMIN-DIAGNOSTICAR-INDICE-HOMONIMIA-TERCERO.md` | `POST /diagnosticar`, comparacion de solo lectura y verificacion final |
| `PROMPT-BE-22-ADMIN-ESTADO-INDICE-HOMONIMIA-TERCERO.md` | `GET /estado`, resumen liviano, vigencia y ultima ejecucion |
| `PROMPT-BE-23-ADMIN-LISTAR-OPERACIONES-HOMONIMIA-TERCERO.md` | `GET /operaciones`, historial paginado y aislado por tenant |
| `PROMPT-FE-13` a `PROMPT-FE-16` en repo React | Contratos, pagina, diagnostico, backfill, polling, reanudacion, historial y pruebas |
| Ampliacion de `PROMPT-BE-16-PRUEBAS-INDICE-HOMONIMIA-TERCERO.md` | Contract tests y E2E React/API/BD para backfill, persistencia, reanudacion y cierre del navegador |

Relacion entre prompts:

```text
BE-15
  └── implementa indice, normalizador, mantenimiento y backfill interno

BE-18 a BE-23
  └── exponen por separado inicio, progreso, reanudacion, diagnostico y estado

FE-13 a FE-16
  └── implementa la consola React

BE-16 ampliado
  └── demuestra el flujo completo y el estado final en base de datos
```

El prototipo visual de referencia debe mantenerse en el repositorio React:

```text
docs/Architecture/radicacion/terceros-remitentes/mockup-admin-indice-homonimia.html
```

## Conclusion

La entrega requiere una pagina, un controller, un servicio administrativo, un servicio de
backfill, dos repositorios, cinco endpoints operativos, un listado paginado y dos permisos. Resuelve la carga historica y su
verificacion sin convertir el frontend en propietario del indice ni ampliar el alcance hacia un
administrador completo de reglas.

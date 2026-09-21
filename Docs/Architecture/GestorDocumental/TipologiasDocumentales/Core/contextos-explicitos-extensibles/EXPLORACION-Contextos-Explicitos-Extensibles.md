# Exploracion - Contextos explicitos y extensibles de tipologias documentales

## 1. Proposito

Analizar la correccion del endpoint existente:

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

para que el modulo consumidor declare explicitamente su contexto y el backend valide y resuelva los parametros propios de ese contexto, sin inferir `WORKFLOW` solamente porque existen `idTareaWf` o `idRutaWf`.

El cambio debe soportar como minimo `RADICACION`, `WORKFLOW` y `GESTION_RESPUESTA`, conservar los contextos ya implementados y permitir incorporar otros sin modificar repetidamente un coordinador central.

## 2. Limite de la correccion

Esta iniciativa modifica exclusivamente la consulta de tipologias documentales, sus contratos, resolucion, validaciones, observabilidad, pruebas y documentacion.

Quedan fuera de alcance:

```text
POST /api/gestor-documental/almacenamiento
AlmacenamientoDocumentalController
AlmacenarDocumentoRequest
AlmacenarDocumentoUseCase
StorageValidationPipeline
repositories y validadores transaccionales de almacenamiento
terminacion o continuacion de tareas Workflow
```

El GET informa la politica y el catalogo aplicable. En este cambio no se agrega una segunda validacion al guardar el documento.

## 3. Fuentes canonicas que deben leerse antes de implementar

- `Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/obligatoriedad-tipologias-documentales/`.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-303-tipologias-documentales-carga-archivos/`.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/`.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-309-idrutawf-opcional-contexto/`.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-393-obligatoriedad-tipologias-documentales/`.
- Implementacion y pruebas reales de `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services` y `MiApp.Repository`.
- Contratos reales de registro, estado activo y toma/restauracion de pendientes de Radicacion.
- Implementacion legacy `D:/imagenesda/DocuachiNet/DocuArchiNet/` cuando sea necesaria para demostrar paridad de Workflow o Gestion Respuesta.

## 4. Diagnostico del incidente

### 4.1 Estado esperado

Una pantalla de Radicacion debe consultar V2 declarando:

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=RADICACION
    &idTipoTramite=1
    &tipoPlantillaTramite=RADICACION%20ENTRANTE
    &versionContrato=2
```

La direccion es funcional: determina si las consultas usan la relacion de tramite entrante o saliente.

### 4.2 Estado observado

El estado entregado al frontend contenia:

```text
idTipoTramite = 1
tipoPlantillaTramite = null
idTareaWorkflow = valor valido
idRutaWorkflow = valor valido
```

La presencia de IDs Workflow llevo al consumidor a seleccionar conceptualmente `WORKFLOW`. Esos IDs pueden coexistir legitimamente en Radicacion porque el proceso crea o relaciona tareas Workflow; no identifican por si solos el modulo que solicita el catalogo.

### 4.3 Punto exacto del error

El error es una combinacion de tres fallas contractuales:

1. Los servicios que construyen/restauran el estado de Radicacion no entregan consistentemente el contexto y la direccion documental.
2. El consumidor utilizo la presencia de IDs Workflow como heuristica para cambiar de `RADICACION` a `WORKFLOW`.
3. La consulta V2 tolera una direccion ausente y puede convertirla silenciosamente en entrada, ocultando un request incompleto y produciendo un catalogo incorrecto para salida.

La API de tipologias no debe adivinar el modulo de origen. Tampoco debe usar un valor por defecto que cambie materialmente la fuente consultada.

## 5. Separacion de conceptos

| Concepto | Ejemplos | Responsabilidad |
|---|---|---|
| Contexto consumidor | `RADICACION`, `WORKFLOW`, `GESTION_RESPUESTA` | Define quien solicita y que validacion aplica. |
| Clave de resolucion | tramite, tarea/ruta, respuesta | Permite obtener la configuracion efectiva. |
| Direccion | entrante, saliente | Selecciona la relacion/configuracion del tramite. |
| Politica | `RequiereTipologia` | Indica si cada archivo requiere seleccion. |
| Reglas de item | `Obligatorio`, `Unico` | Describen restricciones de cada tipologia. |

`idTareaWf` es una clave de resolucion o correlacion. No reemplaza `contexto`.

## 6. Contrato objetivo

### 6.1 Reglas comunes

- `contexto` es obligatorio y explicito en V2.
- `versionContrato=2` conserva la respuesta V2 implementada por SCRUM-393.
- La presencia de campos pertenecientes a otro flujo no cambia el contexto declarado.
- Un contexto desconocido retorna `400` con codigo funcional sanitizado.
- Un parametro obligatorio faltante o contradictorio retorna `400`; no se usa fallback silencioso.
- V1 se conserva sin ruptura mientras exista compatibilidad documentada.

### 6.2 RADICACION

Entrada minima directa:

```text
contexto=RADICACION
idTipoTramite > 0
tipoPlantillaTramite = RADICACION ENTRANTE | RADICACION SALIENTE
versionContrato=2
```

Si `tipoPlantillaTramite` falta, V2 debe responder `400`. No debe asumir `RADICACION ENTRANTE` ni cambiar a `WORKFLOW`.

### 6.3 WORKFLOW

Debe conservar la resolucion canonica ya implementada en SCRUM-304 y SCRUM-309. `idRutaWf` puede ser una pista opcional si el backend puede resolver y verificar la ruta desde la tarea. La implementacion no debe endurecer el contrato sin revisar esas decisiones previas.

### 6.4 GESTION_RESPUESTA

Debe existir como contexto funcional explicito, separado de `WORKFLOW`, aunque internamente pueda reutilizar la misma fuente de configuracion por tramite.

Antes de fijar sus parametros se debe demostrar, mediante codigo moderno, base de datos y legado, cual es la clave canonica suficiente:

- tarea Workflow;
- tarea y ruta;
- identificador de respuesta radicada;
- radicado asociado;
- o una combinacion validada de los anteriores.

No imponer `idRespuestaRadicado` si la consulta de tipologias no lo necesita. No aceptarlo como autoridad si solo es correlacion. El prompt de implementacion exige documentar la decision y sus consultas.

### 6.5 Respuesta V2 comun

Todos los contextos mantienen la misma forma:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "requiereTipologia": true,
    "contextoSolicitado": "GESTION_RESPUESTA",
    "contextoResuelto": "GESTION_RESPUESTA",
    "fuenteConfiguracion": "RA_DIG_CONFIG_DIGITALIZACION",
    "tipologias": [
      {
        "id": 85,
        "descripcion": "Documento principal",
        "obligatorio": true,
        "unico": true
      }
    ]
  },
  "meta": {
    "status": "success",
    "requestId": "...",
    "total": 1
  },
  "errors": []
}
```

El significado de `contextoResuelto` debe documentarse: representa el contexto funcional efectivo, no necesariamente el nombre de la tabla o provider reutilizado.

## 7. Arquitectura objetivo

```text
Cliente
  -> Controller GET
  -> Servicio coordinador
  -> Registro de estrategias por contexto
       -> RADICACION: validar + resolver
       -> WORKFLOW: validar + resolver
       -> GESTION_RESPUESTA: validar + resolver
       -> contextos existentes: conservar comportamiento
  -> Repository/provider existente
  -> Respuesta V1 o V2
```

Cada estrategia debe encapsular:

1. identificacion inequívoca del contexto;
2. validacion de parametros;
3. resolucion de la clave/configuracion efectiva;
4. delegacion a repositories existentes;
5. fuente y contexto resueltos.

Agregar un contexto futuro debe requerir una implementacion y su registro en DI, no editar varias cadenas de `if` o `switch` distribuidas. El controlador permanece neutral y sin reglas de negocio.

## 8. Flujo esperado y ubicacion del error

```text
Estado de Radicacion
  |
  | DEBE conservar contexto=RADICACION,
  | idTipoTramite y direccion
  v
Frontend
  |
  | PROHIBIDO inferir contexto por idTareaWf
  v
GET tipologias?contexto=RADICACION&...
  |
  v
Controller
  |
  v
Estrategia RADICACION
  |
  | si falta direccion -> 400
  | no default ENTRANTE
  v
Consulta por tramite + direccion
  |
  v
Respuesta V2 comun
```

## 9. Compatibilidad y regresion

- No cambiar la forma de `data` V1.
- No cambiar la forma de `data` V2.
- Preservar los seis contextos probados por SCRUM-393.
- No convertir `RADICACION ENTRANTE` y `RADICACION SALIENTE` en contextos nuevos; son direcciones.
- Determinar expresamente el efecto sobre consumidores que hoy envian `RADICACION` sin direccion.
- No romper la resolucion Workflow donde `idRutaWf` es opcional y verificable desde la tarea.
- Agregar `GESTION_RESPUESTA` sin tratarlo silenciosamente como alias publico de `WORKFLOW`.
- No modificar almacenamiento.

## 10. Pruebas requeridas

Pruebas unitarias y de contrato:

- Radicacion entrante y saliente.
- Radicacion sin direccion: `400`.
- Radicacion con IDs Workflow presentes: sigue usando estrategia Radicacion.
- Workflow con tarea valida y ruta resuelta.
- Workflow con pista de ruta consistente e inconsistente.
- Gestion Respuesta positiva con su clave canonica demostrada.
- Gestion Respuesta con parametros faltantes o contexto inconsistente.
- Contexto desconocido: `400`.
- Regresion de PRODUCCION, TRD_SERIE, TRD_SUBSERIE y MIGRACION.
- V1 sin cambio y V2 con contrato comun.

E2E real:

- API desplegada/ejecutandose realmente.
- autenticacion real con JWT;
- conexion real a MySQL y datos persistidos verificables;
- HTTP real contra el endpoint;
- escenarios positivos y negativos de `RADICACION`, `WORKFLOW` y `GESTION_RESPUESTA`;
- sin mocks, stubs, base en memoria, respuestas fabricadas, `TestServer` ni `WebApplicationFactory` como sustituto del E2E live;
- evidencia de request sanitizado, status, codigo funcional y respuesta.

## 11. Conclusion arquitectonica

La correccion no consiste solamente en agregar otro literal al enum. Debe separar contexto funcional, clave de resolucion y direccion; cerrar los fallbacks ambiguos; preservar V1/V2; y establecer un punto de extension por estrategia. La fuente SQL puede reutilizarse entre contextos, pero su identidad publica y su validacion no deben confundirse.

# Flujo técnico detallado — Autocomplete de Consulta Previa

**Estado:** preimplementación; contrato de documentación as-built obligatorio  
**Fecha de verificación:** 2026-09-15  
**Regla de fidelidad:** todo elemento marcado `[POR IMPLEMENTAR]` deberá sustituirse por el nombre y comportamiento real existente en el commit final. No podrá declararse terminado el cambio mientras permanezca algún marcador.

## 1. Advertencia de estado

En la revisión actual **no existe una operación de autocomplete dentro de `ConsultaPreviaRadicadoController`**, ni un servicio o repositorio de autocomplete en el dominio `Radicacion/ConsultaPrevia`. Por esa razón no es técnicamente correcto presentar todavía un recorrido implementado `Controller → Service → Repository → Respuesta` para dicha operación.

Este documento contiene:

1. el recorrido real y verificable que hoy decide cómo se renderizan los campos;
2. el punto exacto donde el flujo de autocomplete está ausente;
3. el esquema que deberá actualizarse con evidencia del código al finalizar la implementación;
4. los criterios que impiden documentar comportamientos inventados.

## 2. Flujo vigente verificable

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ CLIENTE REACT                                                               │
│ ConsultaPreviaRadicadoFilters                                               │
│                                                                              │
│ Entrada: fields, value, loading, onFieldChange, onApply, onClear, onClose   │
│ Método interno: renderField(field)                                          │
│ Estado: value[field.id]                                                     │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                                    ▼
                         ┌──────────────────────┐
                         │ ¿field.tipo?        │
                         └───┬────┬────┬───────┘
                             │    │    │
              ┌──────────────┘    │    └────────────────┐
              ▼                   ▼                     ▼
     ┌────────────────┐  ┌────────────────┐   ┌────────────────────┐
     │ date           │  │ select         │   │ text / number      │
     │ 2 input date   │  │ HTML select    │   │ HTML input         │
     │ Desde / Hasta  │  │ opciones[]     │   │ controlado         │
     └───────┬────────┘  └───────┬────────┘   └─────────┬──────────┘
             │                   │                      │
             └───────────────────┴──────────────────────┘
                                 │ onFieldChange(field.id, scalar)
                                 ▼
                       ┌──────────────────────┐
                       │ ¿tipo autocomplete? │
                       └──────────┬───────────┘
                                  │ NO EXISTE en la unión actual
                                  ▼
                    ┌──────────────────────────────────┐
                    │ No hay llamada HTTP de sugerencia│
                    │ No hay Controller/Service/Repo   │
                    └──────────────────────────────────┘
```

Clases y funciones verificadas en el cliente:

| Elemento real | Comportamiento real |
|---|---|
| `ConsultaPreviaCampoTipo` | Solo admite `text`, `date`, `number`, `select`. |
| `ConsultaPreviaRadicadoFilters` | Renderiza controles y mantiene el valor externamente controlado. |
| `getValue(value, fieldId)` | Convierte valores significativos a `string`; vacío en otro caso. |
| `hasInvalidDateRange(fields, value)` | Impide consultar cuando fecha desde es mayor que fecha hasta. |
| `onFieldChange(field.id, value)` | Actualiza el filtro; no ejecuta por sí mismo la consulta principal. |
| `onApply()` | Ejecuta la consulta solo por acción explícita del usuario. |
| `mapConsultaPreviaQueryRequest(...)` | Convierte valores a `Filtros[]`, usando `NombreCanonico`, operador `contains` y `Valor`. |

## 3. Flujo real de estructura que antecede al autocomplete

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ CLIENTE                                                                     │
│ fetchConsultaPreviaEstructura(idPlantilla, tipo)                            │
│ GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura     │
│     ?tipo={entrante|saliente}                                               │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ CONTROLLER                                                                  │
│ ConsultaPreviaRadicadoController.GetEstructuraAsync(                        │
│   long idPlantilla, string tipo, CancellationToken cancellationToken)       │
│                                                                              │
│ Seguridad: [Authorize]                                                      │
│ requestId: HttpContext.TraceIdentifier o GUID                               │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                    ┌────────────────────────────────┐
                    │ ¿claim "defaulalias" válido? │
                    └──────────────┬─────────────────┘
                         NO        │            SÍ
                         ▼         │            ▼
       ┌────────────────────────┐   │  ┌──────────────────────────────┐
       │ HTTP 400               │   │  │ ¿claim "usuarioid" válido, │
       │ ...CLAIM_REQUIRED      │   │  │ no vacío y convertible long?│
       │ field=defaulalias      │   │  └─────────────┬────────────────┘
       └────────────────────────┘   │       NO        │ SÍ
                                    │       ▼         ▼
                                    │ ┌───────────┐  llamada Service
                                    │ │ HTTP 400  │
                                    │ │ CLAIM...  │
                                    │ │ usuarioid │
                                    │ └───────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ FACHADA DE SERVICIO                                                         │
│ ConsultaPreviaRadicadoService.GetEstructuraAsync(                           │
│   idPlantilla, tipo, defaultDbAlias, usuarioId, requestId, token)            │
│                                                                              │
│ Delega sin transformación a IConsultaPreviaRadicadoEstructuraService.       │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ SERVICIO DE ESTRUCTURA                                                      │
│ ConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync(...)             │
│                                                                              │
│ NormalizeTipo: Trim + ToLowerInvariant                                      │
│ ValidateEstructuraRequest:                                                  │
│ - idPlantilla > 0                                                           │
│ - tipo es "entrante" o "saliente"                                         │
│ - defaultDbAlias no vacío                                                   │
│ - usuarioId > 0                                                             │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         ┌──────────────────────┐
                         │ ¿validación exitosa?│
                         └──────┬───────────────┘
                   NO           │ SÍ
                   ▼            ▼
        ┌──────────────────┐  llamada Repository
        │ AppResponses fail│
        │ HTTP final 400   │
        └──────────────────┘
                                    │
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ REPOSITORY                                                                  │
│ ConsultaPreviaRadicadoEstructuraRepository.GetCamposEstructuraAsync(        │
│   ConsultaPreviaRadicadoEstructuraQuery query, defaultDbAlias,              │
│   requestId, cancellationToken)                                             │
│                                                                              │
│ QueryOptions:                                                               │
│ - TableName: detalle_plantilla_radicado                                     │
│ - Filter: System_Plantilla_Radicado_id_Plantilla = query.IdPlantilla        │
│ - Order: Orden_Campo ASC, id_detalle_plantilla_radicado ASC                 │
│ - Limit: 100                                                                │
│ - DefaultAlias: defaultDbAlias                                               │
│ - Columnas: plantilla, campo, alias, tipo, comportamiento, orden, estado,   │
│   obligatorio y longitud máxima                                             │
│ Ejecución: IDapperCrudEngine.GetAllAsync<CampoMetadata>(options)            │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                    ┌────────────────────────────────┐
                    │ ¿resultado null o Success=false│
                    └──────────────┬─────────────────┘
                         SÍ        │             NO
                         ▼         │             ▼
            InvalidOperationException         Data o []
                         │                       │
                         ▼                       ▼
              Service captura y crea     ┌─────────────────┐
              REPOSITORY_ERROR/500        │ ¿campos.Count=0?│
                                         └───────┬─────────┘
                                           SÍ    │     NO
                                           ▼     │     ▼
                                  NO_CONFIGURADA │ normalización
                                      HTTP 400   │
                                                 ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ NORMALIZACIÓN Y RESPUESTA                                                   │
│ - concatena CamposFijos + configurados visibles                            │
│ - elimina duplicados por NombreCanonico conservando el primero             │
│ - ordena por Orden                                                         │
│ - Take(100)                                                                │
│ - TipoCampo solo se normaliza a date, number o text                        │
│ - Opciones = []                                                            │
│                                                                              │
│ Resultado exitoso: HTTP 200, AppResponses<EstructuraDto>, meta RequestId    │
│ Resultado inesperado: ...UNEXPECTED, HTTP 500                              │
└──────────────────────────────────────────────────────────────────────────────┘
```

Decisión relevante: aunque el repositorio lee `Comportamiento_Campo`, `NormalizeCampoLegacy` y `MapToDto` no lo convierten hoy en un control autocomplete. Por tanto, el cliente nunca recibe una instrucción efectiva para abrir el flujo de sugerencias.

## 4. Esquema as-built obligatorio para la implementación

El siguiente flujo define la forma documental exigida, no nombres anticipados. Los marcadores se reemplazarán después de compilar y probar el código final.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ CLIENTE — [POR IMPLEMENTAR: componente y método/hook reales]                │
│ Parámetros reales: [POR IMPLEMENTAR]                                        │
│ Validaciones cliente: [POR IMPLEMENTAR]                                     │
│ Evento que consulta sugerencias: [POR IMPLEMENTAR]                          │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                    ┌────────────────────────────────┐
                    │ ¿condición enabled real?       │
                    └──────────────┬─────────────────┘
                         NO        │             SÍ
                         ▼         │             ▼
                sin llamada HTTP   │    request real documentado
                                   ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ CONTROLLER — [POR IMPLEMENTAR: clase.método y firma reales]                 │
│ Ruta/verbo reales: [POR IMPLEMENTAR]                                        │
│ Auth/claims/policies reales: [POR IMPLEMENTAR]                              │
│ Validaciones ModelState/manuales reales: [POR IMPLEMENTAR]                  │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                 ┌─────────────────────────────────────┐
                 │ ¿autenticación/autorización válida?│
                 └───────┬──────────────────────┬──────┘
                         │ NO                   │ SÍ
                         ▼                      ▼
              HTTP/código real           llamada Service
              [POR IMPLEMENTAR]                 │
                                                ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ SERVICE — [POR IMPLEMENTAR: interfaz, clase, método y firma reales]         │
│ Normalización: [POR IMPLEMENTAR]                                            │
│ Reglas de negocio: [POR IMPLEMENTAR]                                        │
│ Resolución por rol/permisos/proveedor: [POR IMPLEMENTAR]                    │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                 ┌─────────────────────────────────────┐
                 │ ¿plantilla/campo permitido y activo?│
                 └───────┬──────────────────────┬──────┘
                         │ NO                   │ SÍ
                         ▼                      ▼
              HTTP/código real        ┌───────────────────────┐
              [POR IMPLEMENTAR]        │ ¿proveedor resuelto?  │
                                       └───────┬─────────┬─────┘
                                               │ NO      │ SÍ
                                               ▼         ▼
                                      error real      Repository/adaptador
                                                       │
                                                       ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ REPOSITORY — [POR IMPLEMENTAR: interfaz, clase, método y firma reales]      │
│ Fuente física resuelta por servidor: [POR IMPLEMENTAR]                      │
│ Columnas/filtros/order/limit reales: [POR IMPLEMENTAR]                      │
│ Parametrización, tenant y timeout reales: [POR IMPLEMENTAR]                 │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                    ┌────────────────────────────┐
                    │ ¿consulta exitosa?        │
                    └───────┬─────────────┬──────┘
                            │ NO          │ SÍ
                            ▼             ▼
                   error técnico     mapeo real de items
                   y HTTP real            │
                                          ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ RESPUESTA — [POR IMPLEMENTAR: DTO real]                                     │
│ HTTP éxito real: [POR IMPLEMENTAR]                                          │
│ Shape y semántica value/label reales: [POR IMPLEMENTAR]                     │
│ Códigos de validación, seguridad, negocio y técnicos: [POR IMPLEMENTAR]     │
└──────────────────────────────────────────────────────────────────────────────┘
```

## 5. Bifurcaciones que deben documentarse desde el código final

Solo se incluirá una bifurcación si aparece en código productivo o middleware configurado y está cubierta por una prueba:

- token ausente/inválido y efecto real de `[Authorize]`;
- claim de tenant ausente o inválido;
- claim de usuario ausente o inválido;
- rol, permiso o policy, si finalmente existe una decisión por rol;
- plantilla inexistente/no accesible/no configurada;
- campo inexistente, invisible o sin autocomplete habilitado;
- tipo `entrante`/`saliente` y fuente resultante;
- longitud mínima y límite máximo reales;
- proveedor genérico o especializado realmente seleccionado;
- cero coincidencias frente a fallo del repositorio;
- cancelación de request;
- excepción conocida frente a excepción inesperada;
- rate limit, únicamente si queda configurado realmente.

No se documentará `403`, `404`, `422` o `429` solo porque parezca deseable. Cada código deberá estar respaldado por atributos, middleware, catálogo de errores, fábrica de respuesta y prueba observable.

## 6. Matriz de trazabilidad as-built obligatoria

Al finalizar la implementación debe agregarse una fila por cada salida real:

| Paso | Archivo y línea | Clase.método | Entrada | Decisión/regla | Salida | HTTP | Prueba |
|---|---|---|---|---|---|---:|---|
| Cliente | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | N/A | `[POR IMPLEMENTAR]` |
| Controller | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` |
| Service | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | N/A | `[POR IMPLEMENTAR]` |
| Repository | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` | N/A | `[POR IMPLEMENTAR]` |
| Response | `[POR IMPLEMENTAR]` | DTO real | N/A | mapeo real | payload real | `[POR IMPLEMENTAR]` | `[POR IMPLEMENTAR]` |

## 7. Definición de terminado documental

La tarea de autocomplete no estará terminada hasta que este documento:

1. se actualice dentro del mismo cambio/PR que la implementación;
2. no contenga `[POR IMPLEMENTAR]`;
3. nombre clases, interfaces, métodos y parámetros exactamente como existen;
4. detalle `QueryOptions`, SQL parametrizado o mecanismo de acceso realmente usado;
5. enumere solo filtros y reglas ejecutadas por el código;
6. muestre todas las decisiones y retornos tempranos observables;
7. relacione cada HTTP con el código estable de error real;
8. incluya rutas y líneas correspondientes al commit final;
9. enlace pruebas unitarias, integración y E2E que recorran los caminos descritos;
10. sea contrastado contra el diff final después de implementar, no antes.

## 8. Evidencia revisada

- `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs`
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs`
- `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs`
- `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs`
- `src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.tsx`
- `src/modules/radicacion/consulta/types/consultaPreviaRadicado.types.ts`
- `src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.mapper.ts`
- `src/modules/radicacion/consulta/services/consultaPreviaRadicado.service.ts`


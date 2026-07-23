# Frontend React - Preparacion Para Migracion a Microservicios

Fecha: 2026-07-22

Frontend analizado: `D:\imagenesda\GestorDocumental\DocuArchiCore.react\src`

## Decision Arquitectonica

La migracion del backend a microservicios no debe convertir el frontend en consumidor directo de multiples servicios. El React debe seguir hablando con un unico `VITE_API_URL`, apuntando al API Gateway.

El gateway debe absorber la topologia interna:

```text
React
  |
  | VITE_API_URL
  v
API Gateway
  |-- identity-service
  |-- menu-service
  |-- radicacion-service
  |-- workflow-service
  |-- document-service
  |-- editor-service
  |-- correspondencia-service
  |-- ui-metadata-service
  `-- document-processing-service
```

Esto evita que el frontend conozca hosts internos, puertos, despliegues o detalles de extraccion. Cuando un endpoint pase del monolito a un microservicio, el cambio debe resolverse en gateway o en una capa central de endpoints, no en pantallas.

## Estado Actual Observado

El frontend ya tiene una base favorable para esta migracion:

- Existe un cliente Axios central en `src/api/Clienteaxios.ts`.
- El cliente usa `baseURL: import.meta.env.VITE_API_URL`.
- El token JWT se agrega en interceptor.
- Las llamadas pasan mayoritariamente por `clienteApi`.
- Hay servicios por modulo que encapsulan endpoints.

Riesgo principal:

- Muchos endpoints estan hardcodeados como strings dentro de servicios/hooks.
- Hay rutas legacy mezcladas con rutas mas nuevas.
- Algunos servicios aceptan endpoints dinamicos, especialmente UI metadata/tablas dinamicas.
- El frontend refleja aun la organizacion historica del backend, no las capacidades futuras.

## Regla Principal

No crear varios clientes HTTP por microservicio en React.

Evitar:

```text
VITE_IDENTITY_API_URL
VITE_RADICACION_API_URL
VITE_WORKFLOW_API_URL
VITE_DOCUMENTOS_API_URL
VITE_CORRESPONDENCIA_API_URL
```

Preferir:

```text
VITE_API_URL=https://gateway.docuarchi.local
```

El gateway decide si `/api/radicacion/*` va al monolito o al `radicacion-service`.

## Zonas de Impacto

| Capacidad futura | Archivos/zonas frontend | Rutas actuales relevantes | Riesgo |
| --- | --- | --- | --- |
| identity | `modules/login`, `modules/OTP`, `modules/RecoveryPassword`, `app/auth` | `/api/accout/*`, `/api/auth/renew` | Alto por typo legacy `accout`, JWT, OTP, recovery y cookies. |
| menu | `modules/dashboard/services/menuService.ts` | `/api/Menu/inicioMenu` | Medio; debe convivir con permisos/claims. |
| radicacion | `modules/radicacion` | `/api/radicacion/*`, `/api/PlantillaRadicado/*`, `/api/tramite/*` | Alto por mezcla de plantilla, tramite, validaciones y autocompletes. |
| workflow | `modules/Workflow`, visor PDF, correspondencia | `/api/workflow/*`, `/api/workflowInboxgestion/*` | Alto por uso cruzado desde otros modulos. |
| document-service | `modules/almacenamientoDocumental`, `modules/digitalizacion`, visor PDF | `/api/gestor-documental/*` | Alto por blobs, upload por chunks, URL temporales, permisos y eliminacion. |
| correspondencia | `modules/gestionCorrespondencia` | `/api/GestionCorrespondencia/*`, `/api/gestion-correspondencia/*` | Medio-alto por adjuntos, workflow y documentos. |
| ui-metadata | `app/Components/UI/AppTable` | `/api/workflowInboxgestion/inboxgestion`, `/api/dynamic-ui-table/actions/execute`, endpoints dinamicos | Alto si no se gobiernan rutas permitidas. |
| document-processing | llamadas documentales/contexto historico | `/api/document-processing/jobs/*` cuando aplique | Medio; buena candidata para gateway y jobs asincronos. |

## Estrategia Recomendada

### 1. Mantener `Clienteaxios.ts`

El archivo `src/api/Clienteaxios.ts` debe seguir siendo el punto unico de configuracion HTTP:

- `baseURL`
- JWT
- cookies
- errores comunes
- correlation id futuro
- headers transversales

No mover autenticacion ni rutas internas a componentes.

### 2. Crear registry de endpoints por capacidad

Crear una carpeta frontend:

```text
src/api/endpoints
|-- identityEndpoints.ts
|-- menuEndpoints.ts
|-- radicacionEndpoints.ts
|-- workflowEndpoints.ts
|-- documentEndpoints.ts
|-- correspondenciaEndpoints.ts
|-- uiMetadataEndpoints.ts
`-- index.ts
```

Objetivo:

- Centralizar rutas legacy actuales.
- Documentar ruta canonica futura.
- Evitar strings `/api/...` dispersos.
- Permitir migracion modulo por modulo.

### 3. Migrar servicios, no pantallas

La migracion debe tocar primero archivos `*.service.ts`, hooks de API y adaptadores. Las paginas/componentes visuales no deberian cambiar salvo que cambie el contrato funcional.

### 4. Conservar rutas legacy en gateway

Durante la transicion, el gateway debe aceptar rutas actuales:

```text
/api/accout/*
/api/Menu/inicioMenu
/api/PlantillaRadicado/*
/api/tramite/*
/api/gestor-documental/*
/api/GestionCorrespondencia/*
```

Y enrutarlas al monolito o al microservicio correspondiente.

### 5. Introducir rutas canonicas sin romper compatibilidad

Ejemplo:

```text
Actual:
/api/PlantillaRadicado/plantilla-default

Canonica futura:
/api/radicacion/plantillas/default
```

El frontend puede seguir usando la ruta legacy hasta que el gateway y backend confirmen la ruta canonica. Despues solo se cambia el endpoint centralizado.

## Ejemplo de Migracion Frontend

### Antes

Archivo actual:

```ts
// src/modules/radicacion/hooks/usePlantillaRadicacionDefault.ts

const PLANTILLA_DEFAULT_ENDPOINT = "/api/PlantillaRadicado/plantilla-default";

export function usePlantillaRadicacionDefault() {
  // ...
  queryFn: async () => {
    const { data } = await clienteApi.get<ApiResponse<unknown>>(
      PLANTILLA_DEFAULT_ENDPOINT,
    );
    return data;
  };
}
```

Problema:

- La ruta legacy queda encerrada en un hook.
- Si se migra a `/api/radicacion/plantillas/default`, hay que buscar strings.
- No queda visible que esa ruta pertenece a la capacidad `radicacion`.

### Paso 1 - Crear endpoint centralizado

```ts
// src/api/endpoints/radicacionEndpoints.ts

export const radicacionEndpoints = {
  plantillaDefault: "/api/PlantillaRadicado/plantilla-default",
  listaPlantilla: "/api/PlantillaRadicado/listaPlantilla",
  registrarEntrante: "/api/radicacion/registrar-entrante",
  autocompleteCampos: "/api/PlantillaRadicado/solicitaAutoCompleteCampos",
  autocompleteTercero: "/api/PlantillaRadicado/autoCompleteTercero",
  autocompleteDestinatarioRestriccion:
    "/api/PlantillaRadicado/solicitaAutoCompleteDestinatarioRestriccion",
  asignarCamposValidacionDinamica:
    "/api/PlantillaRadicado/validacion-dinamica/asignar-campos",
  fechaLimiteRespuesta:
    "/api/tramite/tramites/solicitaFechaLimiteRespuesta",
} as const;
```

### Paso 2 - Usar registry desde el hook

```ts
// src/modules/radicacion/hooks/usePlantillaRadicacionDefault.ts

import { radicacionEndpoints } from "../../../api/endpoints/radicacionEndpoints";

export function usePlantillaRadicacionDefault() {
  // ...
  queryFn: async () => {
    const { data } = await clienteApi.get<ApiResponse<unknown>>(
      radicacionEndpoints.plantillaDefault,
    );
    return data;
  };
}
```

### Paso 3 - Migrar a ruta canonica cuando exista

Cuando el gateway soporte la ruta canonica:

```ts
// src/api/endpoints/radicacionEndpoints.ts

export const radicacionEndpoints = {
  plantillaDefault: "/api/radicacion/plantillas/default",
  listaPlantilla: "/api/radicacion/plantillas",
  registrarEntrante: "/api/radicacion/registrar-entrante",
  autocompleteCampos: "/api/radicacion/plantillas/autocomplete/campos",
  autocompleteTercero: "/api/radicacion/terceros/autocomplete",
  autocompleteDestinatarioRestriccion:
    "/api/radicacion/restricciones/destinatarios/autocomplete",
  asignarCamposValidacionDinamica:
    "/api/radicacion/plantillas/validacion-dinamica/asignar-campos",
  fechaLimiteRespuesta:
    "/api/radicacion/tramites/fecha-limite-respuesta",
} as const;
```

El hook no cambia. Las pantallas no cambian.

## Ejemplo Para Identity

### Antes

```ts
// src/modules/login/services/seLoginUsuario.ts

export async function seLoginUsuario(data: LoginRequestDTO) {
  const response = await clienteApi.post(
    "/api/accout/ValidaUserAplicacion",
    data,
  );

  const resp = response.data;

  if (!resp.success) {
    throw response;
  }

  return resp;
}
```

### Despues, fase legacy centralizada

```ts
// src/api/endpoints/identityEndpoints.ts

export const identityEndpoints = {
  login: "/api/accout/ValidaUserAplicacion",
  verificarSegundoFactor: "/api/accout/VerificarSegundoFactor",
  recoveryStart: "/api/accout/recovery/start",
  recoveryVerifyOtp: "/api/accout/recovery/verify-otp",
  recoveryResetPassword: "/api/accout/recovery/reset-password",
  renew: "/api/auth/renew",
} as const;
```

```ts
// src/modules/login/services/seLoginUsuario.ts

import { identityEndpoints } from "../../../api/endpoints/identityEndpoints";

export async function seLoginUsuario(data: LoginRequestDTO) {
  const response = await clienteApi.post(identityEndpoints.login, data);

  const resp = response.data;

  if (!resp.success) {
    throw response;
  }

  return resp;
}
```

### Despues, fase canonica

```ts
// src/api/endpoints/identityEndpoints.ts

export const identityEndpoints = {
  login: "/api/identity/login",
  verificarSegundoFactor: "/api/identity/otp/verify",
  recoveryStart: "/api/identity/recovery/start",
  recoveryVerifyOtp: "/api/identity/recovery/verify-otp",
  recoveryResetPassword: "/api/identity/recovery/reset-password",
  renew: "/api/identity/token/renew",
} as const;
```

## Ejemplo Para Documentos y Blobs

Los endpoints de documentos requieren cuidado adicional porque manejan:

- `responseType: "blob"`.
- URL temporales devueltas por backend.
- Normalizacion de URLs absolutas a rutas relativas.
- Upload por chunks.
- Cancelacion con `AbortSignal`.

El frontend debe conservar la regla de descargar blobs mediante `clienteApi`, no `fetch` directo, para mantener headers, cookies, token y `baseURL`.

Ejemplo de registry:

```ts
// src/api/endpoints/documentEndpoints.ts

export const documentEndpoints = {
  visualizacionResolve:
    "/api/gestor-documental/documentos/visualizacion/resolve",
  firmaElectronica: (idArchivo: number, nombreGabinete: string) =>
    `/api/gestor-documental/documentos/${idArchivo}/firma-electronica?nombreGabinete=${encodeURIComponent(nombreGabinete)}`,
  almacenamientoBase:
    "/api/gestor-documental/almacenamiento",
  uploadTemporalBase:
    "/api/gestor-documental/almacenamiento/upload-temporal",
  reemplazoPdfBase:
    "/api/gestor-documental/documentos/reemplazopdf",
  eliminarDocumento: (idAlmacen: number) =>
    `/api/gestor-documental/eliminar-documento/${idAlmacen}`,
} as const;
```

Cuando exista `document-service`, el gateway puede enrutar estas rutas legacy al nuevo servicio. Mas adelante se puede cambiar el registry:

```ts
export const documentEndpoints = {
  visualizacionResolve:
    "/api/documentos/visualizacion/resolve",
  firmaElectronica: (idArchivo: number, nombreGabinete: string) =>
    `/api/documentos/${idArchivo}/firma-electronica?nombreGabinete=${encodeURIComponent(nombreGabinete)}`,
  almacenamientoBase:
    "/api/documentos/almacenamiento",
  uploadTemporalBase:
    "/api/documentos/almacenamiento/upload-temporal",
  reemplazoPdfBase:
    "/api/documentos/reemplazopdf",
  eliminarDocumento: (idAlmacen: number) =>
    `/api/documentos/${idAlmacen}`,
} as const;
```

## Gobierno de Endpoints Dinamicos

`AppTable` y UI metadata permiten pasar endpoints dinamicos. Esto debe tratarse como una zona de gobierno.

Riesgo:

```ts
getDynamicTable(endpoint, request)
```

Si el endpoint viene de metadata backend o configuracion externa sin validacion, podria convertirse en una puerta generica hacia rutas no previstas.

Reglas recomendadas:

- El backend/gateway debe validar allowlist de endpoints dinamicos.
- El frontend debe preferir keys logicas cuando sea posible.
- Las rutas dinamicas deben pertenecer a `ui-metadata-service` o a una capacidad explicita.
- No permitir que metadata UI apunte libremente a servicios internos.

Patron recomendado:

```ts
export const uiMetadataEndpoints = {
  defaultTable: "/api/workflowInboxgestion/inboxgestion",
  defaultAction: "/api/dynamic-ui-table/actions/execute",
  exportAppTable: "/api/AppTable/export",
} as const;
```

Fase futura:

```ts
export const uiMetadataEndpoints = {
  defaultTable: "/api/ui-metadata/tables/query",
  defaultAction: "/api/ui-metadata/actions/execute",
  exportAppTable: "/api/ui-metadata/tables/export",
} as const;
```

## Criterios Para Cambiar Una Ruta En React

Cambiar una ruta hardcodeada por ruta canonica solo cuando:

- El gateway soporte la ruta nueva.
- La ruta legacy siga operando durante la transicion.
- Existan pruebas de servicio/hook.
- Si es blob/upload, existan pruebas de `responseType`, headers y cancelacion.
- El contrato de error mantenga `ApiResponse` o el adapter lo normalice.
- El cambio quede limitado al registry de endpoints o al servicio de modulo.

## Orden de Trabajo Recomendado

1. Crear `src/api/endpoints`.
2. Migrar primero `identityEndpoints` sin cambiar rutas reales.
3. Migrar `radicacionEndpoints` sin cambiar rutas reales.
4. Migrar `documentEndpoints`, cuidando blobs y upload por chunks.
5. Migrar `workflowEndpoints` y `correspondenciaEndpoints`.
6. Migrar `uiMetadataEndpoints` con reglas de allowlist.
7. Solo despues cambiar rutas legacy por rutas canonicas.

## Pruebas Recomendadas

Por cada grupo de endpoints:

- Unit test de servicios: verifica que llamen al endpoint centralizado.
- Test de adapters: normalizacion de `ApiResponse`, errores y blobs.
- E2E real por flujo critico:
  - login
  - menu
  - registrar radicacion
  - editar tercero
  - subir documento
  - visualizar documento
  - workflow inbox
  - gestion correspondencia con adjuntos

## Conclusion

La migracion a microservicios si impacta el frontend, pero el impacto debe ser contenido. La preparacion correcta no es multiplicar `baseURL`, sino centralizar endpoints por capacidad, mantener `Clienteaxios.ts` como salida unica y dejar que el gateway resuelva la ubicacion real de cada servicio.

El frontend puede prepararse desde ahora sin bloquear el avance funcional: primero se centralizan rutas legacy, despues se cambian a canonicas cuando el backend y gateway esten listos.

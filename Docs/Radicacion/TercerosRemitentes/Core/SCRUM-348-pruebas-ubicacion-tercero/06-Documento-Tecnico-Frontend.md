# Documento Tecnico Frontend

## Objetivo Frontend

No hay cambio de integracion frontend en SCRUM-348. El objetivo es garantizar por pruebas que el contrato backend consumido por frontend no regrese a nombres legacy ni pierda metadata de ubicacion.

## Seguridad

Frontend debe enviar el JWT vigente. Backend valida `[Authorize]`, claim `defaulalias` y permisos de terceros. No se debe enviar alias, tabla, columna ni permisos calculados desde UI.

## Tabla De Flujo

| Paso | Accion UI | Endpoint | Response Esperado |
|---|---|---|---|
| 1 | Abrir formulario tercero | `POST api/PlantillaRadicado/terceros/formulario` | `AppResponses<TerceroFormularioResponseDto>` |
| 2 | Cargar paises si ubicacion habilitada | `GET .../ubicacion/paises` | `AppResponses<List<TerceroCampoOpcionDto>>` |
| 3 | Seleccionar pais | `GET .../ubicacion/departamentos` | departamentos filtrados |
| 4 | Seleccionar departamento | `GET .../ubicacion/municipios` | municipios filtrados |

## Contratos Que Frontend Puede Seguir Usando

- `POST api/PlantillaRadicado/terceros/formulario`
- `GET api/PlantillaRadicado/terceros/ubicacion/paises`
- `GET api/PlantillaRadicado/terceros/ubicacion/departamentos`
- `GET api/PlantillaRadicado/terceros/ubicacion/municipios`

## Response

El response mantiene `ubicacion.habilitada`, `ubicacion.campos`, `nombreCampoLegacy`, `nombreCanonico`, `etiqueta`, `valorActual`, `idValorActual`, `opciones` y `dependencia`.

## Valores Que Frontend Debe Conservar

- `nombreCampoLegacy` para persistir el campo dinamico correcto.
- `nombreCanonico` para estado interno moderno.
- `valorActual` cuando el valor historico no existe en catalogo.
- `meta.RequestId` para soporte.

## Estados UI Recomendados

Frontend debe conservar los estados definidos en SCRUM-347:

- loading de formulario.
- ubicacion deshabilitada.
- ubicacion habilitada con catalogos.
- catalogo vacio.
- error funcional con `meta.Status` y `meta.RequestId`.

## Manejo De Errores

Mostrar mensajes funcionales desde `errors[].UserMessage` cuando existan. Registrar para soporte `meta.Status` y `meta.RequestId`; no registrar token JWT ni payload sensible.

## Checklist

- Consumir `nombreCanonico`, no hardcodear typos legacy.
- Mostrar `etiqueta`.
- Persistir con `nombreCampoLegacy`.
- Manejar listas vacias como estado valido.
- Manejar `idValorActual = null` sin autoseleccionar un catalogo incorrecto.

## Compatibilidad

El campo `nombreCampoLegacy = "Departemento"` puede llegar para persistencia legacy. La UI debe mostrar `etiqueta = "Departamento"` y manejar `nombreCanonico = "departamento"` como estado moderno.

# Documento Tecnico Frontend

## Objetivo

Consumir ubicacion condicional sin hardcodear campos legacy ni replicar reglas de backend.

## Seguridad

El frontend solo oculta o muestra controles. La autorizacion real permanece en backend mediante JWT, claims y validacion de permisos.

## Tabla De Flujo

| Paso | Accion UI | Backend |
|---|---|---|
| 1 | Abrir formulario | `POST /terceros/formulario` |
| 2 | Render si `ubicacion.habilitada` | Metadata backend |
| 3 | Seleccionar pais | `GET /ubicacion/departamentos` |
| 4 | Seleccionar departamento | `GET /ubicacion/municipios` |
| 5 | Guardar | CRUD terceros existente |

## Request

Usar query params documentados: `idScript`, `idPais`, `idDepartamento`.

## Response

Usar `AppResponses<T>` y leer `data`.

## Contrato esperado

El frontend no debe hardcodear `Pais`, `Departamento`, `Municipio` ni `Ciudad`. Debe usar:

- `nombreCanonico` para estado UI.
- `nombreCampoLegacy` para persistencia en el payload CRUD.
- `dependencia.campoPadreCanonico` para cascadas.
- `dependencia.endpointOpciones` y `dependencia.parametroPadre` para cargar opciones hijas.

## Render

- `control = select` debe mapearse a select moderno.
- `opciones[].id` puede usarse como value visual.
- `opciones[].valor` debe mostrarse como label.
- `seleccionado` indica el valor actual en modo editar.

## Persistencia

Para compatibilidad legacy, los campos dinamicos deben conservar el contrato actual de guardado. Si la plantilla dinamica almacena texto visible, el frontend debe enviar `valor`; si el contrato del formulario existente espera ID, debe respetar el valor actual del campo.

## Deshabilitado

Si `ubicacion` es `null` o `ubicacion.habilitada = false`, el frontend no debe renderizar controles de ubicacion ni llamar endpoints de cascada.

## Estados UI

- `sinUbicacion`
- `paisDisponible`
- `departamentosCargando`
- `municipiosCargando`
- `errorUbicacion`

## Manejo De Errores

Mostrar `errors[].userMessage` cuando exista. No mostrar `message` tecnico completo al usuario final.

## Valores Que Frontend Debe Conservar

- `nombreCampoLegacy`
- `nombreCanonico`
- `dependencia.parametroPadre`
- `opciones[].id`
- `opciones[].valor`

## Checklist

- No usar nombres legacy hardcodeados.
- No enviar alias, tabla ni columna.
- No renderizar ubicacion si esta deshabilitada.
- No cambiar el payload CRUD existente sin contrato backend.

# Modelo De Requerimientos

## Objetivo Funcional

Permitir que la radicacion entrante avance por Q07 cuando la configuracion funcional de plantilla sea `RADICACION SIMPLIFICADA`, `RADICACION INTERNA` o `RADICACION PUBLICA`.

## Actores

- Usuario de radicacion.
- Frontend de radicacion entrante.
- Backend Radicacion.
- Repository transaccional Q01-Q09.

## Precondiciones

- El request conserva el contrato actual.
- Existe configuracion para `IdPlantilla + TipoPlantillaRadicado.IdTipoPlantillaRdicado`.
- `Descripcion_tipo_radicacion` esta configurada.

## Postcondiciones

- Q07 inserta log de respuesta con `MODULO_REGISTRO = RADICACION`.
- La modalidad funcional sigue disponible en configuracion de plantilla.
- No se exige `ModuloRegistro` al frontend.

## Reglas De Negocio

- `Descripcion_tipo_radicacion` no es modulo tecnico de auditoria.
- El modulo tecnico de auditoria para radicacion es `RADICACION`.
- `RegistroLogRespuestalBuilder` debe seguir rechazando `WORKFLOW`, `DOCUARCHI` y `PRODUCCION` en Q07.

## Criterios De Aceptacion

| Caso | Resultado |
|---|---|
| `IdTipoPlantillaRdicado = 2`, descripcion `RADICACION SIMPLIFICADA` | Q07 no falla por ModuloRegistro invalido; persiste `RADICACION`. |
| `IdTipoPlantillaRdicado = 3`, descripcion `RADICACION INTERNA` | Q07 no falla; persiste `RADICACION`. |
| `IdTipoPlantillaRdicado = 4`, descripcion `RADICACION PUBLICA` | Q07 no falla; persiste `RADICACION`. |
| Builder recibe `WORKFLOW` | Error controlado; no se relaja validacion. |

## Fuera De Alcance

- Cambiar contrato publico del endpoint.
- Cambiar controller.
- Cambiar tablas.
- Pedir `ModuloRegistro` al frontend.
- Cambiar significado de `tipoModuloRadicacion`.


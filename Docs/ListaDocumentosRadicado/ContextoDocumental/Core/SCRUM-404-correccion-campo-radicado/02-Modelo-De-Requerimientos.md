# Modelo de requerimientos

## Objetivo funcional y actores

Separar el índice que localiza un radicado del campo físico que relaciona documentos. Actúan el consumidor autenticado, el Controller de Gestor Documental, los servicios de contexto/listado y sus repositorios.

## Precondiciones y postcondiciones

Precondiciones: radicado válido, proveedor `RADICACION` o `WORKFLOW`, gabinete resoluble y columna `ENLASE` presente. Postcondiciones: el GET entrega `campoRadicado=ENLASE`; el POST revalida el contexto y lista con `SourceModule=CONSULTA` y `documentsOnly`.

## Reglas de negocio

- `CAMPO_RADICADO=1` determina el índice funcional, nunca la relación documental.
- La relación documental canónica es `ENLASE`.
- La ausencia física de `ENLASE` produce `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`.
- El POST no confía en gabinete ni campo enviados por el cliente: los revalida contra el radicado.
- En CONSULTA, `CanDelete=false`.

## Casos de uso y flujos alternos

Flujo principal: validar → resolver proveedor → localizar gabinete por su índice → validar metadata ENLASE → responder contexto → revalidar en POST → listar. Alternos: 400 por solicitud/fuente inválida, 404 por radicado inexistente, 409 por ambigüedad, 500 funcional por metadata inválida y 401/403 por seguridad.

## Criterios de aceptación

1. `2500496700021` resuelve y lista por ENLASE.
2. `2600496700085` entrega el resultado funcional real sin excepción por índice.
3. La manipulación del contexto del POST se rechaza.
4. Build, pruebas focales, contrato, DI y E2E pasan.

## Dependencias, restricciones y fuera de alcance

Participan Models, Repository, Services y Core. No hay DDL ni migración. Quedan fuera cambios de interfaz de usuario, React, borrado documental y reescritura de SCRUM-392.

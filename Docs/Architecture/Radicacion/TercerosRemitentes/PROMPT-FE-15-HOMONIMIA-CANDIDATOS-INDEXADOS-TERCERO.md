# PROMPT FE-15 - Flujo frontend para homonimia empresarial con candidatos indexados

## ROL ESPERADO

Actua como arquitecto frontend senior del modulo de radicacion. Debes validar que el cambio backend de indice de homonimia empresarial no rompa el flujo existente de creacion/edicion de terceros remitentes.

## CONTEXTO

El backend puede cambiar su busqueda de homonimia para usar `ra_tercero_homonimia_indice`, pero el frontend no debe conocer ni depender de esa tabla. El flujo visible para el usuario sigue siendo revisar candidatos y confirmar homonimia.

Rutas fisicas canonicas obligatorias:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/
Tools/e2e-agent/
```

## RESTRICCIONES CRITICAS

- No exponer detalles fisicos del indice al usuario.
- No enviar `valor_normalizado` desde frontend.
- No calcular homonimia en frontend.
- No hardcodear empresas o nombres de tablas dinamicas.
- No permitir confirmacion sin candidatos revisados.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- Si se toca contrato API, validar `AppResponses<T>`, `requestId`, `Code` y `UserMessage`.
- Si se toca controller backend por soporte del flujo, mantener `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion de errores.
- ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- Toda API nueva debe ubicarse en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- No ex.Message crudo hacia frontend.
- Sanitizacion de mensaje tecnico.
- Sanitizacion de errores tecnicos.
- No ejecutar SQL ni acceder a repositories desde controller.
- Debe delegar a service/use case.
- Los repositorios backend, si se modifican por esta tarea, deben usar `DapperCrudEngine` y `QueryOptions`.

## Rutas canonicas esperadas

- Docs backend espejo: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-indice-homonimia-tercero/`
- Controller API si se modifica: `DocuArchi.Api/Controllers/Radicacion/PlantillaValidacion/`
- Repository backend si se modifica: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/`

## DOCUMENTACION TECNICA

Actualizar documentacion existente y crear/actualizar, segun aplique:

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-indice-homonimia-tercero/
```

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `05-Pruebas.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Documentar funciones nuevas o modificadas con parametros, retorno, errores y estados UI.

## Observabilidad requerida

Si se toca integracion API o manejo de errores, conservar trazabilidad de:

- `requestId`
- `usuarioId`
- `durationMs`
- `errorCode`
- `metaStatus`

## Objetivo

El indice `ra_tercero_homonimia_indice` es una optimizacion backend. El frontend no debe conocer la tabla ni enviar datos del indice.

El frontend debe conservar el contrato funcional:

1. Envia datos del tercero.
2. Recibe respuesta de homonimia con candidatos.
3. Muestra candidatos al usuario.
4. Si el usuario confirma, reenvia la solicitud con `Homonimia.CandidatosRevisados`.
5. No permite confirmar si no hay candidatos visibles/revisados.

## Reglas frontend

- No hardcodear nombres como `TAX META`, `EMSA`, `PROVENTO` ni `destinatario_externo`.
- No construir reglas de homonimia en el frontend.
- No calcular `valor_normalizado` en el frontend.
- No enviar ids inventados de candidatos.
- No permitir omitir la revision si el backend retorna homonimia.

## Manejo de respuestas

Cuando el backend retorne homonimia:

- mostrar la lista de candidatos retornados
- conservar el identificador tecnico del candidato
- solicitar confirmacion explicita del usuario
- reenviar exactamente los candidatos revisados segun el contrato backend
- conservar y reenviar el token/hash opaco de revision retornado por backend, sin interpretarlo ni calcularlo
- tratar la lista como conjunto exacto: no omitir, agregar ni duplicar ids
- si backend retorna una nueva revision porque cambiaron candidatos, reemplazar la lista visible y exigir confirmacion nuevamente
- si existen mas candidatos que el maximo retornable, completar la paginacion/revision definida por backend y no confirmar un subconjunto

Cuando el backend retorne `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`:

- mantener el formulario
- mostrar el error funcional existente
- no asumir que el registro fue creado

Cuando el backend retorne error tecnico controlado por validacion no disponible:

- no permitir persistencia optimista
- mostrar error de validacion no disponible segun patron existente

## Pruebas frontend requeridas

Agregar o ajustar pruebas para:

- renderizar candidatos de homonimia retornados por backend
- bloquear confirmacion si no hay candidatos
- reenviar `Homonimia.CandidatosRevisados` con ids reales recibidos
- manejar `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`
- manejar exito `TERCEROS_HOMONIMIA_CONFIRMADA`
- manejar candidatos modificados entre revision y confirmacion
- manejar paginacion o bloqueo controlado cuando el conjunto excede el maximo

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar:

- build o typecheck frontend segun scripts existentes
- pruebas unitarias/componentes del flujo de terceros
- prueba focal del reenvio con `Homonimia.CandidatosRevisados`
- validacion manual o E2E si el repo tiene cobertura existente para radicacion
- E2E real en `Tools/e2e-agent/` o justificacion formal si no se puede ejecutar

## Criterios de aceptacion

- No cambia el payload inicial de crear/editar tercero.
- El payload de confirmacion incluye `Homonimia.CandidatosRevisados`.
- El frontend no depende de detalles fisicos del indice.
- El usuario puede registrar si revisa y confirma candidatos validos.
- El usuario no puede registrar saltandose la revision de homonimia.

## ENTREGABLE FINAL

Entregar:

- cambios frontend realizados o confirmacion de no cambio necesario
- pruebas ejecutadas
- documentacion tecnica actualizada
- contrato API validado contra backend
- riesgos residuales

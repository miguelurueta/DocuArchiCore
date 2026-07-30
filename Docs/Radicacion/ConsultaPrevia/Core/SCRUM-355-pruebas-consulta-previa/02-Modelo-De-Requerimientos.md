# Modelo De Requerimientos

## Objetivo Funcional

Garantizar con pruebas automatizadas que Consulta Previa Radicado conserva contratos, seguridad, separacion por capas, persistencia segura, observabilidad y ausencia de deuda WebForms.

## Actores

| Actor | Interes |
|---|---|
| Frontend React | Consumir contratos estables y predecibles. |
| Backend | Mantener controller delgado y servicios/repositories separados. |
| QA | Ejecutar pruebas focales y E2E reales por capacidad. |
| Arquitectura | Bloquear deuda tecnica antes de merge. |

## Precondiciones

- SCRUM-350 a SCRUM-354 estan mergeados.
- Los repos satelite estan disponibles como referencias de proyecto.
- El proyecto de pruebas compila contra `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.

## Postcondiciones

- La suite focal `ConsultaPreviaRadicado` falla si se rompe contrato HTTP, separacion controller-service-repository o patron `DapperCrudEngine + QueryOptions`.
- La documentacion tecnica conserva evidencia de build, pruebas focales y E2E reales con datos de radicacion.
- El cambio queda trazable como `single_repo`: solo `DocuArchiCore` contiene implementacion nueva; los repos satelite permanecen como referencia validada.

## Reglas De Negocio

- Toda respuesta HTTP de Consulta Previa usa `AppResponses<T>`.
- Toda API requiere `[Authorize]`.
- Controller no accede directamente a repositories.
- Repositories no aceptan tabla, columna ni SQL desde frontend.
- Mutaciones de relacion usan transaccion.
- Deuda WebForms queda prohibida en codigo productivo moderno.

## Casos De Uso

| Caso | Actor | Resultado Esperado |
|---|---|---|
| Validar contratos del controller | Arquitectura/QA | Cada endpoint expone `AppResponses<T>`, seguridad y metadata HTTP esperada. |
| Validar query y persistencia | Arquitectura/QA | Repositories mantienen `DapperCrudEngine`, `QueryOptions`, parametros y whitelist. |
| Validar deuda legacy | Arquitectura/QA | Artefactos WebForms no aparecen en codigo productivo moderno. |
| Validar E2E real | QA | Los endpoints responden con datos reales de estructura, consulta, detalle, copia y acciones. |

## Flujo Principal

1. Ejecutar validacion estricta OpenSpec.
2. Compilar solucion completa.
3. Ejecutar pruebas focales `ConsultaPreviaRadicado`.
4. Levantar API local con conexion real.
5. Ejecutar E2E live para estructura, query, detalle, copiar datos y acciones.
6. Registrar evidencia en documentacion tecnica y cerrar revision arquitectonica.

## Flujos Alternos

- Si una prueba focal falla, se corrige el repo satelite que rompio el contrato antes de publicar.
- Si E2E no puede conectar a API o base de datos, el cambio queda bloqueado porque SCRUM-355 exige prueba real.
- Si GitHub Actions no puede ejecutar por limite operativo del repositorio privado, se conserva evidencia local y se usa el flujo OPSXJ autorizado para merge admin cuando el PR sea mergeable.

## Validaciones

- Ruta base del controller: `api/radicacion/consulta-previa`.
- Autorizacion: `[Authorize]` obligatoria.
- Retornos: `Task<ActionResult<AppResponses<T>>>`.
- Persistencia: uso de `IDapperCrudEngine`, `QueryOptions`, `RawParameters` y filtros parametrizados.
- Acciones: transacciones con `Commit` y `Rollback`.
- Estructura services: sin `.cs` planos en la raiz de `MiApp.Services/Service/Radicacion/ConsultaPrevia/`.
- Errores: catalogo con codigos unicos y descriptores completos.

## Restricciones

- No se hardcodean valores funcionales de plantilla en codigo productivo.
- No se agregan nuevos endpoints ni se cambian rutas existentes.
- No se agregan tablas ni migraciones.
- No se permite SQL dinamico desde frontend.

## Criterios De Aceptacion

- OpenSpec valida estricto.
- Build compila.
- Pruebas focales `ConsultaPreviaRadicado` pasan.
- E2E reales pasan con datos de estructura, query, detalle, copia y acciones.
- Documentacion tecnica lista contratos, funciones, pruebas, observabilidad y riesgos.
- El cambio puede publicarse como `single_repo` porque no modifica runtime satelite.

## Dependencias

- `DocuArchi.Api` para controller y DI existentes.
- `MiApp.DTOs` para contratos publicos.
- `MiApp.Models` para modelos internos.
- `MiApp.Services` para servicios, errores y mapeo.
- `MiApp.Repository` para persistencia.
- `Tools/e2e-agent` para E2E live.

## Fuera De Alcance

- Nuevas APIs.
- Cambios de base de datos.
- Cambios de UI.
- Nuevas reglas funcionales de Consulta Previa.

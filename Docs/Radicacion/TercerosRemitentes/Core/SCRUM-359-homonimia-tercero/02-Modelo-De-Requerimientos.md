# Modelo De Requerimientos

## Objetivo Funcional

Permitir que terceros/remitentes empresariales con nombres equivalentes por sufijo juridico sean detectados antes de crear o editar, sin bloquear definitivamente cuando no existe duplicidad fuerte. El usuario puede continuar solo despues de revisar candidatos y confirmar de forma explicita.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario autenticado | Crea o edita terceros/remitentes y revisa candidatos homonimos. |
| Frontend radicacion | Envia payload, muestra candidatos y reenvia confirmacion. |
| Controller terceros | Expone contrato HTTP y delega al service. |
| Service terceros | Orquesta metadata, validaciones, duplicidad, homonimia y persistencia. |
| Motor de reglas configurables | Evalua reglas activas por plantilla/campo. |
| Repository reglas | Lee configuracion y candidatos reales desde metadata validada. |

## Precondiciones

- El usuario tiene sesion valida, claim `defaulalias` y permiso para crear o editar terceros.
- El `idScript` resuelve una plantilla activa con metadata de campos.
- Existe una regla activa `HOMONIMIA_NOMBRE_EMPRESARIAL` configurada por plantilla/campo.
- La regla usa `tipo_regla = HOMONIMIA` o `accion = PERMITIR_CON_CONFIRMACION`.
- El campo objetivo se resuelve desde metadata; no lo define el frontend.

## Postcondiciones

| Condicion | Resultado |
|---|---|
| Duplicidad fuerte | No se persiste el registro. |
| Homonimia sin confirmacion | No se persiste el registro y se retornan candidatos. |
| Homonimia con confirmacion valida | Se persiste el registro y se retorna status de confirmacion. |
| Confirmacion invalida | No se persiste el registro. |

## Reglas De Negocio

| Regla | Descripcion |
|---|---|
| Separacion semantica | Duplicidad fuerte y homonimia revisable son resultados diferentes. |
| No bypass | Confirmar homonimia no desactiva reglas `BLOQUEAR`. |
| Configuracion generica | La regla no contiene nombres empresariales concretos. |
| Metadata backend | Tabla, primary key y campo nombre salen de metadata validada. |
| Normalizacion empresarial | `S.A.`, `S A`, `SAS`, `S.A.S.`, `LTDA`, `CIA`, `ESP` y equivalentes se excluyen para comparar la base empresarial. |
| Confirmacion explicita | El usuario debe enviar bandera de confirmacion y codigo de regla detectada. |
| Candidatos obligatorios | La confirmacion requiere `Homonimia.CandidatosRevisados` con candidatos detectados por backend. |
| Compatibilidad | Payloads existentes sin confirmacion siguen haciendo model binding correctamente. |

## Casos De Uso

| Caso | Entrada | Resultado |
|---|---|---|
| Crear sin homonimia | Nombre no equivalente a registros existentes | `200 OK` flujo existente |
| Crear con duplicidad fuerte | Identificacion/NIT equivalente | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| Crear con homonimia | Nombre equivalente y documento distinto/ausente | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| Crear con homonimia confirmada | Confirmacion y codigo correctos | `200 TERCEROS_HOMONIMIA_CONFIRMADA` |
| Editar con homonimia | Nuevo nombre equivalente a otro registro | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| Editar mismo registro | Nombre equivalente al mismo registro editado | No se considera candidato propio |
| Confirmacion invalida | Codigo o candidatos no corresponden | `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` |
| Servicio de duplicidad no disponible | Dependencia no resuelta en crear/editar | Error tecnico controlado; no persiste |

## Flujo Principal

1. Frontend envia crear o editar tercero.
2. Controller valida autorizacion existente y delega al service.
3. Service resuelve plantilla, tabla dinamica, primary key y metadata de campos.
4. Service valida obligatorios, tipos y visibilidad segun reglas existentes.
5. Service invoca motor de duplicidad.
6. Motor carga reglas activas y candidatos.
7. Motor normaliza nombre empresarial y compara.
8. Si detecta homonimia confirmable sin confirmacion, retorna detalle.
9. Service construye `AppResponses<TerceroOperacionResponseDto>` con `Duplicidad` y `Homonimia`.
10. Frontend muestra candidatos y pide decision al usuario.
11. Frontend reenvia con confirmacion explicita.
12. Service valida codigo de regla y candidatos revisados.
13. Service persiste y retorna `TERCEROS_HOMONIMIA_CONFIRMADA`.

## Flujos Alternos

| Flujo | Resultado |
|---|---|
| Regla fuerte antes de homonimia | Se bloquea por duplicidad fuerte. |
| Regla de homonimia inactiva | No se aplica revision; conserva comportamiento segun reglas activas restantes. |
| Confirmacion enviada sin homonimia detectada | Se ignora para el flujo normal o se rechaza si contradice el resultado detectado, segun validacion del service. |
| Error tecnico | Respuesta sanitizada con requestId y codigo catalogado del modulo. |

## Validaciones

- `IdScript` requerido y activo.
- Metadata de plantilla activa.
- Campos requeridos por metadata.
- Tipos de datos dinamicos.
- Campo de nombre resuelto por metadata.
- Regla activa con campo configurado.
- Codigo de confirmacion coincide con la regla detectada.
- Candidatos revisados existen dentro del resultado de homonimia detectado.
- En la implementacion actual, el conjunto revisado debe coincidir con el conjunto detectado para evitar confirmaciones parciales silenciosas.
- No persistir ante revision pendiente.

## Restricciones

- No hardcodear nombres como `EMSA`, `TAX META`, `PROVENTO` o equivalentes en business logic.
- No aceptar tabla, columna, alias ni SQL desde frontend.
- No acceder a repository desde controller.
- No relajar permisos de crear/editar.
- No exponer SQL, rutas fisicas, connection strings, tokens ni stack traces.
- No mover reglas de negocio a DTOs o controllers.

## Criterios De Aceptacion

| Criterio | Evidencia |
|---|---|
| Nombre empresarial equivalente retorna revision | E2E con `TAX META S. A.` -> `TAX META`. |
| Confirmacion valida permite persistir | E2E confirmado retorna `TERCEROS_HOMONIMIA_CONFIRMADA`. |
| Confirmacion sin candidatos no permite persistir | Test focal retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`. |
| Confirmacion con candidato ajeno no permite persistir | Test focal retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`. |
| Duplicidad fuerte no se salta | Test focal de service. |
| Regla es generica | SQL y repository usan metadata, no nombres concretos. |
| Error es seguro | ErrorCatalog y response sanitizada. |
| Frontend puede integrar | `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md`. |

## Dependencias

- Reglas de duplicidad configurables de SCRUM-357.
- Metadata dinamica de plantilla validacion.
- ErrorCatalog del modulo de terceros.
- E2E agent bajo `Tools/e2e-agent`.
- SQL idempotente de reglas en `Docs/Architecture/Radicacion/TercerosRemitentes/Sql/001-ra-terceros-reglas-duplicidad-mysql51.sql`.

## Fuera De Alcance

- Tabla dedicada de auditoria de confirmaciones.
- Indice fisico sobre nombre normalizado.
- Cambio visual frontend dentro de este repo backend/core.
- Migracion de reglas historicas no relacionadas.

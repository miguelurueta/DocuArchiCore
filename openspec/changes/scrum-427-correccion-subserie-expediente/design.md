## Context

**Restricción vigente: solo backend, según corrección explícita del usuario.** No modificar ni probar React. Las propuestas previas que incluyen implementación frontend quedan fuera del alcance; conservarlas únicamente como diagnóstico y dependencia externa. Los cambios React realizados se retiraron. La validación manual del usuario sigue pendiente; no tratar las pruebas locales como aprobación del frontend.

- Jira issue key: SCRUM-427
- Jira summary: CORRECCION-SUBSERIE-EXPEDIENTE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-427

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

El PROMPT-17 transcrito a continuación conserva el alcance original de subserie. La ampliación autorizada de nombre/tema/asunto se define en D-04 a D-07 y en `02-Nombre-Tema-Asunto.md`; esas decisiones prevalecen sobre las restricciones originales que excluían cambios frontend/DTO/Services. La evidencia del fix original no acredita la ampliación.

# PROMPT-17-BE-CORRECCION-LOOKUP-SUBSERIE-EXPEDIENTE

## Rol esperado

Actuar como ingeniero backend senior .NET. Corregir el identificador SQL defectuoso mediante el menor cambio posible, verificar creación y edición, y separar los resultados comprobados de las hipótesis. No declarar ausencia de regresiones sin evidencia.

## Objetivo y seguimiento

Corregir el lookup compartido de subseries que afecta la creación y edición de expedientes.

Gestionar el trabajo mediante un SCRUM independiente de tipo Bug, con título sugerido: **Corregir lookup de subserie en creación y edición de expedientes**. Buscar primero si existe un ticket equivalente para evitar duplicados. No reabrir SCRUM-421, ya finalizado, ni inventar una clave Jira.

Adjuntar este diagnóstico al ticket y seguir el flujo Jira/OpenSpec vigente del workspace. Este documento es una instrucción de trabajo; su existencia no acredita creación del ticket, implementación, pruebas ni cierre.

## Inspección previa obligatoria

Leer las instrucciones aplicables de cada repositorio y verificar las referencias contra el código vigente. Las rutas siguientes son relativas al workspace que contiene los repositorios:

- `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs`.
- `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs`.
- `MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/Descriptors/IStorageDescriptorCatalogRepository.cs`.
- `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs`.
- `MiApp.Services/Service/GestorDocumental/Expedientes/EditarExpedienteUseCase.cs`.
- Controladores vigentes de creación y edición en `DocuArchi.Api`: localizar sus rutas reales antes de editar o probar.
- Pruebas de expedientes en `DocuArchiCore/tests/TramiteDiasVencimiento.Tests`.

Leer como contexto, sin mezclar sus cambios, [PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md](PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md).

## Diagnóstico y nivel de evidencia

La revisión del código local confirmó que `ExpedienteWriteRepository.ResolveLookupAsync()` proyecta una columna incorrecta en `subseries_documentales`:

```sql
SELECT NOMBRE_SUB_SERIE AS Name
FROM subseries_documentales
```

Este fragmento representa la proyección defectuosa, no la consulta completa: el repositorio también aplica filtros y límite.

Evidencia de ejecución aportada durante la investigación:

```text
RequestId: 0HNPE5389FD36:00000001
Stage: lookup
result.ErrorMessage: GetAllAsync Unknown column 'NOMBRE_SUB_SERIE' in 'field list'
Exception: InvalidOperationException: EXPEDIENTE_LOOKUP_FAILED

ExpedienteWriteRepository.OneAsync(): línea 422
ExpedienteWriteRepository.ResolveLookupAsync(): línea 201
CrearExpedienteUseCase.ExecuteAsync(): línea 150
```

La ejecución reportada corresponde a creación; no fue repetida al preparar este prompt. El impacto en edición se verificó mediante el flujo de código, pendiente de reproducción.

Referencias concordantes del identificador esperado:

- `InstrumentoArchivisticoRepository.cs:231`: `Nombre_Subserie AS NombreSubSerie`.
- `IStorageDescriptorCatalogRepository.cs:85`: `Nombre_Subserie AS Nombre`.

Verificar `Nombre_Subserie` en el esquema del alias efectivo de la aplicación. Las referencias de código y la evidencia aportada no demuestran que todos los ambientes tengan esquemas idénticos.

## Corrección puntual

En `ExpedienteWriteRepository.cs`, dentro de `ResolveLookupAsync()`, aproximadamente en la línea 206:

```diff
- ["NOMBRE_SUB_SERIE AS Name"]
+ ["Nombre_Subserie AS Name"]
```

Conservar `AS Name`: `NameLookup.Name` alimenta `lookup.SubSerie`, cuyo valor se utiliza en la persistencia del nombre de la subserie. No cambiar el alias a `NombreSubSerie` al copiar la referencia de otro repositorio.

La diferencia incluye un guion bajo adicional en el identificador defectuoso; no es únicamente una variación de mayúsculas.

Si el código vigente ya contiene la corrección, verificar su commit, despliegue y evidencia antes de modificarlo. Si el esquema contradice este diagnóstico, detener la sustitución y documentar la discrepancia sin alterar la base de datos.

## Alcance funcional

- Creación: `POST /api/gestion-expedientes` alcanza el lookup desde `CrearExpedienteUseCase`, aproximadamente en la línea 150.
- Edición: `PUT /api/gestion-expedientes/{idExpediente}` alcanza el mismo lookup desde `EditarExpedienteUseCase`, aproximadamente en la línea 370.
- Edición puede fallar aunque únicamente se cambie el nombre, si el payload conserva una subserie y supera las validaciones previas.
- La consulta se ejecuta cuando `IdSubSerie > 0` y las referencias anteriores del lookup son válidas.
- El fallo interrumpe ambos flujos antes de llamar a `CreateAsync()` o `UpdateAsync()`. En esos flujos no se alcanza la transacción de escritura correspondiente ni sus inserciones, actualizaciones o auditoría transaccional.
- En creación tampoco se alcanza la inicialización XML invocada desde `CreateAsync()`. No atribuir a edición una escritura XML que no se haya comprobado en su implementación.

## Restricciones y compatibilidad

- Corregir la referencia compartida; no duplicar lógica para creación y edición.
- No agregar, renombrar ni migrar columnas de la base de datos.
- Conservar las firmas, los DTO, el alias de mapeo y el contrato frontend.
- No modificar los códigos HTTP ni los códigos públicos de error.
- Conservar los filtros de `Id_SubSeries`, `Series_Documentales_Id_Series`, `Ra_registro_instrumento_archivistico_id_instrumento`, `Estado_SubSerie` y `Estado_Publico_Sub_Serie`.
- No modificar retención, autorización, clasificación, concurrencia, transacciones, auditoría ni reglas de negocio.
- No realizar reemplazos globales de nombres similares.
- No modificar archivos ajenos al defecto para hacer pasar los checks.

La modificación es compatible por estructura con ambos consumidores porque conserva la proyección `Name` y todos los filtros. La compatibilidad efectiva y la ausencia de regresiones deben respaldarse con las validaciones siguientes.

## Validación y criterios de aceptación

1. Registrar el commit, ambiente de prueba y esquema/alias utilizado, sin credenciales ni cadenas de conexión. Para pruebas con escrituras reales, obtener autorización explícita del ambiente y las cuentas de prueba conforme a las instrucciones del workspace.
2. Confirmar mediante una consulta de solo lectura que el esquema contiene `Nombre_Subserie`. Ejecutar el lookup mediante el motor real y un esquema representativo: demostrar el fallo del identificador anterior y el éxito del corregido. No alterar producción para reproducir el error.
3. Incorporar una prueba de regresión con el motor SQL real y datos controlados que alcance efectivamente la consulta de subserie. Un mock o una aserción sobre el texto de la columna puede complementar, pero no sustituir, esta comprobación.
4. Compilar `MiApp.Repository` y los consumidores afectados; ejecutar las pruebas pertinentes de creación, edición y persistencia. Identificar las pruebas ejecutadas y sus resultados.
5. Crear un expediente con serie y subserie válidas: comprobar respuesta exitosa, persistencia del identificador y nombre de subserie, auditoría e inicialización XML esperadas.
6. Editar un expediente con subserie válida, incluyendo un caso que cambie solo el nombre: comprobar guardado, conservación de la clasificación y auditoría. Utilizar una versión de concurrencia vigente.
7. Verificar creación y edición sin subserie usando `null`; no usar `0`, porque las validaciones actuales rechazan valores no positivos cuando están presentes. Escoger una serie y configuración que permitan este caso.
8. Confirmar que subseries incompatibles con la serie o instrumento, inactivas o no públicas siguen siendo rechazadas, sin escrituras del expediente. No cambiar las reglas para facilitar la prueba.
9. Registrar RequestId, resultado esperado/obtenido y comprobaciones de persistencia de cada caso. Limpiar únicamente los datos de prueba autorizados.
10. Revisar el diff final: el cambio funcional esperado es una única proyección en el repositorio compartido, acompañado de las pruebas y evidencias necesarias. Cualquier ampliación debe justificarse por un defecto comprobado y gestionarse separadamente cuando corresponda.

No marcar como PASS una prueba omitida, no ejecutada o sustituida por análisis estático. Si falta un ambiente autorizado, informar la validación pendiente; no declarar el defecto validado de extremo a extremo.

## Deuda adicional fuera del cambio

`OneAsync()` descarta el detalle de `result.ErrorMessage`:

```csharp
if (!result.Success)
    throw new InvalidOperationException("EXPEDIENTE_LOOKUP_FAILED");
```

El catch de edición registra `ex.GetType().Name`, pero no entrega `ex` al logger. Mantener ambas mejoras de observabilidad fuera del parche SQL y gestionarlas mediante su alcance o ticket correspondiente. No exponer errores SQL crudos en la respuesta pública.

## Entrega requerida

- Clave y enlace del Bug utilizado.
- Archivos y commits modificados, con explicación de compatibilidad.
- Evidencia de consulta real y matriz de resultados de creación/edición, con y sin subserie y casos rechazados.
- Resultados de compilación y pruebas, distinguiendo aprobadas, fallidas y pendientes.
- PR y estado de los checks según el flujo del workspace.
- Diagnóstico actualizado con el alcance realmente corregido, sin afirmar resolución de otros fallos no reproducidos.

**Estado inicial de este prompt:** defecto identificado en código y corrección propuesta; no se aplicó el parche ni se ejecutaron pruebas de integración durante su redacción.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-427-correccion-subserie-expediente.

## Decisions

- D-01: Sustituir una proyeccion en ResolveLookupAsync; conservar AS Name y filtros. No modificar esquema ni observabilidad.
- D-02: Regresion con DapperCrudEngine y MySQL Testcontainers, fixture minimo schema.sql/seed.sql. Ejecutar antes/despues del parche. Los E2E contra ambiente real requieren autorizacion de ambiente/cuentas; no equiparar prueba de lookup con POST/PUT reales.
- D-03: Repository contiene el fix; Core contiene pruebas y seguimiento. Consumidores API/Services mantienen trazabilidad sin PR vacio. Mantener pendientes E2E y gates que no se hayan ejecutado.
- D-04: En creación, nombreExpediente informa CODIGO_UNICO; si se omite, es null, vacío o solo espacios, usar el generador existente. Conservar contador y CODIGO_LARGO. Máximo 70 caracteres para el nombre efectivo, sin truncar ni rechazar duplicados por nombre.
- D-05: Los controles React temaExpediente/asuntoExpediente ya existen. Conectar estado, request, DTO, comando y persistencia a TEMA_EXPEDIENTE/ASUNTO_EXPEDIENTE respectivamente. Nunca rellenarlos con nombreExpediente ni con el código generado. La normalización de vacíos y compatibilidad de clientes que omiten estos campos debe quedar explícita antes de implementar.
- D-06: Auditar lecturas, búsqueda, selector, edición, XML y referencias por CODIGO_UNICO para conservar identidad por ID_EXPEDIENTE cuando se repiten nombres. No autogenerar ni renombrar códigos durante edición como consecuencia implícita de esta regla de creación; definir el comportamiento de edición antes de cambiarlo.
- D-07: Ampliación funcional pendiente. Reconciliar composición y matriz operativa con DTOs, Services, Repository y el frontend real externo al catálogo backend; confirmar el rol de API. No publicar con la composición original de solo Repository/Core.

### D-08: QA backend encadenado

Reutilizar auth/config/httpClient/masking/mysqlQuery de Tools/e2e-agent en un escenario SCRUM-427, sin importar suites históricas que registran tests con otras expectativas o hacen UPDATE SQL. Crear nueve expedientes sintéticos, editar cada ID después de comprobar su registro y volver a consultar. Escribir solo por POST/PUT; leer catálogos, snapshots de todas las columnas y auditoría mediante SELECT. Mantener XML y rechazos de concurrencia bajo comprobación. Contratos sin soporte y renombrado permanecen pendientes explícitos. La ejecución live requiere ambiente/cuenta identificados y autorización; el comando deshabilitado se omite, no acredita PASS. Diseño operativo: `Docs/GestorDocumental/Expedientes/Core/SCRUM-427-correccion-subserie-expediente/03-QA-Registro-Edicion-Real.md`.

### D-09: Contrato de validación y conservación

Ampliación autorizada posterior al diagnóstico: nombre de hasta 70 en POST/PUT; POST ausente genera y PUT ausente conserva, mientras PUT explícito vacío/null rechaza. Renombrar actualiza CODIGO_UNICO por ID y versión, sin alterar consecutivo/CODIGO_LARGO/identidad/XML. Propiedades opcionales PUT registran presencia JSON para distinguir omisión de borrado; resolver omitidos desde el registro autorizado antes de retención/lookup. Incorporar tema/asunto/observación/solicitante a escritura y lectura, con identificación de solicitante de 60 caracteres; contadores permanecen derivados y de solo lectura. No inventar un límite de negocio para LONGTEXT. Rechazar propiedades desconocidas en DTO de escritura para no aceptar silenciosamente campos no soportados. Proteger fechas fuera del rango SQL y desbordamiento de retención con error funcional. Reutilizar E2E real y probar también omisión y borrado, sin modificar React.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

Composición actualizada para D-09. Los cambios locales aún requieren publicar/revisar sus PR y comprobar los gates correspondientes. API recompila y consume los contratos, sin diff propio. React está excluido.

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Validación y revisión del contrato |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | Validación SQL y revisión |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | Validación de reglas y revisión |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services | Gates y evidencia E2E actualizados |

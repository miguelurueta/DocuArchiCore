# PROMPT-18-FE-CORRECCION-CREACION-EDICION-NOMBRE-Y-CAMPOS

## Objetivo y alcance

Actuar como ingeniero React/TypeScript y corregir el recorrido de datos de creación y edición de expedientes: carga, presentación, validación, petición, respuesta y selección en radicación.

Este documento conserva la exploración del 2026-10-20 asociada al contexto de SCRUM-427. No acredita implementación frontend, publicación, despliegue ni cierre del ticket. Verificar el seguimiento Jira/OpenSpec vigente antes de asignar el trabajo; no inventar claves ni crear duplicados.

Repositorio frontend de referencia:

```text
D:\imagenesda\React\DocuArchiCore.react
```

Leer las instrucciones aplicables y verificar las referencias contra el código vigente antes de modificarlo. Los cambios React anteriores de esta investigación fueron revertidos: no asumir que están implementados. Preservar cambios ajenos, incluido cualquier cambio preexistente de `package-lock.json`.

El presente encargo documental no autoriza ejecutar cambios en React ni pruebas reales por sí mismo. El agente que implemente debe trabajar con la autorización y alcance de su sesión. Las dependencias backend deben coordinarse explícitamente; no resolverlas inventando propiedades que la API no consume.

## Política confirmada por el usuario

### Actualización backend D-09 de SCRUM-427

La matriz de exploración posterior describe el estado anterior. La implementación backend local ahora admite tema/asunto/observación, nombre del solicitante e identificación del solicitante en POST y PUT, y los devuelve en detalle/edit-model. Identificación del solicitante: máximo 60 caracteres. No duplicar nombre en tema/asunto.

POST conserva la política de nombre opcional; PUT permite renombrar hasta 70 caracteres y conserva el nombre si se omite. Un nombre explícito null, vacío o solo espacios en PUT se rechaza. Los demás opcionales omitidos se conservan; null explícito limpia los campos anulables y establece folios en cero. Tema/asunto/observación conservan también la cadena vacía cuando se envía.

Los contadores `paginasDigitalizadas` y `documentosElectronicos` son de solo lectura. Los DTO de escritura rechazan propiedades desconocidas: construir el payload explícitamente, sin reenviar todo el objeto recibido en detalle/edit-model. Mantener `rowVersion` y los identificadores obligatorios de clasificación.

Esta actualización no acredita cambios React ni pruebas de navegador. Comprobar que el backend desplegado incorpora D-09 antes de conectar estos campos; las evidencias y resultados de la ampliación se registran en la carpeta documental de SCRUM-427.

- En creación, si se envía nombre, persistirlo como nombre del expediente en `CODIGO_UNICO`; si falta o solo contiene espacios, usar la generación backend.
- Se permiten nombres repetidos. La selección y las relaciones deben conservar `idExpediente` como identidad.
- `CODIGO_UNICO` es `varchar(70) NOT NULL`. El DDL aportado tiene clave primaria compuesta `(ID_EXPEDIENTE, CODIGO_UNICO)` y no establece unicidad independiente para el nombre.
- Tema y asunto representan los valores propios de sus controles; no copiar el nombre a esas columnas.
- El control que recibe el expediente creado debe mostrar su nombre persistido, no utilizar el alias como nombre.
- No modificar esquema SQL, reglas de clasificación, autorización, retención ni lógica de subseries como parte de esta corrección frontend.

## Hallazgos confirmados por lectura de código

Rutas siguientes relativas a `src/modules/`.

| Etapa | Hallazgo | Referencia aproximada |
|---|---|---|
| Creación | Captura siete campos que no incorpora al POST. | `gestionExpedientes/components/ExpedienteForm/ExpedienteForm.tsx`, `buildCreateRequest`, línea 431; controles desde 1535. |
| Contrato de escritura | El tipo `ExpedienteWriteRequest` tampoco incluye esos siete campos. | `gestionExpedientes/types/expediente.types.ts`, línea 213. |
| Edición: lectura | `valuesFromDetail` inicializa los siete campos con cadenas vacías; el tipo de detalle tampoco los contempla. | `ExpedienteForm.tsx`, línea 163; `expediente.types.ts`, línea 58. |
| Edición: pantalla | La sección `mode === "edit"` no renderiza los siete controles. No afirmar que el usuario los modifica y luego se pierden en este formulario: actualmente no puede editarlos allí. | `ExpedienteForm.tsx`, línea 1653. |
| Edición: petición | `buildEditRequest` reutiliza `buildCreateRequest` y agrega `rowVersion`; mantiene las omisiones. | `ExpedienteForm.tsx`, línea 487. |
| Nombre | Creación exige nombre y permite 120 caracteres, incompatible con la política opcional y el máximo físico de 70. Edición permite modificar el nombre. | `ExpedienteForm.tsx`, líneas 1535 y 1655; revisar además validadores del servicio. |
| Pruebas existentes | Una prueba espera que tema y páginas digitalizadas no se envíen. Esa expectativa consolida el comportamiento defectuoso y debe revisarse según contrato acordado. | `ExpedienteForm.spec.test.tsx`, caso «envía fecha civil y excluye idResponsable/campos locales», aproximadamente línea 470. |

Los siete campos son:

| Campo frontend | Situación backend local observada | Acción |
|---|---|---|
| `temaExpediente` | DTO de creación local ya lo contempla. | Verificar contrato realmente ejecutado y conectar creación; acordar lectura y escritura de edición. |
| `asuntoExpediente` | DTO de creación local ya lo contempla. | Igual que tema; conservar independencia del nombre. |
| `observacionExpediente` | No está en el DTO de creación revisado. | Requiere contrato backend; columna candidata `OBSERVACION_EXPEDIENTE`. |
| `nombreSolicitante` | No está en el DTO de creación revisado. | Confirmar semántica antes de mapear a `NOMBRE_PERSONA_EXPEDIENTE`. |
| `identificacionSolicitante` | No está en el DTO de creación revisado. | Confirmar semántica antes de mapear a `IDENTIFICACION_PERSONA_EXPEDIENTE` (varchar 60). |
| `paginasDigitalizadas` | Repositorio inicializa el contador en cero; no forma parte del DTO revisado. | Decidir si es calculado o editable; columna candidata `NUMERO_DIGITALIZADO_CONTENIDO`. |
| `documentosElectronicos` | Repositorio inicializa el contador en cero; no forma parte del DTO revisado. | Decidir si es calculado o editable; columna candidata `NUMERO_ELECTRONICO_CONTENIDO`. |

Las correspondencias candidatas no constituyen contratos aprobados. La presencia de una columna en la base de datos no autoriza a aceptar su escritura desde el cliente. Cambios locales del backend no prueban que estén desplegados.

## Nombre y alias en el control receptor

Recorrido confirmado:

1. `gestionExpedientes/components/ExpedienteFormDrawer/ExpedienteFormDrawer.tsx` entrega `result.data` al callback de creación.
2. `radicacion/components/RadicacionForm.tsx`, `handleCreatedExpediente` (aprox. 1249), guarda `idExpediente`, `codigoUnico` y el alias opcional.
3. `gestionExpedientes/components/ExpedientePicker/expedientePicker.model.ts`, `buildExpedientePickerLabel` (153), construye:

```ts
return value.aliasExpediente
  ? `${value.codigoUnico} · ${value.aliasExpediente}`
  : value.codigoUnico;
```

4. `ExpedientePicker.tsx` usa `idExpediente` como clave y valor de opción (129–130), y el helper para resultados y selección (137 y 829).
5. `radicacion/adapters/radicacionRegistroRequest.mapper.ts` (67) envía `{ Expediente: value.codigoUnico.trim(), idExpediente }`.
6. `handleEditedExpediente` (1275) reemplaza la selección con ID y código, sin alias. Verifica que la respuesta corresponda al expediente seleccionado.

Conclusión: el alias se concatena en la etiqueta; no sustituye al ID en este recorrido. No afirmar que el alias se envía como identificador.

Con el registro 611 aportado (`CODIGO_UNICO=prueba2`, `ALEAS_EXPEDIENTE=segunda prueba22`), si la respuesta contiene esos datos, el código revisado produciría:

```text
Después de crear: prueba2 · segunda prueba22
Después de editar: prueba2
```

Esto es una predicción del código, no evidencia de navegador. Si se observa solo el alias después de crear, capturar la respuesta sanitizada y verificar la versión ejecutada.

Corregir la etiqueta compartida para mostrar consistentemente el nombre persistido devuelto por la API (`codigoUnico`, según la política actual), tanto en resultados como en selección tras crear/editar. Mantener el alias como metadato si el contrato lo entrega. No reemplazar el ID con el nombre, no agregar restricciones de unicidad y no usar exclusivamente el nombre de la petición: puede estar vacío cuando el backend lo genera.

## Decisiones pendientes antes de cerrar implementación

### Renombrado en edición

El frontend permite escribir otro nombre y lo envía. El backend local revisado conserva `CODIGO_UNICO`: `EditarExpedienteUseCase` pasa el código existente y `ExpedienteWriteRepository.UpdateAsync` no actualiza esa columna. Tampoco copia el nombre a tema/asunto.

No hay decisión confirmada sobre renombrar expedientes existentes:

- Si se permite: coordinar persistencia, respuesta y lectura backend, respetando máximo 70 e identidad por ID.
- Si no se permite: mostrar el nombre como no editable y conservarlo en la petición solo si el contrato lo requiere.

No presentar como corregido el renombrado mientras el backend ignore ese cambio. La política de autogeneración en creación no decide qué debe ocurrir al vaciar un nombre durante edición.

### Contadores

Confirmar si se calculan a partir de documentos o si el usuario puede modificarlos. Si son calculados, presentarlos como solo lectura con valores del servidor. Si son editables, acordar contrato, permisos y validación de enteros no negativos antes de enviarlos.

### Vacío, omisión y conservación

Definir con el backend cómo distinguir «sin cambios» de «borrar el contenido». No enviar vacíos desde el constructor compartido mientras el formulario de edición no haya cargado los valores existentes.

## Trabajo propuesto

1. Revisar DTO/API vigentes para creación, detalle/edit-model y edición; registrar la matriz de campos soportados y dependencias pendientes.
2. Alinear tipos TypeScript, adaptadores de respuesta y validadores del servicio con esos contratos. Evitar `any` y no silenciar campos desconocidos para aparentar compatibilidad.
3. Hacer opcional el nombre de creación y limitarlo a 70; delegar su generación al servidor. No aplicar esta regla automáticamente a edición.
4. Incorporar los campos acordados al POST y verificar su persistencia. Mantener intactos los campos que ya se envían: clasificación, fechas, folios, responsable, alias y unidad de conservación.
5. Completar carga y controles de edición antes de ampliar el PUT. Preservar `rowVersion`, capacidades, bloqueos y protecciones contra respuestas de otro expediente.
6. Resolver renombrado según decisión explícita; documentar cualquier dependencia backend.
7. Unificar la etiqueta del selector en búsqueda, selección, creación y edición con el nombre persistido.
8. Actualizar las pruebas que hoy esperan omisiones. No modificar expectativas de identidad para usar nombres.
9. Ejecutar pruebas enfocadas y compilación; después realizar el recorrido real autorizado. Informar claramente qué quedó pendiente.

## Matriz de aceptación y pruebas

| Caso | Resultado esperado |
|---|---|
| Crear con nombre, tema y asunto distintos | POST y consulta posterior conservan cada valor en su campo. |
| Crear sin nombre o con espacios | Backend genera el nombre; la respuesta alimenta el selector. |
| Crear dos expedientes con el mismo nombre | Ambos se guardan con IDs distintos; seleccionar uno no relaciona el otro. |
| Nombre de 70 / 71 caracteres | Aceptar 70 y rechazar 71 según contrato, sin truncamiento silencioso. |
| Observación y solicitante | Enviar, persistir y recuperar solo cuando exista contrato acordado; no marcar como aprobado si falta. |
| Abrir edición de un expediente con datos | Cargar sus valores reales; no sustituirlos por vacíos. |
| Editar un campo y volver a consultar | Guardar el cambio y conservar los demás campos, incluidos tema/asunto. |
| Borrar explícitamente un campo opcional | Cumplir semántica acordada de borrado; distinguirlo de omitir un campo no modificado. |
| Renombrar o bloquear renombrado | Comportamiento coherente con la decisión aprobada en UI y API. |
| Crear/editar y seleccionar en radicación | Mostrar nombre persistido; relacionar por ID; alias no determina identidad. |
| Editar con versión desactualizada o sin permiso | Conservar manejo de concurrencia y capacidades vigente. |
| Con y sin subserie; subserie incompatible | Mantener selecciones válidas y rechazo de incompatibles. |
| Contadores | Mostrar o editar según la política acordada, sin controles que aparenten guardar valores descartados. |

Separar evidencia de pruebas unitarias, integración con MySQL, API real y navegador. Una prueba con mocks no demuestra persistencia real ni ausencia de regresiones.

## Evidencia ya disponible y sus límites

El 2026-10-20 se ejecutó en el workspace backend:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ExpedienteSubserieLookupMySqlTests|FullyQualifiedName~ExpedienteCreationDescriptionContractTests" --logger "trx;LogFileName=scrum427-validacion-creacion-edicion.trx" --results-directory .tmp/scrum427-validacion --verbosity quiet
```

Resultado: **8 aprobadas, 0 fallidas, 0 omitidas**.

Evidencia local:

```text
.tmp/scrum427-validacion/scrum427-validacion-creacion-edicion.trx
tests/TramiteDiasVencimiento.Tests/ExpedienteSubserieLookupMySqlTests.cs
tests/TramiteDiasVencimiento.Tests/ExpedienteCreationDescriptionContractTests.cs
```

La prueba de repositorio usa MySQL aislado, crea y consulta expedientes con nombres repetidos, vacíos y de 70 caracteres; verifica tema/asunto, XML y auditoría; luego actualiza y consulta para verificar conservación de código, tema y asunto. Las pruebas de contrato verifican nombre opcional, límite 70/71 y transporte independiente de nombre, tema y asunto.

No demuestra el recorrido HTTP completo, la visualización de React, el renombrado ni el guardado de los otros campos pendientes. No equivale a «todos los campos no modificados están cubiertos».

Existe `playwright/gestionExpedientes/crear-expediente-real.e2e.spec.ts`, pero no cubre por sí solo creación → consulta → edición → consulta. Revisar y ampliar cobertura según autorización; no ejecutar indiscriminadamente scripts E2E que escriben en una base real.

La ejecución real está pendiente de identificar y autorizar ambiente/URL y cuenta de prueba. `D:\imagenesda\GestorDocumental\AGENTS.md` exige: «No ejecutar E2E real, carga, ni activar el gate sin autorización explícita para el ambiente y las cuentas de prueba». No guardar credenciales, cookies, tokens ni cadenas de conexión en este documento, resultados o commits.

## Entrega

- Resumen de archivos y contratos modificados, con las decisiones de renombrado y contadores.
- Matriz anterior con resultado, evidencia y pendientes por caso.
- Evidencia sanitizada de petición/respuesta y consultas de comprobación en el ambiente autorizado.
- Dependencias backend separadas de la implementación React.
- No declarar implementado, desplegado, probado en navegador o cerrado SCRUM-427 sin evidencia específica.

Contexto relacionado: [PROMPT-15](PROMPT-15-FE-CORRECCION-JERARQUIA-SELECCION-EXPEDIENTE.md), [PROMPT-17](PROMPT-17-BE-CORRECCION-LOOKUP-SUBSERIE-EXPEDIENTE.md) y diagnóstico backend `Docs/GestorDocumental/Expedientes/Core/SCRUM-427-correccion-subserie-expediente/02-Nombre-Tema-Asunto.md`.

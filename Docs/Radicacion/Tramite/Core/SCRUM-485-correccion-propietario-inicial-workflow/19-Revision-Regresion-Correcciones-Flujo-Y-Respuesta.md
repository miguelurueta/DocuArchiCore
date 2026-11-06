# SCRUM-485 — Riesgo de regresión de las correcciones de flujo y respuesta

Revisión arquitectónica de las correcciones propuestas después de [comparar el legado 0106 con la E2E 0105](18-Comparacion-Confirmada-Legacy-0106-Vs-E2E-0105.md). **No se implementaron cambios productivos ni se repararon registros en esta revisión. No se certifica ausencia de regresión de un parche que todavía no existe.**

## Dictamen

El cambio local del argumento de nodo es de alcance reducido si conserva las propiedades del DTO y la actividad/propietario del actor. La corrección de respuesta requiere más cuidado: debe mantener intacto el caso de una respuesta válida y añadir una rama validada para su ausencia legítima. Hay una segunda ruta de creación en pendientes que presenta el mismo error de nodo. Cambiar únicamente el alta dejaría una corrección incompleta, aunque no fuera una regresión nueva de esa línea.

## Línea base ejecutada

| Ejecución | Aprobadas | Fallidas | Omitidas | Límite |
|---|---|---|---|---|
| Registro, repositorio Workflow, consulta de inicio, toma, preview/preparación y datos de alta | 192 | 0 | 1 | Integración histórica Docker omitida; no se presenta como aprobada. |
| Provisioner real como clase, pruebas existentes | 4 | 0 | 0 | Reutilización y rechazos tempranos/causa; no cubre creación completa con nodo distinto de actividad. |
| MySQL local actual, fixture propio existente | 11 | 0 | 0 | Concurrencia alta/alta, alta/toma y toma/toma, contextos distintos, vínculo repetido, rollback y auditoría. Esquemas efímeros propios; sin Docker ni filas de negocio existentes. |

Total de pruebas ejecutadas y aprobadas en esos grupos disjuntos: **207**, más una integración Docker omitida. Se usó --no-build sobre el binario reconstruido y probado durante la corrección anterior de auditoría; se registró su SHA256. Las 192+4 no son nuevas E2E. La revisión inspeccionó las fuentes correspondientes; los cambios posteriores a la base de negocio 0105 ya se documentaron aparte y no se atribuyen a estas pruebas.

El PASS actual es una línea base de comportamientos existentes, no una aprobación del valor de nodo erróneo ni de la obligación de respuesta que provocó el HTTP 400. Las pruebas antiguas que repiten esas suposiciones también pasan hoy.

## Matriz de riesgos y controles

| Frente | Riesgo concreto | Forma acotada de corregir y verificar |
|---|---|---|
| Nodo inicial | Cambiar alias/properties globalmente mezclaría nodo y actividad. | Conservar ambas propiedades: IdRegistroActividadFlujoTrabajo para el argumento de nodo; actividad de grupo y propietario independientes. Flujo cero conserva nodo cero. |
| Recuperación de pendiente sin tarea | ObtieneOTomaTareaWorkflow también pasa IdActividadFlujoTrabajo al argumento de nodo. | Incluir esa creación en la revisión y pruebas, sin alterar el retorno inmediato de una tarea ya persistida. No es una regresión nueva: es un defecto duplicado existente. |
| Respuesta obligatoria | Permitir cualquier ausencia aceptaría un documento que sí debía tener respuesta. | Validar desde servidor únicamente la ausencia: configuración explícita opcional permite continuar; requerida o desconocida conserva rechazo controlado. |
| Respuesta existente | Un guardia permisivo podría aceptar duplicados o vínculos ajenos. | Conservar la rama actual de una respuesta compatible y los rechazos por más de una, otra tarea o distinta ruta. No crear una respuesta ficticia. |
| Acceso a responseRows[0] | Quitar solo Count!=1 sigue dejando accesos al índice cero. | Encapsular los usos de respuesta cuando haya una fila validada; el resto del vínculo debe continuar incluso sin ella. |
| Confirmación de estado y plantilla | Encerrar toda la confirmación dentro de if(hayRespuesta) devolvería éxito sin completar vínculo/marcador. | Siempre completar el vínculo DA y Flag_Flow 2 a 7 cuando corresponda, dentro del commit DA existente. Respuesta es el único paso opcional. |
| Repetición del vínculo | Reescrituras incondicionales pueden devolver cero filas afectadas en una operación ya realizada. | Mantener comprobaciones y updates condicionales; repetir mismo vínculo no duplica ni debe producir falso error. |
| Contexto SQL/concurrencia | Agregar joins a un SELECT FOR UPDATE amplía o modifica los bloqueos; una consulta nueva global añade precondiciones. | Limitar la lectura nueva al caso sin respuesta y revisar orden de locks si cambia SQL. Repetir las pruebas de concurrencia y rollback después del parche. No afirmar que se probó un SQL futuro. |
| Fixtures | La tabla tipo_doc_entrante del fixture MySQL mínimo no tiene requiere_respuesta. | Sembrar la nueva rama con configuración explícita 0/1 y casos inválidos; no interpretar un campo no proyectado como cero/optativo. |
| DTO/HTTP y errores | Cambiar firmas, payload o estados afecta consumidor, mocks y contratos. | Conservar interfaces públicas, DI y HTTP; cualquier cambio explícito de errores aplica ERR-01..08, diagnóstico sanitizado y pruebas de compatibilidad. |
| Marcador inicial | Cambiarlo aisladamente a 1 bloquea terminación manual Normal/Final. | Mantener la dependencia separada con Prompt 18 y la selección moderna. |

## Hallazgos de cobertura

En RegistrarRadicacionEntranteServiceTests el fixture devuelve IdRegistroActividadFlujoTrabajo=66 e IdActividadFlujoTrabajo=77; pruebas exitosas verifican 77 en el argumento de nodo. Esas expectativas deben corregirse por el significado del campo, no conservarse por estar verdes. También existen fixtures con actividad inicial genérica 77 y actividad de grupo 18: una prueba positiva de preview real necesita coherencia entre nodo, flujo y actividad del estado, y una prueba negativa debe cubrir la incompatibilidad antes de escribir.

La consulta de inicio actual usa Limit=1 y FirstOrDefault. Cambiar el argumento no demuestra unicidad de configuración. El caso real flujo 22 sí tiene un inicio único; inicio ausente/ambiguo y nodo de otro flujo deben tener cobertura explícita y comportamiento definido, sin convertirlo en una promesa general por el caso válido actual.

TomarRadicadoPendienteWorkflowProvisioner retorna inmediatamente si IdTareaWorkflow>0; ese camino debe mantenerse. Si no hay tarea, su llamada a RegistrarTareaWorkflowAsync usa de nuevo la actividad general como nodo. Las pruebas del servicio principal doblan ese provisioner. Las cuatro pruebas de la clase concreta no alcanzan la creación exitosa; por eso esos PASS no acreditan el mapeo de esa rama. La integración Docker de toma no se ejecutó en esta revisión ni sustituye una E2E local de recuperación.

## Aceptación necesaria después de implementar

1. Flujo con IDs distintos para nodo/actividad, flujo cero y flujo backend normalizado; conservar usuario/actividad y rechazos de propietario incompatible.
2. Configuración opcional sin respuesta acepta; obligatoria ausente, desconocida, respuesta duplicada o vínculo cruzado rechazan sin confirmar cambios DA.
3. Respuesta existente válida conserva escritura y contrato; vínculo repetido, marcador incompatible, fallo de UPDATE y rollback mantienen su comportamiento.
4. Pendiente con tarea reutiliza la misma; pendiente sin tarea crea un nodo correcto sin alterar módulo 3 ni autorizar un hint del cliente.
5. Reconstruir y repetir la línea base sobre las fuentes nuevas; no reutilizar este PASS como si correspondiera al parche.
6. E2E real con entradas de 0106, incluido destinatario 136/área 46/fecha documental 2023-04-22/dos folios, con diferencias modernas declaradas. Comprobar alta, vínculos, ausencia legítima de respuesta y resolución de conectores. No reparar masivamente la tarea 1096 ni otros históricos.

Los commits DA y Workflow continúan separados. Esta corrección puede eliminar el rechazo indebido, pero no garantiza atomicidad distribuida ni habilita reintentos ciegos tras un fallo parcial.

## Evidencia

[Resultado sanitizado, fuentes, casos y SHA256](Evidencias/revision-riesgo-regresion-correcciones-flujo-2026-11-02.json). Los TRX y logs completos permanecen en .tmp/scrum485-revision-regresion. La aplicación y los registros de negocio no se modificaron. La revisión global y publicación permanecen pendientes de implementación y validación posterior.

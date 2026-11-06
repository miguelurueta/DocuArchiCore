# SCRUM-485 — Riesgo de regresión al omitir respuestas en soporte documental

Actualización posterior aprobada e implementada: [24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md). Este análisis y sus resultados se conservan como antecedente; la evidencia vigente usa nueva alta 2600456700112 y política real corregida.


Fecha: 2026-11-03. Análisis solicitado por el usuario después de confirmar que soporte documental no debe crear solicitud en ra_respuesta_radicado. Antecedente: [E2E 0110/0111 y regla confirmada](22-E2E-Soporte-Documental-Legacy-0110.md). **No se modificó la política productiva ni se ejecutó otra alta de negocio.**

## Dictamen y alcance

La modificación puede mantenerse acotada a Q06/Q07 para una modalidad **3 identificada en la configuración backend**. El repositorio ya tiene un guard común para solicitud y auditoría, y ejecuta Q08 y Q09 por decisiones independientes. No se encontró una dependencia obligatoria de idRespuesta fuera del guard que impida registrar el estado de soporte sin esas filas.

La simulación del cambio pasó, pero no equivale a aplicar el parche ni demuestra cero regresiones del sistema completo. La advertencia técnica propuesta, la configuración administrativa y una E2E HTTP con el nuevo oráculo no se implementaron ni probaron aquí. La diferencia pendiente de Flag_Flow=2 frente a 7 sigue independiente.

Alcance inspeccionado: alta y builders de MiApp.Repository, servicio de alta y toma/envío a pendiente de MiApp.Services, política/cierre de Radicación en Models/Services/Repository, bandeja Workflow de correspondencia, preparación de Gestión de Respuesta, consumidores de registro React y ramas relevantes de asignación legacy. No se certifican informes SQL externos, integraciones no inventariadas, todo el módulo saliente ni toda la interfaz legacy.

## Matriz de riesgo y evidencia de código

| Área | Comportamiento comprobado | Riesgo / condición para conservarlo |
|---|---|---|
| Solicitud y auditoría | RegistrarRadicacionEntranteRepository ejecuta Q06 y Q07 dentro del mismo if; idRespuesta se consume en Q07. | Suprimir ambas juntas. Omitir solo Q06 dejaría una auditoría sin solicitud; omitir solo Q07 perdería trazabilidad de solicitudes válidas. |
| Estado DA | Q08 depende de modalidad 2/3 y no de idRespuesta. | Mantener EjecutaQ08 sin cambios; se comprobó estado e ID público presentes en modalidad 3 simulada. |
| Otras modalidades | La política actual crea solicitud por requiere_respuesta=1 en modalidad 1/2. | Conservarlo. Cambiar a «solo modalidad 2 crea respuesta» alteraría modalidad 1 y excedería la regla confirmada. |
| Origen de modalidad | Evaluate calcula tipoModuloEnvio usando backend positivo y fallback al request. | La excepción nueva debe usar backend==3. Usar la variable con fallback permitiría que un request=3 suprima respuestas con backend=0. |
| Tarea Workflow | Modalidad 3 no crea tarea; modalidad 2 puede tener tarea cero antes de crearla. | No condicionar solicitud a idTareaWorkflow!=0 ni quitarla después de un fallo de creación Workflow: alteraría el orden de preparación y reintentos existentes. |
| PQR | Q09 depende del TipoRadicado y recibe documento/consecutivo; no recibe idRespuesta. | Preservar EjecutaQ09. Se verificó la decisión en matriz; no se ejecutó SQL PQR real en la simulación. |
| Transacción y exclusión | Q01/Q02/Q03/Q05/Q08 permanecen en la transacción existente; el control de activo usa el estado DA. | No cambiar orden de locks, commits ni filtros. Rollback Q08 se probó en MySQL con la política simulada; concurrencia completa del parche sigue pendiente. |
| Tomar/enviar pendiente | Envío valida estado/propietario/plantilla; toma de modalidad 3 omite Workflow y conserva su vínculo. | No requiere crear respuesta. La selección de pruebas de línea base cubre toma y política de cierre; no es una E2E de ambas con el parche. |
| Cierre | RadicationCompletionPolicyRules clasifica modalidad 3 como CloseRadication incluso con requiere_respuesta=1. CloseRadicationRepository no consulta ra_respuesta_radicado. | Compatible por inspección con la ausencia de solicitud. Conservar estado/autorización/idempotencia/auditoría de cierre y comprobar el recorrido completo después de implementar. |
| Gestión de Respuesta | Preparación exige tarea positiva y contexto de ruta; la bandeja Workflow necesita filas de tarea y sus filtros. | Un soporte sin tarea ya no cumple ese contexto. No modificar consultas ni autorizaciones para darle acceso artificial; no se ejecutó toda Gestión de Respuesta con el cambio propuesto. |
| React | El contrato de alta devuelve consecutivo, IdRadicado e IdEstadoRadicado; no devuelve IdRespuesta. El mapper envía tipoModuloRadicacion=1 por defecto. | No se requiere eliminar campos públicos ni delegar modalidad al cliente. Mantener el request y la respuesta; la revisión fue por código, sin navegador con política modificada. |
| Advertencia técnica | El evaluador actual es puro y no recibe ILogger. El servicio ya dispone de logger. | La simulación no incorpora warning. Reutilizar infraestructura y correlación sin romper constructores/DI, sin exponer datos, y probar que el aviso no convierta el alta válida en fallo. |
| Convivencia legacy | El productor viejo sigue creando solicitud por requiere_respuesta=1; su rama modalidad 3 de asignación oculta envío por actividad/usuario y no exige la rama manual de modalidad 2. | Cambiar solo el backend moderno no unifica al productor viejo. Mantener esa diferencia explícita y revisar configuración/otros productores por separado; no reparar históricos ni falsear la referencia para igualar conteos. |

La condición de supresión se limita a modalidad canónica 3; otros módulos o configuraciones desconocidas conservan su comportamiento existente hasta una revisión independiente.

## Comprobación aislada de la regla propuesta

Se creó un ejecutable temporal fuera de los proyectos productivos. Implementa IRegistroRadicacionPolicyService como adaptador: toma la decisión actual y desactiva únicamente Q06/Q07 cuando el tipo backend declara modalidad 3. No reemplaza el DLL de Repository, ni modifica la implementación actual, ni altera la configuración del trámite.

El adaptador se inyectó por el constructor existente de RegistrarRadicacionEntranteRepository. Para persistencia se reutilizó, mediante reflexión, el fixture MySQL compilado de AltaRadicacionActivoUnicoMySqlTests: esquemas propios con GUID y limpieza restringida por prefijo. Se usó el MySQL actual del equipo, sin Docker ni escrituras sobre los radicados 0110/0111.

Resultado: **214 comprobaciones aprobadas y cero fallidas** en esta simulación:

- **144 combinaciones**: modalidades -1/0/1/2/3/4, requiere_respuesta -1/0/1/2, request de modalidad 1/2/3 y TipoRadicado ENTRANTE/PQR. Cambian exactamente seis decisiones Q06/Q07: backend=3 y requiere_respuesta=1. Q08/Q09 permanecen iguales.
- **Nueve escenarios MySQL**: modalidades 1/2/3 con respuesta activada/desactivada; backend=0 con request=3 preservando la respuesta existente; modalidad 3 con tablas de respuesta/auditoría ausentes en su fixture; fallo de Q08 inducido mediante restricción única, con rollback de documento/general/consecutivo y preservación de la fila semilla pendiente.
- Los casos exitosos conservaron documento, registro general, estado DA cuando corresponde, identificadores públicos y avance único de consecutivo. La ausencia efectiva de solicitud eliminó también su auditoría.

Estos resultados prueban el comportamiento del repositorio actual al recibir la decisión simulada. **No prueban una implementación productiva futura**, logging, nuevos constructores/DI, cambios administrativos, navegación React, concurrencia completa ni cierre HTTP/SQL de extremo a extremo con el parche.

## Línea base ejecutada y bloqueo independiente

Se ejecutó una selección de tests existentes de política, transacción de alta, toma de pendientes y cierre/política HTTP. Resultado: **58 aprobados, uno fallido, cero omitidos**. La prueba fallida es CloseRadicationHostingTests.ActualApiProgram_ResolvesCloseGraphAndPublishesCanonicalOpenApi: el arranque/validación DI no carga Azure.Communication.Email, versión 1.1.0.0.

El fallo se observó **sin aplicar la política propuesta**. Se registra como bloqueo de la validación global, no como regresión causada por ella; no se modificaron paquetes ni configuración para ocultarlo. No se declara una línea base completamente verde.

## Pruebas que deben cambiar al implementar

Los fixtures actuales de AuditoriaCompletaPersisteDestinatarioExternoIndicadorYDescripcion y AuditoriaNoDisponibleRevierteTodasLasEscriturasDa usan modalidad 3 con requiere_respuesta=1. Con la regla confirmada no deben seguir exigiendo esa creación. Sus comprobaciones de respuesta/auditoría y fallo Q07 deben conservarse en una modalidad que realmente genere respuesta, añadiendo las comprobaciones negativas de modalidad 3. No eliminar la cobertura de Q06/Q07 para conseguir un PASS.

El arnés previo de soporte compara cardinalidad de respuesta/auditoría contra el legado 0110, donde existen. Debe distinguir esa diferencia intencional bajo la nueva regla y esperar cero en el nuevo registro. La referencia histórica y el reporte de 28 PASS/1 FAIL se conservan.

Antes de aprobar el parche: matriz backend/request y nulabilidad, registros sin solicitud/auditoría, modo 1/2 con respuesta, exclusión y rollback/concurrencia, warning seguro no bloqueante, toma/envío a pendiente y cierre sin respuesta. Después, E2E real con nueva alta y comparación documental, separando Flag_Flow y las diferencias de representación ya abiertas. No autoriza borrar solicitudes anteriores.

## Evidencia y conclusión

Scripts, programa temporal y resultados sanitizados se conservan en Evidencias. Las fuentes productivas y los binarios utilizados se identifican por hash; el reporte distingue simulación de ejecución actual. Los datos de conexión no se incluyen.

**Riesgo acotado bajo las condiciones anteriores; no garantía de cero regresión.** La inspección y simulación respaldan el cambio limitado al backend canónico 3. Las implementaciones genéricas por ausencia de tarea, por fallback del request, por modificación global de flags o por cambios a consultas Workflow/Gestión tienen un alcance y riesgo mayores y no quedan respaldadas por esta revisión.

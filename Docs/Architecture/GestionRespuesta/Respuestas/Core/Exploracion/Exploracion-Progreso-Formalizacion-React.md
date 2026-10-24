# Seguimiento del progreso de respuesta: ubicación real en React

Fecha: 2026-10-24. Revisión estática del checkout React (HEAD 07f93dc22870695e639b45908774611c3fcef0be); no se ejecutó la interfaz ni se acredita un endpoint de progreso implementado.

## Evidencia y ubicación

Raíz React: D:/imagenesda/React/DocuArchiCore.react/. Rutas relativas:

| Archivo | Evidencia observada | Cambio requerido por FE-11 |
|---|---|---|
| src/app/routes/routes.tsx:83 | gestion-correspondencia contiene respuesta/:id. | Conservar entrada actual; agregar acceso de consulta recuperable para operación, separado del editor. |
| src/modules/gestionCorrespondencia/routes/GestionCorrespondenciaRoute.tsx:33 | Resuelve estructura por tarea, bloquea detalle vacío/error y pasa id de tarea/ruta/respuesta. | No hacer depender recuperación de operación del éxito de esta carga ni de pertenencia a pendientes. |
| src/modules/gestionCorrespondencia/pages/GestionRespuesta.tsx:171 | GestionRespuestaMainTabContent se presenta en modos tabs/parallel, dentro de provider documental. | Una sola consulta compartida por operación, sin duplicar polling entre vistas. |
| src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/GestionRespuestaMainTabContent.tsx:244,300,405 | Enviar abre GestionDocumentoModal; modal recibe solamente open/onClose. Toolbar junto al editor y adjuntos separados. | Agregar Ver progreso junto a Enviar y resumen persistente bajo toolbar, antes de workbenchBody. Pasar contexto validado y operación; consultar fuera del ciclo de vida del modal. |
| src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/GestionDocumentoModal.tsx:105 | Confirmar envío cambia estado local y cierra; destroyOnHidden. | Tras aceptación real abrir progreso de la operación, no declarar respuesta enviada. Cerrar vista no cancela trabajo. |
| src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/ConfirmacionEnvioModal.tsx:21,49,67 | Construye certificado TXT en navegador y muestra Respuesta enviada correctamente. | Sustituir ese resultado simulado por estado real; no usarlo como evidencia de envío. |
| src/modules/gestionCorrespondencia/hooks/useEstructuraRespuestaIdTarea.ts:1,60 | Usa TanStack Query, clave por tarea y cliente de servicio. | Reutilizar biblioteca/cliente existente con hook propio de operación, autorización y cancelación de consulta. |
| src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/GestionRespuestaInfoHeader.tsx | Componente de metadatos existente; no aparece montado en MainTabContent inspeccionado. | No atribuirle un punto de integración activo: usar toolbar efectivamente renderizado. |

## Interacción propuesta

Editor de respuesta -> Enviar (preparación/confirmación) -> aceptación backend con operación durable -> panel de progreso.
Barra del editor -> Ver progreso -> mismo panel y misma operación.
Recarga/nuevo navegador -> localizar operación autorizada por respuesta/tarea -> recuperar snapshot.
Tarea fuera de pendientes -> enlace de consulta de operación + listado autorizado de operaciones -> mismo panel en modo consulta, sin cargar editor.

Implementar en FE-11 una entrada secundaria «Seguimiento de respuestas» en el módulo existente y una vista de consulta por operationId. Ruta propuesta relativa a gestion-correspondencia: seguimiento/:operationId, con índice paginado de seguimiento; verificar colisiones antes de registrarla. No declararla existente. Montarla bajo el layout del módulo, sin el gate de estructura de tarea de GestionCorrespondenciaRoute. No ampliar otras bandejas ni conceder acceso por conocer el ID. El endpoint de lectura valida empresa/área/objeto incluso después del cierre; revocación de permisos bloquea la lectura.

El panel y resumen propuestos son componentes de presentación del dominio, no parte del núcleo preview. Respetar AppToolbar/AppModal y estilos existentes, móvil, foco, teclado y aria-live moderado. No abrir modales superpuestos de confirmación y progreso. Permitir cerrar consulta, actualizar y ejecutar únicamente acciones autorizadas.

## Contrato y consistencia

### Aprobación previa a formalización

Decisión aprobada: mostrar «Pendiente de aprobación» antes de formalizar y bloquear formalización mientras exista una solicitud vigente sin resolver. Es una dimensión previa e independiente de la operación durable: la fuente inicial es preparación 06A, también sin operationId. Resumen bajo toolbar y formulario muestran este estado; el panel lo presenta antes de las etapas de formalización. No crear una operación para representar una espera de aprobación.

Evidencia legacy: Gestion/Classgestionrespuesta.vb:2579 verifica solicitudes sin decisión y bloquea Responder_a_la_solicitud; radicador/ClassRaSolicitudesAprobacion.vb:789 consulta ra_cd_solicitudes_aprobacion con FECHA_REGISTRO_APROBACION IS NULL por respuesta. En ese mismo archivo:1346 la anulación escribe estado 4 y fecha de decisión; por tanto, fecha no nula no acredita decisión positiva. No asumir códigos adicionales ni reglas de agregación de aprobadores sin inspeccionar catálogo y escritores.

Evidencia moderna: MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs contiene HasPendingApprovalAsync. MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs lo llama condicionado a actorOwnsResponse en envío a Gestión; WorkflowManagedResponseEvaluator comprueba ausencia de fecha cuando existe solicitud. Esto no acredita bloqueo universal en formalización ni correspondencia entre decisión y versión documental. React MainTabContent.tsx:305 muestra Solicitud de Aprobación sin onClick; no demuestra un envío operativo.

Regla backend: solicitud vigente pendiente bloquea aunque solicitar aprobación fuera inicialmente opcional. Si la política exige aprobación, también bloquean ausencia de solicitud/decisión positiva o falta de evidencia de vigencia/version. No requerida y sin pendiente no añade este requisito. Decisión desfavorable/anulada no se transforma en aprobación; resolver elegibilidad según política real sin inventar reglas. La aprobación debe corresponder al documento/version a formalizar; si el legado no conserva esa evidencia, diseñar adaptación focal y documentar el impedimento, sin inventar una correspondencia.

06A publica estado/capacidad/motivos mediante lectura sin efectos. 06 valida API directa antes de aceptar 02; 02/06 revalidan ejecución, reintentos y commit. Coordinar concurrencia con escritores de solicitudes/decisiones/edición: comprobación previa aislada no impide carreras. No mantener transacción SQL durante PDF/firma. Si surge bloqueo durante operación ya aceptada, conservar progreso/artefactos recuperables y no declarar formalización completa. Reanudar solo tras revalidar snapshot y requisitos. 09 preserva control de aprobación al cerrar, independiente del actor y bajo revalidación.

Probar pendiente sin operación, aprobación opcional solicitada y pendiente, obligatoria sin solicitud, anulación con fecha, positiva vigente, versión anterior, múltiples solicitudes, evidencia desconocida, cambio entre preparación y confirmación, carreras con commit y API directa eludiendo React. Actualizar 01/02/06A/06/09/13 y FE-11A/11. Implementar envío/decisión de aprobación pertenece a su corte dueño; este ajuste no declara ese módulo terminado ni crea endpoints ficticios. Aplican ERR-01 a ERR-08 a contratos afectados con evidencia HTTP y compatibilidad.


BE-01 define contrato HTTP público; BE-02 implementa operación, consulta por ID, búsqueda por respuesta/tarea y listado paginado autorizado para recuperar sin memoria local. BE-06 devuelve identidad persistida tras aceptación y publica confirmación tras commit. BE-09 aporta estado real de cierre y bloqueos. BE-13 prueba recuperación completa.

Mostrar etapas realmente persistidas: preparación/validación, resolución de expediente, generación PDF, firma cuando corresponde, almacenamiento/incorporación y formalización, con dependencias reales y sin imponer secuencia lineal ficticia. Separar resultado Workflow (pendiente/bloqueado/terminado) de seguimiento electrónico/físico (pendiente/no integrado/etc.). Formalización completa no significa trámite terminado ni entrega acreditada.

Contrato propuesto a concretar en OpenAPI: operationId, identidad de respuesta/tarea, versión de snapshot, estado global de formalización, etapas con código estable/estado/fechas, requisitos faltantes con código y mensaje funcional, acciones permitidas, última actualización y correlación. Cierre y entrega tienen estados separados y origen identificable. No derivar faltantes de logs ni enviar rutas, certificados privados, stack traces o documentos. Cuando hay resultados inciertos, informar reconciliación pendiente; cuando consulta falla, mostrar último snapshot como desactualizado, no convertir trabajo en fallido.

Polling inicial usando TanStack Query, intervalo configurable/acotado, sin solicitudes solapadas, cancelación de HTTP al desmontar, backoff en fallos transitorios, pausa oculto/offline y actualización al volver. Detener al terminar el trabajo de formalización o revocarse acceso; entrega pendiente indefinida no mantiene polling de formalización. Cierre en ejecución puede tener refresco acotado independiente. Una consulta obsoleta de otro ID o menor versión no reemplaza snapshot actual. El backend ejecuta sin depender de pestaña abierta.

No ofrecer porcentaje ni ETA inventados. Mostrar qué está completo, qué falta y quién puede resolverlo. Diferenciar Actualizar consulta, Reintentar etapa y Terminar tarea; cada mutación usa permiso, versión e idempotencia y revalidación backend. Si falla cierre, no reiniciar formalización. No guardar datos personales ni estado autoritativo en localStorage; URL/operationId es referencia, no permiso.

## Atomicidad y verificación

No existe transacción global entre PDF, firma, almacenamiento, formalización y Workflow. Progreso durable por etapas; formalización local y cierre Workflow son unidades distintas. Un efecto confirmado con registro pendiente exige reconciliación antes de reportar éxito o repetirlo.

Pruebas requeridas: cierre/reapertura de modal, recarga y nuevo navegador, tarea retirada de pendientes, pestaña oculta/offline, polling no duplicado tabs/parallel, respuesta tardía de otro ID, snapshot antiguo, consulta fallida con último estado, operación inexistente/sin permiso, doble confirmación/reintento, formalizada con cierre fallido, firma no requerida, ejecutor no integrado, recuperación tras timeout sin operationId recibido y sin crear segunda operación. Aplicar ERR-01 a ERR-08 en APIs y compatibilidad del consumidor; revisión textual no acredita runtime.

# Reversión controlada de respuesta — decisiones aprobadas

Fecha: 2026-10-24. Revisión estática; reglas de implementación aprobadas por el usuario. No acredita API ni interfaz operativa.

## Evidencia de los tres contextos

| Fuente | Evidencia y límite |
|---|---|
| Legado Gestion/Classgestionrespuesta.vb:7099,7115,7121,7134 | Reversa_respuesta_radicado exige respuesta/notificación, bloquea ESTADO_ENVIO > 0 y solicitudes de aprobación consultadas en estados 0/1. No interpretar esos estados fuera del escritor/lector inspeccionado. |
| Mismo archivo:7252,7291 | Limpia fecha/radicado/documentos/ruta/tarea, audita y confirma transacción RA; después actualiza Workflow. No demuestra compensación de efectos externos. |
| workflow/Class_DAT_ADIC_TAR.vb:712 | Actualiza únicamente estado_tramite en dat_adic_tar de la ruta. No acredita reapertura de actividad finalizada. |
| Gestion/Classgestionrespuesta.vb:11841 | El indicador del cliente decide validar autorizador. No reproducir ese mecanismo ni pedir password administrativo en React. |
| MiApp.Services/Service/Seguridad/Autorizacion/Permisos/DocuArchiPermissionsWF.cs y Constructoras/WorkflowClaimsBuilder.cs | Existe wf.respuesta.reversar y construcción de claim. No se localizó caso de uso/controller de reversión en la búsqueda anterior; revalidar checkout antes de implementar. |
| React src/modules/gestionCorrespondencia/pages/GestionCorrespondencia.tsx | Existe handler de reasignación; no se localizó flujo de reversión conectado. MainTabContent tiene toolbar Enviar; progreso FE-11 es contrato de implementación futura, no componente acreditado. |

## Reglas aprobadas

- Conservar radicado saliente, sin nuevo consecutivo ni reutilización del número para otra respuesta.
- Reversión explícita, motivo obligatorio, permiso wf.respuesta.reversar y autorización por objeto/empresa/área. Actor real desde servidor. No suplantación ni bandera cliente que suprima autorización.
- Alcance inicial: tarea abierta, sin despacho físico ni envío electrónico efectivo. Resultado externo incierto o intento en ejecución sin cancelación acreditada bloquea hasta reconciliar. Una devolución no convierte un envío ejecutado en «nunca enviado».
- No reabrir tareas finalizadas, no modificar FECHA_FIN para aparentar reapertura. Corrección posterior al envío y reapertura quedan fuera de este corte.
- Conservar fecha de formalización previa en historial inmutable junto con documento/version, actor y motivo de reversión. Estado actual explícito de reversada/pendiente de nueva formalización, sin asignar un código numérico legacy nuevo por suposición.
- La nueva formalización tiene fecha real y versión nueva enlazada a la anterior. Preservar fecha de radicación, vencimiento y duración acumulada: reversar no reinicia ni amplía plazos. Auditar consecuencias en indicadores, no falsificar fechas.
- Documento firmado anterior permanece íntegro. Editar una nueva versión desde borrador, nunca el PDF firmado. Contenido modificado requiere aprobación cuando aplica y firma nueva conforme a política; no trasladar una aprobación a otra versión automáticamente.
- Conservar documentos e incorporaciones al expediente; antecedente reversado y relación con sustituto cuando exista. No borrar índices ni extraer documentos del expediente para simular que no se incorporaron.
- Cancelar únicamente intenciones de envío todavía no ejecutadas, coordinándose con workers/leases. Conservar historial y prohibir que un worker atrasado envíe una versión reversada. EMAIL-SERVICE permanece diferido: no simular cancelación en proveedor, no cambiar sus tickets.
- Proteger frente a formalización, decisión/solicitud de aprobación, envío y cierre concurrentes. Reversar no es rollback de una transacción global ni devolución logística.

## Decisión aprobada: limpiar fecha vigente con auditoría atómica

Se aprueba limpiar FECHA_RESPUETA y HORA_RESPUESTA a NULL al reversar. Guardar previamente sus valores anteriores, estado previo, versión, actor, motivo y correlación en auditoría durable dentro de la misma transacción local. Si falla auditoría o actualización, rollback de ambas; conservar radicado saliente, referencias documentales e historia. La decisión funcional está cerrada; la matriz de consumidores sigue siendo requisito de compatibilidad. Antes de escribir, inventariar reportes, consulta pública, contexto histórico incremental/backfill, editor y Workflow que la consumen. Definir contrato compatible de fecha histórica versus vigencia actual. No declarar reversión entregada si alguno sigue mostrando la versión reversada como respuesta vigente.

Inspeccionar esquema e índices con lecturas autorizadas, fuente de versionado, auditoría y operaciones durables antes de proponer tablas/columnas. Si faltan, diseñar migración aditiva versionada y reversión que preserve evidencia. No inventar tablas existentes. La clasificación de documentos históricos debe impedir que el agente los recomiende como respuesta vigente, sin destruir historial ni afectar otras respuestas.

Las restricciones de aprobación legacy deben mapearse a solicitudes vigentes y ciclo real: no anular/archivar automáticamente para conseguir reversar. Si el mecanismo de archivo o la evidencia de versión no está disponible, devolver bloqueo funcional y documentar integración faltante.

## Entrega

BE-14 preparación de elegibilidad, comando idempotente, historial/lectores y recuperación; FE-15 acción contextual, confirmación de impacto y seguimiento. Dependen de las capacidades reales de formalización/progreso y de las fuentes de Workflow/despacho. No deben retrasar la carga inicial 06A/11A. BE-13 amplía su verificación de integración con estos dos cortes antes de declarar entregada la reversión. Jira SCRUM-473..483 conserva el contenido publicado; los nuevos prompts aún no tienen ticket.

Pruebas exigidas: radicado estable; sin respuesta; tarea cerrada; envíos previos aunque luego devueltos; incertidumbre externa; pendientes/aprobación archivada según reglas reales; cancelación de intenciones; carrera worker/reversión; cierre/formalización concurrentes; reintento tras commit parcial; historial/expediente/firma intactos; nueva formalización con versión y fecha reales; lectura pública/reportes/contexto histórico sin vigencia falsa; plazos sin reinicio.

## Evidencia adicional del legado y límites — 2026-10-24

En D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion/Classgestionrespuesta.vb, Reversa_respuesta_radicado:
- Líneas 7245–7251: inserta REVERSA RESPUESTA en ra_log_respuesta_radicado con desc_op, USER_OPER, ID_USER, DATE_TRANS, ID_RESPUESTA_RADICADO, IP_TRANS, HORA_REGISTRO, MODULO_REGISTRO y CAMPOS (autorizador).
- Líneas 7252–7261: limpia FECHA_RESPUETA/HORA_RESPUESTA y otros campos; establece ESTADO_RESPUESTA=0. No copiar íntegramente: también limpia RADICADO_RESPUESTA y referencias documentales que la decisión nueva exige conservar.
- Líneas 7264–7291: actualización y log usan la misma transacción MySQL; fallo del log ejecuta rollback. No registra explícitamente fecha anterior ni snapshot previo en ese INSERT; el nuevo desarrollo debe incorporarlos con esquema verificado.
- Líneas 7293–7298: Workflow se actualiza después del commit y puede fallar independientemente. Mantener recuperación durable; no prometer atomicidad global.

Aplicar esta decisión en BE-14 y BE-16. La exclusión histórica inmediata sigue siendo obligatoria: limpiar la fecha no elimina índices/caches anteriores. Evidencia estática del código, sin prueba de ejecución ni consulta de esquema productivo.
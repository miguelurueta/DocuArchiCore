# 11 — Formalización de respuesta en React

## ROL ESPERADO

Desarrollador y arquitecto senior React/TypeScript. Implementar en D:/imagenesda/React/DocuArchiCore.react, respetando AGENTS y componentes reales. Este archivo vive en el coordinador documental.

## CONTEXTO

Leer [guía y dependencias](../README.md), [decisiones aprobadas](../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md) y [contraste](../../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
Inspeccionar src/modules/gestionCorrespondencia/, componentes UI compartidos, servicios de almacenamiento y el núcleo preview existente antes de editar. Reutilizar las guías frontend que entregan los prompts backend; no derivar el DTO HTTP de modelos internos de C#.

## OBJETIVO Y DEPENDENCIAS

11A ya integrado, 06A disponible y 01–06 con confirmación HTTP implementada/verificada; cierre opcional solamente cuando 09 esté disponible.

Implementar el recorrido descrito con datos reales y sin ampliar otras pantallas por conveniencia.

## ALCANCE Y COMPORTAMIENTO

1. Extender el formulario entregado por 11A con versión del borrador, validaciones, formalización y consulta de operación; reutilizar preparación 06A sin duplicar su carga. Reutilizar cliente HTTP, hooks, formularios, errores y design system existentes.
2. Inspeccionar src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/GestionDocumentoModal.tsx y ConfirmacionEnvioModal.tsx: eliminar radicado fijo, éxito local y certificado TXT simulado. Los prompts visuales 06/07 de ImplementacionVisualGestionCorrespo son antecedentes, no contratos de negocio.
3. Resolver contexto de respuesta/radicado/tarea desde la página y contratos reales, no valores hardcodeados ni IDs suministrados como autoridad. El backend determina permisos y canales.
4. Mostrar alternativas de clasificación/expediente solo cuando backend las requiera; usar selectores existentes y revalidación al enviar. No calcular TRD, defaults, retención o relación de radicados en React.
5. Correo principal registrado, válido y solo lectura; copias no lo sustituyen. La corrección se realiza fuera del formulario en gestión autorizada del solicitante/tercero o radicación. Repreparar y exigir revisión si cambió antes de confirmar.
6. Mostrar requisitos de aprobación, documento/versión, firma y expediente. Certificado default y políticas de firma se resuelven backend; React no manipula PIN ni secretos.
7. Solicitar formalización con clave idempotente estable por intención; deshabilitar doble envío mientras está en curso. Tras timeout recuperar operación antes de generar otra clave. Cambio real de intención requiere preparación/version nueva.
8. Consultar progreso durable con mecanismo disponible (polling con cancelación/backoff si es el elegido), recuperar al recargar y no asumir cancelación del trabajo al cerrar modal. Distinguir pendiente, fallido recuperable y formalizado.
9. Separar formalización, cierre y seguimiento. No presentar entrega confirmada por respuesta HTTP exitosa. EMAIL-SERVICE diferido: mostrar pendiente/no integrado según contrato real, sin crear botones que simulen correo.
10. Si se integra preview, usar adaptador externo al núcleo reutilizable. No introducir dependencias de Gestión Respuesta dentro del preview ni decidir Normal/Final en React.
11. Documento definitivo solo se visualiza/descarga desde recurso autorizado backend; conservar edición del borrador separada de constancias posteriores.

## ACTIVACION DE CONFIRMACION SOBRE 11A

### Aprobación visible antes de formalizar

Mostrar Aprobación como bloque previo a Formalización en el resumen/panel, incluso sin operación: obtenerlo de preparación 06A y no fabricar operationId. Estado visible Pendiente de aprobación impide Formalizar; diferenciar no requerida, requerida sin solicitar, decisión registrada, vigencia/version y motivo seguro según DTO, sin interpretar números legacy. Reconsultar al volver a foco o después de una decisión real; backend es autoridad y también bloquea API directa. No dar por aprobada una solicitud anulada solo porque tiene fecha, ni habilitar con aprobación de versión anterior. Si la operación ya existe y aparece impedimento concurrente, mostrar Bloqueada por aprobación manteniendo artefactos/etapas confirmadas; permitir solo acciones autorizadas tras revalidación. Sin operación no abrir listado de operaciones como único acceso al estado: resumen y formulario actual deben mostrarlo desde 06A. Probar estado previo sin operación, confirmación bloqueada, decisión con fecha no positiva, versión cambiada, backend que rechaza tras preparación antigua y reintento sin duplicar efectos. No activar el botón Solicitud de Aprobación sin API real ni crear un flujo ficticio.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


### Ubicación concreta y recuperación del progreso

Leer [evidencia de archivos, flujo y contrato de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). En src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/GestionRespuestaMainTabContent.tsx, integrar resumen persistente debajo del AppToolbar y antes de workbenchBody; agregar acción «Ver progreso» junto a «Enviar». No ubicarlo en GestionRespuestaInfoHeader suponiendo que está montado: no lo está en el contenido inspeccionado. Mantener editor y adjuntos en sus ubicaciones.

Crear componentes de dominio propuestos GestionRespuestaProgresoResumen y GestionRespuestaProgresoPanel (nombres a validar con convenciones locales), compartidos entre resumen, modal y vista de seguimiento. El panel muestra etapas reales, estado, fecha, motivo funcional del bloqueo, requisito faltante y acción autorizada; sin porcentajes/ETA inventados. Etapas no requeridas se explican y no bloquean; orden y dependencias vienen del backend. Separar bloques Formalización, Terminación y Envío/entrega; «Formalizada» no significa «Trámite terminado» ni «Entregada».

GestionDocumentoModal hoy solo recibe open/onClose; extenderlo con contexto validado y callback de operación aceptada. Al confirmar vía 06, abrir el panel de la operación devuelta sin modal de éxito local ni modales superpuestos. Sustituir el uso ficticio de ConfirmacionEnvioModal y certificado TXT; no reutilizar su título «Respuesta enviada correctamente» como progreso. Botón «Cerrar» cierra vista, no cancela proceso. No permitir nueva confirmación sobre intención en curso; no perder advertencia de borrador sin guardar al navegar.

Reutilizar TanStack Query ya usado en useEstructuraRespuestaIdTarea, cliente HTTP y adaptador común de errores. Crear hook/service/types de operación bajo hooks/services/types del módulo. Clave aislada por contexto de sesión autorizado e identidad de operación; limpiar al salir/cambiar contexto. Una consulta compartida por operación entre resumen/panel y layouts tabs/parallel. Consultar fuera del estado local del modal destroyOnHidden. Polling inicial con intervalo configurable/acotado, sin solapamientos, AbortSignal al desmontar, backoff transitorio, pausa oculto/offline y refetch al recuperar foco/red. Detener al acabar formalización; cierre en curso puede actualizarse de manera acotada, entrega pendiente no mantiene indefinidamente ese polling. No escribir timers que simulen avance. Descartar respuestas de otro ID o versiones anteriores. Error de consulta muestra último snapshot como desactualizado, no cambia estado del trabajo a fallido. Permisos revocados detienen consulta y retiran datos protegidos.

Recuperar operación desde BE-02 al entrar por tarea/respuesta, incluso sin estado local. Tras timeout sin operationId, localizar intención antes de crear otra. El backend es fuente autoritativa; no persistir datos personales ni snapshots en localStorage. Agregar entrada secundaria «Seguimiento de respuestas» en el módulo, listado paginado autorizado y vista por operationId reutilizando el panel. Ruta propuesta gestion-correspondencia/seguimiento/:operationId y su índice: revisar colisiones en src/app/routes/routes.tsx. Montar bajo GestionCorrespondenciaLayout sin depender del gate de estructura de GestionCorrespondenciaRoute ni de que la tarea siga en pendientes. No editar las reglas del editor para forzar una lectura de progreso; no cargar ni crear documentos al consultar seguimiento. Nueva ruta aún no implementada, requiere contrato/listado BE-01/02. Validar acceso backend por objeto y empresa/área, incluso con URL compartida.

Acciones separadas: Actualizar consulta, Reintentar etapa y Terminar tarea. Mostrar solo capacidades del snapshot y revalidar en servidor con versión/idempotencia. Reintentar cierre no invoca otra formalización. EMAIL-SERVICE diferido muestra pendiente de integración cuando backend lo indique; no habilitar envío ficticio. Aplicar AppModal/AppToolbar y componentes del design system, foco restaurado, teclado, móvil y aria-live moderado. Mantener el núcleo preview sin lógica ni referencias de Gestión Respuesta.

Pruebas adicionales obligatorias: cerrar/reabrir modal, recarga/nuevo navegador, tarea retirada de pendientes, timeout sin ID, dos vistas sin doble polling, cambio de ID con respuesta tardía, snapshot atrasado, offline y retorno, error GET con estado previo, revocación/ID ajeno, formalizada con cierre bloqueado, doble reintento, firma no requerida, ejecutor no integrado y cero éxito simulado. Validar HTTP real sanitizado en fixtures y E2E cuando disponible; distinguir dobles de prueba de evidencia runtime.


No reimplementar carga, catálogos o casillas de 11A. Habilitar confirmación solo con endpoint 06 operativo, permisos vigentes y preparación válida; no basta que el formulario tenga datos. Revalidar condiciones documentales y de expediente mediante backend, sin incorporar listado de adjuntos al contrato de preparación inicial.

Enviar IDs reales de firmante/tipo, decisiones permitidas, copias y referencia/versionado de preparación con clave idempotente según DTO público. El principal se resuelve por servidor; no enviar reemplazo ni campos que concedan permisos, actor o tenant. Ante cambio del principal o política, mostrar conflicto y exigir revisión explícita, sin cambiar decisiones silenciosamente. La corrección de datos maestros pertenece a su módulo autorizado.

Una intención ya aceptada se consulta y no se sobrescribe al reabrir. Recuperar operación tras timeout antes de crear otra clave; distinguir formalización pendiente/completa de envío o entrega. Sustituir la confirmación deshabilitada de 11A únicamente con resultado real; EMAIL-SERVICE permanece diferido y no habilita mensajes de envío exitoso.

## RESTRICCIONES CRITICAS

Integración Final aprobada (2026-10-24): consumir capacidades y preparación autorizada de 09; React no decide Normal/Final ni actividad destino. No exigir localmente estado 2, guía o entrega para todo cierre habitual. El circuito delegado del centro conserva su política física de despacho registrado, resuelta por backend. Mantener formalización, cierre y entrega separados; fallo de cierre permite reintentar solo terminación. Núcleo preview reutilizable y desacoplado. Probar cierre habitual permitido sin despacho, delegado físico incompleto bloqueado, entrega pendiente tras cierre y concurrencia con otro actor.


No SQL ni reglas de autorización en cliente. No secretos, alias confiables o identidad técnica en payloads editables. No normalizar campos nulos inventando datos. Validar contrato serializado y casing real. No introducir una librería si el repo ya tiene solución equivalente.
Usar errors[].UserMessage/códigos mediante el adaptador común existente, conservando comportamiento de módulos actuales; no comparar textos traducidos ni mostrar TechnicalDetail como mensaje al usuario. Diagnóstico seguro/correlación solo según capacidades vigentes; no logs de datos personales, tokens o documentos.
Aplicar accesibilidad: labels, foco, teclado, errores asociados, loading y estados vacíos. No modificar el núcleo de preview para que conozca páginas/comandos del dominio.
No crear mocks que puedan activarse como éxito en producción. Si backend falta, avanzar UI contractual en pruebas aisladas y registrar integración pendiente; no declarar flujo entregado.
No modificar prompts ni tickets de correo ni habilitar el proveedor.

## PRUEBAS OBLIGATORIAS Y ACEPTACION

Correo inválido, copia válida sin principal, selección ambigua, perfil cambiado, doble clic/timeout/recarga, error HTTP funcional, firma pendiente, expediente bloqueado, navegación por teclado, ausencia de certificado ficticio.

Agregar regresión de carga 11A, principal no editable, conflicto por corrección externa, política/permisos cambiados, payload sin reemplazo de principal, clave idempotente y recuperación tras timeout/recarga. Confirmar que no hay éxito local ni llamadas a servicios aún no disponibles.
Inventariar pruebas frontend existentes. Ejecutar typecheck/build, pruebas unit/focal de comportamiento y contract de mappers contra fixtures HTTP reales sanitizados; pruebas de componente con MSW u herramienta ya existente. E2E autorizado cuando los endpoints dependientes existan; incluir permisos, recuperación, concurrencia y accesibilidad.
No usar tests que solo repliquen implementación; verificar resultados visibles y solicitudes. Evidencia distingue doble de prueba de integración real. Una compilación no acredita funcionalidad.
Aceptar cuando los escenarios pasan, los consumidores existentes conservan comportamiento y el flujo es recuperable sin éxito simulado.

## DOCUMENTACION TECNICA Y ENTREGABLE FINAL

Actualizar documentación existente del módulo y crear guía específica de esta integración bajo docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/ en el repo React, después de verificar convenciones locales. Documentar rutas de componentes, tipos/contratos, funciones y parámetros/retorno/errores, permisos, estados, accesibilidad, pruebas y limitaciones.
Incluir 01-Arquitectura.md, 02-Flujo-Integracion.md, 03-Contratos.md, 04-Estados-Errores.md, 05-Pruebas.md y diagramas Mermaid. Enlazar documentación técnica frontend de los backend dependientes, commits inspeccionados y resultados de pruebas.
No publicar, desplegar ni editar Jira por ejecutar este prompt.


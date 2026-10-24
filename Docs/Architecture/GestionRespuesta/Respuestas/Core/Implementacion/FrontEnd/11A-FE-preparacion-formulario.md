# 11A — Preparación inicial del formulario en React

## ROL ESPERADO

Desarrollador y arquitecto senior React/TypeScript. Implementar en D:/imagenesda/React/DocuArchiCore.react, respetando AGENTS y componentes reales. Este archivo vive en el coordinador documental.

## CONTEXTO

### Aprobación visible antes de formalizar

En la preparación 06A mostrar estado de aprobación aunque no exista operationId: Pendiente de aprobación con motivo funcional y confirmación deshabilitada. No iniciar operación de formalización ni polling de BE-02 para pintar este estado. Reutilizar los datos autorizados de preparación y permitir actualizar su lectura. Mantener confirmación deshabilitada en todo este corte inicial; cuando FE-11 la active seguirá bloqueada si backend informa pendiente, falta aprobación exigida, evidencia desconocida o versión no vigente. No habilitar por fecha de aprobación no nula. El botón Solicitud de Aprobación observado en toolbar carece de handler: no declarar envío operativo ni simularlo; conectar solo si existe contrato implementado/verificado en su corte dueño.

Leer la sección «Aprobación previa a formalización» de [la exploración de progreso](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). Los códigos nuevos del DTO son propuesta contractual: contrastar catálogo y escritores reales, no asignar significados a números legacy sin evidencia.


El progreso de operación pertenece a FE-11 y a contratos BE-01/02/06/09; ver [ubicación React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md). No activar ni simular progreso desde este corte de preparación ni agregar esa dependencia a la carga inicial. Dejar la integración posterior compatible con el formulario existente.


Leer [guía y dependencias](../README.md), [decisiones aprobadas](../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md) y [contraste](../../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
Inspeccionar src/modules/gestionCorrespondencia/, componentes UI compartidos, servicios de almacenamiento y el núcleo preview existente antes de editar. Reutilizar las guías frontend que entregan los prompts backend; no derivar el DTO HTTP de modelos internos de C#.

## OBJETIVO Y DEPENDENCIAS

Depende solo del contrato 01 y de [06A preparación backend](../BackEnd/06A-BE-preparacion-formulario.md) disponible y verificado. No depende de operación durable, generación/firma documental, expediente ni confirmación. Entregar carga e interacción del formulario con botón de confirmar deshabilitado hasta implementar 06 y 11. No simular éxito.

## ALCANCE Y COMPORTAMIENTO

1. Inspeccionar GestionDocumentoModal.tsx, ConfirmacionEnvioModal.tsx y su padre en src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/, adapters/mapEstructuraRespuesta.ts y types/gestionRespuestaEstructura.types.ts. Reutilizar cliente HTTP, hooks, UI y errores comunes; consumir DTO público de 06A sin reconstruirlo desde modelos C#.
2. Pasar contexto real de respuesta/tarea al modal y consultar preparación al abrir. Cancelar/descartar respuestas atrasadas al cambiar de contexto; no arrastrar selección entre radicados. Manejar carga, error recuperable, dato ausente y bloqueo de negocio de forma accesible, sin valores ficticios.
3. Reemplazar radicado/destinatario/vencimiento fijos y eliminar tipoDocumentoOptions/prioridadOptions: firma muestra nombres/cargos e IDs autorizados y tipo de respuesta usa el catálogo real. Respetar selección inicial backend; si falta pedir elección, si no hay candidatos mostrar bloqueo. No usar actor ni certificado default como firmante.
4. Representar las casillas «Enviar respuesta por correo electrónico», «Certificar digitalmente el documento de respuesta» y «Solicitar envío al centro de correspondencia» según aplicabilidad, valor, obligatoriedad, edición y razón backend. Obligatoria marcada y bloqueada; opcional editable solo si autorizado; no aplicable no activable. No inferir política de números legacy ni confundir firma PDF con correo certificado.
5. Correo principal visible y solo lectura; copias en control separado. Corregir/completar el principal requiere la gestión autorizada del solicitante/tercero o radicación, no una corrección de la notificación. Enlazar únicamente una pantalla existente y autorizada, si la hay, y ofrecer recarga tras corrección externa. No crear captura local de principal, motivo ni auditoría nueva. Ausente/inválido debe informar bloqueo del canal electrónico, sin sustituirlo por una copia.
6. No duplicar listado ni cantidad de adjuntos en el modal; conservar la sección existente. Eliminar el contador fijo. No introducir decisiones de expediente o requisitos de PDF definitivo para esta carga inicial; se integran en 11 con la operación real.
7. Retirar el comportamiento de éxito local y la descarga de certificado TXT simulado. El botón de confirmar permanece deshabilitado con explicación funcional hasta la segunda etapa; no emitir POST de formalización, solicitudes de firma/expediente/envío ni polling de operaciones todavía inexistentes. Se puede cancelar/cerrar y volver a cargar.
8. Preservar versión/referencia de preparación para la futura integración 11. Al recargar con decisiones locales, pedir revisión explícita si cambian datos o política; no cambiar selecciones silenciosamente. No persistir datos sensibles en almacenamiento del navegador por conveniencia.

## RESTRICCIONES CRITICAS

No SQL ni reglas de autorización en cliente. No secretos, alias confiables o identidad técnica en payloads editables. No normalizar campos nulos inventando datos. Validar contrato serializado y casing real. No introducir una librería si el repo ya tiene solución equivalente.
Usar errors[].UserMessage/códigos mediante el adaptador común existente, conservando comportamiento de módulos actuales; no comparar textos traducidos ni mostrar TechnicalDetail como mensaje al usuario. Diagnóstico seguro/correlación solo según capacidades vigentes; no logs de datos personales, tokens o documentos.
Aplicar accesibilidad: labels, foco, teclado, errores asociados, loading y estados vacíos. No modificar el núcleo de preview para que conozca páginas/comandos del dominio.
No crear mocks que puedan activarse como éxito en producción. Si backend falta, avanzar UI contractual en pruebas aisladas y registrar integración pendiente; no declarar flujo entregado.
No modificar prompts ni tickets de correo ni habilitar el proveedor.

## PRUEBAS OBLIGATORIAS Y ACEPTACION

Verificar carga con contrato HTTP real sanitizado, selección de firmante, tipos de respuesta, estados de cada casilla, principal solo lectura, copias separadas, ausencia/error de correo y recarga tras corrección externa. Probar cambios rápidos de tarea, respuesta tardía, fallos HTTP, accesibilidad y teclado. Asegurar botón deshabilitado incluso con formulario válido y ausencia de POST de negocio, certificado ficticio y duplicación de adjuntos. No exigir endpoints de confirmación aún inexistentes.

Inventariar pruebas existentes; ejecutar typecheck/build y pruebas focales de componente/hooks/mappers con herramientas ya disponibles. E2E autorizado contra 06A para demostrar lectura real; diferenciar mocks de evidencia de integración. Registrar comandos, commits y resultados. Aceptar como preparación funcional, nunca como formalización entregada.

## DOCUMENTACION TECNICA Y ENTREGABLE FINAL

Actualizar documentación existente del módulo y crear guía específica de esta integración bajo docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/ en el repo React, después de verificar convenciones locales. Documentar rutas de componentes, tipos/contratos, funciones y parámetros/retorno/errores, permisos, estados, accesibilidad, pruebas y limitaciones.
Incluir 01-Arquitectura.md, 02-Flujo-Integracion.md, 03-Contratos.md, 04-Estados-Errores.md, 05-Pruebas.md y diagramas Mermaid. Enlazar documentación técnica frontend de los backend dependientes, commits inspeccionados y resultados de pruebas.
No publicar, desplegar ni editar Jira por ejecutar este prompt.


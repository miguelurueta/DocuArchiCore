# Implementación del núcleo de Gestión Respuesta

Paquete de 18 prompts derivados de las decisiones aprobadas: 14 backend y 4 React. Son instrucciones para implementación futura, no evidencia de capacidades implementadas. Se conservan nombres existentes; 06A y 11A entregan primero la preparación. 14-BE y 15-FE incorporan reversión controlada; 16-BE integra el ciclo de respuesta con contexto histórico. El 13 coordina verificación de ambos repos sin duplicar funcionalidades.

## Entrega prioritaria: carga inicial del formulario

**Ejecutar primero 01 (contrato de preparación) → 06A (consulta backend) → 11A (formulario React).** Este recorrido no depende de 02–05, de confirmación ni de EMAIL-SERVICE. Entrega datos reales y reglas de casillas, con principal solo lectura y confirmación deshabilitada. La corrección del correo pertenece a la gestión autorizada del tercero/solicitante o radicación; no se duplican los adjuntos en el modal.

Después completar 02–05 → 06 (confirmación/formalización, reutilizando 06A) → 11 (activar confirmación sobre 11A). La numeración preserva referencias anteriores y no impone esperar 02–05 para ejecutar 06A/11A.

## Orden y dependencias

Integración histórica: acordar primero contrato de evento/version y barrera de vigencia de [16-BE](../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md); implementar productores 06/14 y consumidor/lectura 16; después validar con 13. Formalización puede registrar obligación pendiente sin esperar OCR; reversión no se activa antes de verificar exclusión del contexto vigente. Preparación inicial permanece independiente. No hay que renumerar ni mover prompts ya publicados en Jira.

Organización: las funcionalidades ya publicadas conservan sus rutas. La nueva [Reversión](../Reversion/README.md) tiene carpeta propia con exploración, prompts backend/React y revisión; los enlaces siguientes apuntan a sus ubicaciones definitivas actuales.

| Orden | Área | Prompt | Dependencias |
|---|---|---|---|
| 01 | Backend | [Contratos, estados y permisos](BackEnd/01-BE-contratos-estados-permisos.md) | Ninguna; leer exploraciones antes de diseñar. |
| 06A — primero | Backend | [Preparación inicial del formulario](BackEnd/06A-BE-preparacion-formulario.md) | Contrato de preparación 01 y consultas existentes; sin 02–05 ni 06. |
| 11A — primero | React | [Carga inicial del formulario](FrontEnd/11A-FE-preparacion-formulario.md) | 01 y 06A implementado; confirmación deshabilitada. |
| 02 | Backend | [Operación durable de formalización](BackEnd/02-BE-operacion-durable-formalizacion.md) | 01 aprobado; los ejecutores documentales se conectan en 03–06. |
| 03 | Backend | [Configuración y resolución de expediente](BackEnd/03-BE-configuracion-resolucion-expediente.md) | 01–02; API existente de creación y create-model inspeccionadas. |
| 04 | Backend | [Incorporación documental al expediente](BackEnd/04-BE-incorporacion-documental-expediente.md) | 03; contratos de almacenamiento e índice XML existentes. |
| 05 | Backend | [Documento definitivo y firma propia](BackEnd/05-BE-documento-definitivo-firma.md) | 02–04; contrato real del firmador verificado antes de conectar. |
| 06 | Backend | [Confirmación de formalización](BackEnd/06-BE-confirmacion-formalizacion.md) | 01–05 y 06A integrados y verificados. No duplica preparación. |
| 07 | Backend | [Centro de envío y despacho físico](BackEnd/07-BE-centro-envio-despacho-fisico.md) | 01,06; esquema de guías y permisos contrastados. |
| 08 | Backend | [Seguimiento físico, devolución y nuevo despacho](BackEnd/08-BE-seguimiento-devoluciones-redespacho.md) | 04,07; cierre independiente compatible con 09. |
| 09 | Backend | [Terminación autorizada por el centro](BackEnd/09-BE-cierre-autorizado-centro.md) | 01,06 para cierre habitual; 07 adicional para delegado físico; 08 sin dependencia cíclica. |
| 10 | Backend | [Batch de terminación autorizada](BackEnd/10-BE-batch-terminacion.md) | 09 y persistencia durable de operaciones. |
| 11 | React | [Formalización de respuesta en React](FrontEnd/11-FE-formalizacion-respuesta.md) | 11A y 06A, más 01–06 con confirmación operativa; cierre opcional cuando 09 esté disponible. |
| 12 | React | [Bandeja del centro y seguimiento físico en React](FrontEnd/12-FE-centro-seguimiento-fisico.md) | 07–09; estados batch de 10 cuando esté habilitado; contratos base 01 y errores compartidos. |
| 14 | Backend | [Reversión controlada de respuesta](../Reversion/Prompts/BackEnd/14-BE-reversion-controlada-respuesta.md) | 01–06 y 06A, lectura/coordinación 09 y despacho/batch cuando activos. Matriz de lectores obligatoria antes de escribir. |
| 16 | Backend | [Integración del ciclo con contexto histórico](../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md) | Contrato primero con 06/14; consumidor asíncrono y barrera de lectura reutilizan núcleo histórico. Requerido para activar reversión y certificar alimentación automática. |
| 15 | React | [Acción y seguimiento de reversión](../Reversion/Prompts/FrontEnd/15-FE-reversion-controlada-respuesta.md) | BE-14 operativo y FE-11/progreso integrado. |
| 13 | Backend + React (verificación) | [Verificación integrada y documentación de entrega](BackEnd/13-BE-verificacion-integrada-entrega.md) | 01–12 incluidos 06A/11A implementados; correo excluido del circuito operativo hasta su integración futura. |

La numeración consolida el orden de lectura. No obliga a esperar toda la cadena para desarrollar React: 11 puede integrarse cuando 01–06 estén disponibles, y 12 tras 07–09. 08 y 09 pueden avanzar sobre contratos comunes una vez disponible 07. 13 es verificación transversal final; cada corte incluye sus propias pruebas y documentación. 01 define contratos, 02 prepara persistencia y puertos; no activar un orquestador incompleto antes de integrar 03–06.

## Fuentes de verdad

- [Reversión controlada: reglas aprobadas y evidencia](../Reversion/Exploracion/Exploracion-Reversion-Controlada-Respuesta.md). Ejecutar 14 → 15 y ampliar el recorrido de verificación 13 con sus escenarios antes de entregar reversión. No bloquea entrega inicial 06A/11A. Los nuevos prompts no están publicados en Jira; el inventario SCRUM-473..483 sigue siendo la fotografía del lote anterior.

- [Progreso durable y ubicación quirúrgica en React](../Exploracion/Exploracion-Progreso-Formalizacion-React.md): BE-01 contrato, BE-02 consulta/recuperación/listado, BE-06 aceptación y commit, BE-09 cierre, FE-11 resumen/panel/seguimiento recuperable y BE-13 validación. El progreso no bloquea la entrega inicial 06A/11A; se activa con la operación real.


- [Flujo y reglas aprobadas](../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md).
- [Contraste quirúrgico de repos y BD](../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
- [Recorrido legacy](../Exploracion/Exploracion-Flujo-Legacy-Gestion-Respuesta.md).
- [Norma de errores ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).

Ubicaciones reales: backend en repos hermanos bajo D:/imagenesda/GestorDocumental/DocuArchiCore/; React en D:/imagenesda/React/DocuArchiCore.react; legado D:/imagenesda/DocuachiNet/DocuArchiNet. Revalidar commits y AGENTS al comenzar. La BD explorada corresponde a Development/E2E, no certifica producción.

## Límites que ningún prompt debe cambiar

- Aprobación previa visible desde preparación 06A aun sin operación: solicitud vigente pendiente bloquea formalización en backend y React; fecha de decisión no equivale a aprobación positiva/version vigente. Revalidar al aceptar, ejecutar y confirmar; preservar control concurrente con escritores de aprobación/edición. Ver exploración de progreso.

- Formalización, cierre y entrega son hechos separados; sus fechas no se sustituyen.
- Expediente propio prevalece; relacionados explícitos sin recursión; ambiguos requieren selección autorizada. Todos los documentos aplicables se incorporan cuando hay expediente.
- Firma mediante API propia, si la política la exige; certificado del firmante y default solo ante ausencia de asociación.
- Cierre habitual de Gestión: resolver actividad final en backend y ejecutar núcleo Workflow; no exigir universalmente estado 2, despacho ni confirmación de entrega. En el circuito delegado físico, centro registra empresa/guía/fecha; centro o batch autorizado cierra sin esperar entrega. Devoluciones conservan cierre y documentos.
- Claims existentes de guía no otorgan por sí solos cierre de tarea ajena. No suplantar propietario.
- Enviar a gestión crea sucesora: no equivale a terminar definitivamente.
- Núcleo preview React desacoplado del dominio.
- Correo válido del solicitante en el flujo electrónico; confirmación futura por entrega acreditada al principal, no por aceptación ni apertura.

## Integración electrónica diferida

Por instrucción expresa no se crea ahora un prompt ejecutable de integración EMAIL-SERVICE ni se modifican sus tickets. Las decisiones de envío certificado, adjuntos, seguimiento por destinatario, alerta configurable propuesta de 24 horas desde aceptación y reenvío autorizado permanecen en la exploración para la integración posterior.
Este paquete puede preparar intenciones durables y contratos, pero no debe comunicar que el correo fue enviado o entregado mientras no exista integración real. La activación de funcionalidades dependientes debe explicitar la disponibilidad de ese canal.

## Verificación textual y evidencia

El script npm opsxj:test-prompt-review ejecuta la suite del revisor con fixtures propios; no inspecciona un archivo recibido como argumento. Para cumplir la solicitud se ejecutará esa suite y además opsxj:prompt-review por cada prompt backend, guardando reportes en Revision/.
Ejemplo desde raíz del coordinador:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review --
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review "Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md"
```

Revisión inicial: suite PASS y 11 prompts backend PASS. Tras separar la preparación se revisaron nuevamente 01, 06 y 13, y se revisó el nuevo 06A: todos PASS, sin bloqueantes, mayores ni menores. El paquete vigente tiene 12 prompts backend y conserva evidencias de los ocho restantes. Consultar [resultados y alcance de la revisión](Revision/README.md).

PASS significa revisión de instrucciones textuales. No acredita compatibilidad runtime, pruebas HTTP, seguridad ni implementación de ERR-01..08. La evidencia de implementación y commits se genera al ejecutar los prompts, nunca se rellena con resultados ficticios.


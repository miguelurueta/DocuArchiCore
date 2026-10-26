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

## REGLAS DE ARQUITECTURA Y CALIDAD FRONTEND

- Aplicar Clean Architecture y SOLID con responsabilidad única y separación entre UI de presentación, hooks de orquestación, services de transporte, adapters/mappers y types. Consumir preparación mediante un servicio dedicado y un hook del módulo, reutilizando equivalentes existentes si los hay; el componente no realiza solicitudes HTTP directas. Reutilizar el cliente HTTP y los contratos existentes; no introducir infraestructura paralela ni capas vacías.
- Usar TypeScript estricto: props, eventos, modelos, DTOs y errores tipados, sin `any`, casts amplios ni supresiones para ocultar datos desconocidos. Validar datos externos como `unknown` antes de consumirlos y conservar las comprobaciones estrictas del proyecto.
- Seguir convenciones React y patrones existentes para componentes, hooks, services, adapters, imports, estilos y pruebas. Esta preparación pertenece al módulo funcional: ubicar cambios en `src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/`, `src/modules/gestionCorrespondencia/hooks/`, `src/modules/gestionCorrespondencia/services/`, `src/modules/gestionCorrespondencia/adapters/` y `src/modules/gestionCorrespondencia/types/`, según responsabilidad. Reutilizar el componente compartido existente desde `src/app/Components/` o `src/shared/`; las políticas de preparación permanecen en el módulo.
- Declarar ownership del estado y fuente única de verdad: contexto respuesta/tarea desde el padre/provider vigente, snapshot remoto en TanStack Query según convenciones comprobadas y selecciones locales en el formulario. No duplicar estado derivado; no convertir la referencia de preparación en autorización. La revisión explícita tras cambios remotos debe conservar decisiones locales hasta que el usuario resuelva las diferencias.
- Usar keys estables de dominio en listas dinámicas de firmantes, tipos, copias y bloqueos; no usar índices como key ni generar identidades aleatorias por render. Resolver identidad desde el contrato real sin inventar IDs de negocio.
- Revisar re-renders innecesarios y estabilidad de props/callbacks/objetos al conectar modal, toolbar y editor/visor. Memoizar solo cuando exista impacto justificado; no cambiar keys, provocar remount ni reinicializar el núcleo preview o descartar el borrador para actualizar la preparación.
- Aplicar reglas de validación de formulario, props, contexto y datos requeridos: identidad consistente, selecciones entre candidatos autorizados, políticas de casillas y correo según contrato. Mostrar estados inválidos con errores controlados, sin inferir políticas ni habilitar confirmación. Respetar restricciones existentes de edición y navegación del padre.
- No agregar librerías nuevas si las dependencias disponibles resuelven la necesidad. Cualquier dependencia nueva requiere justificación, alternativa evaluada e impacto en mantenimiento, bundle y compatibilidad documentados.

## RESTRICCIONES CRITICAS

No SQL ni reglas de autorización en cliente. No secretos, alias confiables o identidad técnica en payloads editables. No normalizar campos nulos inventando datos. Validar contrato serializado y casing real. No introducir una librería si el repo ya tiene solución equivalente.
Usar errors[].UserMessage/códigos mediante el adaptador común existente, conservando comportamiento de módulos actuales; no comparar textos traducidos ni mostrar TechnicalDetail como mensaje al usuario. Diagnóstico seguro/correlación solo según capacidades vigentes; no logs de datos personales, tokens o documentos.
Aplicar accesibilidad: labels, foco, teclado, errores asociados, loading y estados vacíos. No modificar el núcleo de preview para que conozca páginas/comandos del dominio.
No crear mocks que puedan activarse como éxito en producción. Si backend falta, avanzar UI contractual en pruebas aisladas y registrar integración pendiente; no declarar flujo entregado.
No modificar prompts ni tickets de correo ni habilitar el proveedor.

## PRUEBAS OBLIGATORIAS Y ACEPTACION

Verificar carga con contrato HTTP real sanitizado, selección de firmante, tipos de respuesta, estados de cada casilla, principal solo lectura, copias separadas, ausencia/error de correo y recarga tras corrección externa. Probar cambios rápidos de tarea, respuesta tardía, fallos HTTP, accesibilidad y teclado. Asegurar botón deshabilitado incluso con formulario válido y ausencia de POST de negocio, certificado ficticio y duplicación de adjuntos. No exigir endpoints de confirmación aún inexistentes.

Inventariar pruebas existentes; ejecutar typecheck/build y pruebas focales de componente/hooks/mappers con herramientas ya disponibles. E2E autorizado contra 06A para demostrar lectura real; diferenciar mocks de evidencia de integración. Registrar comandos, commits y resultados. Aceptar como preparación funcional, nunca como formalización entregada.

### Ejecución y evidencia de pruebas

Inventariar y ampliar pruebas unitarias/focales con Vitest y Testing Library, de servicios/hooks/mappers y componentes reales. Usar fixtures HTTP sanitizados del contrato publicado; no escribir tests que copien la implementación. Verificar resultados visibles y solicitudes: contexto real, selección/políticas, errores, respuestas tardías descartadas y cero comandos de negocio aunque el formulario sea válido.

Ejecutar `npm.cmd run build` (incluye TypeScript), `npm.cmd run test -- --run <archivos-reales>` y lint aplicable según convenciones locales. Elegir archivos tras el inventario y no ejecutar placeholders literalmente. Registrar comandos y resultados en `05-PruebasEvidencia.md`.

Realizar exploración E2E con Playwright existente y registrar runner, cobertura reutilizable y decisión. Con 06A disponible y ambiente autorizado, demostrar lectura real, cambios de contexto, revisión de selecciones, accesibilidad/foco/teclado/móvil y ausencia de POST de formalización, firma, expediente, envío y polling durable. Si falta backend o entorno, entregar pruebas aisladas e impedimento preciso; no acreditar integración con mocks ni copiar infraestructura del coordinador. Documentar evidencia manual, limitaciones y escenarios pendientes.

## CRITERIOS DE ACEPTACION

- El modal consume la preparación pública verificada de 06A con contexto real de respuesta/tarea; no conserva datos de otro radicado ni acepta respuestas tardías de otro contexto.
- Radicado, destinatario, vencimiento, firmantes, tipo y políticas provienen del backend. Las selecciones y casillas respetan autorizaciones y revisión explícita tras recarga; no se inventan valores ni se pierden decisiones silenciosamente.
- El correo principal es visible y solo lectura, las copias están separadas y un principal ausente/inválido bloquea el canal electrónico. Se conserva la sección de adjuntos sin listado/contador duplicado.
- Confirmar permanece deshabilitado incluso con datos válidos; aprobación pendiente o desconocida se muestra sin operationId ni polling. No hay éxito local, certificado TXT ficticio ni comandos de formalización, aprobación, firma, expediente o envío agregados por este corte.
- Las pruebas focales y build tienen resultados registrados; la evidencia distingue dobles, lectura real y E2E. Solo declarar preparación integrada si el contrato y su consumo real están verificados. Si faltan dependencias, documentar entrega parcial comprobable y su impedimento; no declarar formalización entregada.

## DOCUMENTACION TECNICA Y ENTREGABLE FINAL

Actualizar documentación existente del módulo y su índice. Crear carpeta propia de esta integración bajo `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/`, conforme a convenciones comprobadas. Para un ticket del proyecto SCRUMCORE, el patrón es `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/SCRUMCORE-000-preparacion-formulario/`: `000` es un marcador y debe sustituirse por el número real antes de crear esa carpeta. Si el ticket pertenece a otro proyecto usar su clave real. Mientras no exista ticket usar `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/11A-preparacion-formulario/`; no inventar identificadores ni consultar/modificar Jira por este prompt.

Mantener separados los cambios, contratos, pruebas y evidencias de esta integración y enlazar documentación previa, incluida la guía frontend del backend realmente consumido. No acumular distintos tickets en la carpeta de la implementación original. Registrar commits React/backend inspeccionados y distinguir contrato publicado de propuesta o dependencia pendiente.

| Archivo | Contenido obligatorio |
|---|---|
| `00-Indice.md` | Objetivo, alcance, componentes, hooks/adapters/servicios, módulos, dependencias y listado documental con enlaces al paquete y antecedentes. |
| `01-Arquitectura.md` | Decisiones arquitectónicas, reutilización, responsabilidades, desacople y alternativas descartadas; componentes de presentación, contenedores, hooks, servicios, adapters/mappers e infraestructura real. Ownership del estado y frontera del núcleo preview. |
| `02-FlujoIntegracion.md` | Flujo del usuario, renderizado, carga de datos, requests backend, responses, estado e interfaz UI: abrir, consultar, seleccionar, revisar diferencias, cerrar y recargar. Batch/lote no aplica a esta preparación y no debe implementarse. |
| `03-ContratoUploadYMapping.md` | Nombre heredado del paquete documental del validador: aquí documenta consumo y mapping de preparación 06A. Props, contexto, DTOs, request/response, modelos, transformación/mapping, deduplicación e identidad de catálogos/copias según contrato, metadata/correlación, permisos, versión/referencia y frontera frontend/backend. No introduce carga documental; onStored y onBatchComplete no participan en la preparación: no crearlos ni conectarlos para consultar, confirmar o recargar, y conservar contratos/efectos existentes si ya están en el editor. |
| `04-EstadosErroresYAntiregresion.md` | Estado inicial, carga/loading, éxito de lectura, errores, datos incompletos, estados parciales y respuestas inválidas; aprobación, bloqueos, contexto obsoleto y revisión de selecciones. Antirregresión de borrador, remount, refresh, recargas silenciosas, duplicación de adjuntos, lógica heredada y retirada de soluciones temporales/simuladas. Éxito de lectura nunca acredita formalización. |
| `05-PruebasEvidencia.md` | Pruebas unitarias, integración, manuales y E2E; comandos, resultados, evidencia sanitizada, entorno autorizado, limitaciones y riesgos. Distinguir fixtures de integración real y registrar escenarios pendientes. |
| `06-Diagramas.md` | Diagramas Mermaid de componentes, secuencia, flujo principal, flujo alterno, casos de uso y estados. Enlazar archivos individuales en `Diagramas/`, representando solo preparación y las dependencias posteriores sin implementarlas. |
| `07-Metadata.md` | Clave real del ticket y proyecto (SCRUMCORE cuando corresponda, pendiente si no existe), branch/rama, fecha, estado, archivos modificados, prompts de origen, commits inspeccionados, dependencias, riesgos y deuda técnica. Registrar si la lectura quedó integrada y qué falta. |

Incluir tabla de funciones creadas/modificadas con columnas `Función | Ruta | Ubicación | Parámetros | Retorno | Errores | Responsabilidad`, para componentes, hooks, servicios y adapters/helpers afectados. Documentar solo funciones existentes o efectivamente implementadas, con sus efectos y contratos reales.

Si ya existen `02-Flujo-Integracion.md`, `03-Contratos.md`, `04-Estados-Errores.md` o `05-Pruebas.md` del mismo ticket, conservar sus referencias y enlazarlos desde el índice, evitando contenido duplicado.

En la respuesta final indicar código implementado, archivos afectados, contratos/commits revisados, comandos y resultados, si la preparación quedó integrada y sus limitaciones. Confirmar que el botón sigue deshabilitado y que no se agregó ejecución de negocio ni progreso durable. No publicar, desplegar ni editar Jira por ejecutar este prompt.

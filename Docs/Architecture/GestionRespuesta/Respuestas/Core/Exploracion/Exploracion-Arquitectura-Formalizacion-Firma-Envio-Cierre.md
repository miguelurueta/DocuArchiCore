# Exploración de arquitectura: formalización, firma, envío y cierre de respuesta

Fecha: 2026-10-23.

Integración histórica aprobada: [evidencia y tarea específica](../IntegracionContextoHistorico/Exploracion/Integracion-Ciclo-Respuesta-Historico.md). Formalización produce obligación durable; indexación asíncrona; reversión excluye vigencia aunque índice/cache estén atrasados; nueva versión con mismo radicado alimenta histórico. BE-06/14/16 coordinados, verificación BE-13. No declarar alimentación automática por existencia del servicio incremental.

Reversión aprobada: [reglas, evidencia y límites]EExploracion-Reversion-Controlada-Respuesta.md). Conservar radicado saliente e historia documental; tarea abierta y sin envío ejecutado/incierto. Motivo y permiso obligatorios, cancelación coordinada de intenciones no ejecutadas, plazos sin reinicio. Tratamiento físico de FECHA_RESPUETA se define con matriz de lectores antes de mutar. Nuevos prompts BE-14 y FE-15.

Aprobación previa E2026-10-24): mostrar Pendiente de aprobación aun sin operación durable y bloquear formalización con solicitudes vigentes pendientes. La fecha de decisión no demuestra aprobación positiva del documento/version. Revalidar API directa, ejecución y commit con protección de concurrencia. Evidencias, alcance y pruebas en [Aprobación previa a formalización]EExploracion-Progreso-Formalizacion-React.md#aprobación-previa-a-formalización).

Seguimiento visible aprobado: [análisis de ubicación real en React y contrato durable]EExploracion-Progreso-Formalizacion-React.md). Resumen bajo toolbar de respuesta, acción Ver progreso, panel de etapas y consulta recuperable aun fuera de pendientes. Es implementación exigida por prompts, no capacidad ya acreditada. No hay transacción global: formalización y cierre mantienen resultados independientes.

Actualización aprobada 2026-10-24: ver «Cierre final de Gestión contrastado con el legado» al final. Distinguir cierre habitual Esin despacho como requisito universal) y circuito delegado centro/batch Epolítica específica de despacho físico). Esta precisión delimita las referencias anteriores a condiciones de cierre físico; no exige entrega ni confirmación electrónica.

Estado: exploración con decisiones funcionales aprobadas y diseño técnico propuesto, contrastado con código y consultas de solo lectura. No constituye implementación, contrato HTTP definitivo ni evidencia de funcionamiento en ejecución. El flujo y el orden siguientes incorporan las decisiones posteriores de cierre, seguimiento e integración diferida del correo.

Relacionado: [Exploración del flujo legacy de Gestión Respuesta]EExploracion-Flujo-Legacy-Gestion-Respuesta.md).

## Objetivo y prioridad

Priorizar en el sistema nuevo la formalización de la respuesta, generación del documento definitivo y firma, notificación y envío, terminación de tarea y envío físico. El alcance abarca el proceso completo y sus funciones; el radicado de referencia aporta evidencia de un caso, pero no sustituye el contraste de todos los recorridos.

Se recomienda un proceso coordinado por el backend, reutilizando almacenamiento, correo y terminación Workflow. React solicita la operación y muestra su avance. La consistencia no debe depender de que el navegador complete varios llamados consecutivos.

En el circuito delegado centro/batch con envío físico obligatorio, el centro registra empresa, guía y fecha de despacho antes del cierre, conservando el medio requerido. El centro o un batch autorizado pueden terminar sin esperar entrega. El evaluador moderno contiene comprobaciones reutilizables, pero dependen de la rama y del actor: aún se necesita la integración explícita y segura del cierre delegado.

## Evidencia actual y decisiones técnicas

| Capacidad | Evidencia inspeccionada | Decisión recomendada |
|---|---|---|
| Edición | `ServiceFullSaveEditorDocument` persiste documento y contexto mediante transacción. | Reutilizar para el borrador. Guardar el editor no equivale a formalizar la respuesta. |
| Formalización | En el recorrido revisado no se identificó un caso de uso que coordine documento definitivo, registro de respuesta, despacho y cierre. | Incorporar un caso de uso específico, después de completar el inventario para evitar duplicaciones. |
| Firma | `FirmaElectronicaDocumentoService` consulta un registro e identificador de certificado; no ejecuta la firma del PDF. | Separar selección de firmante, representación gráfica y firma criptográfica. Verificar o implementar el ejecutor requerido. |
| Correo | `ServicioDespachoCorreo` persiste despacho, idempotencia y estado inicial antes de publicar. El `MessageBus` localizado conserva mensajes en memoria y está descrito como provisional. | Integración/configuración diferida hasta que EMAIL-SERVICE esté implementado. Conservar requisitos; no crear otro motor ni actualizar ahora sus prompts/tickets. |
| Terminación | `CompleteWorkflowTaskService` contempla validaciones, concurrencia e idempotencia y exige al propietario efectivo. | Reutilizar el motor mediante autorización explícita para centro/batch; no suplantar al propietario ni actualizar directamente tablas Workflow. |
| Envío físico | Se contrastaron guías, permisos, áreas, estados y escritores legacy. Hay diferencias documentadas con el evaluador moderno y con las decisiones de devolución sin reapertura. | Implementar despacho e historial preservando compatibilidad; no copiar la reversión legacy que borra fechas y vuelve la respuesta a pendiente. |
| React | El modal revisado usa un radicado fijo y abre la confirmación mediante estado local; el modal de confirmación genera un archivo de certificado local. | Consumir el estado real del backend y presentar únicamente comprobantes respaldados por evidencia del servidor. |

Estas observaciones corresponden al código inspeccionado; no certifican configuración activa, despliegue ni resultados de ejecución. La ausencia de un caso de uso en el recorrido revisado no demuestra ausencia universal en todos los repositorios.

### Fuentes de código

Rutas relativas a las raíces indicadas; revisar su versión antes de implementar.

| Raíz | Archivo |
|---|---|
| `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services` | `Service/GestorDocumental/Editor/ServiceFullSaveEditorDocument.cs` |
| Misma raíz | `Service/GestorDocumental/Documentos/FirmaElectronica/IFirmaElectronicaDocumentoService.cs` |
| Misma raíz | `Service/Email/ServicioDespachoCorreo.cs` |
| Misma raíz | `Service/Email/Queue/MessageBus.cs` |
| Misma raíz | `Service/Email/Queue/ServicioColaCorreo.cs` |
| Misma raíz | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` |
| Misma raíz | `Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs` |
| Misma raíz | `Service/Radicacion/Terminar/CloseRadicationService.cs` |
| Misma raíz | `Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs` |
| `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository` | `Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs` |
| Misma raíz | `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs` |
| `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api` | `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` |
| `D:\imagenesda\React\DocuArchiCore.react` | `src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/GestionDocumentoModal.tsx` |
| Misma raíz | `src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/ConfirmacionEnvioModal.tsx` |

## Flujo de ejecución recomendado

```text
[React: confirmar respuesta]
              |
              v
[Controller: autenticar, validar contrato e idempotencia]
              |
              v
[Servicio de formalización]
  - Resolver empresa, respuesta, tarea y responsable
  - Verificar permisos y aprobación, cuando corresponda
  - Verificar versión del borrador y anexos
  - Resolver firmante y canales autorizados
  - Exigir correo válido del solicitante para el flujo electrónico
              |
              v
[Registrar operación durable + fijar versión documental]
              |
              v
[Resolver expediente según reglas confirmadas]
  - Propio: prevalece
  - Sin propio: expediente de radicado relacionado explícitamente
    Evarios expedientes distintos: selección autorizada; no recursión)
  - Sin ninguno y configuración activa: resolver clasificación y crear
    Euna alternativa: automática; varias: selección autorizada y auditada)
  - Sin ninguno y configuración inactiva: continuar sin expediente
              |
              v
[Si hay expediente: asociar e incorporar documentos existentes]
              |
              v
[Preparar documento definitivo]
  - Resolver/reservar radicado saliente si corresponde
  - Componer contenido, numeración y metadatos
  - Convertir al formato definitivo
              |
              v
         ¿Requiere firma?
          /          \
        Sí            No
        |              |
 [Ejecutar y           |
  verificar firma      |
  con API propia]      |
          \           /
              v
[Almacenar documento definitivo y registrar su identidad]
  - Incorporarlo al expediente resuelto, cuando exista
  - Verificar índice y consistencia documental requerida
              |
              v
[Confirmar formalización en transacción local]
  - Vincular documento definitivo
  - Registrar estado y fecha de respuesta
  - Registrar auditoría
  - Persistir intenciones de despacho
              |
              +----------------------------------------------+
              |                                              |
              v                                              v
 [RAMA DE TERMINACIÓN]                         [RAMA DE SEGUIMIENTO]
              |                                              |
      ¿Cierre delegado físico?                    ¿Canal electrónico?
          /           \                                      |
        Sí             No                       [Integrar EMAIL-SERVICE
        |              |                         cuando esté implementado]
 [Centro registra      |                                     |
  medio, empresa,      |                         [Envío y eventos durables]
  guía y fecha]        |                                     |
        |              |                         ¿Entrega al solicitante
        +------+-------+                          acreditada por proveedor?
               |                                     /             \
 [Revalidar requisitos de formalización,             Sí              No
  expediente, aprobación y cierre;                   |               |
  no esperar confirmación/entrega]              [Confirmada]  [Pendiente/fallida
               |                                Copias con     según evidencia;
      ¿Requisitos completos?                    seguimiento    alerta por plazo
         /              \                       separado       configurable]
       No                Sí                                          |
       |                 |                              [Reenvío autorizado;
 [Pendiente con   [Resolver política backend:             corrección de correo;
  motivo]          no confundir derivación                conservar historial]
                   con cierre definitivo]
                         |
              [Ejecución de terminación autorizada]
                - Flujo manual: preview cuando corresponda
                - Físico: centro de envío manual o batch
                - Batch: preparación interna confiable,
                  mismas reglas y revalidación bajo bloqueo
                         |
              [Núcleo existente: concurrencia,
               idempotencia, auditoría y cierre]
                         |
                   [Trámite terminado]
                         |
               [Seguimiento físico continúa]
                         |
                  ¿Resultado del envío?
                    /             \
                Entregado        Devuelto
                    |               |
             [Constancia]   [Centro autorizado corrige dirección
                    |        y registra nuevo despacho vinculado;
                    |        conserva documento e historial]
                    |               |
                    +-------+-------+
                            |
 [Constancias físicas/electrónicas posteriores:
  almacenar e incorporar al expediente aplicable,
  sin duplicar documentos ni reabrir el trámite]
```

Las ramas de terminación y seguimiento son independientes después de formalizar; no se unen esperando entrega. La generación/firma puede tardar y la operación debe sobrevivir al cierre del navegador y al reinicio de la API. Devolver un identificador de operación y recuperar etapas sin repetir consecutivo, firma o documentos. Un fallo previo a formalización mantiene la operación pendiente y no habilita un cierre ficticio.

El bloque electrónico describe la integración futura aprobada, no una dependencia que deba implementarse ahora ni un envío ya operativo. Mientras no exista integración, no informar envío, entrega o certificado exitosos. La confirmación válida es entrega acreditada al solicitante, sin exigir apertura; las copias no la bloquean. Se propone alerta inicial de 24 horas desde aceptación, configurable, sin reenvío automático por vencimiento.

Para el circuito delegado físico, empresa/guía/fecha habilitan el cierre junto con los demás requisitos; la entrega posterior no lo bloquea. Centro y batch utilizan el mismo núcleo con autorización explícita y efectos deduplicados. La devolución no borra el despacho anterior, no altera la fecha de formalización y no reabre el trámite. La fecha de respuesta, FECHA_FIN de Workflow y fechas logísticas conservan significados independientes; cerrar Workflow no sustituye la persistencia de formalización ni certifica por sí solo todos los indicadores de tiempo.

## Formalización: límite principal de negocio

### Modelo mixto de configuración — decisión aprobada

El usuario aprobó separar controles obligatorios fijos de valores y fuentes de creación configurables mediante opciones controladas. Se propone un perfil de creación de expediente asociado al tipo de trámite, con sus alternativas de clasificación relacionadas. Este perfil es diseño pendiente de implementación; no se declara una tabla o API existente con ese nombre.

Las decisiones de campos registradas a continuación constituyen la configuración inicial aprobada del perfil. No deben interpretarse como constantes dispersas en código ni como permiso para cambiar sus valores arbitrariamente. En la primera implementación se habilitarán únicamente variaciones con necesidad real y contrato definido, evitando construir un motor genérico de reglas sin alcance concreto.

| Elemento | Tratamiento aprobado |
|---|---|
| Precedencia de expediente propio y, en su ausencia, relacionado | Regla fija. |
| Incorporación obligatoria cuando existe expediente aplicable | Regla fija, independiente de la configuración de creación. |
| Expediente cerrado, permisos, auditoría y prevención de duplicados | Controles obligatorios, no desactivables desde el perfil. |
| Exigir expediente y crearlo si no existe uno aplicable | Configurable por tipo de trámite. |
| Clasificaciones permitidas | Configurables por tipo de trámite; conservar las reglas de selección aprobadas. |
| Nombre, tema, asunto, solicitante y responsable | Fuentes configurables desde un catálogo limitado de opciones conocidas por el backend. Los orígenes aprobados son la configuración inicial. |
| Tipo de expediente, unidad documental, ciclo, fondo y conservación | Configuración del perfil mediante catálogos y predeterminados existentes, siempre sujeta a sus validaciones. El tipo inicial aprobado es electrónico. |
| Fechas extremas | Reglas de origen configurables y controladas; inicialmente fecha de radicación y fecha final null. |
| Folios y retención | Calculados mediante mecanismos del backend; no permitir valores arbitrarios que evadan sus reglas. El detalle del conteo de folios sigue pendiente de contraste. |

No permitir SQL, scripts ni nombres de columnas escritos libremente por el administrador. El backend debe ofrecer fuentes conocidas y validar tipo, tamaño, codificación, permisos y compatibilidad archivística. Una fuente configurable no permite evadir la obligatoriedad de campos del contrato ni alterar un expediente reutilizado.

#### Configuración inicial consolidada

| Campo o grupo | Valor o fuente inicial aprobada |
|---|---|
| `idTipoExpediente` | Electrónico, resuelto mediante catálogo/configuración, sin ID fijo en código. |
| Clasificación | Alternativa permitida para el trámite: organigrama, área, instrumento, serie y subserie cuando aplique. |
| `idTipoUnidadDocumental` | Predeterminado del modelo de creación existente. |
| `idCiclo` | Predeterminado compatible con el instrumento seleccionado. |
| `idFondo` | Predeterminado existente; null cuando no haya uno. |
| `idUnidadConservacion` | Null si no se requiere; predeterminado válido o selección si se requiere. |
| `nombreExpediente` | Número del radicado actual que origina la creación. |
| `aliasExpediente` | Null. |
| `temaExpediente` | Descripción del tipo de trámite. |
| `asuntoExpediente` | Asunto del radicado. |
| `observacionExpediente` | Null. |
| Solicitante | Nombre e identificación del mismo solicitante/peticionario del radicado. |
| Responsable | Nombre e identificación del responsable de la gestión al crear. |
| `fechaExtremaInicial` | Fecha de radicación de la solicitud. |
| `fechaExtremaFinal` | Null al crear. |
| `numeroFolios` | 0 al crear. |

Las asignaciones null de alias y observación forman parte del perfil inicial; esta aprobación no define fuentes alternativas para esos campos. Cualquier variación habilitada debe estar expresamente descrita y validada, no inferida por el implementador.

#### Versionado y reintentos

Cada operación debe conservar la versión del perfil utilizada y los valores resueltos necesarios para su ejecución y auditoría. Un cambio posterior de configuración no debe alterar silenciosamente un reintento ni modificar expedientes existentes. Los valores personales se conservarán solo en persistencia autorizada y no se expondrán en logs o diagnósticos.

La fijación del perfil no sustituye la revalidación de permisos, estado del expediente, catálogos y concurrencia. Si una condición vigente impide ejecutar una operación preparada, informar el conflicto y aplicar la recuperación definida; no cambiar silenciosamente de perfil, clasificación o expediente. El momento exacto de fijación, la persistencia y la reanudación de operaciones pendientes de selección se deben especificar en el diseño técnico.

### Consolidación funcional: expediente por tipo de trámite

Las siguientes reglas fueron confirmadas por el usuario durante la exploración. Son requisitos para Gestión Respuesta; no se declaran ya implementados. Debe adicionarse una configuración nueva por tipo de trámite, sin reinterpretar automáticamente las opciones legacy como si fueran esa nueva regla.

La configuración expresa que el trámite exige expediente y debe crearlo automáticamente cuando no haya uno aplicable. Si está desactivada y no existe expediente aplicable, se permite continuar sin expediente. El nombre de campo, almacenamiento y contrato de administración están pendientes de diseño.

| Prioridad | Condición | Comportamiento confirmado |
|---|---|---|
| 1 | El radicado actual tiene expediente asignado, incluido el asignado al radicar. | Incorporar los documentos a ese expediente. Prevalece aunque el antecedente tenga otro distinto. |
| 2 | El radicado actual no tiene expediente propio, pero el relacionado o antecedente sí. | Incorporar los documentos al expediente de ese radicado relacionado. |
| 3 | No se encuentra expediente propio ni aplicable por relación y la configuración del trámite está activa. | Crear un expediente e incorporar todos los documentos. |
| 4 | No existe expediente aplicable y la configuración está desactivada. | Permitir continuar sin expediente; no exigir selección ni creación. |

La incorporación a un expediente existente es obligatoria, aunque la configuración esté desactivada. Esta configuración no es un interruptor para omitir la incorporación documental: controla la exigencia de expediente cuando todavía no existe uno aplicable.

**Decisión adicional aprobada por el usuario:** si el radicado actual no tiene expediente propio y existen varios radicados relacionados con expedientes distintos, el backend debe detectar la ambigüedad y solicitar que un usuario autorizado seleccione uno de esos expedientes. La elección debe quedar auditada. No se selecciona automáticamente el primero ni se crea uno nuevo para evitar la ambigüedad. La resolución queda pendiente hasta esa selección; se conserva la precedencia del expediente propio cuando exista. Los detalles del permiso, contrato de selección y auditoría quedan pendientes de diseño técnico.

El alcance confirmado es **todos los documentos**: solicitud inicial, anexos de entrada, documentos producidos, respuesta definitiva y constancias de envío. Los documentos que se generen posteriormente deben incorporarse al mismo expediente resuelto. No se debe crear un expediente por cada respuesta, regeneración, reintento o constancia. La política de versiones, documentos sustituidos y posibles borradores técnicos requiere detalle posterior; no se presupone que cada autosave sea un documento archivístico distinto.

La precedencia del expediente propio no autoriza mover documentos ya incorporados a otro expediente ni fusionar expedientes. Tales operaciones no forman parte de la regla confirmada.

**Expediente cerrado — decisión aprobada por el usuario:** si el expediente que corresponde está cerrado, bloquear la incorporación y conservar la operación pendiente hasta su reapertura mediante el procedimiento autorizado. No incorporar documentos al expediente cerrado, crear otro automáticamente ni reabrirlo de forma implícita desde la formalización. Esta regla también aplica a documentos posteriores, como constancias de envío. Los permisos y el mecanismo concreto de reapertura deben contrastarse con lo implementado; la aprobación de esta regla no declara que exista una API de reapertura ni autoriza cambios de estado sin ese procedimiento.

### Evidencia: vínculo del modo de radicación relacionada

Precisión del usuario: el radicado relacionado es el seleccionado explícitamente mediante el modo de radicación relacionada, por ejemplo al registrar un radicado como respuesta de otro. No se refiere a inferir antecedentes por contenido ni a recorrer recursivamente una cadena histórica. Las menciones a «antecedente» en este documento deben entenderse restringidas a esa relación directa.

Inspección estática del repositorio `D:\imagenesda\DocuachiNet\DocuArchiNet`, realizada el 2026-10-23:

| Paso | Evidencia de código legacy |
|---|---|
| Entrada de interfaz | `radicador/WebFormRadicacionEntrante.aspx:224` muestra «RADICAR COMO RELACIONADO»; utiliza `CheckBox_relacionado_radicado` y la lista `Dropdowlis_sel_val_radciacion`. |
| Asignación de selección | `radicador/WebFormRadicacionEntrante.aspx.vb:728`, `Button_Asignar_radicado_relacionado_Click`, llama a `ClassRadicador.Asigna_valores_seleccionados_gridview_vieestate`. |
| Construcción de lista | `radicador/ClassRadicador.vb:16970`: lee `Hidden_selecion_radicado`, separa sus valores, evita textos duplicados, permite reemplazar/agregar y activa el checkbox de relacionado. Puede incluir varios radicados. |
| Validación del modo | `ClassRadicador.vb:1319`: si se marca relacionado, exige elementos seleccionados. En `:1553` asigna `tipo_radicado_plnatilla=3` Enuevo=1, anexo=2). |
| Persistencia entrante | `ClassRadicador.vb:1696`, dentro de `Registra_Radicacion_entrante`: para el modo 3 inserta una fila por radicado seleccionado en `ra_entr_relacion_radicados`. |
| Otros recorridos | `ClassRadicador.vb:2860` en radicación entrante interna y `:5684` en saliente contienen el mismo esquema de inserción de relaciones. |

La dirección se demuestra por los valores insertados, no por la interpretación intuitiva de PADRE/HIJO:

| Columna legacy | Valor asignado en la inserción inspeccionada |
|---|---|
| `ID_PLANTILLA_RADICACION_PADRE` | Plantilla del radicado nuevo. |
| `ID_RADICADO_PLANTILLA_PADRE` | ID del registro recién insertado en su plantilla. |
| `ID_RADICADO_GENERAL_PADRE` | Consecutivo del radicado nuevo/actual. |
| `ID_PLANTILLA_RADICACION_HIJO` | El código revisado repite `Codigo_Plantilla` del nuevo; no acredita la plantilla real del relacionado. |
| `ID_RADICADO_PLANTILLA_HIJO` | El código revisado escribe 0. No es una referencia interna fiable en esos registros legacy. |
| `ID_RADICADO_GENERAL_HIJO` | Texto del consecutivo seleccionado en la lista de radicados relacionados. |

```text
Radicado B se registra mediante «RADICAR COMO RELACIONADO» con A
    → ra_entr_relacion_radicados
        ID_RADICADO_GENERAL_PADRE = B Enuevo)
        ID_RADICADO_GENERAL_HIJO  = A Eseleccionado)

Resolver expediente para B:
    expediente propio de B
      → si no existe: relaciones directas donde PADRE = B
      → resolver cada radicado HIJO seleccionado
      → consultar sus expedientes
      → aplicar unicidad o selección autorizada entre expedientes distintos
```

Para resolver el radicado relacionado existe `radicador/Class_ra_registro_general_radicacion.vb:2`, `SolicitaNombrePlantillaRadicado`, que consulta `ra_registro_general_radicacion.Nombre_plantilla_radicado` por `Consecutivo_Rad` E`:23`). La lectura de la plantilla en `radicador/Class_plantillas_radicacion.vb:286` incluye `Expediente` e `id_Expediente` y filtra por consecutivo. Estos puntos sustentan la resolución del expediente mediante la plantilla real; no autorizan confiar en el ID hijo 0 ni en la plantilla hija repetida por el INSERT legacy.

`CITARADICADO` aparece también en la plantilla, pero no es el soporte de la lista multirradicado del modo relacionado: ese recorrido escribe la tabla de relaciones. Tampoco debe confundirse con `RADICADO_RESPUESTA` de la gestión de una respuesta. La relación directa por sí sola no demuestra una categoría semántica de respuesta frente a otras clases de relación: el INSERT inspeccionado no registra ese discriminador.

Contraste puntual moderno: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs:439`, método `ExecuteQ04InsertRelacionesAsync`, ya recorre `request.radicadoRelacionados` e inserta en la misma tabla. Conserva nuevo/actual como padre y relacionado como hijo; acepta variantes de columnas como `consecutivo_padre`/`ID_RADICADO_GENERAL_PADRE` y `consecutivo_relacionado`/`ID_RADICADO_GENERAL_HIJO`. Los IDs de plantilla y registro hijo proceden del request cuando son positivos. La integración debe contrastar el esquema efectivo y la validación del request, sin duplicar la persistencia de relaciones.

Alcance de la evidencia: se inspeccionó código de selección, escritura y consultas de resolución; no se ejecutó una radicación ni se comprobó una relación concreta del radicado de referencia en base de datos para este apartado. No se afirma que ya exista en el backend la resolución completa del expediente por esta relación. Debe reutilizarse el vínculo persistido, respetar empresa/autorización, rechazar inconsistencias y deduplicar por expediente antes de aplicar la regla de ambigüedad. No incorporar relaciones inversas ni transitivas automáticamente.

### Clasificaciones permitidas por tipo de trámite — decisión aprobada

Un tipo de trámite puede relacionarse con varias clasificaciones archivísticas permitidas. No se exige una clasificación única por trámite ni crear tipos de trámite artificiales para representar cada alternativa.

Cada alternativa contiene una combinación válida de `idOrganigrama`, `idArea`, `idInstrumento`, `idSerie` e `idSubSerie` cuando aplique. Esta configuración debe reutilizar catálogos y validaciones existentes, sin duplicar una clasificación paralela. El contrato actual de creación permite subserie nula; cuando se informa, debe pertenecer a la serie y al instrumento y cumplir sus validaciones.

| Situación | Regla aprobada |
|---|---|
| Existe expediente aplicable, propio o resuelto por relación. | Utilizarlo y conservar su clasificación. No reclasificarlo por las alternativas del trámite. |
| Debe crearse expediente y existe una sola clasificación configurada. | Utilizarla automáticamente, respetando las validaciones de creación. |
| Debe crearse expediente y existen varias clasificaciones configuradas. | El usuario autorizado selecciona la correspondiente entre las permitidas y la elección queda auditada. No escoger automáticamente la primera. |

```text
Tipo de trámite
    ├── Clasificación permitida A
    ├── Clasificación permitida B
    └── Clasificación permitida C
                 |
       Solo si debe crearse expediente
                 |
         ¿Cuántas alternativas?
           /              \
         Una             Varias
          |                 |
    Automática       Selección autorizada
                     con auditoría
```

La selección de clasificación para crear y la selección de un expediente existente entre varios relacionados son decisiones diferentes. La segunda conserva su precedencia: no crear uno nuevo para evitar resolver la ambigüedad entre expedientes existentes.

Como controles técnicos, validar las combinaciones al configurar y nuevamente al crear, incluidos el alcance autorizado y la vigencia/estado de sus referencias. Una alternativa inválida no debe sustituirse silenciosamente por otra. Si la creación es obligatoria y no hay ninguna clasificación configurada, reportar la configuración faltante y no inventar valores. Los detalles del permiso, persistencia, versión de configuración y contrato de selección siguen pendientes de diseño; las reglas funcionales anteriores ya están aprobadas.

Las decisiones de campos de las secciones siguientes detallan el perfil inicial del modelo mixto aprobado; sus validaciones obligatorias permanecen aplicables aunque se habiliten otras opciones controladas.

### Tipo de expediente y unidad documental — decisiones aprobadas

Los expedientes nuevos creados desde Gestión Respuesta serán de tipo electrónico, según lo indicado por el usuario. Resolver ese tipo mediante el catálogo/configuración existente, sin fijar un identificador numérico en el código. No cambiar el tipo de un expediente existente que corresponda reutilizar.

Para `idTipoUnidadDocumental`, el usuario aprobó utilizar el predeterminado del modelo de creación existente E`defaults.idTipoUnidadDocumental`). Reutilizar la política backend de `ExpedienteCreateModelService`; no exigir su selección manual en cada creación ni añadir una selección obligatoria por alternativa de clasificación.

En el código inspeccionado, el predeterminado se obtiene ordenando los elementos del catálogo por `IdTipoUnidadDocumental` y tomando el primero. Esta descripción documenta la implementación actual: no autoriza fijar ese ID en Gestión Respuesta ni duplicar su algoritmo. El consumidor debe utilizar el valor resuelto por el mecanismo existente y mantener la validación del caso de uso de creación.

`idTipoUnidadDocumental` sigue siendo obligatorio en el contrato, también para expediente electrónico. Si el predeterminado no está disponible o resulta inválido, reportar la configuración faltante o inválida y no inventar un valor. Esta condición de fallo es un control técnico para preservar el contrato existente.

Esta decisión no afecta a `idUnidadConservacion`: es otro dato y su obligatoriedad depende de `REQUIERE_UNIDAD_CONSERVACION` en el tipo de expediente. Los datos aún no definidos se revisarán por separado. El ciclo de archivo, el fondo documental, la unidad de conservación, el nombre, las personas relacionadas y las fechas se rigen por las decisiones siguientes.

### Ciclo de archivo — decisión aprobada

Para crear el expediente, utilizar el ciclo predeterminado del mecanismo existente, siempre que sea compatible con el tipo de instrumento archivístico de la clasificación seleccionada. `idCiclo` es obligatorio en la API actual. No fijar un ciclo universal ni reutilizar sin validación el default obtenido para un instrumento distinto.

Reutilizar la política backend de resolución de ciclos compatibles. Si cambia la clasificación o su instrumento antes de crear, resolver y validar el ciclo correspondiente. Si no se puede obtener un predeterminado compatible, informar la configuración faltante o inválida; no inventar un identificador ni omitir el dato requerido. Al reutilizar un expediente existente, conservar su ciclo.

### Fondo documental — decisión aprobada

Para crear el expediente, utilizar `defaults.idFondo` del modelo de creación existente. Si no hay un predeterminado, enviar `idFondo=null`, dado que el contrato actual permite omitirlo. No elegir un fondo arbitrariamente ni fijar su identificador en el código.

Si se informa un fondo, mantener la validación backend de existencia y estado activo. Un error consultando el modelo o un predeterminado inválido no equivale a ausencia de default: informar el error y no sustituirlo silenciosamente por null. Al reutilizar un expediente existente, conservar su fondo.

### Unidad de conservación — decisión aprobada

Para crear el expediente, resolver `idUnidadConservacion` conforme al atributo `REQUIERE_UNIDAD_CONSERVACION` del tipo de expediente, expuesto como `requiereUnidadConservacion` en el catálogo. No asumir que el tipo electrónico exime automáticamente del requisito. Este campo es distinto de `idTipoUnidadDocumental`.

| Condición | Regla aprobada |
|---|---|
| El tipo de expediente no requiere unidad de conservación. | Enviar `idUnidadConservacion=null`. |
| La requiere y hay un predeterminado válido. | Utilizar el predeterminado del modelo de creación existente. |
| La requiere y no hay un predeterminado válido. | Solicitar selección de una opción válida antes de crear; no omitir el requisito ni inventar un identificador. |

Mantener la validación backend de la opción seleccionada y su habilitación para expediente. Revalidar el requisito y la selección al crear. Un error consultando la configuración no equivale a que la unidad no sea obligatoria. Al reutilizar un expediente existente, conservar su unidad de conservación; estas reglas de creación no autorizan modificarla.

### Nombre del expediente — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta, informar `nombreExpediente` con el número del radicado actual que origina la creación. Conservarlo como texto, sin conversión numérica que elimine ceros iniciales, y respetar el máximo de 70 caracteres del contrato existente. No sustituirlo por el asunto ni por el radicado saliente de la respuesta; no utilizar la generación automática por omisión para este flujo.

Resolver el radicado desde el contexto validado del backend. Si falta o no cumple el contrato, informar el problema sin truncarlo ni inventar otro nombre. Al reutilizar un expediente propio o relacionado, conservar su nombre; no renombrarlo con el radicado actual. Esta decisión solo define `nombreExpediente`: alias y asunto se rigen por las decisiones siguientes; los demás datos descriptivos siguen pendientes. El nombre por sí solo no sustituye la asociación persistida ni la idempotencia de creación.

### Alias del expediente — decisión aprobada

Para los expedientes nuevos creados automáticamente desde Gestión Respuesta, enviar `aliasExpediente=null`. El campo es opcional y el contrato actual admite hasta 120 caracteres cuando se informa; en este flujo no se derivará del asunto ni se duplicará el número del radicado como alias.

Al reutilizar un expediente existente, conservar su alias, sin borrarlo ni modificarlo. La decisión de enviar null aplica únicamente a la creación de un expediente nuevo.

### Asunto del expediente y tamaños de campos — decisión aprobada

Para crear un expediente nuevo, tomar `asuntoExpediente` del asunto del radicado actual que origina la creación, no del texto de la respuesta. Al reutilizar un expediente existente, conservar su asunto. El usuario exigió considerar los tamaños de campos para evitar errores de registro.

Comprobación de solo lectura realizada el 2026-10-23 mediante `information_schema.columns`, en la base `docuarchi` configurada para E2E:

| Origen/destino | Tipo observado | Tamaño y codificación |
|---|---|---|
| `rad_gestion.Asunto` | `varcharE240)`, nullable | 240 caracteres / 240 bytes, `latin1`. |
| `expediente_archivo.ASUNTO_EXPEDIENTE` | `longtext`, nullable | Capacidad declarada de 4.294.967.295 bytes, `latin1`; no es una recomendación de tamaño de payload. |

Para esta plantilla y base, el asunto almacenado cabe en la columna de destino sin recorte por longitud. No generalizar este resultado a otras tablas dinámicas o despliegues sin comprobar su esquema. El DTO de creación y `ValidateRequest` inspeccionados no declaran un límite específico para `AsuntoExpediente`; no se afirma que exista ya una validación integral de tamaño para ese campo.

Para la implementación, contrastar cada correspondencia de datos con el DTO, las validaciones y la columna real de destino, incluyendo longitud, nulabilidad y codificación. Validar antes de persistir y reportar un error funcional identificable si un valor no cabe o no puede representarse; no delegar la detección al error SQL ni truncar silenciosamente. No se ha autorizado resumir o recortar el asunto ni los demás campos. Revisar los tamaños en todos los datos de creación que se resuelvan desde el radicado, sin extender esta tarea a una migración general de APIs.

### Tema del expediente — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta, tomar `temaExpediente` de la descripción del tipo de trámite del radicado que origina la creación. Mantener su independencia de `asuntoExpediente`, que recibe el asunto específico del radicado, y de `nombreExpediente`, que recibe su número.

Resolver la descripción en backend a partir del tipo de trámite validado del radicado; no aceptar una etiqueta arbitraria del cliente como fuente autoritativa. Antes de implementar, confirmar la correspondencia exacta de origen y destino y sus tamaños, nulabilidad y codificación, conforme a la regla aprobada para todos los campos. No truncar silenciosamente. El contrato actual permite tema nulo; falta definir el tratamiento funcional de una descripción de trámite ausente, sin inventar contenido ni confundir ausencia con consulta fallida.

Al reutilizar un expediente existente, conservar su tema. Esta decisión aplica únicamente a la creación nueva y no autoriza actualizar la descripción de expedientes existentes.

### Observación del expediente — decisión aprobada

Para expedientes nuevos creados automáticamente desde Gestión Respuesta, enviar `observacionExpediente=null`, conforme al carácter opcional del campo en el contrato actual. No trasladar notas internas del radicado ni repetir el asunto como observación. La trazabilidad de la creación debe registrarse en la auditoría prevista para la operación, sin utilizar este campo como sustituto.

Al reutilizar un expediente existente, conservar su observación, sin borrarla ni modificarla. La decisión de enviar null aplica únicamente a la creación nueva.

### Solicitante del expediente — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta, tomar `nombreSolicitante` e `identificacionSolicitante` del solicitante o peticionario del radicado que origina la creación. Resolver ambos datos de la misma persona; no mezclar el nombre de un registro con la identificación de otro ni sustituir al solicitante por el usuario que ejecuta la gestión.

Antes de implementar, confirmar los campos y relaciones exactos de origen para cada plantilla aplicable. Esta aprobación define la fuente funcional, no un mapeo técnico todavía no verificado. Mantener la identificación como texto y validar tamaños y codificación de origen, contrato y destino antes de persistir. El contrato actual limita `identificacionSolicitante` a 60 caracteres; no recortar la identificación ni truncar silenciosamente el nombre. El límite efectivo del nombre debe comprobarse contra el destino, sin inventar un tamaño.

Al reutilizar un expediente existente, conservar sus datos de solicitante. Decisión aprobada para la creación: si falta el nombre o la identificación del solicitante en el origen, enviar null en el campo faltante y conservar los valores disponibles de la misma persona; si ambos faltan, enviar ambos en null. No exigir completarlos ni inventar datos. La resolución de una identidad ambigua sigue pendiente y no se equipara a ausencia comprobada.

### Responsable del expediente — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta, tomar `nombreResponsable` e `identificacionResponsable` del responsable de la gestión del radicado al momento de crear el expediente. No sustituirlo automáticamente por el usuario que presiona el botón o ejecuta la operación; este último conserva su papel de actor en la auditoría.

Resolver ambos datos de la misma persona y verificar en backend el mapeo y la relación efectiva con el radicado. La aprobación define la fuente funcional; no certifica todavía un mapeo concreto de columnas. No confundir la identificación personal con un ID interno de usuario o tarea. Respetar los límites del contrato: 255 caracteres para `nombreResponsable` y 120 para `identificacionResponsable`, además de comprobar tamaño y codificación del destino. No truncar silenciosamente.

Al reutilizar un expediente existente, conservar su responsable. Esta decisión no autoriza reasignar expedientes existentes ni cambiar automáticamente su responsable ante una reasignación posterior del radicado. Decisión aprobada para la creación: enviar null en cada dato faltante de nombre o identificación del responsable, conservando los valores disponibles de la misma persona; si ambos faltan, enviar ambos en null. No exigir completarlos ni sustituirlos por datos del actor. Queda pendiente diseñar la resolución de ambigüedad y la comprobación de concurrencia si el responsable cambia durante la preparación.

La regla de null para datos personales faltantes no autoriza convertir fallos de consulta, problemas de permisos o valores inválidos en ausencia de información. Mantener las validaciones de tamaños, codificación y coherencia de identidad para los valores informados. No modifica las precondiciones de autorización o responsabilidad del trámite: solo define los campos descriptivos del expediente nuevo.

### Fechas extremas del expediente — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta:

| Campo | Valor aprobado |
|---|---|
| `fechaExtremaInicial` | Fecha de radicación de la solicitud que origina el expediente. |
| `fechaExtremaFinal` | `null` inicialmente, porque el expediente puede seguir recibiendo documentos. |

Resolver la fecha inicial desde el radicado actual validado que origina la creación, no desde la fecha de generación de la respuesta, la ejecución del proceso ni un valor predeterminado del formulario. Confirmar el campo de origen de la plantilla y preservar su fecha de calendario conforme al tratamiento temporal existente, evitando desplazarla por conversiones de zona horaria. Si la fecha requerida está ausente o es inválida, informar el problema sin sustituirla por la fecha actual.

La fecha inicial es obligatoria en el contrato existente y participa en el cálculo de retención del backend. Reutilizar ese cálculo y sus validaciones; la aprobación de estas fechas no autoriza calcular retención en React ni asignar fechas de retención manualmente.

Al reutilizar un expediente existente, conservar sus fechas extremas. Esta decisión fija únicamente los valores iniciales al crear: no define todavía cómo se actualizará la fecha extrema final durante el ciclo de vida del expediente ni autoriza fijarla automáticamente al formalizar una respuesta o terminar una tarea.

### Número de folios inicial — decisión aprobada

Para un expediente nuevo creado desde Gestión Respuesta, enviar explícitamente `numeroFolios=0`, según lo confirmado por el usuario. No copiar el número de folios del radicado como valor inicial ni precargar un total que pueda contabilizarse nuevamente al incorporar documentos.

La incorporación documental debe reutilizar los mecanismos existentes para actualizar los contadores que correspondan. Sigue pendiente contrastar la semántica de cada contador y su actualización; no equiparar automáticamente folios, páginas digitalizadas y documentos electrónicos. Verificar idempotencia para evitar doble contabilización en reintentos. Al reutilizar un expediente existente, conservar sus contadores, sin reiniciarlos a cero.

### Constancias de envío posteriores — decisión aprobada

Cuando las constancias de envío estén disponibles, incorporarlas automáticamente en segundo plano al mismo expediente resuelto para la operación, aunque la respuesta ya esté formalizada o la tarea haya terminado. La incorporación no debe reabrir la tarea ni duplicar documentos, índices o contadores ante reintentos o recepción repetida de la misma constancia.

Si el expediente está cerrado, conservar la incorporación pendiente hasta su reapertura mediante el procedimiento autorizado, conforme a la regla ya aprobada. No reabrirlo automáticamente ni crear un expediente alternativo para incorporar la constancia.

La implementación debe registrar trabajo durable, correlacionar constancia, envío, respuesta y expediente, y permitir recuperación y consulta del estado. Revalidar identidad, autorización y estado del expediente al ejecutar. El mecanismo de recepción de constancias, la identidad idempotente y el trabajador concreto quedan pendientes de contraste con las capacidades existentes; no se declara implementado este procesamiento.

Esta decisión aplica cuando la operación tiene expediente resuelto. No modifica la regla que permite continuar sin expediente cuando no hay uno aplicable y la configuración del trámite no lo exige; la llegada de una constancia no activa por sí sola una creación nueva. Para el cierre y seguimiento del correo aplica la decisión posterior «Terminación independiente de la confirmación del correo».

### Distinciones técnicas y reutilización

Crear expediente, asociarlo al trámite e incorporar documentos son operaciones distintas. La API existente `POST /api/gestion-expedientes`, mediante `CrearExpedienteUseCase`, cubre la creación con validaciones de permisos, alcance, clasificación, retención y referencias, además de inicialización del XML. No demuestra por sí sola asociación automática al radicado ni incorporación de todos sus documentos.

La coordinación backend debe reutilizar ese caso de uso y los mecanismos de almacenamiento existentes, preservando autorización. La persistencia de operación debe conservar el expediente resuelto y permitir recuperar el mismo resultado ante reintentos, evitando creación duplicada y doble contabilización de documentos o folios.

El pipeline de almacenamiento contiene actualización de folios, registro de índice en `ra_cert_indice_expediente` y actualización de XML. La inserción del índice depende de condiciones concretas, entre ellas registro de producción documental, `AplicaUnidadConservacion` y expediente resuelto. Pasar solamente `IdExpediente` no prueba una incorporación completa. La vinculación de documentos previamente almacenados requiere completar su contraste sin suponer que deben cargarse nuevamente.

La actualización del XML puede devolver `POST_COMMIT_INCONSISTENCY` después de persistir datos. Se recomienda registrar esa inconsistencia como trabajo pendiente de recuperación y verificar el estado documental antes de declarar incorporación completa. La condición exacta que bloqueará formalización o cierre debe diseñarse explícitamente; no basta comprobar que existe un identificador de expediente.

Fuentes adicionales inspeccionadas:

- `MiApp.Models/Models/Radicacion/TipoTramite/TipoDocEntrante.cs`: conserva referencia de autorregistro y opciones de copia/vinculación legacy.
- `MiApp.Services/Service/Radicacion/Tramite/SolicitaEstructuraTipoDocEntranteService.cs`: consulta el modelo del trámite; no constituye ejecución del autorregistro.
- `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`: endpoint de creación existente.
- `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs`: caso de uso de creación.
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`: condiciones e inserción del índice electrónico.
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Physical/StoragePhysicalPhaseExecutor.cs`: actualización física/XML y resultado de inconsistencia posterior al commit.
- Legado `Gestion/ClassGaExpediente.vb`: `AutoRegistraExpedienteTramite` y funciones de vinculación; existen llamadas desde `webservice/WebServiceGaExpediente.asmx.vb`. El autorregistro sí existe en el legado y había quedado insuficientemente desarrollado en el mapa inicial.

En la consulta de solo lectura del tipo de trámite `1`, correspondiente al radicado `2600466700078`, `ra_auto_registro_expediente_id_auto_registro` estaba en NULL y los campos `wf_copia_doc_expediente_actualiza_exped_gabinete`, `wf_auto_vincula_doc_expediente_actualiza_exped_gabinete` y `wf_copia_doc_expediente_produc_actualiza_exped_gabinete` tenían valor 0. Es evidencia de esas opciones legacy en ese caso; no representa el valor de la nueva configuración, todavía pendiente de implementación.

### Controles recomendados y decisiones todavía abiertas

Recomendación arquitectónica: distinguir ausencia comprobada de expediente de un error de consulta. Un fallo, una referencia inválida, un expediente cerrado o una relación ambigua no deben convertirse silenciosamente en permiso para continuar sin expediente ni para crear otro. Para ambigüedad y expediente cerrado ya están aprobadas las reglas anteriores. La acción correctiva para los demás casos debe definirse y exponerse de forma explícita.

Pendientes específicos, sin reabrir las reglas confirmadas:

1. Integrar la relación directa del modo de radicación relacionada, documentada en el apartado de evidencia, contrastando esquema efectivo y consumidores modernos. No recorrer cadenas de antecedentes ni relaciones inversas por inferencia. Para varios expedientes relacionados distintos ya está aprobada la selección por usuario autorizado con auditoría; falta diseñar el permiso, contrato y revalidación de la selección.
2. Diseñar administración y contrato de la nueva configuración por tipo de trámite, valores iniciales y aplicación a trámites en curso.
3. Implementar el diseño de la relación tipo de trámite–clasificaciones permitidas y su selección conforme a las reglas aprobadas. El tipo de expediente nuevo será electrónico, el tipo de unidad documental se tomará del predeterminado existente y el ciclo del predeterminado compatible con el instrumento seleccionado. El fondo usará el predeterminado existente o null cuando no haya uno. La unidad de conservación será null si no es requerida; si es requerida, usar el predeterminado válido o solicitar selección antes de crear. El nombre será el número del radicado actual que origina la creación. El responsable será el de la gestión del radicado al crear. La fecha extrema inicial será la fecha de radicación de la solicitud y la final será null al crear. Resolver por separado los datos aún pendientes; no inventar defaults ni omitir controles existentes.
4. Determinar la identidad idempotente, asociación persistida y protección ante cambios concurrentes del expediente o relación.
5. Completar la operación de incorporación de documentos existentes, tratamiento de versiones y comprobación de duplicados, folios e índice.
6. Implementar la incorporación automática en segundo plano de constancias cuando estén disponibles, sin duplicados ni reapertura de tarea, conforme a la decisión aprobada. Diseñar recepción, correlación, persistencia durable y recuperación pendiente de reapertura autorizada si el expediente se cierra; falta contrastar procedimiento, permisos y mecanismo de reanudación. Definir aparte el tratamiento de otros cambios de estado.
7. Precisar cuándo una inconsistencia de incorporación bloquea formalización o cierre y cómo se recupera sin repetir creación o envío.

### Responsabilidades del servicio de formalización

Se propone un servicio de aplicación, por ejemplo `FormalizarRespuestaService`. El nombre es una propuesta, no una clase cuya implementación haya sido comprobada.

| Responsabilidad | Regla recomendada |
|---|---|
| Identidad | Resolver empresa y usuario desde autenticación y verificar relación respuesta–radicado–tarea. |
| Concurrencia | Formalizar exactamente la versión revisada por el usuario. Si cambió, rechazar y solicitar revisión. |
| Aprobación | Cuando sea obligatoria, verificar aprobación válida para esa versión documental. |
| Documento | Vincular una versión definitiva identificable, con hash y referencias de almacenamiento. |
| Idempotencia | La misma solicitud recupera la misma operación; no genera otro consecutivo ni otro despacho. Una clave reutilizada con otra solicitud debe producir un conflicto explícito. |
| Auditoría | Registrar actor, operación, versión y resultados de cada etapa. |
| Recuperación | Retomar la etapa pendiente sin repetir etapas ya finalizadas. |

No basta con crear una fachada que llame secuencialmente a servicios existentes. Deben persistirse el avance y las reglas de recuperación ante interrupciones entre llamadas. Las tablas o entidades concretas para esta coordinación quedan pendientes de diseño y de contraste con la infraestructura existente; este documento no declara creadas tablas nuevas.

Para el radicado `2600466700078`, la exploración anterior encontró la respuesta `734` sin vínculo persistido de tarea/ruta, aunque existe la tarea `1069`. Esa asociación debe resolverse explícitamente antes de formalizar; no se recomienda depender del GET que puede reparar el vínculo. La causa de la ausencia y el funcionamiento efectivo de esa recuperación siguen pendientes de comprobación.

## Documento definitivo y firma

### Evaluación pendiente del conversor HTML a PDF/A — 2026-10-24

Se incorpora como tarea explícita del [05-BE]E../Implementacion/BackEnd/05-BE-documento-definitivo-firma.md), no como elección definitiva ni implementación existente. Primera candidata: iText Core + pdfHTML con licencia comercial. MiApp.Services.csproj referencia itext 9.6.0 y su adaptador criptográfico; no se ha acreditado la licencia comercial ni la integración de pdfHTML. La existencia de paquetes no acredita autorización de uso o conversión del HTML de respuesta.

Antes de elegir: inventariar licencia y despliegue, probar plantilla/HTML editado con grafo y recursos controlados, fijar perfil PDF/A según política documental y validar independientemente Ecandidato: veraPDF). Incluir respuestas largas, tablas, imágenes, tildes, fuentes, encabezados/pies y paginación, sin pérdida de contenido. Validación de conformidad e inspección visual son complementarias. Registrar versiones, plataforma, reportes/hashes, rendimiento y limitaciones.

La conversión debe ejecutarse en trabajador con límites de recursos y recuperación durable; impedir URLs arbitrarias, acceso libre a archivos, servicios internos y ejecución innecesaria de scripts. No enviar documentos o grafos reales a servicios públicos de conversión. Generar y validar PDF/A antes de la firma digital propia y volver a validar el resultado firmado sin modificarlo; no sustituir ese firmador por el SDK elegido.

Si iText/pdfHTML no supera la prueba/licenciamiento, evaluar Syncfusion HTML Converter EBlink) + PDF con las mismas condiciones. LibreOffice ya disponible es reutilizable para Office, pero no está aprobado para el HTML del editor y su fallback de reconstrucción desde texto no demuestra preservación de formato/grafo. No seleccionar herramientas ni comprometer compras desde esta exploración. La decisión final debe quedar respaldada por evidencia en 05-BE y no bloquea la preparación 06A/11A.

Referencias oficiales: [iText PDF/A]Ehttps://kb.itextpdf.com/itext/improved-html-to-pdf-a), [licencia iText]Ehttps://itextpdf.com/how-buy/AGPLv3-license), [Syncfusion Blink]Ehttps://help.syncfusion.com/document-processing/pdf/conversions/html-to-pdf/net/blink), [conformidad PDF/A Syncfusion]Ehttps://help.syncfusion.com/document-processing/pdf/pdf-library/net/working-with-pdf-conformance), [perfiles veraPDF]Ehttps://github.com/verapdf/verapdf-validation-profiles). Revalidar versiones y condiciones al implementar; no se ejecutó aquí una conversión de aceptación.

### Grafo visible y certificación digital

Decisión explícita 2026-10-24: incorporar obligatoriamente la firma visible o grafo del firmante seleccionado y autorizado, con su nombre y cargo, antes de convertir a PDF. No confundir esta obligación con la certificación digital condicionada por política. La plantilla HTML 1/v1 consultada en Development contiene datos del responsable, pero no imagen/marcador de firma; sus tokens se sustituyen al generar el contenido inicial. Se exige bloque de firma persistente, adaptación controlada de borradores existentes sin pérdida de ediciones y resolución del grafo del firmante aunque sea distinto del actor. Grafo ausente/inválido o ubicación no resuelta impiden completar el definitivo, sin sustitución por firma genérica. Tarea y pruebas explícitas en [05-BE]E../Implementacion/BackEnd/05-BE-documento-definitivo-firma.md); no cambia el alcance de preparación inicial 06A/11A.

```text
Borrador/versionado
   → composición final con radicado y grafo/nombre/cargo del firmante autorizado
   → conversión
   → certificación digital, cuando aplique
   → verificación
   → almacenamiento del resultado definitivo
```

Después de firmar no debe ejecutarse una transformación que altere los bytes firmados. El backend debe conservar la relación entre versión del borrador y plantilla, radicado saliente, identidad y autorización del firmante, documento definitivo y su hash, ubicación lógica y evidencia de firma.

Si cambia el contenido aprobado, la aprobación debe reevaluarse conforme a la regla definida. Seleccionar una imagen de firma o localizar un registro de certificado no demuestra que el archivo tenga firma criptográfica.

Se identificó posteriormente una integración legacy con una API de firma, descrita a continuación. Debe evaluarse su reutilización antes de seleccionar otro ejecutor. Su presencia no acredita que la formalización de respuesta ya la invoque ni demuestra el resultado criptográfico del servicio desplegado.

### Firma digital por tipo de trámite — decisión aprobada

Aplicar en backend la siguiente regla para `tipo_doc_entrante.util_firma_digital_protocolo_respuesta`, resolviendo el tipo de trámite desde el radicado validado:

| Valor | Comportamiento aprobado |
|---|---|
| `1` | Firmar obligatoriamente el PDF definitivo mediante la API propia antes de enviarlo. Si la firma falla, conservar la operación pendiente; no enviar el PDF sin la firma exigida. |
| `0` o `NULL` | No exigir firma digital. Esta regla no define por sí sola una modalidad de firma opcional. |
| Otro valor | Informar configuración inválida, sin elegir otra política silenciosamente. |

La firma digital del documento y el envío de correo certificado son decisiones independientes. No derivar una del parámetro de la otra. Una consulta fallida de configuración no equivale a NULL: mantener diagnóstico y evitar continuar con una política supuesta.

El usuario confirmó que la API propia de firma funciona. Se registra esa confirmación como evidencia aportada por el usuario, distinta de una prueba ejecutada durante esta exploración. La revisión realizada aquí no invocó el firmador; el acceso desde el backend nuevo, su contrato y la recuperación entre firma y registro todavía deben verificarse. La fecha de vencimiento observada en la base consultada no demuestra cuál es la configuración efectiva del servicio operativo indicado por el usuario.

### Selección del certificado — decisión aprobada

Para firmar la respuesta, resolver primero el certificado asociado al firmante autorizado. Si ese firmante no tiene certificado asociado, utilizar el certificado predeterminado Edefault), conforme a lo indicado por el usuario. No elegir el certificado del actor por el solo hecho de que este ejecute la operación si es distinto del firmante autorizado.

La condición aprobada para recurrir al default es la ausencia de certificado asociado. No equiparar a esa ausencia una consulta fallida, una asociación ambigua ni un certificado asociado vencido o revocado. Mantener validaciones de vigencia, revocación, configuración y autorización del certificado que finalmente se utilice. Si no se puede resolver un certificado predeterminado válido cuando corresponde utilizarlo, conservar la operación pendiente e informar el impedimento, sin enviar el documento sin la firma requerida.

Registrar en auditoría el firmante autorizado, el actor de la operación, el certificado efectivamente utilizado y si se recurrió al default por ausencia de asociación. No atribuir al certificado predeterminado la identidad criptográfica del firmante seleccionado: conservar la distinción entre la autorización funcional y la identidad del certificado usado. No registrar credenciales ni PIN.

### Evidencia de la API de firma utilizada por el legado

Inspección estática del 2026-10-23 en `D:\imagenesda\DocuachiNet\DocuArchiNet`. El usuario indicó que existe una API propia; en el legado se localizó su recorrido consumidor bajo nombres Andes. No se ha inspeccionado todavía el código servidor de esa API ni ejecutado una firma.

```text
LoadFileStamp.LoadFilesStampAndesE) [JavaScript]
  → POST WebServiceFirmaDigital.asmx/Service_Solicita_estrutura_andes_firma
      → permisos por módulo y sesión
      → Class_andes_firma.Solicita_estrutura_andes_firma
      → certificado, ente certificador, servicio y archivo
  → POST a url_service configurada [API de firma]
      → lista JSON de parámetros
      → el consumidor espera la cadena JSON "YES"
  → POST WebServiceFirmaDigital.asmx/Service_Agrega_certificado_digital_a_documento
      → registro de firma y actualización de estados documentales
```

| Evidencia | Archivo / punto inspeccionado |
|---|---|
| Orquestación de los tres llamados | `js/java_general/JS_firma_digital.js:24`, `LoadFilesStampAndes`; preparación en `:241`, firma REST en `:302`, registro posterior en `:362`. |
| Frontera ASMX | `webservice/WebServiceFirmaDigital.asmx.vb:14`, `Service_Solicita_estrutura_andes_firma`; usa sesión y comprueba permisos para módulos 1, 2 y 3. No se ha certificado aquí cobertura de autorización para otros valores. |
| Preparación de firma | `AndesFima/Class_andes_firma.vb:40`, `Solicita_estrutura_andes_firma`. |
| URL del ejecutor | Se obtiene de `ra_cert_servicio_certificado.url_servicio`; lectura en `Gestion/Class_ra_cert_servicio_certificado.vb:23` y asignación a `url_service` en `AndesFima/Class_andes_firma.vb:169`. No hay un endpoint fijo que deba inventarse en la migración. |
| Registro posterior | `Gestion/Class_ra_cert_registro_certificado_archivo.vb:13`, `Agrega_certificado_digital_a_documento`, invocada por el segundo método ASMX. |

La preparación legacy busca certificado asociado al usuario de gestión mediante `ra_cert_certificado_has_remit_dest_interno` y, si no lo encuentra, intenta certificado predeterminado. Consulta `ra_cert_certificado`, comprueba revocación y vencimiento, valida firma previa cuando se solicita y resuelve extensiones permitidas, ente certificador y servicio. Para el sistema nuevo rige la selección aprobada arriba: asociación del firmante autorizado y, si no existe, default. Debe contrastarse el mapeo de identidad y autorización al adaptar el consumidor legacy.

El contrato consumidor envía una lista con campos `Login_service`, `password_service`, `documento`, `pinFirma`, `tipodocumento`, `formatoEntrada`, `formatoSalida`, `file_entrada`, `file_salida`, `tsa`, `tsaUser` y `tsaPass`. Se documentan solo nombres, no valores. Los formatos se asignan a 1 y el tipo documental a "1" en el código; falta verificar su significado con el servicio. Entrada y salida se asignan al mismo archivo. El cliente espera respuesta JSON que sea exactamente "YES", no bytes PDF ni un contrato estructurado de evidencias.

Tras esa respuesta, el legado inserta en `ra_cert_registro_certificado_archivo`, actualiza los campos de firma de `registro_producion_documental`, el estado en el gabinete y, si existe versión, `ra_ver_version_documento`. Esto demuestra registro de una operación reportada como exitosa; no demuestra validación criptográfica del PDF. La firma externa y el registro SQL son pasos separados, coordinados desde el navegador, con posibilidad de éxito de firma y fallo posterior de registro.

### Configuración de consumo comprobada en base de datos

Consulta de solo lectura realizada el 2026-10-23 sobre `docuarchi`, usando la conexión configurada para E2E. Se inspeccionó el esquema de las cuatro tablas y se consultaron únicamente configuración operativa, relaciones, fechas y presencia de credenciales; no se extrajeron PIN, passwords, claves privadas ni identificación personal. No se invocó el endpoint ni se ejecutó una firma.

| Tabla | Función y evidencia |
|---|---|
| `ra_cert_servicio_certificado` | Define servicio, URL y parámetros de intercambio. Registro 2: nombre `andes`, endpoint normalizado sin credenciales/query `https://localhost/webFirma/api/values`; `tipo_servicio`, `tipo_send` y `tipo_load` tienen valor `comp`. Hay valores configurados en `url_archivo_send` y `url_archivo_load`; no se publican sus contenidos. El significado operativo de `comp` requiere contrastar el servidor. |
| `ra_cert_certificado` | El certificado 2 apunta al servicio 2 y al ente 3; `default_certificado=1`, `estado_revocado=0`, `util_tsa_certificado=0`. Vigencia registrada: 2025-02-17 a 2026-02-17. |
| `ra_cert_ente_certificador` | El ente 3 está activo y tiene login/password de servicio informados. La presencia de valores no demuestra autenticación válida; no se publican credenciales. |
| `ra_cert_certificado_has_remit_dest_interno` | Hay una asociación de usuario para el certificado 2. El código consulta por usuario de gestión y recurre al predeterminado si no encuentra asociación. No se ha comprobado que ese usuario sea el actor de la operación de respuesta. |

También se encontró el servicio 1, denominado SII, y el certificado 3, no predeterminado, con referencia de servicio 0 y vencimiento registrado 2025-12-31. No deben seleccionarse como sustitutos válidos por inferencia. La configuración registrada no prueba disponibilidad ni el despliegue actual del firmador.

Hallazgos para la integración:

1. El endpoint de consumo ya está localizado en la configuración. No es necesario pedir al usuario que lo reconstruya; falta localizar y contrastar su implementación/contrato servidor.
2. `localhost` se resuelve desde quien realiza la llamada. En el recorrido JavaScript inspeccionado corresponde al equipo del navegador; si la llamada se traslada al backend, corresponderá al host de ese backend. Debe verificarse la ubicación y conectividad real del firmador y su acceso a archivos antes de reutilizar la dirección.
3. A la fecha de consulta, el certificado predeterminado tiene fecha de vencimiento pasada en la base consultada. El legado comprueba vencimiento antes de invocar el servicio. No se declara que la API funcione con este registro; debe verificarse la configuración vigente del ambiente objetivo, sin omitir la validación de vigencia.
4. El consumidor revisado usa `url_service` y rutas de archivo en el payload. No se observó en ese recorrido uso de `url_archivo_send`/`url_archivo_load`; que estén informadas no demuestra un protocolo de carga/descarga activo.

### Implicaciones para la migración de firma

- Reutilizar la API existente mediante un adaptador backend después de verificar contrato, autenticación, disponibilidad, acceso a archivos y resultado efectivo. React debería enviar referencias documentales y mostrar estado, sin recibir credenciales, PIN ni rutas físicas del servicio.
- El recorrido legacy devuelve esos parámetros sensibles al navegador para llamar a la API. No copiar esa exposición al nuevo diseño. La revisión no extrajo valores de credenciales ni consultó certificados privados.
- Conservar la operación durable, controlar concurrencia de versión y verificar el archivo firmado antes de marcar éxito. No volver a firmar a ciegas si la firma ocurrió pero falló el registro posterior.
- Verificar cómo adaptar el contrato basado en rutas al almacenamiento definitivo y su publicación. No asumir que el ejecutor puede acceder a cualquier ruta de la API nueva ni que admite salida separada: el consumidor revisado usa la misma ruta para entrada y salida.
- La búsqueda en los archivos de Gestión Correspondencia y su JavaScript no identificó llamadas directas a `LoadStampFile`/`LoadFilesStampAndes` en ese recorrido. Debe contrastarse su conexión con la formalización y el parámetro del trámite; no inferirla por existir la función de firma general.
- Esta API de firma y el futuro envío certificado mediante Certicámara son integraciones diferentes; no equiparar proveedor, contrato ni evidencia.

Pendientes concretos: localizar el código o contrato servidor de la API indicada en `url_servicio`, verificar el significado de sus parámetros, comprobar autorización y selección del certificado, validar una firma real y sus evidencias, diseñar recuperación y conectar la política del trámite. Esta evidencia corrige la impresión de ausencia total de integración de firma, sin invalidar el hallazgo de que la función de generación del documento revisada no ejecutaba por sí misma una firma criptográfica.

## Transacciones y recuperación

No mantener una transacción SQL abierta mientras se genera un PDF, se firma o se comunica con un proveedor externo.

| Frontera | Qué debe quedar consistente |
|---|---|
| Aceptar operación | Idempotencia, versión objetivo y estado inicial. |
| Reservar consecutivo | Reserva única asociada a la operación; no generar uno nuevo al reintentar. |
| Formalizar | Referencia definitiva, estado de respuesta, auditoría e intenciones de despacho en una transacción local, si la topología lo permite. |
| Despachar | Resultado y referencia del proveedor, con recuperación ante resultados inciertos. |
| Terminar tarea | Transacción propia del núcleo Workflow, conservando sus controles actuales. |

La topología de bases y la participación real de repositorios en cada transacción deben verificarse antes de prometer atomicidad. Almacenamiento y archivos no quedan automáticamente cubiertos por una transacción de Gestión Respuesta. Debe definirse cómo identificar y recuperar un documento almacenado cuando falle su vinculación posterior, sin duplicarlo ni eliminar evidencia válida.

Si falla el correo después de formalizar, la respuesta permanece formalizada y el correo queda pendiente o fallido. No se debe regenerar el documento ni revertir silenciosamente la formalización.

Si el proveedor aceptó un envío pero se perdió la respuesta HTTP, primero se reconcilia el resultado. Reintentar sin esa comprobación puede duplicarlo. La idempotencia interna no demuestra entrega exactamente una vez por un proveedor externo.

Si falla la terminación, se conserva la formalización y el estado de los despachos; el reintento debe utilizar el contrato del núcleo Workflow y revalidar sus precondiciones.

## Correo certificado por tipo de trámite: decisión y evidencia

El usuario indicó que la modalidad certificada la determina la configuración del tipo de trámite y que requiere integrar el servicio de Certicámara, sin aplicarlo a todas las respuestas. Posteriormente aprobó terminar el trámite sin esperar la confirmación del correo, manteniendo seguimiento independiente por API.

Verificación de solo lectura realizada el 2026-10-23 en la base `docuarchi` configurada para E2E:

| Evidencia | Resultado |
|---|---|
| Campo existente | `tipo_doc_entrante.util_envio_correo_certificado` |
| Esquema | `intE10)`, admite NULL, default 0. |
| Distribución observada | 144 registros, todos con valor 0. El tipo de trámite 1 del caso revisado está incluido en ese grupo. |
| Otro campo de correo | `resp_correo_fisico_electronico`, entero unsigned, no nullable, default 0. No se atribuye aquí su semántica ni se lo equipara al certificado. |

Evidencia en código moderno:

- `MiApp.Models/Models/Radicacion/TipoTramite/TipoDocEntrante.cs:81` declara `util_envio_correo_certificado` como `int`.
- `MiApp.Services/Service/Radicacion/PlantillaRadicado/SolicitaParametrosRadicadosService.cs:144` lo mapea a `TipoDocEntranteParametroDto.UtilEnvioCorreoCertificado`.
- `MiApp.Services/Service/Email/ServicioDespachoCorreo.cs:65` resuelve proveedor y tipo de envío desde la solicitud o los defaults del proceso de correo; acepta `AZURE_ACS`/`CERTIMAIL` y `NORMAL`/`CERTIFICADO`. En ese servicio no se encontró lectura del parámetro del trámite.
- Las búsquedas exactas de este parámetro y de Certicámara/Certimail en los archivos VB/JS del legado no arrojaron coincidencias. Tampoco se encontraron referencias explícitas al nombre del parámetro en los archivos TS/TSX de React buscados. Esto delimita la evidencia; no prueba ausencia de cualquier integración externa o código dinámico.

Conclusión: reutilizar el parámetro existente, sin crear otro indicador equivalente. Su existencia y publicación no demuestran aplicación de la política en el despacho. La coordinación de Gestión Respuesta debe resolver el tipo de trámite desde el radicado validado y aplicar en backend la modalidad correspondiente antes de solicitar el envío, sin confiar en una selección libre del cliente que contradiga la configuración.

### Interpretación del parámetro — decisión aprobada

| Valor de `util_envio_correo_certificado` | Regla aprobada |
|---|---|
| `1` | Si corresponde enviar correo, el envío certificado mediante Certicámara es obligatorio. |
| `0` | No exige certificación; si corresponde enviar correo, utilizar modalidad normal. |
| `NULL` | Tratar como 0 por compatibilidad. |
| Cualquier otro valor | Informar configuración inválida; no elegir una modalidad por defecto. |

El parámetro determina la modalidad, no activa por sí solo el canal de correo. Su normalización y validación deben ocurrir en backend a partir del tipo de trámite del radicado. No equiparar una consulta fallida a NULL ni permitir que el cliente contradiga la modalidad exigida por la configuración.

Pendientes técnicos: implementar y verificar la normalización aprobada de NULL a 0 Eel esquema permite NULL, mientras el modelo C# inspeccionado es no nullable), sin depender de conversiones implícitas del mapeador; verificar administración y validación de ese campo; contrastar el producto y contrato contratado con Certicámara y si el código de proveedor `CERTIMAIL` realmente corresponde a él. No afirmar esa equivalencia por similitud de nombre ni declarar implementado el adaptador. La base consultada no aporta un caso con certificación activada para probar el recorrido.

Recomendación de integridad: si la política exige certificado y el proveedor falla, no degradar silenciosamente a correo normal. Diseñar seguimiento, recuperación y evidencias con el mecanismo durable descrito. La confirmación del correo no bloquea la terminación aprobada; conservar el estado real del envío para seguimiento.

## Envío físico y terminación

El evaluador `WorkflowManagedResponseEvaluator` comprueba, cuando corresponde:

- Fecha de respuesta y `ESTADO_RESPUESTA=2`.
- Radicado saliente.
- Documento definitivo y gabinete.
- Medio, empresa, guía y fecha del envío físico.
- Fecha de aprobación cuando existe una solicitud vinculada.

La formalización y el despacho deben producir los datos que consume ese núcleo, verificando el significado y la compatibilidad de cada campo. La comprobación de una fecha de aprobación en el evaluador no sustituye la validación completa de autorización y versión aprobada del caso de uso.

No imponer la terminación inmediata después de formalizar. El backend determina cuándo está habilitado el cierre. React tampoco decide Normal/Final: esa resolución pertenece al núcleo existente.

Para correo aplica la decisión siguiente: la terminación no espera confirmación del proveedor, entrega ni evidencia completa. El evaluador inspeccionado no establece una condición de entrega del correo.

### Terminación independiente de la confirmación del correo — decisión del usuario

El usuario establece: «que el usuario termine el trámite y que solo quede el estado de confirmación y se revise por la API». Sustituye la propuesta de condicionar la terminación a la aceptación del proveedor.

- Permitir al usuario terminar el trámite sin esperar la confirmación del correo. Mantener separados el estado del trámite y el estado de envío/confirmación.
- La API de seguimiento y la vista de pendientes deben mostrar el estado real: pendiente de envío, enviado/aceptado, pendiente de confirmación, confirmado o fallido, según los eventos disponibles. Estos son conceptos funcionales; no se ordena sustituir los códigos existentes sin contrastar sus contratos.
- No exigir mantener el navegador abierto. El envío, recuperación, recepción de eventos y obtención de evidencias continúan en segundo plano. Un fallo no debe presentarse como confirmación ni quedar oculto bajo un pendiente genérico.
- La confirmación posterior actualiza el seguimiento e incorpora las constancias al expediente aplicable, sin reabrir el trámite ni repetir formalización, firma o cierre.
- Conservar los requisitos previos de formalización, firma cuando aplica, almacenamiento e incorporación acordados. Esta decisión elimina la espera de confirmación; no autoriza omitir esos requisitos ni modifica las reglas pendientes del envío físico.
- Salvaguarda técnica propuesta: persistir de forma durable la obligación de envío y su correlación con la respuesta antes de confirmar el cierre al usuario. La aceptación externa no es prerrequisito; una pérdida de la intención de envío tampoco debe producir un cierre aparentemente correcto.
- Conservar fechas independientes de terminación, despacho y confirmación. La intención del usuario es finalizar su gestión sin esperar al proveedor; aún debe identificarse el cálculo implementado de tiempos para integrar el cierre sin sobrescribir la fecha real de entrega ni afirmar cumplimiento de plazos por la sola terminación.

Reutilizar/ampliar la consulta prevista en SCRUM-254 y los eventos de SCRUM-252. No se afirma que esas APIs ya estén implementadas. Exigir pruebas de cierre con confirmación pendiente, llegada posterior de confirmación, fallos y recuperación después del cierre, reinicio del proceso y eventos duplicados sin reapertura ni doble incorporación.

### Corrección del destinatario y reenvío de notificación — decisión aprobada

Ante la pregunta sobre correo fallido después de terminar el trámite, el usuario aprobó corregir el destinatario y reenviar desde la vista de seguimiento: «sí, y reenviar la notificación».

- Permitir la corrección del destinatario y el reenvío de la notificación por un usuario autorizado, con auditoría. No reabrir el trámite ni repetir su cierre.
- Conservar el documento definitivo y su versión firmada cuando corresponda; el reenvío no autoriza editar ni regenerar la respuesta formalizada.
- Conservar el historial del envío original y de los reenvíos, con destinatarios anterior/nuevo, actor, motivo, fechas, estado y correlación con la respuesta. La corrección se aplica a la nueva solicitud, sin sobrescribir el envío anterior ni actualizar por implicación los datos maestros del solicitante.
- Mantener la modalidad normal o certificada exigida por el trámite. Un fallo del proveedor certificado no autoriza convertir el reenvío en correo normal.
- Integrar esta acción con el reenvío controlado previsto en SCRUM-255: nueva solicitud vinculada a la original y nuevo MessageId, preservando la correlación funcional. Distinguirlo del reproceso técnico de SCRUM-253, que conserva la operación original. Verificar idempotencia frente a doble clic y repetición HTTP antes de implementar.
- Consultar el estado de cada envío por la API de seguimiento. Las confirmaciones y constancias posteriores deben asociarse al envío correspondiente e incorporarse al expediente aplicable sin duplicaciones ni reapertura del trámite.

Verificación requerida: corregir y reenviar después del cierre, autorización denegada, destinatario inválido, doble clic, fallo del nuevo envío, conservación del documento definitivo y de la modalidad certificada, e identificación correcta de confirmaciones tardías del envío original. Esta sección registra la decisión funcional; no afirma que SCRUM-255 esté implementado ni modifica Jira.

### Confirmación prioritaria del solicitante — decisión aprobada

El usuario establece prioridad para el correo del solicitante y confirma que su confirmación basta para marcar la notificación como confirmada, aunque existan destinatarios en copia pendientes.

- Identificar explícitamente al solicitante como destinatario principal de la notificación; no inferirlo por el orden de los destinatarios ni por el primer evento recibido.
- La confirmación correspondiente al correo del solicitante basta para confirmar funcionalmente la notificación. Las copias pendientes o fallidas conservan su seguimiento individual, pero no bloquean ni revierten esa confirmación.
- La confirmación de una copia no sustituye la del solicitante. No marcar todos los destinatarios como confirmados a partir del resultado del principal.
- Mantener separados el estado de confirmación de la notificación, el estado individual de los destinatarios y la disponibilidad de evidencia certificada. Confirmar la notificación no permite declarar una evidencia COMPLETA antes de obtenerla y validarla.
- Esta regla no cambia la terminación independiente ya aprobada: el trámite puede estar terminado mientras se espera la confirmación del solicitante.

El usuario eligió la primera alternativa propuesta: **entrega acreditada por el proveedor al correo del solicitante**. Ese es el hito de confirmación de la notificación. No se exige apertura; si el proveedor la informa, se conserva como información adicional. La aceptación del envío por el proveedor no equivale a entrega ni confirma la notificación. La elección de la primera alternativa no significa aceptar el primer evento recibido ni la entrega a una copia.

Antes de implementar, contrastar la granularidad y el contrato real de los eventos del proveedor para atribuir una entrega acreditada al destinatario principal, validando autenticidad y correlación. Si no existe evidencia suficiente de esa entrega, conservar el estado pendiente o fallido correspondiente, sin inferir confirmación por aceptación o por tiempo transcurrido. Verificar entrega al solicitante sin apertura, aceptación sin entrega, solicitante confirmado con copias pendientes/fallidas, copia confirmada con solicitante pendiente y eventos duplicados o tardíos; preservar auditoría y correlación en las correcciones y reenvíos. Esta decisión no modifica la terminación independiente del trámite ni permite declarar completa una evidencia certificada todavía pendiente.

### Correo válido del solicitante obligatorio — decisión aprobada

Ante la alternativa de corregir el correo antes de formalizar o permitir un canal alternativo, el usuario establece: «obligatorio correo válido».

- En el flujo de notificación electrónica de Gestión Respuesta explorado, exigir correo válido del solicitante antes de formalizar la respuesta. Si falta o es inválido, solicitar su corrección y bloquear la formalización; no sustituirlo por una copia ni continuar automáticamente por otro canal.
- React debe mostrar la validación y el backend debe exigirla, incluso cuando la solicitud no provenga de la interfaz. Reutilizar las validaciones del motor de correo y contrastar longitudes y contrato existentes antes de implementar.
- Validar también el destinatario corregido en un reenvío, manteniendo autorización y auditoría. No actualizar por implicación los datos maestros del solicitante.
- Un correo con formato válido no acredita existencia del buzón ni entrega. La confirmación sigue dependiendo de la entrega acreditada por el proveedor; no se introduce una verificación externa síncrona del buzón como condición de formalización.
- Una vez cumplidos los requisitos de formalización, se mantiene la terminación independiente de la confirmación. Esta decisión no impone una migración general de otros módulos ni define las reglas aún pendientes del circuito exclusivamente físico.

Verificar correo ausente, vacío, inválido y corrección válida antes de formalizar; rechazo backend aunque se omita la validación React; copia válida con correo del solicitante inválido; y correo de formato válido que posteriormente rebota, conservando el seguimiento y reenvío sin reabrir el trámite. Son requisitos de implementación, no pruebas ejecutadas en esta exploración.

### Alerta por confirmación pendiente — decisión aprobada

El usuario aprueba un plazo configurable para alertar en la vista de seguimiento cuando el proveedor ha aceptado el envío y todavía no se acredita la entrega al solicitante.

- Al vencer el plazo, mostrar una alerta y conservar el estado «Pendiente de confirmación». El vencimiento no acredita entrega ni convierte por sí solo el envío en fallido.
- No reenviar automáticamente por la sola ausencia de confirmación, para evitar duplicados. Mantener la posibilidad de revisión y reenvío autorizado y auditado ya aprobada; distinguirla de la recuperación técnica de fallos del motor de correo.
- La alerta no reabre el trámite ni revierte su terminación. La confirmación posterior de entrega al solicitante resuelve esa alerta y actualiza el seguimiento, preservando el historial y sin esperar a las copias.
- Exponer el pendiente y su condición de alerta mediante la API de seguimiento para que la vista refleje el estado del servidor. No depender de que el usuario mantenga abierta la pantalla.
- Propuesta técnica posterior: valor inicial de 24 horas desde la aceptación registrada del envío, configurable. Su alcance de configuración y reglas de modificación se concretarán al integrar el servicio, conservando la fecha y política aplicadas; los envíos sin aceptación requieren seguimiento diferenciado. No equivale a un plazo legal ni cambia los tiempos del trámite.

Verificación requerida: pendiente antes y después del umbral, confirmación recibida antes y después del vencimiento, copias confirmadas sin entrega al solicitante, reinicio del proceso, ausencia de reenvío automático por vencimiento y conservación del trámite terminado. Esta sección registra una decisión de exploración; no implementa alertas ni modifica tickets.

### Integración del servicio de correo diferida — instrucción del usuario

El usuario indica dejar pendiente la configuración e integración hasta que el servicio de correo esté implementado. Conservar las decisiones anteriores como requisitos de integración; no actualizar ahora los prompts ni los tickets de EMAIL-SERVICE. No crear otro motor de correo. La propuesta de valor inicial para la alerta es 24 horas desde la aceptación del proveedor, configurable; es un umbral operativo y no modifica los tiempos del trámite ni acredita entrega. Su configuración se realizará en la integración diferida.

### Terminación delegada con despacho físico registrado — decisión aprobada

El usuario aprueba permitir terminar el trámite al registrar empresa transportadora, guía y fecha de despacho, dejando la entrega física pendiente de seguimiento.

El usuario aprueba que **el centro de correspondencia registre la empresa transportadora, la guía y la fecha de despacho**, como responsable de ejecutar el despacho físico. Preparar la respuesta no otorga por sí solo autorización para registrar esos datos; si una persona ejerce ambas funciones, debe contar con la autorización correspondiente al centro. Posteriormente el usuario aprobó también el cierre manual por el centro de envío o automático mediante batch, conforme a las condiciones siguientes; registrar una guía por sí solo no sustituye la validación de todos los requisitos.

Antes de implementar, identificar los permisos y el alcance organizacional existentes para esta función, sin inventar identificadores de roles. El backend debe comprobar la autorización y auditar actor, fecha y datos registrados; React debe presentar las acciones de acuerdo con ese permiso. Verificar registro por personal autorizado del centro y rechazo de un usuario que únicamente prepara respuestas. Estos son requisitos de implementación, no evidencia de permisos ya implementados.

- Cuando corresponda envío físico, exigir esos datos antes del cierre y conservar el medio de envío requerido por el evaluador existente. La aprobación no elimina las demás validaciones de formalización y terminación.
- No esperar la entrega física para permitir terminar el trámite. Mantener separado el estado de despacho del estado de entrega; registrar una guía no acredita recepción por el destinatario.
- Continuar el seguimiento de entrega después del cierre. La constancia posterior se incorpora al expediente aplicable según las reglas aprobadas, sin repetir el cierre ni reabrir el trámite por su sola recepción.
- Conservar fechas independientes de despacho, terminación y entrega. Contrastar su integración con el cálculo de tiempos existente, sin sustituir la fecha real de entrega por la del cierre.
- Contrastar los campos y operaciones con el circuito legacy y `WorkflowManagedResponseEvaluator`; no se afirma que el seguimiento físico completo ya esté implementado.

Verificación requerida: rechazo de cierre cuando falta empresa, guía o fecha de despacho; validación del medio de envío existente; cierre con despacho completo y entrega pendiente; recepción posterior de constancia y eventos duplicados sin doble incorporación ni reapertura. Son requisitos para implementación, no pruebas ejecutadas.

### Cierre por centro de envío o proceso batch — decisión aprobada

El usuario aprueba ambas modalidades: el centro de envío puede terminar manualmente el trámite y un proceso batch puede hacerlo automáticamente cuando estén completos los requisitos. No se requiere que el responsable de preparar la respuesta vuelva a capturar el despacho o intervenga para cerrar.

- Ambas modalidades deben utilizar el mismo servicio y reglas de terminación existentes, incluyendo las validaciones y resolución de ruta/conectores que correspondan. No introducir un cierre alternativo mediante actualización directa de estados en base de datos.
- El batch debe volver a validar los requisitos al ejecutar. Si falta alguno, conservar el caso pendiente con su motivo; no forzar el cierre ni inventar datos de despacho.
- Exigir autorización y alcance organizacional tanto para el operador del centro como para la identidad técnica del proceso. Auditar modalidad manual/batch, actor o identidad técnica, operación, fecha y resultado, sin atribuir al usuario una ejecución automática.
- Proteger la terminación frente a concurrencia entre operador y batch, doble clic y reintentos, evitando duplicar cierre, transiciones, notificaciones u otros efectos asociados. Reconciliar resultados inciertos antes de repetir efectos.
- El cierre no espera entrega física ni confirmación del correo, conforme a las decisiones previas. Sus seguimientos y evidencias posteriores continúan de forma independiente.
- La periodicidad del batch, selección de candidatos, política de reintentos y permisos concretos deben definirse al contrastar la infraestructura existente. Esta aprobación funcional no acredita que el proceso esté implementado.

Verificación requerida: cierre manual autorizado, cierre batch con requisitos completos, caso incompleto pendiente con motivo, rechazo fuera del alcance autorizado, ejecución manual y batch simultáneas, reinicio/reintento y operación ya terminada sin duplicación de efectos.

### Devolución física y nuevo despacho sin reapertura — decisión aprobada

El usuario aprueba que, si el envío físico es devuelto después del cierre, se permita corregir la dirección y registrar un nuevo despacho manteniendo el trámite cerrado, con autorización, auditoría e historial de guías.

- Registrar la devolución y su motivo asociados al despacho correspondiente. Conservar dirección, transportadora, guía, fechas y resultado originales; no sobrescribir ese historial con los datos del nuevo envío.
- El centro de envío, con la autorización correspondiente, podrá corregir la dirección para el nuevo despacho y registrar su transportadora, guía y fecha. La corrección del destino no implica actualizar automáticamente los datos maestros del solicitante.
- Vincular el nuevo despacho al anterior y a la misma respuesta definitiva. No regenerar ni modificar el documento formalizado por la sola devolución o corrección de dirección.
- Auditar actor, fecha, motivo y cambios de dirección, junto con la relación entre despachos. Conservar un seguimiento independiente de cada guía y asociar correctamente las constancias o eventos tardíos.
- No reabrir el trámite, repetir su terminación ni modificar su fecha de cierre por registrar la devolución o el nuevo despacho. Mantener la incorporación de las constancias al expediente aplicable conforme a las reglas ya aprobadas.
- La aprobación permite el nuevo despacho autorizado; no ordena realizarlo automáticamente ante cualquier devolución. Proteger su registro frente a doble clic, concurrencia y reintentos, evitando despachos o incorporaciones duplicados.

Verificación requerida: devolución posterior al cierre, corrección y nuevo despacho autorizados, rechazo sin permiso, conservación del documento y del historial de guías, evento tardío vinculado a la guía original, repetición de la operación sin duplicaciones y trámite que permanece cerrado. Estos son requisitos para la implementación; no se afirma que el circuito esté implementado ni se modifican tickets.

El inventario técnico del envío físico debe completar asignación al centro, registro de guía, fechas, seguimiento de entrega, devoluciones, nuevos despachos y evidencias antes de fijar su contrato. El hito funcional de cierre y sus modalidades manual/batch ya están aprobados; no se afirma que el circuito esté totalmente auditado ni que deba reemplazarse íntegramente.

## Contrato propuesto y comportamiento React

Las siguientes operaciones son propuestas funcionales; las rutas y DTO definitivos deben contrastarse con el inventario de APIs existente.

| Operación | Propósito |
|---|---|
| Consultar preparación | Mostrar requisitos, bloqueos, versión, firmantes y canales permitidos sin modificar datos. |
| Solicitar formalización | Crear o recuperar una operación idempotente. |
| Consultar operación | Mostrar etapa, documento, despachos y fallos recuperables. |
| Reintentar etapa autorizada | Recuperar un fallo sin repetir toda la formalización. |
| Registrar despacho físico | Gestionar centro, guía, fechas y evidencia. |
| Terminar manualmente | Reutilizar núcleo y preview cuando corresponda; ampliar explícitamente autorización del centro, sin asumir que el endpoint actual permite cerrar tareas ajenas. |
| Terminar por batch | Preparación interna confiable, autorización técnica y mismas reglas transaccionales, sin suplantar usuario ni depender de un navegador. |
| Registrar devolución/nuevo despacho | Conservar guía y destino anteriores; corregir destino con autorización y vincular el nuevo envío sin reabrir. |
| Consultar entrega y constancias | Seguimiento independiente del cierre; incorporar evidencia posterior al expediente. Correo diferido hasta integrar EMAIL-SERVICE. |

React debe distinguir formalizada, correo pendiente, despachada físicamente y tarea terminada. No debe presentar un único éxito que oculte etapas pendientes ni generar localmente una constancia que se interprete como evidencia del proveedor.

El preview reutilizable mantiene su desacoplamiento: Gestión Respuesta lo integra mediante un adaptador, sin incorporar reglas de respuesta dentro del núcleo visual. La aplicación debe poder recuperar el estado de la operación después de recargar la pantalla.

## Orden recomendado de implementación

Los cortes de este orden ya cuentan con [paquete de 13 prompts de implementación]E../Implementacion/README.md), separados en BackEnd y FrontEnd. La numeración detallada del paquete distribuye este flujo en unidades ejecutables; no implica que sus funcionalidades estén implementadas. La revisión textual backend se conserva en Implementacion/Revision.

| Orden | Área | Entregable | Motivo |
|---|---|---|---|
| 1 | Backend/datos | Contratos y modelo de estados/fechas; respuesta–tarea–despacho; autorización del centro/batch; política de expediente por trámite. | Incorpora el contraste real y define compatibilidad sin mezclar formalización, despacho, entrega y cierre. |
| 2 | Backend | Operación durable, versión documental, concurrencia, idempotencia y radicado saliente. | Recupera etapas sin duplicar consecutivo; generar el número no formaliza. |
| 3 | Backend/documentos | Resolver/crear expediente, incorporar documentos, generar definitivo, ejecutar firma propia cuando aplica y almacenar/incorporar el resultado. | Reutiliza creación y almacenamiento; cumple las reglas documentales aprobadas. |
| 4 | Backend | Confirmación transaccional de formalización, fecha de respuesta, auditoría e intenciones durables. | Fija el hecho de respuesta sin esperar entrega; separa sus tiempos de Workflow y logística. |
| 5 | Backend/físico | Asignación al centro, registro de despacho, historial, devolución, corrección de dirección, nuevo despacho y constancias. | Habilita cierre con empresa/guía/fecha y conserva cada envío sin revertir la respuesta. |
| 6 | Backend/Workflow | Cierre manual autorizado por centro sobre el núcleo existente; preparación, reglas y revalidación bajo bloqueo. | Resuelve restricciones actuales de propietario sin suplantación ni omitir requisitos por actor distinto. |
| 7 | Backend/batch | Selección de candidatos y cierre automático con identidad técnica, pendientes con motivo y control de concurrencia manual/batch. | Reutiliza el mismo caso de uso autorizado; no crea un segundo motor ni cierra por mera existencia de guía. |
| 8 | React | Formalización, bandeja del centro, captura de despacho, cierre manual, seguimiento y nuevos despachos. | Consume contratos reales y permisos; mantiene el preview desacoplado y elimina confirmaciones locales ficticias. |
| 9 | Backend/React | Verificación integrada de formalización, expediente, cierre manual/batch, tiempos, devolución e incorporación tardía. | Demuestra compatibilidad y recuperación sin pérdida de historia ni reapertura. |
| Diferido | Integración correo | Configurar/conectar EMAIL-SERVICE y su seguimiento cuando esté implementado. | Requisito conservado para una fase posterior; no modificar ahora sus prompts/tickets ni bloquear todo el diseño físico esperando correo. |

El orden expresa dependencias de integración. No obliga a posponer todo el desarrollo React hasta el último paso: contratos acordados permiten avanzar en consumidores, pero el flujo no se entrega como completo hasta verificar su integración real.

## Validación necesaria

Exigir pruebas que cubran doble confirmación de formalización, edición concurrente, reinicio entre etapas, firma fallida, almacenamiento exitoso con confirmación transaccional fallida y cierre bloqueado por guía faltante. Cubrir autorización del centro y del batch, validación completa con actor distinto del responsable, concurrencia manual/batch, devolución sin reapertura y nuevo despacho sin pérdida del anterior. Las pruebas de publicación de correo fallida, resultado incierto del proveedor y entrega al solicitante corresponden a la integración diferida; su falta no autoriza declarar operativo el envío electrónico.

También verificar recuperación sin nuevo consecutivo ni documento duplicado, conservación de la evidencia ante fallo de cierre, aislamiento por empresa y permisos, correspondencia entre documento firmado y enviado, y consulta del estado tras recargar React.

Para expediente: probar precedencia del propio sobre el del antecedente; incorporación obligatoria con configuración desactivada cuando existe expediente; creación única cuando está activa y no existe; continuación sin expediente cuando está desactivada y no existe; incorporación de constancias posteriores; reintentos sin duplicación de documentos, índice ni folios; y distinción de ausencia frente a consulta fallida o resolución ambigua.

Para la ambigüedad aprobada: comprobar que varios expedientes relacionados distintos requieren selección explícita autorizada y auditada; que no se elige el primero ni se crea otro automáticamente; y que una selección fuera de los candidatos aplicables o sin autorización se rechaza. Revalidar candidatos y estado del expediente al ejecutar la selección para evitar aplicar una decisión sobre datos obsoletos.

No se ejecutaron esas pruebas para redactar esta propuesta. Los resultados de las consultas del radicado de referencia están en el documento de exploración legacy y no acreditan estos escenarios.

Para expediente cerrado: comprobar bloqueo de incorporación, conservación de la operación pendiente y ausencia de creación alternativa o reapertura automática. Después de una reapertura autorizada, revalidar acceso y estado al reanudar, sin duplicar documentos ni folios. Cubrir también el cierre ocurrido entre la preparación y la incorporación, y las constancias generadas después del envío.

Para clasificaciones por trámite: comprobar uso automático de una única alternativa válida, selección autorizada y auditada cuando hay varias, rechazo de selección ajena al trámite y revalidación al crear. Verificar que reutilizar expediente conserva su clasificación y que la ausencia o invalidez de configuración no genera un expediente con valores supuestos.

Para los tipos aprobados: verificar creación de expediente electrónico con `defaults.idTipoUnidadDocumental`, sin ID fijo ni selección manual obligatoria; comprobar diagnóstico ante default ausente o inválido y conservación de tipo y clasificación al reutilizar un expediente existente. No confundir este default con la regla de unidad de conservación.

Para ciclo de archivo: verificar resolución del predeterminado compatible con el instrumento elegido, revalidación cuando cambia la clasificación, rechazo de ciclo incompatible y diagnóstico si no existe un predeterminado compatible. Comprobar que la reutilización de expediente no altera su ciclo.

Para fondo documental: comprobar uso del predeterminado existente, envío de null cuando no haya default y rechazo del identificador inexistente o inactivo. Distinguir ausencia de default de consulta fallida y verificar que reutilizar un expediente no altera su fondo.

Para unidad de conservación: comprobar envío de null cuando no es requerida, uso del predeterminado válido cuando es requerida y solicitud de selección cuando falta un predeterminado válido. Verificar rechazo de una opción no habilitada, revalidación al crear y ausencia de una excepción implícita por ser expediente electrónico. La reutilización de expediente debe conservar su unidad existente.

Para nombre del expediente: verificar que se envía el número del radicado actual como texto, conservando ceros iniciales; que no se usa el radicado saliente ni el asunto; que no se truncan valores fuera del contrato; y que reutilizar un expediente existente conserva su nombre.

Para alias del expediente: verificar que la creación automática envía `aliasExpediente=null` y que reutilizar un expediente existente conserva su alias.

Para asunto y límites: verificar correspondencia exacta con el asunto del radicado, conservación del asunto al reutilizar expediente y ausencia de truncamiento silencioso. Probar límites de contrato/destino, caracteres acentuados y no representables según la codificación efectiva, y otras plantillas cuando se incorporen al alcance. La consulta de metadatos documentada no sustituye esas pruebas de escritura y respuesta HTTP.

Para tema: comprobar que la creación toma la descripción del tipo de trámite correspondiente al radicado y mantiene separados tema, asunto y nombre. Verificar validación de tamaño/codificación sin truncamiento silencioso y conservación del tema al reutilizar un expediente existente. Resolver y cubrir el tratamiento de descripción ausente antes de dar por cerrado ese caso.

Para observación: comprobar que la creación automática envía `observacionExpediente=null`, que no copia notas internas ni el asunto y que la reutilización conserva la observación existente. Verificar la trazabilidad de creación mediante la auditoría de la operación.

Para solicitante: comprobar que nombre e identificación provienen de la misma persona vinculada al radicado, conservación de la identificación como texto y rechazo sin truncamiento cuando exceda los 60 caracteres del contrato. Validar también el límite y codificación del nombre y la conservación de ambos datos al reutilizar expediente. Probar origen incompleto con null solo en el campo faltante y ausencia de ambos con ambos en null, sin solicitar captura adicional. Completar la definición y pruebas de identidad ambigua.

Para responsable: comprobar que nombre e identificación pertenecen al mismo responsable de la gestión al crear, incluyendo un escenario donde el actor sea distinto. Verificar límites 255/120 y codificación sin truncamiento, conservación del responsable de un expediente reutilizado y ausencia de sustitución por identificadores internos. Probar campos faltantes enviados como null sin sustitución por el actor ni captura adicional. Distinguir ausencia de consulta fallida; completar pruebas de ambigüedad y cambio concurrente conforme al diseño que se defina.

Para fechas extremas: verificar fecha inicial igual a la fecha de radicación de la solicitud, fecha final null en la creación y conservación de fechas al reutilizar expediente. Cubrir fechas inválidas o ausentes y conversiones temporales sin cambio de día; comprobar que la retención se calcula en backend con la fecha inicial aprobada y que formalizar o terminar tarea no asigna por inferencia una fecha extrema final.

Para el modelo mixto: verificar que el perfil no desactiva controles obligatorios ni admite SQL, scripts o columnas arbitrarias; que la configuración inicial reproduce los valores aprobados; y que cambiar el perfil no altera una operación ya preparada ni un expediente existente. Cubrir reintentos con versión fijada, revalidación de permisos/estado y rechazo explícito de conflictos sin sustitución silenciosa de configuración.

Para radicación relacionada: probar que B relacionado explícitamente con A resuelve las filas con B como padre y A como hijo; que múltiples filas hacia el mismo expediente no producen falsa ambigüedad; y que se aplica selección autorizada cuando los expedientes son distintos. Cubrir registros legacy con ID de registro hijo 0 y plantilla hija no fiable, resolución mediante registro general, variantes de esquema moderno y rechazo de inconsistencias. Verificar que no se utilizan CITARADICADO, relaciones inversas o cadenas transitivas como sustitutos del vínculo directo aprobado.

Para folios iniciales: comprobar que la creación envía `numeroFolios=0`, sin copiar los folios del radicado; que reutilizar expediente no reinicia contadores; y que la incorporación y sus reintentos actualizan únicamente los contadores correspondientes sin duplicaciones, una vez contrastada su semántica.

Para constancias posteriores: probar llegada después de formalización y después de terminación de tarea, incorporación al expediente resuelto sin reabrir la tarea, recepción duplicada y reintentos sin duplicar documentos ni contadores, y recuperación tras reinicio del trabajador. Cubrir expediente cerrado con operación pendiente y reanudación después de reapertura autorizada. Verificar que no se crea expediente por la sola llegada de una constancia cuando el proceso continuó legítimamente sin expediente.

Para modalidad de correo: probar 1 como certificado obligatorio mediante Certicámara cuando aplica el canal, 0 y NULL como modalidad normal, y otros valores como configuración inválida. Verificar que el indicador no activa por sí solo el canal ni que un error consultando configuración se trate como NULL. Cubrir el contrato serializado y la resolución backend para impedir que una solicitud del cliente eluda la modalidad exigida.

Para política de firma: probar 1 como firma obligatoria del PDF definitivo mediante la API propia antes del envío, fallo con operación pendiente sin envío del documento sin firmar, 0/NULL sin exigencia y valores distintos como configuración inválida. Verificar normalización explícita, independencia frente al parámetro de correo certificado y rechazo de intentos del cliente de eludir la política. Un resultado incierto de la llamada debe reconciliarse antes de repetir la firma; estas pruebas siguen pendientes de ejecución.

Para selección de certificado: probar certificado del firmante autorizado, uso del default cuando no existe asociación y un escenario donde actor y firmante sean distintos. Verificar que consulta fallida, ambigüedad o certificado asociado inválido no se convierten silenciosamente en ausencia; comprobar validación del default, operación pendiente si no puede utilizarse un certificado válido y auditoría que distingue actor, firmante y certificado efectivo.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentación. Este archivo registra una propuesta, sin modificar contratos ni implementar APIs. Para las APIs nuevas y los cambios explícitos de contrato o manejo de errores que se deriven, son obligatorias [ERR-01 a ERR-08]E../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).

Antes de implementar se deben identificar contrato serializado, consumidores y puntos donde se pierde la causa, reutilizando mecanismos existentes. Conservar significado de `message`, códigos públicos y comportamiento HTTP de contratos existentes; distinguir mensaje funcional de diagnóstico técnico sanitizado y correlacionado. Preservar la causa principal y diferenciar fallos secundarios de recuperación o compensación, incluidos resultados fallidos sin excepción.

Exigir pruebas de respuesta HTTP serializada, propagación de causa, sanitización antes del truncado, compatibilidad, correlación con logs y configuración Production. No exponer secretos, SQL, rutas absolutas, datos documentales ni excepciones crudas. Registrar evidencia por requisito en `architecture-review.json.apiErrorReview`, con código, pruebas, resultados y commits revisados. Los traspasos a repos hermanos deben incluir la norma y las obligaciones de evidencia: las instrucciones del coordinador no se heredan allí.

Este diseño, una compilación o un PASS textual de prompt-review no certifican cumplimiento. No se ordena una migración general de errores de APIs ajenas a este alcance.

## Contraste del servicio de correo con Jira y código — 2026-10-23

Consulta de solo lectura en Jira, proyecto SCRUM: los tickets siguientes pertenecen al sprint `EMAIL-SERVICE`. El estado de Jira no acredita ejecución en producción. Contraste limitado a los checkouts locales disponibles; no se ha ejecutado un envío real.

| Componente | Tickets | Estado consultado | Diagnóstico para Gestión Respuesta |
|---|---|---|---|
| Contratos, persistencia y API | SCRUM-240, SCRUM-241, SCRUM-244 | Finalizado | Existe base reutilizable para solicitar despacho y consultar estados. |
| Orquestador y publicación | SCRUM-242, SCRUM-245 | En revisión | Código presente; persistencia atómica antes de publicar. La implementación local de MessageBus usa memoria y no demuestra transporte durable. |
| Trabajador y envío normal | SCRUM-246, SCRUM-247 | Por hacer | El trabajador y el adaptador Azure siguen planificados; no se localizaron sus implementaciones en Services/API inspeccionados. |
| Proveedor certificado | SCRUM-248 | Por hacer | El título menciona Certicámara, el cuerpo prescribe Certimail y sufijo `.rcs2.biz`. Verificar contra el contrato técnico del producto contratado; el título no prueba compatibilidad. |
| Seguimiento y evidencias | SCRUM-252, SCRUM-254 | Por hacer | Se prevén webhooks, históricos y consulta por radicado, MessageId y CorrelationId. No equivalen a una integración operativa existente. |
| Recuperación y reenvío | SCRUM-253, SCRUM-255 | Por hacer | Distinguen reproceso de la misma operación de un nuevo envío auditado. |

**Recomendación arquitectónica:** reutilizar Email Dispatch Engine como servicio común. Gestión Respuesta debe resolver su política y solicitar el envío; el motor común debe ejecutar proveedores, registrar eventos y recuperar fallos.

Brechas concretas antes de utilizarlo como solución completa:

1. Transporte durable, consumo y recuperación de publicaciones inciertas. `MessageBus.cs` contiene un `ConcurrentDictionary`; `NackAsync` no reprograma. `ServicioDespachoCorreo` registra `persisted=true`, `recoveryRequired=true` y `publicationOutcome=unknown` cuando falla la publicación posterior al commit. No basta con reintentar indiscriminadamente la solicitud HTTP.
2. Documento definitivo y anexos: `SolicitudEnvioCorreoDto` no contiene adjuntos; SCRUM-248 los excluye expresamente. Definir entrega de la versión inmutable almacenada, autorizada y firmada cuando corresponda, límites y trazabilidad. El circuito actual no acredita el envío de ese documento.
3. Política del trámite: enlazar la decisión aprobada de `util_envio_correo_certificado` con el despacho backend. El servicio actual toma proveedor/tipo del request o del catálogo de proceso; no se encontró lectura de ese indicador en el módulo Email.
4. Integración del proveedor: validar protocolo, autenticación, identificadores y eventos reales. El prompt SCRUM-248 prepara evidencia PENDIENTE y deja reconciliación y consolidación automática fuera de alcance. SCRUM-252 propone actualizar rutas/hashes/estados; concretar obtención, validación y almacenamiento efectivo de PDF/XML y recuperación si falta el callback. No asumir que actualizar una ruta descarga o incorpora el archivo.
5. Integración documental: correlacionar envío con respuesta, versión documental, radicado y expediente resuelto. Incorporar las constancias posteriores mediante almacenamiento e incorporación idempotente; registrar la operación pendiente si no puede completarse.
6. Cierre: no equiparar EN_COLA, ENVIADO, ENTREGADO y evidencia COMPLETA. SCRUM-248 define ENVIADO como aceptación del proveedor. La decisión posterior del usuario permite terminar sin esperar confirmación, conservando seguimiento independiente por API. `WorkflowManagedResponseEvaluator` no comprueba entrega de correo.

El adaptador existente `WorkflowTaskEmailDispatchRequestFactory` usa `NOTIFICACION_TAREA_WORKFLOW`: acredita reutilización para notificaciones de tareas, no el envío formal de la respuesta al peticionario.

Orden técnico recomendado: completar persistencia/publicación durable y recuperación → adaptadores de proveedor y trabajador → webhooks, evidencias, consulta y recuperación operativa → integración con formalización, documentos y expediente → pruebas del hito de cierre aprobado. Definir primero contratos compartidos entre trabajador y adaptadores para no crear dependencias incompatibles.

Fuentes de código Erepos hermanos): `MiApp.Services/Service/Email/ServicioDespachoCorreo.cs`, `Service/Email/Queue/MessageBus.cs`, `Service/Workflow/Terminar/WorkflowTaskEmailDispatchRequestFactory.cs`, `Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs`; `MiApp.DTOs/DTOs/Email/Core/SolicitudEnvioCorreoDto.cs`; `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs`. Esta última extensión no registra IServicioColaCorreo/IMessageBus; no se encontró su registro en la búsqueda de API/Services, por lo que debe verificarse la composición del host antes de habilitar despacho.

Fuentes Jira: [sprint y base SCRUM-242]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-242), [cola SCRUM-245]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-245), [trabajador SCRUM-246]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-246), [Certicámara SCRUM-248]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-248), [webhooks SCRUM-252]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-252), [trazabilidad SCRUM-254]Ehttps://contasoftcompany.atlassian.net/browse/SCRUM-254). No se modificaron tickets. Las ampliaciones de contrato derivadas deben cumplir ERR-01 a ERR-08 y verificar consumidores y respuestas serializadas; esta exploración no certifica su cumplimiento.

## Política del formulario de formalización y corrección del correo — 2026-10-24

Consolidación solicitada por el usuario tras contrastar la grabación del popup antiguo, su código y el modal React. Las reglas siguientes son el diseño acordado para completar la implementación; no se declaran ya disponibles en las APIs ni conectadas en React.

El backend determina las obligaciones del trámite y las decisiones permitidas. React representa esas reglas y permite únicamente las modificaciones autorizadas. Una casilla deshabilitada en pantalla no sustituye la validación del servidor.

| Elemento | Regla para la implementación |
|---|---|
| Enviar respuesta por correo electrónico | Usar esta etiqueta para distinguir solicitar el envío de confirmar su entrega. El backend determina si el canal aplica y si es obligatorio u opcional según trámite y canal. El usuario no puede desactivar una notificación obligatoria. |
| Certificar digitalmente el documento de respuesta | Mantenerlo separado de seleccionar al firmante y del envío de correo certificado con Certicámara. Si la política exige firma digital, mostrar marcado y bloqueado. Permitir elección solo cuando la política lo considere opcional; ausencia de exigencia no concede por sí sola autorización. Validar de nuevo al formalizar. |
| Solicitar envío al centro de correspondencia | Derivar obligatoriedad y posibilidad de edición de la necesidad de despacho físico y de la configuración del trámite. No dejarlo como preferencia libre ni fijar un valor universal en React. |
| Correo principal del solicitante | Precargarlo desde su fuente real y mostrarlo solo lectura. Su corrección/captura pertenece a la gestión autorizada del tercero/solicitante o radicación, no a esta notificación. Después recargar el formulario. Una dirección sintácticamente válida no acredita pertenencia al solicitante. |
| Correos adicionales | Separarlos visualmente del destinatario principal y tratarlos como copias. No sustituyen silenciosamente al solicitante ni determinan la confirmación de entrega aprobada para el destinatario principal. |

Decisión posterior del usuario: se sustituye la propuesta anterior de corrección por notificación. El principal no se edita en formalización; debe corregirse en la gestión autorizada del tercero/solicitante o radicación. No se crea permiso ni auditoría adicional de corrección en este formulario. Si falta o es inválido, se informa bloqueo para el canal electrónico y se permite recargar tras corrección externa. Si cambia entre preparación y confirmación, backend exige revisión explícita; no altera silenciosamente el destino. Conservar el historial de intentos previos.

### Contraste con el comportamiento existente

- En el antiguo, `Generar_interface_confirmar_respuesta` condiciona las casillas con `estado_tipo_respuesta`: en una rama obliga al centro y permite correo; en la otra obliga al correo y permite centro. Esto acredita que existían restricciones, pero no autoriza trasladar el valor numérico legacy sin resolver su significado en el modelo nuevo.
- `event_responder_solicitud` recoge por separado firmante, tipo de respuesta, correos y las tres opciones. Puede reincorporar `CORREO_GESTION` si fue retirado y quedan otros destinatarios. El nuevo diseño debe mostrar explícitamente el destinatario principal de solo lectura y remitir su corrección a la gestión autorizada; no incorporar destinatarios de forma oculta.
- El modal React inspeccionado mantiene valores locales para las casillas y opciones fijas para firma y tipo de respuesta. Las APIs de correo, firmas y tipos de respuesta existentes son piezas reutilizables; su existencia no acredita una preparación completa ni una formalización conectada.

Fuentes contrastadas: `D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion_correspondencia/WebForm_interface_gestion_tramite.aspx` Epopup `Panel_confirma_envio_respuesta`), `Gestion/Classgestionrespuesta.vb` Efunción `Generar_interface_confirmar_respuesta`), `js/gestion_correspondencia/WebForm_interface_gestion_tramite.js` Efunción `event_responder_solicitud`), y `D:/imagenesda/React/DocuArchiCore.react/src/modules/gestionCorrespondencia/components/gestionRespuestaMainTab/modalGestionDocumento/GestionDocumentoModal.tsx`. Evidencia visual local: `C:/Users/maum_/Downloads/Grabación 2026-10-24 061334-evidencia-popup.mp4`. La grabación ilustra un caso; no demuestra por sí sola todas las combinaciones de política.

### Preparación backend y verificación pendiente

La preparación debe entregar contexto real, firmantes autorizados y selección inicial, catálogo de tipos de respuesta, correo principal y, por cada opción, valor inicial, aplicabilidad, obligatoriedad y posibilidad de edición. Estos son requisitos semánticos; los nombres y la forma del DTO deben definirse contrastando los contratos existentes, sin inventar endpoints ni duplicar consultas disponibles.

Al confirmar, el backend revalida permisos, política vigente y estado de la operación según el versionado acordado. Si hay un conflicto con lo preparado, debe comunicarlo y solicitar actualización, sin aceptar una alteración del cliente ni cambiar silenciosamente la decisión del usuario. Conservar auditoría protegida de destinatarios; no publicar direcciones en diagnósticos técnicos o logs generales.

Pruebas exigidas: opciones obligatorias no desactivables por request; opciones no aplicables rechazadas; principal solo lectura; correo ausente/inválido y consulta fallida diferenciados; copias sin sustituir principal; ausencia de actualización de maestros desde formalización; recarga tras corrección externa autorizada; conflicto por cambio del principal; conservación de intentos anteriores; cambios concurrentes de política y ausencia de destinatarios ocultos. Verificar contratos HTTP y consumidores bajo ERR-01 a ERR-08; esta documentación no acredita ejecución.

### Entrega inicial separada — actualización 2026-10-24

Orden prioritario: contrato de preparación [01-BE]E../Implementacion/BackEnd/01-BE-contratos-estados-permisos.md) → [06A-BE preparación]E../Implementacion/BackEnd/06A-BE-preparacion-formulario.md) → [11A-FE carga inicial]E../Implementacion/FrontEnd/11A-FE-preparacion-formulario.md). Sin dependencia de 02–05 ni EMAIL-SERVICE; no generar PDF, firmar, crear expediente, iniciar operación durable o enviar al abrir. La consulta no debe usar el fallback de estructura que puede actualizar la tarea. No duplicar listado/cantidad de adjuntos en la carga; se mantienen en su sección y se validan al formalizar. Confirmación deshabilitada en la primera entrega.

Etapa posterior: 02–05 y 06A verificados → [06-BE confirmación]E../Implementacion/BackEnd/06-BE-confirmacion-formalizacion.md) → [11-FE formalización]E../Implementacion/FrontEnd/11-FE-formalizacion-respuesta.md). Reutilizar políticas y contrato, revalidar autorización y datos, y fijar documentos/destinatarios en la operación real. La confirmación de entrega permanece independiente de la terminación y EMAIL-SERVICE diferido. Ver [guía]E../Implementacion/README.md) y [revisión textual]E../Implementacion/Revision/README.md); implementación/pruebas funcionales pendientes.

## Decisiones y exploraciones pendientes

Contraste posterior de las decisiones con los checkouts de backend, React, legado y prompts: [matriz de compatibilidad, brechas y orden técnico]EContraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md). Incluye las restricciones actuales de autorización por propietario, validaciones dependientes del actor, diferencia entre derivación y cierre, y reversión de estados del despacho legacy. No declara implementado el cierre por centro/batch ni el nuevo tratamiento de devoluciones.

La separación entre reglas fijas y perfil configurable, así como su configuración inicial, ya está aprobada. Falta concretar persistencia, catálogo de fuentes habilitadas, administración autorizada, versionado y momento de fijación por operación. Estos pendientes técnicos no reabren las decisiones funcionales confirmadas.

1. Completar la matriz función legacy → regla/efectos → backend → React → prompt existente → trabajo faltante, especialmente para el circuito físico.
2. Implementar y verificar la firma mediante API propia según la política ya aprobada, incluida selección de certificado del firmante y default cuando no existe asociación; concretar contrato técnico, autorización y recuperación.
3. Resolver configuración de plantilla, consecutivo y almacenamiento definitivo para los escenarios prioritarios.
4. Integrar, cuando esté implementado el servicio de correo, la separación aprobada entre terminación y confirmación; contrastar su efecto en el cálculo de tiempos existente. Para envío físico, aplicar el hito aprobado de empresa, guía y fecha de despacho registradas, dejando entrega pendiente de seguimiento; completar el contraste técnico sin confundir despacho con entrega.
5. Al integrar EMAIL-SERVICE, verificar transporte durable, trabajador, recuperación y configuración efectiva; diferir esa configuración hasta que el servicio esté implementado, sin modificar ahora sus prompts/tickets.
6. Diseñar persistencia y transiciones de la operación reutilizando lo existente; comprobar topología transaccional y recuperación de archivos.
7. Contrastar aprobación y concurrencia documental, asociación respuesta–tarea y contratos actuales de preview/terminación.
8. Convertir la propuesta en prompts de implementación solo después de contrastar los prompts ya existentes y fijar las decisiones anteriores.
9. Completar los pendientes técnicos de expediente descritos en la consolidación funcional. La precedencia, obligatoriedad de incorporación, alcance de todos los documentos y continuación sin expediente con configuración desactivada ya están definidos por el usuario.
## Cierre final de Gestión contrastado con el legado — aprobación 2026-10-24

El recorrido de referencia es Service_finalizar_tramite -> Classgestionrespuesta.Finalizar_tramite -> Solicita_actividad_workflow_final -> validación de respuesta y aprobaciones -> Terminar_Tarea_Workflow_Bacth. No es Auto_terminar_flujo_documental Eenvío a Gestión).

| Evidencia en D:/imagenesda/DocuachiNet/DocuArchiNet | Comportamiento observado |
|---|---|
| webservice/WebService_gestion_correspondencia.asmx.vb:424 | Recibe id_tarea y llama a Finalizar_tramite. |
| Gestion/Classgestionrespuesta.vb:6033 | Resuelve destino final, valida respuesta y aprobaciones pendientes, invoca motor Workflow. |
| workflow/Class_Listado_Actividades_workflow.vb:161 | SELECT Id_Actividad FROM listado_actividades_workflow WHERE actividad_final=1; ausencia bloquea, toma primera fila sin filtro de ruta ni control de ambigüedad. |
| Gestion/Classgestionrespuesta.vb:8431 | Omite obligatoriedad si usuario de Gestión es cero o no encuentra respuesta asociada a ese usuario. Es comportamiento legacy, no autorización delegada segura. |
| Gestion/Classgestionrespuesta.vb:8557 | Si respuesta obligatoria: exige RADICADO_RESPUESTA y FECHA_RESPUETA; ramas física/electrónica validan ID_IMAGEN Eplantilla). |
| Gestion/Classgestionrespuesta.vb:8625 | Bloqueo por estado_envio_correo comentado. Comprobación ID_IMAGEN_RESPUESTA=0 AND RADICADO_RESPUESTA vacío no acredita por sí sola existencia del definitivo: el radicado ya se exigió antes. |
| Gestion/Classgestionrespuesta.vb:8638 | Solo confirmación: exige FECHA_RESPUETA. No exige universalmente ESTADO_RESPUESTA=2 ni empresa/guía/fecha de despacho. |
| workflow/ClassWorkflow.vb:3234,3303,3344 | Cierra estado actual con FECHA_FIN y duraciones, inserta destino final; actualiza pendiente en la rama aplicable. |

### Regla vigente para los prompts

Formalizar y persistir respuesta -> solicitar terminación autorizada -> resolver actividad final en backend -> revalidar requisitos -> ejecutar núcleo Workflow existente. Formalizar no cierra automáticamente; seguimiento de correo/entrega continúa separado sin reabrir ni cambiar FECHA_RESPUETA o FECHA_FIN.

Distinguir dos circuitos: **cierre habitual de Gestión**, compatible con el recorrido anterior, sin requisito universal de despacho ni estado 2; y **cierre delegado centro/batch**, donde se conserva la política específica aprobada de despacho físico registrado antes del cierre. El canal físico por sí solo no debe convertir todo cierre habitual en cierre delegado. La política y autorización se resuelven en servidor, nunca mediante un selector libre en React.

Las exigencias aprobadas para la nueva formalización Edocumento definitivo, firma cuando corresponde, expediente e incorporación) siguen vigentes; no eliminar controles por debilidades del legado ni afirmar que ya estaban implementados allí. No copiar la omisión por actor como permiso para cerrar una respuesta incompleta.

Reutilizar la resolución confiable de actividad final del motor moderno en el ámbito real; no copiar SELECT primera fila ni inventar una relación de ruta inexistente. Si falta configuración o hay ambigüedad, devolver impedimento funcional seguro. React no elige ID de actividad ni Normal/Final.

Inspeccionar WorkflowTerminationPreparationResolver, WorkflowDocumentRequirementEvaluator, TransitionRuleValidator y CompleteWorkflowTaskService para integrar la satisfacción del requisito response en Final cuando el conector lo exige. No reutilizar indiscriminadamente WorkflowManagedResponseEvaluator Eenvío a Gestión), cuyo estado 2/despacho y RequiresConfirmation dependiente del actor no representan la regla universal de Final. Revalidar bajo bloqueo, conservar token/version, idempotencia y efectos. No escribir estados Workflow desde el caso de uso de formalización.

Pruebas de implementación: final ausente/ambiguo; respuesta obligatoria incompleta; solo confirmación; aprobación pendiente; cierre habitual con formalización válida sin despacho, sin estado 2 y sin confirmación electrónica; circuito delegado físico sin despacho bloqueado y completo habilitado; actor autorizado/no autorizado; concurrencia manual/batch y reintento sin doble transición. Preservar consumidores de ra_respuesta_radicado con matriz escritor/lector por campo y recorrido. Esta revisión es estática, no acredita ejecución ni configuración productiva.


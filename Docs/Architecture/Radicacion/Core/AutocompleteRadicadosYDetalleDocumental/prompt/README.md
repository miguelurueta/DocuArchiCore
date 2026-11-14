# Prompts de autocomplete, detalle y correcciones documentales

Fecha: 2026-11-06. Estado: seis prompts backend registrados en Jira y cinco frontend preparados. Implementación y aceptación pendientes. Las decisiones y verificaciones pendientes se mantienen explícitas; publicar los prompts no las convierte en decisiones resueltas.

Actualización 2026-11-14: FE-06 se añade como prompt frontend separado y autocontenido. Sólo se preparó el documento; no tiene ticket asignado ni implementación autorizada. Los cambios experimentales React fueron revertidos por instrucción del usuario.
La distribución corresponde a la [exploración consolidada, sección 12.1](../Exploracion/01-Exploracion-Consolidada.md#121-listado-consolidado-de-prompts-por-responsabilidad). Referencias compartidas: [contrato nuevo de autocomplete](../Exploracion/02-Contrato-Autocomplete-Radicados.md) y [guía frontend](../Exploracion/03-Guia-Integracion-Frontend.md).

Los cinco archivos de Frontend son autocontenidos y se ejecutarán en el workspace React donde se entreguen. Incluyen sus contratos, reglas, ejemplos y pruebas directamente, sin enlaces al índice, exploración, normas, prompts backend o herramientas de este repositorio. Cada archivo puede copiarse individualmente. Este índice y los documentos de exploración sirven a la coordinación, no son dependencias de ejecución de los prompts frontend.

## Listado y dependencias

| Prompt | Responsabilidad | Dependencia |
|---|---|---|
| [BE-01 — Resolución documental compartida](Backend/BE-01-resolucion-documental-compartida.md) | Resolver tabla e identidad documental explícita e histórica; consumir el selector operativo compartido. | BE-06, SCRUM-496. |
| [BE-02 — Corrección de consultas de Consulta Previa](Backend/BE-02-consultas-consulta-previa.md) | Corregir listado, conteo, detalle y autocomplete de campos, preservando contratos. | BE-01. |
| [BE-03 — Corrección de anexar expediente y relacionar radicados](Backend/BE-03-anexar-y-relacionar.md) | Corregir anexar/relacionar y sus escrituras/transacciones. | BE-01. |
| [BE-04 — Corrección de identidades al copiar datos](Backend/BE-04-identidades-copiar-datos.md) | Corregir origen semántico de IDs al preparar copia de remitente/destinatario. | BE-01, BE-02; coordinación con FE-04. |
| [BE-05 — API nueva de autocomplete, contrato y errores](Backend/BE-05-autocomplete-radicados.md) | Crear autocomplete independiente con contrato, validación y errores. | BE-01; contrato v1. |
| [BE-06 — Corrección de plantilla predeterminada por dirección](Backend/BE-06-correccion-plantilla-predeterminada.md) | Corregir el selector único por dirección y sus diez consumidores; entregar contrato interno a BE-01. | Política 7.1 y auditoría; se ejecuta primero. |
| [FE-01 — Integración del autocomplete de radicados](Frontend/FE-01-integracion-autocomplete.md) | Conectar transporte/hook y AppInputTags con el endpoint nuevo. | BE-05; coordinación con FE-02/05. |
| [FE-02 — Presentación y administración de relaciones](Frontend/FE-02-presentacion-y-relaciones.md) | Presentar sugerencias y administrar relaciones, IDs, eliminación y modalidad existente. | FE-01, BE-05; coordinación con FE-03/05. |
| [FE-03 — Consulta y presentación del detalle existente](Frontend/FE-03-detalle-radicado.md) | Incorporar Ver detalle y normalizar Campos del contrato existente. | BE-02; selección de FE-02. |
| [FE-04 — Consumo de referencias corregidas al copiar datos](Frontend/FE-04-referencias-copiar-datos.md) | Consumir referencias corregidas y conservar nombre/ID hasta el request final. | BE-04 y sus muestras HTTP. |
| [FE-05 — Concurrencia, selección explícita y accesibilidad](Frontend/FE-05-concurrencia-y-accesibilidad.md) | Completar y verificar concurrencia, selección explícita, foco y accesibilidad. | Transversal desde FE-01..04; verifica su integración. |
| [FE-06 — Operadores de selección de Consulta Previa](Frontend/FE-06-operadores-seleccion-consulta-previa.md) | Conservar el operador de estructura al serializar filtros simples de ambos desplegables. | Contrato de estructura/query de BE-02 (SCRUM-492); ejecución frontend separada. |

BE-05 mantiene juntos el endpoint nuevo, su contrato y sus errores. Los demás prompts conservan responsabilidades separadas. Los IDs identifican prompts, no tickets SCRUM; la matriz BE/FE de la exploración identifica pruebas en un espacio distinto. Escribir Prompt BE-01 o Prueba BE-01 al citar para evitar confusiones.

## Registro Jira backend

Proyecto Jira: DocuAchiCore (SCRUM). Sprint: CORRECION-RADICACION, ID 1892. Registro realizado con el comando local opsxj:jira-batch, plan 060a043a-2c3e-44d6-81d6-5c23c33e106d. Se verificaron contenido íntegro, destino y cinco dependencias; no se inició el sprint ni se ejecutaron implementaciones/E2E. Los prompts frontend no se publicaron.

| Prompt | Ticket |
|---|---|
| BE-01 — Resolución documental compartida | [SCRUM-491](https://contasoftcompany.atlassian.net/browse/SCRUM-491) |
| BE-02 — Consultas de Consulta Previa | [SCRUM-492](https://contasoftcompany.atlassian.net/browse/SCRUM-492) |
| BE-03 — Anexar y relacionar | [SCRUM-493](https://contasoftcompany.atlassian.net/browse/SCRUM-493) |
| BE-04 — Identidades al copiar datos | [SCRUM-494](https://contasoftcompany.atlassian.net/browse/SCRUM-494) |
| BE-05 — Autocomplete nuevo | [SCRUM-495](https://contasoftcompany.atlassian.net/browse/SCRUM-495) |
| BE-06 — Plantilla predeterminada por dirección | [SCRUM-496](https://contasoftcompany.atlassian.net/browse/SCRUM-496) |

La [evidencia de registro](Revision/registro-jira-backend.json) conserva hashes, claves, revisión textual, destino y resultado de verificación. BE-01 bloquea BE-02/03/04/05; BE-02 también bloquea BE-04. BE-06 conserva su independencia declarada. Se agregaron dependencias explícitas en metadata local, sin inferirlas por numeración. BE-06 se compactó para el límite ADF del publicador, manteniendo intactas las matrices PD/E2E por servicio y conservando sus cuatro escenarios transversales.

El 2026-11-11 el usuario acordó ejecutar primero BE-06 (SCRUM-496) y después BE-01 (SCRUM-491). BE-06 entrega el selector operativo único por dirección y BE-01 reutiliza su contrato interno para esa selección; su resolución por ID explícito conserva tabla, identidad e históricos. La dependencia adicional SCRUM-496 → SCRUM-491 y las actualizaciones verificadas de ambos tickets se documentan en la [evidencia de coordinación](Revision/actualizacion-jira-be01-be06-2026-11-11.json). El registro inicial conserva sus cinco vínculos históricos.

## Reglas de coordinación

1. BE-01 entrega resolución/documentación interna reutilizable de tabla e identidad explícita e histórica. Para selección operativa consume el contrato de BE-06, ejecutado previamente. Sus consumidores conservan transacciones, identidad y comportamiento propio; no duplicar resolvedores por endpoint.
2. BE-02 entrega el detalle corregido manteniendo ruta, parámetros y JSON públicos. FE-03 lo adapta en React. No crear otra API de detalle.
3. BE-04 y FE-04 acuerdan referencias y whitelists antes de aceptar el recorrido de copia. No aplicar una inversión de columnas universal ni inferir IDs de nombres.
4. BE-05 entrega contrato HTTP y muestras reales a FE-01/02. React puede preparar trabajo independiente con fixtures fieles, sin declarar integración real ni poner mocks en producción.
5. FE-01 conecta búsqueda/transporte y FE-02 presentación/relaciones sobre el mismo AppInputTags y estado canónico. No reconstruir la modalidad calculada ni los checkboxes retirados.
6. FE-05 verifica y completa garantías compartidas desde el inicio, sin segundo hook/normalizador. Las pruebas focales de cada prompt siguen siendo obligatorias.
7. El contrato y la guía son referencias de coordinación. Los prompts frontend incorporan directamente la información de consumo necesaria. Si una implementación acredita un cambio necesario, revisar compatibilidad y actualizar contratos, documentos y contenido embebido de los prompts afectados; no mantener versiones contradictorias.
8. La política de plantilla activa por dirección no autoriza nuevos parámetros HTTP ni cambios frontend en APIs existentes. BE-01 solo propaga dirección internamente cuando su origen backend esté acreditado; registrar los consumidores sin fuente inequívoca como pendientes. El tipo del autocomplete nuevo conserva el contrato propio ya acordado. Véase exploración 7.1.
9. Según aclaración del usuario, el destino contempla ambas direcciones y saliente aún no está implementado. Para el flujo entrante actual, registrar su dirección como contexto interno explícito, conservando HTTP; mantener el resolver común capaz de ambas direcciones. La integración futura saliente debe definir su fuente de contexto antes de reutilizar rutas genéricas, sin reemplazar identidades documentales persistidas ni agregar ese desarrollo incidentalmente.
10. BE-06 adopta la política en el selector default y sus diez consumidores; BE-01 conserva tabla/identidad documental. Reutilizar capacidad común sin implementaciones divergentes. BE-06 exige E2E-PD-01..14: HTTP autenticado/base real para cada servicio, las once combinaciones HTTP, recorrido integrado y escenarios transversales; inventario, mocks y omisiones no son E2E ejecutadas. Mantiene rechazos/transiciones vigentes de enviar/tomar y no habilita operaciones históricas adicionales. Administrar la activación/exclusividad persistente de configuración requiere entrega propia; detectar duplicidad en consulta no certifica esa administración.

## Pendientes que deben cerrarse en los prompts afectados

- Las referencias históricas de código React de la exploración conservan su ruta original, no disponible durante la validación anterior. Esto no fija el destino de ejecución: los prompts frontend operan sobre el workspace React donde se entreguen y registran su versión local.
- Política de dirección y plantilla activa aprobada en exploración 7.1: Tipo_Plantilla=RADICACION ENTRANTE/SALIENTE y una única activa por tipo, coherente con la marca default. BE-06 corrige el selector default y sus diez consumidores; BE-01/05 respetan la misma garantía en su alcance documental. Verificar la configuración real y preservar la resolución histórica. El mantenimiento de activación/exclusividad persistente permanece separado. Prohibido deducir dirección desde modalidad o interna/externa.
- Origen de campos por tabla, identidad y longitudes compatibles con el detalle: BE-01/02/04/05 y consumidores correspondientes.
- Acceso visible a acumulación de relaciones manteniendo el bloqueo acordado: FE-02, coordinado con FE-01/05. La capacidad append interna no acredita una interacción expuesta.
- Política al cambiar plantilla con vínculos confirmados: FE-02/05. Cancelar una petición no decide por sí solo conservar o eliminar relaciones.
- Compatibilidad de NombreCampoIdDestino, whitelist y ausencia/inactividad de referencias: BE-04/FE-04.
- Test focal del indicador de modalidad que falló por esperar una etiqueta externa dentro del nodo de estado: revisar en FE-02/05, conservar el resultado histórico y ejecutar la corrección antes de aceptarla.

Resolver verificaciones técnicas con inspección/evidencia; no inventar valores ni decisiones funcionales. Si hace falta una decisión de producto, presentar el caso concreto y continuar tareas independientes. La aprobación del listado no acredita implementación, ejecución de los once prompts ni autorización para modificar datos históricos.

## Normas, trazabilidad y verificación

Los prompts backend transportan explícitamente [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Por instrucción expresa del usuario, los frontend no dependen de esas rutas: incluyen las obligaciones de consumo seguro, compatibilidad, documentación y pruebas pertinentes, y leen únicamente las instrucciones locales de su workspace React. Cada implementación conserva carpeta propia por SCRUM real y trazabilidad de su entrega.

La [revisión local](Revision/README.md) conserva revisiones textuales backend y los resultados históricos de frontend anteriores a su conversión autocontenida. La versión frontend vigente se comprueba por portabilidad, contratos embebidos, alcance y criterios de aceptación; los FAIL históricos no se atribuyen a textos nuevos ni se presentan como PASS. Ninguna revisión textual certifica implementación, compatibilidad runtime o ejecución de las pruebas exigidas.

## Cierre remoto vigente de SCRUM-485

159/159. Cinco PRs backend mergeadas; archivo https://github.com/miguelurueta/DocuArchiCore/pull/760 verificado en origin/main y Jira confirmado. Cinco repos PRIVATE. React fuera; SCRUM-487 global4.3/4.5 pendientes. Los recuentos y bloqueos de las notas históricas siguientes conservan sus fechas y no sustituyen este cierre. El directorio activo del checkout compartido se conserva como seguimiento local; la fuente operativa de verdad es openspec/changes/archive/2026-11-06-scrum-485-radicacion-coreecion-propietario-workflo.

## Secuencia vigente de publicacion backend485+487

La dependencia existente SCRUM-487 autoriza el impacto de implementacion API/Models con sus cambios reales; no se crean PR vacias de trazabilidad. Orden Models -> Repository -> Services -> API -> Core, con merge verificado de cada predecesor. DTOs/Abstractions conservan versiones fijadas sin PR ni cambio de visibilidad. React fuera. Ventana publica autorizada expresamente por el usuario, con restauracion PRIVATE al finalizar incluso si falla. La planificacion historica traceability_only de API/Models queda sustituida para esta composicion compatible.

# Repo Impact Plan Template

Alcance vigente: backend solamente, por instrucci?n ?react no?. El incidente de parser React queda externo y no bloquea el cierre backend. Persisten integraci?n can?nica de commits485+487, dependencias API/Models del consumidor y revisi?n final por commits antes de10.5. No se aprueba frontend ni se modifican sus archivos. Las copias documentales de los bundles son instant?neas anteriores a esta decisi?n; conservar sus hashes y aplicar la decisi?n vigente del coordinador al preparar el contexto final.

## Estado vigente de integración y traspaso

156/159 tareas completas. [Candidato485+487 y paquete QA](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/49-Integracion-Compatible-Y-Paquete-QA.md) conservados. La [captura302](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/50-Captura-302-Y-Bloqueo-Consumidor-React.md) confirma el bloqueo de parseo de la política en React; se conserva un prompt externo de corrección, sin editar ese repo ni reabrir30.8–30.11.13pruebas directas del GET aprobadas; no acreditan integración UI.20.5,10.5 y10.6 pendientes por corrección/aceptación del consumidor, adopción completa de versiones compatibles en ramas/PR y revisión final. Las matrices y notas posteriores conservan sus fechas y límites históricos.

## Ampliación de impacto RQ-28 — 2026-11-05

Prevalece únicamente para D-28/RQ-28 sobre las matrices históricas que clasificaban React como solo consulta: Services implementará resolución de modalidad; Repository verificará/preservará ambos vínculos; React implementará mapper, formulario sin casillas y fallbacks confirmados. Coordinador contiene plan, pruebas y evidencia propia SCRUM-485. API/DTOs/Models permanecen como contratos a inspeccionar, sin nuevos endpoints/campos obligatorios previstos. Secuencia: auditar configuración/consumidores → backend compatible y pruebas → integración React y pruebas → E2E cuatro combinaciones una a una autorizadas → revisión incremental. Prompt preparado en `Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/PromptFront/01-separar-clasificacion-y-modalidad-radicacion.md`. Tareas30.1..30.16 pendientes; sin cambios productivos ni sincronización externa ejecutados por esta planificación. Transportar normas ERR/LEG/DOC y evidencia a hermanos; esta ampliación debe declararse en la orquestación/revisión antes de implementar/publicar, sin reutilizar una aprobación previa como aprobación del nuevo alcance.

Use this template at the start of each Jira ticket (`SCRUM-485`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-485`
- Summary: `RADICACION-COREECION-PROPIETARIO-WORKFLOW`
- Coordinator change: `openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Dependencia compatible backend de SCRUM-487 requerida por SCRUM-485; cambios reales documentados y revisados, sin nuevo contrato HTTP | pending | https://github.com/miguelurueta/DocuArchi.Api/pull/257 | done | archived |
| DocuArchiCore | yes | implementation_required | Pruebas, documentación, evidencia y reconstrucción final | pending | https://github.com/miguelurueta/DocuArchiCore/pull/759 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | done | archived |
| MiApp.Services | yes | implementation_required | Owner correction plus preparation, active-state coordination, operational dates and deadline scope extension. | done | https://github.com/miguelurueta/MiApp.Services/pull/330 | done | archived |
| MiApp.Repository | yes | implementation_required | Context plus atomic active-state check, dynamic data, response, flags, dates and audit scope extension. | pending | https://github.com/miguelurueta/MiApp.Repository/pull/219 | done | archived |
| MiApp.Models | yes | implementation_required | Dependencia compatible backend de SCRUM-487 requerida por SCRUM-485; cambios reales documentados y revisados, sin nuevo contrato HTTP | pending | https://github.com/miguelurueta/MiApp.Models/pull/140 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-485` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Traspaso de SCRUM-485

Alcance autorizado: Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs y Errors; Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs. Conservar INSERT de tareas y APIs públicas. Aplicar explícitamente AGENTS.md del coordinador, Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08) y BE-12 Docs/Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md. Evidencias: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias. Registrar commits probados finales; estos requisitos no se heredan por proximidad entre repos. Integrar Repository → Services → coordinador, con reconstrucción final completa. No tocar cambios locales previos de API ni rama DTOs ajena.

## Commits locales probados

Los commits/resultados siguientes corresponden al alcance original. No acreditan la ampliación D-08..D-15, pendiente desde el 2026-11-01.

- MiApp.Repository: 4976ad4b255550b42249c58f4b270d1a0724e281.
- MiApp.Services: 0617fb8 (corrección principal), seguido de 2577b9804b4b98140b6755c5a15ddb87eb3660d5 como implementación final probada.
- Suite final: 133 aprobadas, sin omisiones. E2E real posterior aprobado en las bases DA/WF actuales del equipo de pruebas: HTTP 200, propietario 137/actividad 91 del actor 141 y responsable destinatario 144. Evidencia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/e2e-base-local-actual.json. Alta conservada para ampliar escenarios: radicado interno 991, estado 272, tarea 1088. Publicación y validaciones remotas se registran por separado; no se declara merge.

## Traspaso ampliado autorizado el 2026-11-01

La restricción de archivos del traspaso original se amplía únicamente para D-08..D-15: Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs, TomarRadicadoPendienteService.cs, FechaLimiteRespuestaService.cs, preparación de relaciones dinámicas y errores afectados; Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs, TomarRadicadoPendienteRepository.cs, builders de plantilla/general/estado/respuesta/log y PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs. RegistroRadicadoTareaWorkflowRepository.cs y DateHelper existente solo si el paso interno de datos/fecha lo requiere, conservando contratos públicos y sin nuevo reloj transversal. Interfaces y pruebas de esos consumidores se actualizan juntas.

Fuente: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/10-Ampliacion-Correcciones-Alta-Radicacion.md y design/refinement/spec/tasks del cambio. Incluir expresamente AGENTS.md del coordinador, Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). Reutilizar mecanismos existentes y conservar evidencia por requisito en la misma carpeta SCRUM-485/Evidencias, con commits y hashes probados. No renombrar históricos intactos, migrar APIs en general, cambiar esquemas ni prometer atomicidad distribuida.

Pruebas focales primero y nuevo E2E comparativo después, sobre DA/WF actuales del equipo sin Docker. BE-13 y Prompt 18 no se absorben. TipoRadicado válido y selección moderna se conservan. API/DTOs/Models/React siguen como consulta sin PR vacía. La revisión arquitectónica global vuelve a pendiente, con copia de la anterior en Evidencias/architecture-review-alcance-original-2026-11-01.json. Publicación continúa detenida hasta completar la ampliación y levantar expresamente esa detención; no ejecutar orchestrate:new/publish como mecanismo de sincronización de esta planificación.

## Traspaso aplicado y verificado — 2026-11-02

Catorce fuentes modificadas en MiApp.Repository/MiApp.Services, sin commits de ampliación todavía. Aplicar expresamente [AGENTS.md](../../../AGENTS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Las normas del coordinador no se heredan a los hermanos.

Procedencia, fuentes exactas, binarios reconstruidos, comandos y resultados: [verificacion-fuentes-finales-2026-11-02.json](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/verificacion-fuentes-finales-2026-11-02.json). Base Repository 4976ad4b255550b42249c58f4b270d1a0724e281; base Services 2577b9804b4b98140b6755c5a15ddb87eb3660d5. No presentar esos commits como si contuvieran la ampliación local.

153 focales y 11 MySQL local aprobadas; ERR por requisito y LEG por miembro en architecture-review.json. Repetir la aceptación real sobre tablas DA/WF antes de aprobar integralmente. Nuevo E2E pendiente de preparar la entrada comparable y TipoRadicado; configuraciones restantes explícitas. Rectificación del usuario: PLACA no depende de interna/externa y se retira el supuesto defecto de modalidad. No modificar filas históricas ni absorber BE-13/Prompt 18. Conservar los cambios previos de API y la rama DTO ajena. Publicación y merge siguen detenidos.


## E2E comparativa real posterior — 2026-11-02

Entrada positiva reutilizada del caso legacy 0100 con TipoRadicado y PLACA del fixture moderno 0098 declarados por separado. Altas 0101/0102 conservadas (tareas 1092/1093); secuencia 200/400 activo/200 pendiente/200 nueva alta. 37 comprobaciones aprobadas y dos búsquedas reales contra el repositorio; ocho grupos/171 columnas comparadas, siete diferencias residuales documentadas, histórico 0100 sin cambios. Evidencia y hashes: 13-E2E-Real-Comparacion-Legacy.md y expansionPositiveE2E de architecture-review.json. Tareas 84/88; perfiles restantes y revisión integral pendientes. Fuentes de ampliación aún sin commit. Publicación y merge siguen detenidos.


## Retoma de compatibilidad de auditoría

Aplicada únicamente en Repository/RegistroLogRespuestalBuilder: fecha y hora completas invariantes en HORA_REGISTRO del instante compartido. 3 casos rojos antes de corregir, 59 verdes focales después, 20 comprobaciones E2E reales y alta 2600456700103/tarea 1094 conservada activa. 0102 pasó a pendiente por API con guardia del fixture intacto; 0100 sin cambios. Evidencia: 15-Correccion-Fecha-Auditoria-Legacy.md y correccion-fecha-auditoria-2026-11-02.json. Marcador no alterado: dependencia y traspaso al Prompt 18 en 16-Dependencia-Marcador-Con-Terminacion.md. LEG57/DOC370 vigentes. No publicación, merge ni commits nuevos por esta retoma.


RQ-27 planificada por solicitud del usuario: tareas29.1..29.15 pendientes; contrato/configuración compatible, referencias canónicas, Q04 completo, ERR/LEG/DOC y E2E real negativa/positiva/comparación legacy/manual. Documento30 y evidencia plan-radicacion-relacionada-rq27.json. Sin cambios productivos, nueva alta ni nuevas subtareas Jira. Los cinco pendientes globales previos se conservan.

Referencia legacy RQ-27 disponible:2600576700116 relacionado a2600576700082, comprobada con SQL de solo lectura. Documento31 registra trámite TUTELAS3 y vencimiento11-04 frente a captura diferente, sin atribuir causa. No se ejecutó nueva alta moderna ni se completaron tareas29; comparación E2E sigue pendiente.


RQ-27: código y pruebas aplicados,29.1..29.12 completas. Fixture real0117/1010/290/1104/relación2 conservado asignado; comparación exacta fallida por inversión de IDs del arnés, ya corregido. Autorización pendiente antes de enviar ese fixture a pendiente y registrar caso correcto. Fuente documental32 y evidencia implementacion-relacionados-rq27.json; no publicación.


RQ-27 E2E corregida aprobada tras autorización:0117a pendiente mediante API;0118asignado, relación3 con0082 y tarea1105.37checks,9tablas/178columnas, referencias intactas.29.13/29.15 completadas,29.14manual pendiente. Evidencias actualizadas; sin commits/publicación/merge.

RQ-27 aceptación del usuario: mensaje literal «aprobado», posterior al resultado corregido2600576700118 relacionado con2600576700082, tarea1105/relación3.29.14 cerrada por aceptación del resultado presentado; no se especificó módulo ni observación UI, carga o terminación. Evidencia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/aceptacion-usuario-relacionado-0118-rq27.json. Las29.1..29.15 quedan completas; se conservan10.5,10.6,19.4,20.5 y22.4. Sin escrituras de negocio ni publicación en este cierre de aceptación.

Ronda final por aprobación del usuario (19.4/RQ-15): prueba1/flujo aprobada para ejecución con «aprobada». Creó2600466700119/doc1012/DA292asignado0/WF1106;21checks y HTTP200/200,100columnas con29diferencias explicadas. Resultado pendiente de revisión del usuario; no ejecutar caso2 sin aprobación. Documento33 y evidencia regresion-final-01-flujo-e2e-real.json. No se cierra19.4 ni se modifica la aplicación.

Regresión final19.4: usuario aprobó caso1 y confirmó envío por flujo; lectura posterior DA292=2. Autorizó siguiente caso2/ruta, creado2600466700120/doc1013/DA293asignado0/WF1107. 23checks, HTTP200/200 y100columnas con diferencias explícitas sin pendientes de clasificación. Resultado del caso2 pendiente de aprobación; caso3 no autorizado. Documento33 y regresion-final-02-ruta-e2e-real.json.

Regresión final19.4: usuario confirmó caso2 con mensaje literal «aprobada se envio a ruta», radicado2600466700120/WF1107. Aceptación registrada por separado; lectura DA293=2. Casos1 y2 aceptados; caso3 pendiente de autorización. No se ejecutó POST de terminación ni se crearon radicados en este registro de aceptación.

Regresión final19.4: usuario autorizó caso3 con «autorizado». SOLICITUD/modalidad1 creó2600456700121/doc1014/WF1108;21checks aprobados,HTTP200,cero estados DA,marcadorWF0,selecciónNULL,respuesta vinculada. Comparación contra captura moderna0115:159columnas,28diferencias explicadas,0sinexplicar; no es comparación legacy. Resultado pendiente de revisión manual; caso4 no autorizado. Documento33 y regresion-final-03-workflow-e2e-real.json.

Regresión final19.4: usuario respondió «aprobado» al resultado del caso3 y la solicitud de comprobarWF1108/radicado2600456700121 en Workflow. Aceptación registrada con su alcance real; no confirma carga, selección ni terminación. Casos1..3 aceptados; caso4 pendiente de autorización. Sin escrituras de negocio.

Regresión final19.4: usuario autorizó caso4/DEMANDAS/modalidad3. Creado2600456700122/doc1015/DA294asignado0,task0;21checks y HTTP200,sin Workflow ni solicitud/auditoría de respuesta. Contra legacy0110:60columnas comunes,18diferencias explicadas; ausencia de respuesta es política aprobada, no columnas comparadas ficticias. Sin carga documental, pendiente, toma o cierre. Caso4 pendiente de revisión; caso5 no autorizado. Documento33 y regresion-final-04-soporte-e2e-real.json.

Regresión final19.4: usuario respondió «aprobado» al resultado del caso4/2600456700122/DA294 y la solicitud de comprobar su asignación en Radicación. Aceptación registrada sin atribuir carga documental, pendiente ni cierre. Casos1..4 aceptados; caso5 pendiente de autorización. Sin escrituras de negocio.

Regresión final19.4: usuario autorizó caso5 sin/con expediente. Negativo HTTP400/RADICACION_EXPEDIENTE_REQUIRED con snapshot idéntico; positivo2600456700123/doc1016/DA295asignado0/WF1109,exp647abierto.22checks,HTTP200 y171columnas contra captura moderna0114:34diferencias explicadas,0sinexplicar. No es comparación legacy ni prueba de carga documental. Hallazgo de propagación durante almacenamiento del documento27 permanece separado. Caso5 pendiente de revisión; caso6 no autorizado.

Regresión final19.4: usuario confirmó caso5 con «aprobado enviado a gestion», radicado2600456700123/DA295/WF1109/exp647. Lectura DA posterior=2. Envío a Gestión atribuido al usuario; agente sin POST de terminación ni carga. Casos1..5 aceptados; caso6 pendiente de autorización. Hallazgo de propagación documental no cerrado.

Regresión final19.4: usuario autorizó caso6/relacionado. Dos negativos400/NOT_FOUND e INCONSISTENT con snapshot sin cambios; alta2600576700124/doc1017/DA296asignado0/WF1110/relación4,hijo0082/doc975.37checks y178columnas con diferencias explícitas contra legacy0116,0sinexplicar. Una relación y un incremento de consecutivo; referencias intactas. Caso6 pendiente de revisión; caso7 no autorizado. Documento33 y regresion-final-06-relacionado-e2e-real.json.

Regresión final19.4: usuario solicitó «confirma por mi» para caso6. Verificación independiente de solo lectura confirmó relación4, padre1017/2600576700124 e hijo975/2600576700082, plantilla67 en ambos, índices generales únicos y vínculoDA296/WF1110; estado DA observado=0. Evidencia regresion-final-06-verificacion-delegada.json. No es aprobación humana ni prueba UI; caso7 no autorizado. Sin escrituras de negocio.

Regresión final19.4: tras verificación delegada, el usuario confirmó caso6 con «aprobada enviada al usuario», radicado2600576700124/DA296/WF1110/relación4. Lectura DA posterior=2. La verificación anterior con estado0 se conserva como captura histórica. Envío atribuido al usuario, sin POST del agente ni comprobación del receptor final por esta lectura. Casos1..6 aceptados; caso7 pendiente de autorización.

Regresión final19.4: usuario autorizó caso7/alta normal única. Creado2600456700125/doc1018/DA297asignado0/WF1111;nuevo1,exp0,relaciones0.29checks,HTTP200/200,171columnas contra captura inicial legacy0100:52diferencias explicadas y0sinexplicar. Fechas actuales/API y asunto único explícitos; referencia actual intacta. Sin carga, pendiente, toma o terminación. Caso7 pendiente de revisión; caso8 no autorizado. Documento33 y regresion-final-07-normal-e2e-real.json.

Regresión final19.4: usuario autorizó caso8 sobre el fixture7/2600456700125,doc1018/DA297/WF1111. APIs0→1→0 con HTTP200/200,mismoID/misma tarea,WorkflowFueCreado=false;8grupos/171columnas finales idénticos y contadores declarados intactos. Sin alta,carga o cierre. Continuidad7 autorizada sin UI inventada; caso8 pendiente de aprobación. Ocho escenarios automáticos ejecutados; cinco pendientes globales conservados. Documento33 y regresion-final-08-pendiente-retoma-e2e-real.json.

Usuario confirmó «aprobado» tras caso8 y resumen de la ronda. Cerrada aceptación técnica de los8escenarios/194comprobaciones de las ejecuciones finales; caso7 cubierto como resultado técnico, sin UI inventada. Resumen regresion-final-ronda-aprobada.json y aprobación8 separados. No se cierra19.4 ni los otros cuatro pendientes globales; sin autorización de publicación o merge. Sin escrituras de negocio en este cierre documental.

Revisión integral posterior a la ronda:19.4 completada por conciliación de63filas/6tipos con8casos aceptados y57tipos No ejecutados explícitos; no certifica todo el catálogo. Revalidación92miembrosLEG,28pruebasresolver y8provisioner;28PASS incluyen rechazo manual de marcador1, no aceptación487. Jira487 Por hacer;22.4 y20.5 no aprobables,10.5/10.6 pendientes. Quedan4tareas. Ver documento34 y revision-integral-posterior-ronda-e2e.json. Sin publicación, merge o nuevas escrituras de negocio.

Retoma RQ-28,2026-11-05: React solo lectura por instrucción del usuario, cambios propios retirados y sin implementación frontend. Backend30.1..30.6, preparaciónAPI30.12 y dependencia técnica22.4 verificados. Primera E2E nueva2600456700135/DA307/WF1120:35controles, un POST200, Nuevo1 e INTERNA2 independientes. Conservado asignado0; aceptación del usuario y otros3casos pendientes. Evidencia propia en documento41/rq28-retoma-backend-resumen.json. No repetir el POST; intención COMPLETED. Sin publicación, merge ni Jira.

El usuario informó «enviada a pendiente» para2600456700135. Verificación SELECT: DA307estado1, documento1028/tarea1120 conservados, cero activos del radicador27/plantilla67 y ocho grupos DA/WF con hash idéntico al alta. Solo cambió estado en DA.8controles aprobados; agente no ejecutó POST de pendiente ni nueva alta. Se solicitó autorización explícita por caso para Anexo295/exp647; no se deduce del aviso de pendiente. Evidencia rq28-e2e-01-pendiente-verificado.json.

Avance individual30.13/RQ-28: usuario «autorizado» para Anexo295/exp647. Una alta API real Production creó2600456700136/doc1029/DA308asignado0/WF1121/estado2809.36controles, GET/POST200 y un intento. EntradaNuevo1 con expediente validado se persisteAnexo2, manteniendoINTERNA2, cero relaciones y maestro647/referencias intactos. IntenciónCOMPLETED; preflight repetido bloqueado con ceroPOST. Documento42 y rq28-e2e-02-resumen.json. No completar30.13 globalmente: Relacionado/Ambos y aceptación pendientes. Sin React, cargas, pendiente, toma, terminación, publicación, merge ni Jira.


El usuario informó «enviado a pendiente» para2600456700136. Verificación SELECT:DA308estado1, mismo documento1029/WF1121, expediente647 y modalidadAnexo2 conservados; cero activos radicador27/plantilla67. Nueve controles aprobados, ocho grupos documentales/Workflow con hash idéntico al alta y solo cambio de estadoDA. Transición atribuida al usuario; agente sin POST. Evidencia rq28-e2e-02-pendiente-verificado.json. Relacionado3/2600576700082 preparado en solo lectura, autorización individual solicitada, no inferida del aviso de pendiente.

Avance individual30.13/RQ-28: usuario «autorizado» para Relacionado/TUTELAS3 hacia2600576700082, sin expediente. Una alta Production creó2600456700137/doc1030/DA309asignado0/WF1122/estado2810;37controles, GET/POST200 y un intento. EntradaNuevo1 y referencia sinIDs se persisteRelacionado3/INTERNA2 con relación5, nuevo padre1030/plantilla67 e hijo975/plantilla67. Referencias documentales/maestro intactos; intenciónCOMPLETED y preflight repetido bloqueado con ceroPOST. Documento43 y rq28-e2e-03-resumen.json. SoloAmbos queda sin autorizar/ejecutar; aceptación y30.13 global siguen pendientes. Sin React, cargas, pendiente, toma, terminación, publicación, merge ni Jira.


El usuario informó «lo envie a pendiente» para2600456700137. Verificación SELECT:DA309estado1, documento1030/tarea1122/relación5 hacia2600576700082 conservados; modalidadRelacionado3/INTERNA2, sin expediente. Diez controles aprobados, ocho grupos DA/WF con hash idéntico al alta y solo cambio de estadoDA; cero activos radicador27/plantilla67. Agente sin POST. PreflightAmbos pasó9controles sin POST; autorización individual solicitada, no inferida del aviso. Evidencias rq28-e2e-03-pendiente-verificado.json y rq28-e2e-04-preflight-ambos.json.

Cuarta ejecución individual30.13/RQ-28 autorizada: Ambos/TUTELAS_CAMARA295 con exp647 y referencia2600576700082. API Production creó2600456700138/doc1031/DA310asignado0/WF1123/estado2811;38controles, GET/POST200 y un intento. EntradaAnexo2 se persisteRelacionado3/INTERNA2 conservando expediente647 y relación6 hacia hijo975/plantilla67. Referencias documentales/maestro intactos; intenciónCOMPLETED y preflight repetido bloqueado con ceroPOST. Documento44 y rq28-e2e-matriz-cuatro-casos.json reúnen las cuatro ejecuciones positivas. No más altas autorizadas; aceptación del último registro y30.13 global/revisiones pendientes. No cerrar SCRUM por este PASS; sin React, cargas, pendiente, toma, terminación, publicación, merge ni Jira.


El usuario informó «enviado a pendiente» para2600456700138. VerificaciónSELECT:DA310estado1, documento1031/tarea1123, expediente647 y relación6 hacia2600576700082 conservados.11controles aprobados; ocho grupos DA/WF con hash idéntico al alta y solo estadoDA cambiado. Lectura conjunta confirma los cuatro casos0135..0138 pendientes1 con sus mismos IDs documento/tarea y cero activos radicador27/plantilla67. Transición atribuida al usuario, sin POST del agente. Evidencia rq28-e2e-04-pendiente-verificado.json y matriz actualizada sin alterar resultados originales. La etapa de cuatro altas positivas y sus envíos a pendiente quedó verificada;30.13 global y revisión final permanecen pendientes, sin autorizar nuevas altas ni publicar/mergear/modificarReact.


Revisión final local RQ-28: documento45 y Evidencias/rq28-revision-final-backend.json. HTTP/servicio178PASS+12omitidas; componentes100PASS; campos/PLACA26PASS (no sumar casos solapados). LEG132 sin hallazgos, DOC517símbolos/27archivos/4diagramas/11casos aprobado solo local. Se corrigieron expectativas de pruebas y sintaxis Mermaid, sin producción adicional ni nuevos radicados. Tareas30.7/30.14/30.15 verificadas;30.13negativos E2E de negocio,30.8–30.11React,20.5/30.16 y publicación pendientes. Los cuatro registros0135..0138 continúan pendientes1 por acción del usuario. Revisión globalpending, no React, commit/push/merge ni Jira.

Retoma2026-11-06: negativo RQ-28 de expediente obligatorio ausente aprobado por API Production/login/DA-WF reales: HTTP400/RADICACION_EXPEDIENTE_REQUIRED,16controles, un POST y cero altas. Capturas/consecutivos intactos y cuatro casos0135–0138 conservados pendientes1. Se preservan intento previo fallido por Windows EventLog sin POST y guarda de reenvío rechazada antes de consultas/login/POST. Documento46 y Evidencias/rq28-e2e-negativa-expediente-resumen.json. La revisión efectiva concilia los nueve pendientes actuales, retirando22.4 de la lista vigente sin borrar su antecedente.30.13 sigue parcial; no React, publicación, merge ni Jira.

Control final de la retoma: DOC517símbolos/cuatro diagramas/once casos aprobado y OpenSpec válido. LEG actual falla:133miembros, dos hallazgos sobre Failure→Fail93ure en RadicationCompletionPolicyService.cs, archivo fuera del alta con cambio local conservado. Trece llamadas mantienen Failure; no se acredita compilación actual con la E2E de DLL existentes. Evidencia rq28-revision-retoma-negativa.json y referencias actuales reconciliadas; no reutilizar el PASS histórico de132miembros como aprobación global.

Corrección posterior por solicitud del usuario: declaración Failure restaurada y archivo de Services idéntico a HEAD;13pruebas de política compiladas/aprobadas, LEG132 sin hallazgos y DOC517/cuatro diagramas/once casos aprobado. La recompilación cambió únicamente la referencia DLL Services dentro del digest documental; contraste actualizado y fallo inicial conservado. Bloqueo Fail93ure resuelto, evidencia rq28-correccion-failure.json. Nueve tareas pendientes, React solo consulta y publicación detenida; el fallo anterior queda como antecedente histórico.

Continuidad de flujo RQ-28: siete rechazos adicionales aprobados por API/login/DA-WF reales en Production,18controles por caso, cero altas y capturas/consecutivos intactos. Expediente no activo con código canónico ausente: caso no ejecutado y cero POST, sin alterar fixtures. Guarda de matriz bloquea reenvío antes de iniciar casos. Documento47 y rq28-revision-matriz-negativa.json conservan resultados/arneses/versiones; DOC517/cuatro diagramas/once casos aprobado, referencias ERR24 sin diferencias y LEG132 previo vigente sin cambios productivos nuevos. Prompt frontend actualizado y PASS textual, no implementación. React espera autorización expresa; fixture/aceptación,30.16/20.5 y publicación/entrega siguen pendientes.150/159tareas completas, sin nuevas altas válidas, movimientos DA, commits, publicación, merge o Jira.

Avance backend posterior: prueba existente HTTP Production/MySQL real ampliada con inactivo91. Un test/tres escenarios aprobado con cero fallos/omisiones: requerido400, válido200, inactivo400/NOT_AVAILABLE; rechazos sin filas ni incremento de ambos consecutivos, correlación y expediente91 intacto. Usa esquemas propios, no expedientes de negocio. Documento47 y rq28-expediente-inactivo-http-sql.json; DOC517/4/11 aprobado. E2E inactivo sobre datos actuales continúa no ejecutada y no se declara aprobada; se conserva como cobertura pendiente sin exigir nuevas escrituras de negocio. Nueve tareas pendientes por aceptación/UI y revisión/integración/commits; React sigue restringido y publicación detenida.


Confirmación del usuario2026-11-06: React no se trabaja en este coordinador; ya se realizó con otro agente.30.8–30.11 marcadas completadas externamente y evidencia rq28-frontend-cierre-externo-usuario.json. No repetir implementación ni pruebas locales de React.154/159completadas y cinco pendientes10.5/10.6/20.5/30.13/30.16. La revisión final conserva trazabilidad/integración del trabajo externo y no se atribuyen commits o pruebas no suministrados. Publicación detenida.


Revision incremental y cierre tecnico:30.13/30.16 completadas con matriz documentada y fuentes485 aisladas; restore locked/build Release aprobado,312pruebas correctas/una omitida, LEG93 y DOC517/4/11. Tres checkpoints locales (Repository afa21eda, Services e93e8e0b, pruebas Core0cf02699), sin cambiar ramas/indices originales ni publicar. Documento48 y rq28-cierre-revision-incremental.json. La aceptacion local22.4 de487 esta verificada; el antiguo bloqueo de rechazo marcador1 es historico. Queda20.5 para integrar versiones/PR compatibles, adoptar artefactos/checkpoints y cerrar aceptacion funcional antes de levantar detencion. PR759 abierta solo con siete artefactos iniciales; busquedas de satelites485 y487 sin PR identificada, sin inferir ausencia en toda ref remota.156/159completadas; pendientes20.5/10.5/10.6. No React, nuevas escrituras de negocio, push, merge ni Jira.


## Transporte local de versiones revisadas

Ocho commits485+487 conservados en cinco bundles incrementales: Models, Repository, Services, API y pruebas Core. Cada bundle se verific? e import? en un repositorio bare nuevo, contrastando HEAD y ?rbol; bases y dependencias sin diff fijadas en manifiesto. Copia documental propia por SCRUM entregada aparte, sin adoptar sobre checkouts compartidos. Documento51 y Evidencias/traspaso-versionado-commits.json. No equivale a PR, build nuevo ni aceptaci?n UI; persisten20.5/10.5/10.6 y detenci?n de publicaci?n.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

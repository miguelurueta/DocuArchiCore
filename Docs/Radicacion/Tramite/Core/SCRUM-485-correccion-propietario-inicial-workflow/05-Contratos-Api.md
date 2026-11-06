# Contrato API y errores afectados — SCRUM-485

Vigencia RQ-28: modalidad derivada Nuevo1/Anexo2/Relacionado3 (ambos →3), Interna/Externa independiente y configuración por módulo funcional. HTTP200/400 y envelope conservan compatibilidad. [Revisión actual y límites de errores antiguos](45-Revision-Final-Backend-RQ28.md). Los resultados siguientes son antecedentes de cada ampliación, no pruebas repetidas automáticamente.

Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


Actualización vigente 2026-11-03: nodo inicial corregido en alta y pendientes; respuesta opcional validada desde backend; marcador 1 limitado a gestión de Radicación, modalidad 2. Resultado: 212 focales, 18 MySQL local y 21 comprobaciones E2E reales aprobadas; radicado nuevo 2600466700107, tarea 1098. Inventario: 371 símbolos; LEG: 60 miembros. [Detalle, evidencia y límites](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). SCRUM-487 y la matriz restante conservan la aceptación integral pendiente. Las ejecuciones anteriores que siguen abajo son antecedentes, no la verificación de esta retoma.


Tipo: API existente. Aplica ERR-01..08 a la resolución del propietario inicial y las ramas afectadas. No es una migración general de errores del módulo.

| Verbo | Ruta completa | Autorización | Entrada | Salida |
|---|---|---|---|---|
| POST | /api/radicacion/registrar-entrante?tipoModuloRadicacion=1 | [Authorize] y claims validados usuarioid/defaulalias; alias Workflow del servidor cuando se requiere | RegistrarRadicacionEntranteRequestDto; query int tipoModuloRadicacion | AppResponses<RegistrarRadicacionEntranteResponseDto> |

Frontera observada: `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`, método `RegistrarEntrante`. El controller conserva HTTP 200 en éxito y HTTP 400 para success=false del servicio. No se cambia la ruta, request, query, forma del éxito, binding ni política global de autenticación. La serialización existente conserva PropertyNamingPolicy=null: raíz success/message/data/errors/meta, AppError.Code/UserMessage y AppMeta.RequestId/Metadata.

Los errores nuevos utilizan `RADICACION_PROPIETARIO_INICIAL_` seguido del motivo. El mensaje funcional estable indica que no pudo prepararse el propietario; el detalle técnico describe el motivo sin IDs personales, SQL ni secretos.

Las ramas de usuario/grupo afectadas antes podían devolver mensajes del proveedor o del destinatario. Ahora devuelven el mensaje funcional controlado y el motivo técnico del actor. Es un ajuste explícito de esas ramas, documentado y probado; las validaciones históricas ajenas conservan sus mensajes y HTTP. El consumidor sigue usando success/message y puede consultar Code/UserMessage/meta sin incorporar campos de entrada.

| Sufijo del código | Motivo controlado |
|---|---|
| ACTOR_SIN_RELACION | Falta relación Workflow del actor Gestión |
| ALIAS_REQUERIDO | Alias Workflow autenticado no disponible |
| DEPENDENCIA_NO_CONFIGURADA | Dependencia requerida no registrada |
| IDENTIDAD_AUSENTE | No hay identidad utilizable |
| IDENTIDAD_AMBIGUA | Hay más de una identidad por Gestión |
| RELACION_CRUZADA | Relación directa/inversa, grupo o ruta contradictorios |
| CUENTA_NO_HABILITADA | Cuenta bloqueada o acceso vencido |
| GRUPO_ACTIVIDAD_INVALIDOS | Contexto de grupo/actividad/ruta no utilizable |
| RUTA_INCOMPATIBLE | Ruta del actor distinta de la canónica del trámite |
| PROPIETARIO_FLUJO_INCOMPATIBLE | El inicio de flujo prescribe otro propietario efectivo |
| CONSULTA_FALLIDA | Dependencia fallida; diagnóstico tipado disponible o limitación explícita de causa |

Metadata técnica: Stage, Operation, TechnicalCode, TechnicalDetail. Cuando hay excepción se reutiliza la proyección por lista permitida de WorkflowTerminationDiagnostics; los mensajes del proveedor no se publican. Causa desconocida no se presenta como causa precisa. Evidencia HTTP y compatibilidad: [07-Pruebas.md](07-Pruebas.md).

DTOs y endpoint son contexto de contrato revisado, no archivos modificados ni parte del inventario estructural de los 16 archivos declarados para la ampliación. Su obligatoriedad funcional procede del binding y las validaciones existentes; esta corrección no agrega campos al consumidor.

## Ampliación implementada — 2026-11-02

| Verbo | Ruta | Autorización y entrada | Salida / efecto |
|---|---|---|---|
| POST | /api/radicacion/registrar-entrante?tipoModuloRadicacion=1 | Authorize; usuarioid, defaulalias y alias WF cuando aplica; request existente | AppResponses<RegistrarRadicacionEntranteResponseDto>; 200 éxito, 400 fallo funcional |
| POST | /api/radicacion/pendientes/{idEstadoRadicado}/tomar | Authorize; propietario radicador validado y contexto existente | AppResponses<TomarRadicadoPendienteResponseDto>; se conservan 200/400/403 de las ramas probadas |
| GET | /api/tramite/tramites/solicitaFechaLimiteRespuesta | Authorize y defaulalias; int idTipoTramite, DateTime? fechaBase | AppResponses<FechaLimiteRespuestaDto>; cálculo corregido con serialización existente |

Las ramas nuevas usan RADICACION_REGISTRO_ACTIVE_EXISTS, RADICACION_FECHA_OPERATIVA_NO_DISPONIBLE, RADICACION_REGISTRO_WORKFLOW_FALLIDO y RADICACION_VINCULO_WORKFLOW_FALLIDO. Los fallos DA conservan RAD_TXN_Qxx. Se conservan success/message/data/errors/meta y los HTTP de las ramas existentes; los mensajes antes dependientes del proveedor se sustituyen explícitamente por mensajes funcionales controlados. No se promete igualdad literal con textos de proveedor. React radicacionRegistro.service.ts conserva el POST, request y query actuales; no se encontró un mapeo especial de esos códigos en el servicio consultado. Las validaciones ajenas al alcance no se migran.

Stage/Operation/TechnicalCode/TechnicalDetail se publican de forma controlada también en Production. AltaRadicacionConfirmada indica que DA ya se confirmó cuando falla la creación WF o su vínculo; no significa que todo el proceso sea atómico. CommitConfirmed y el diagnóstico de resultado desconocido distinguen el límite alcanzado. SecondaryErrors separa fallos de rollback/limpieza de la causa principal. Se mantiene el significado funcional de message.

DTOs públicos y controllers son contexto de solo lectura y quedan fuera del inventario estructural de los 16 archivos. Este documento no pretende inventariar todas sus propiedades ni todos los endpoints de la aplicación. La obligatoriedad moderna de TipoRadicado se conserva; PLACA es un campo dinámico independiente de interna/externa. La rectificación del diagnóstico previo se detalla en 10-Ampliacion-Correcciones-Alta-Radicacion.md.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.

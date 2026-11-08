# Cambios técnicos SCRUM-490

El contexto documental distingue cinco dominios: clave concreta del trámite, clasificación persistida, dirección, plantilla y tipología seleccionada. La corrección no actualiza tipo_tramite ni transforma globalmente propiedades homónimas.

| Entrada | Fuente del ID | Fuente de dirección | Resultado |
|---|---|---|---|
| Alta documental 2/3 | FK realmente enviada a Q08 | Parámetro tipo_plantilla_radicado efectivamente insertado | Hechos capturados antes del commit y contexto proyectado por Services después de confirmar el flujo existente |
| Toma | IdTipoDocEntrante del estado solicitado | TipoPlantillaRadicado persistido | Contexto tras transición autorizada 1 a 0; IdTipoTramite interno sigue siendo clasificación |
| Activo | FK del estado 0 por actor/plantilla | tipo_plantilla_radicado persistido | Contexto con clave concreta, conservando ausencia de activo y ruta efectiva no resuelta |

Repository transporta hechos de Q08 y no decide navegación documental. Services aplica el mapper puro común. La tarea y ruta se informan sólo cuando el flujo existente las acredita; la ruta configurada permanece separada. No se añaden consultas de activo posteriores al commit para reconstruir el resultado de otro documento.

Workflow directo conserva tarea/ruta/traspaso y su fallo parcial con datos del alta. No se exige ContextoDocumental RADICACION en modalidad 1 ni se agrega una recuperación nueva. Se conserva el significado de message y los HTTP status de las fronteras; los errores inesperados del alta y la lectura del activo exponen descriptores permitidos en lugar de texto del proveedor.

La API requiere un delta focal en el catch de RegistrarEntrante y un ILogger opcional compatible; no cambian rutas ni registros individuales en Program.cs. Se usan los registros modulares existentes. Las fuentes completas y exclusiones están en documentation-local.json; MiApp.Models y Abstractions se usan mediante referencias locales sin cambios.

La revisión de autorización incluye Program.cs y los controladores. Los endpoints relacionados sin delta se conservan en inventario como contexto, sin afirmar una migración general de errores ni una aceptación UI.

La matriz operativa descubrió Code/UserMessage nulos en el rechazo de un flujo sin actividad inicial. Se añadió CrearValidacionActividadInicialWorkflow sólo en esa rama: conserva HTTP 400/message y publica RADICACION_REGISTRO_FLUJO_SIN_INICIO, UserMessage, diagnóstico controlado y correlación. No modifica las otras validaciones históricas.

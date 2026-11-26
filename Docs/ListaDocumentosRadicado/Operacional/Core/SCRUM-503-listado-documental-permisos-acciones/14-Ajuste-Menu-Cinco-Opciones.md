# SCRUM-503 — Menú de cinco opciones y validación por módulo

Estado: criterio funcional vigente por corrección expresa del usuario. Sustituye la propuesta de capacidades por fila de 12 y la planificación anterior de 13 en los puntos incompatibles. No se ha implementado código ni ejecutado E2E. La evidencia 020 registra video, fotogramas, fuentes y validación documental de este ajuste.

El usuario indica: «el menu debe mostar solo esto» y «cada modulo debe validar por si solo», aportando la grabación local del menú. Se inspeccionaron fotogramas a 0, 1,233 y 2,5 segundos de un video de 2,67 segundos y 274×188 píxeles. El contenido visible es el mismo en ellos.

La [aclaración posterior 17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md) confirma que Producción siempre requiere expediente y que sus validaciones corresponden al módulo de origen. Se retira la pregunta incorrecta sobre Producción sin expediente; no altera las cinco entradas observadas ni agrega evaluadores de permisos al listado. Evidencia documental 024; no cambia resultados de implementación 021/023.

## Menú observado y contrato

| Orden | Texto exacto observado | ActionId compatible |
|---|---|---|
| 1 | Eliminar documento | eliminar_item |
| 2 | Cambiar tipología | cambiar_tipologia |
| 3 | Firma digital | firmar_documento |
| 4 | Versiones del documento | ver_versiones |
| 5 | Reemplazar documento | reemplazar_documento |

MenuActions contiene estas cinco entradas directas, en ese orden. El botón documento_menu las referencia mediante BehaviorConfig.menuItems. No hay grupo acciones_avanzadas ni opción Ver documento dentro de este menú. La apertura conserva su interacción existente fuera de él. Restaurar/eliminar versiones pertenecen al módulo de versiones, no son entradas del menú documental.

La API de listado conserva AppResponses, tabla directa, Columns/Rows, aliases, paginación y contexto canónico. La ampliación entrega descriptores de presentación/despacho y referencias necesarias. No entrega Meta.DocumentActions, Authorized, Eligibility, IntegrationStatus, CanPrepare, CanExecute, ReasonCode, ni flags de propietario/maestro como nueva matriz de autorización. Tampoco amplía UserClaims para alimentar esa matriz.

Se conserva el CanDelete histórico y su integración existente por compatibilidad; no se agrega otra política de borrado. Su valor no gobierna las otras cuatro entradas. El contexto es información de encaminamiento que cada módulo vuelve a acreditar, no una autorización transferida por el listado.

La negociación opcional DocumentActionsVersion=2 queda como mecanismo técnico para el menú ampliado y sus handlers, sin significado de permisos. Omitido/1 mantiene el recorrido anterior; las correcciones de aislamiento/origen/alta simulada siguen independientes. Se conserva ResponseVersion y metadata de versión, pero se retira ActionsConfigKey de la propuesta actual. IncludeConfig=true se mantiene inicialmente en React; false necesita la configuración del mismo contexto, sin diseñar otra caché de permisos.

Ejemplos actuales: [02-propuesta-listado-menu-cinco-opciones.json](Contratos/02-propuesta-listado-menu-cinco-opciones.json). El ejemplo 01 se conserva intacto como propuesta anterior superada; no usarlo como contrato vigente.

## Responsabilidad de cada módulo

- Eliminar conserva su DELETE, contexto, confirmación y validación del servidor existentes.
- Tipología recibe documento/contexto y usa su catálogo/PATCH exactos, validando sus permisos y restricciones en su propio flujo. Listar no sondea el PATCH ni ejecuta su preparador.
- Firma valida su autorización, contexto, estado y datos de certificado en su módulo. Mostrar la opción no demuestra que exista ejecutor conectado.
- Versiones valida lectura y operaciones sobre versiones en su propio módulo. Selección, restauración y eliminación no se resuelven desde el listado.
- Reemplazo valida permiso normal/maestro, propiedad, restricciones y archivo en su módulo. H03 sigue siendo requisito externo antes de conectar su ejecución real.

El frontend despacha cada ActionId a su handler/módulo y presenta sus errores seguros. No reconstruye permisos/propiedad ni envía todas las acciones a /action. Un módulo sin integración no responde éxito ficticio. El listado solo mantiene su propia autenticación, acceso/aislamiento y resolución de documentos. CONSULTA conserva sus límites de lectura.

## Efecto sobre acuerdos y tareas

Q-01 conserva los resolutores aprobados. Q-02 conserva eliminación RA. Q-03/Q-05 y sus nueve columnas ya aplicadas se conservan como acuerdos/estructura existentes; la corrección no ordena eliminarlas ni repetir SQL. Su consumo y validación se asignan a los módulos correspondientes y dejan de ser un requisito para publicar una matriz de capacidades desde este listado. Q-04 sigue difiriendo la normalización RBAC.

Las tareas anteriores de evaluadores de cada acción, lectura/JWT adicional y preparación detallada de escritores se retiran del plan activo del listado. Su contenido previo está preservado en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json con hashes y rutas originales. Las evidencias 018/019 son checkpoints anteriores, no aprobación del contrato corregido.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) al contrato/errores afectados, [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) al futuro C# afectado y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al cierre. No se altera almacenamiento, ni se reimplementa DELETE, ni se crean nuevos permisos por esta corrección.

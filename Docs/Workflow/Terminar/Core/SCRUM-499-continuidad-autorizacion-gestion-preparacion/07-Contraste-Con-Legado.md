# SCRUM-499 — contraste del alta y la autoridad con el legado

Revisión de código de solo lectura, 2026-11-10. Repositorio consultado: DocuArchiNet, HEAD `06296e29109e414ac1f2190eadf8a5fc94246e91`. Los hashes de los archivos locales realmente leídos se conservan en Evidencias/08-Contraste-Legado.json. No se ejecutaron endpoints, escrituras ni pruebas autenticadas contra el legado.

## Comportamiento comprobado

1. `radicador/ClassRadicador.vb:1446`, función `Registra_Radicacion_entrante`, construye el INSERT de `ra_respuesta_radicado` con ID_REMIT_DEST_INT, ID_AREA y los datos documentales. No incluye `id_usuario_gestion_propietario`. Las ramas interna/PQR y RadicadorSimplificado revisadas tampoco lo incluyen. En `ClassRadicador.vb:1752` el primer valor es `codigo_destinatario`, seguido de `id_area`. El valor inicial del campo omitido depende de la definición de la base; esta inspección de código no acredita defaults ni triggers del entorno manual.
2. `Gestion/Classgestionrespuesta.vb:9490`, función `Valida_usuario_propietario_respuesta`, compara en la línea 9507 `struc_envio.ID_REMIT_DEST_INT` con `id_usuario_gestion_logueado`. El nombre de la función no significa que valide la columna `id_usuario_gestion_propietario`.
3. `radicador/WebFormRespuestaRadicado.aspx.vb:67` toma el propietario operativo del formulario desde `estru.ID_REMIT_DEST_INT`. En la línea 450 valida ese mismo campo contra el usuario Gestión autenticado para actualizar la nota.
4. `Gestion/Classgestionrespuesta.vb:2513`, función `Responder_a_la_solicitud`, actualiza `id_usuario_gestion_propietario` con `GA_IDUSUARIOGESTION` en la línea 2656, junto con los datos de respuesta. `Confirma_recibido_de_la_solicitud` hace lo mismo en la línea 5563; otras ramas de confirmación/archivo/redirección también escriben el actor de esa operación. El campo no es un histórico inmutable del usuario que radicó.
5. La reasignación revisada en `Classgestionrespuesta.vb:10270` actualiza ID_REMIT_DEST_INT, ID_AREA y las etiquetas del responsable, junto con auditoría; ese UPDATE no transfiere `id_usuario_gestion_propietario`.

## Diferencias del código .NET

- `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs:92` agrega el actor del alta como candidato ID_USER/id_usuario_gestion_propietario. En el esquema local revisado existe la segunda columna, no ID_USER. Esta asignación temprana no aparece en los INSERT legacy examinados.
- El lector original de Preparación priorizaba ese propietario positivo sobre ID_REMIT_DEST_INT para autorizar. El legado examinado autoriza por ID_REMIT_DEST_INT. La corrección del lector implementada en SCRUM-499 corresponde a esta segunda diferencia; no cambia el alta.
- La descripción anterior de SCRUM-499 que llamaba al campo «actor histórico del alta» se dedujo del escritor .NET y queda corregida por esta evidencia. No debe usarse para justificar semántica heredada ni para declarar el alta compatible.

## Impacto en revisión y pruebas

Reabrir D-01 y D-05 para resolver la asignación temprana del builder conforme al legado, preservando auditoría y las operaciones de respuesta fuera de este corte. No equiparar automáticamente propietario con destinatario: el legado omite el campo en el alta y lo escribe en una operación posterior.

Las E2E-01..05 aprobadas partieron de filas sintéticas creadas por `scrum499ContinuidadFixtures.cjs`, con propietario A y responsable B fijados antes de terminar. Ejecutaron realmente terminación, Preparación, rechazos y replay; no ejecutaron el POST de alta que invoca `RegistroSolicitudRespuestaBuilder`. Su PASS no acredita paridad del alta. Se requiere una prueba adicional desde el alta real aislada para verificar esta diferencia y evitar que el fixture la dé por válida.

El fallo manual sigue sin correlacionar con su sesión/petición; el contraste legacy no acredita por sí solo la causa de ese último intento ni autoriza reparar datos del incidente.

## Regla posterior explícita del usuario

Tras revisar el legado, el usuario indicó que ID_REMIT_DEST_INT debe tener prioridad y que propietario debe corresponder al mismo usuario; pidió actualizar Radicación. D-08 adopta inicializar ambos campos con B y conservar A en Q07. Esta es una decisión funcional explícita, distinta de omitir el campo como hace el INSERT VB. Se implementó el ajuste del builder y se verificó con SQL real aislado; no se declara una copia literal del alta antigua.

# Prompt 04 — Coordinar capacidad y ventana temporal

Actúa como ingeniero de operación de CI/OPSXJ. Implementa solo la estrategia de capacidad aprobada para el SCRUM seleccionado. Lee el [README común](README.md) y la decisión específica del [prompt 00](00-Alinear-Alcance-Y-Decisiones.md). Origen: H-05, E-04; QA-06 y QA-07.

## Decisión previa necesaria

Existe una alternativa incompatible: el hardening previo propone retirar `-TemporaryPublicRepos`; la exploración actual contempla conservarlo y coordinarlo. No elijas silenciosamente una ni implementes ambas. Si falta esta decisión, entrega el análisis/fixtures independientes y deja pendiente la implementación dependiente. Esa incertidumbre no impide la corrección focal de checks.

## Si se conserva la opción temporal

1. Inspecciona `repo-visibility.ps1`, apertura/restauración en publicación y archivo, pruebas de visibilidad y datos operativos existentes. Reutiliza estos comandos; no recurras a scripts locales de SCRUM-416 como infraestructura de producto.
2. Exige la opción explícita y la autorización efectiva de la sesión. Limita los repositorios al alcance autorizado. Registra visibilidad previa, issue/change, identidad de la operación y ejecución seleccionada sin credenciales.
3. Coordina apertura, inicio/reintento específico, espera acotada y restauración comprobada. No cierres la ventana solo porque terminó la llamada que inició un workflow todavía pendiente. No reejecutes un run aprobado ni otro branch/PR por inferencia.
4. Distingue cuota/facturación de error real de build, autenticación, red o validación. Automatizar un reintento no significa reparar todo fallo. Conserva el diagnóstico original y evita bucles indefinidos.
5. Usa restauración en `finally` para fallos controlados y un registro recuperable para terminación abrupta. Si la restauración falla, informa el repositorio afectado y la acción pendiente; no declares cierre completo.
6. Define exclusión/ownership para operaciones concurrentes y visibilidad previa pública. Una operación no debe cerrar la ventana de otra ni cambiar a PRIVATE un repositorio que originalmente era público sin autorización correspondiente.

## Si se aprueba capacidad privada

Implementa únicamente el contrato aprobado de selección/diagnóstico de capacidad. No contrates, instales runners, retires flags ni cambies protecciones sin que forme parte del alcance autorizado. Documenta compatibilidad/migración y garantiza que la ruta privada no modifica visibilidad. La introducción de waiver es una decisión separada, no un fallback implícito.

## Pruebas obligatorias

Reutiliza `test-repo-visibility.ps1` y suites de publicación/archivo con fixtures para: éxito, fallo real de build, cuota, cancelación, timeout, error de restauración, interrupción/reanudación, visibilidad previa pública y dos operaciones concurrentes. Comprueba también que sin opción/autorización aplicable no se modifica visibilidad.

El ensayo remoto requiere repositorios de prueba y operaciones autorizados. Antes y después comprueba visibilidad real. Los mocks no prueban restauración remota ni disponibilidad de capacidad. No ejecutar ese ensayo en repositorios de negocio por el mero hecho de leer este prompt.

## Entrega

Documenta estrategia elegida, máquina de estados operativa, plazos, ownership, diagnóstico, recuperación y evidencia de restauración. No prometas que el cambio elimina el límite de facturación ni que `finally` cubre un proceso terminado de forma abrupta.

# SCRUM-246: resolución de la revisión histórica

Fecha: 2026-11-18. Este documento sustituye el estado de 40 coincidencias pendientes del documento 41; no sustituye la evidencia de CI ni autoriza una reescritura remota.

## Resultado

Las 40 coincidencias pendientes tienen una resolución: 39 corresponden a datos de prueba, nombres de variables, comandos, identificadores de solicitud o hashes; un valor ambiguo en un ejemplo de conexión se trató conservadoramente como sensible y se sustituyó por un marcador explícito.

La revisión distingue cada ocurrencia del escáner, incluso cuando varias comparten archivo y línea. Se revisaron adicionalmente las 44 coincidencias clasificadas como expresiones: corresponden a variables de entorno, acceso a propiedades, generación aleatoria, lectura de contraseña y marcadores de ocultamiento. No se modificaron reglas ni se añadieron exclusiones al escáner.

## Corrección y verificación

El documento `Docs/Architecture/DevWorkflow/Codespaces-MultiRepo-Strategy.md` usa ahora `<PASSWORD_FROM_PRIVATE_CONFIGURATION>` en el ejemplo. Se corrigió el documento de trabajo y se preparó una nueva copia local filtrada del historial de Core (v4), conservando las copias anteriores y los respaldos originales.

Se compararon las 1.331 referencias de Core antes y después: solo cambia ese documento, sin cambios en archivos de código. Se corrigieron dos versiones históricas de su contenido. La comparación por lotes y la comprobación secuencial coinciden.

El escáner pasó de 396 a 395 coincidencias en esa copia de Core. Desapareció exactamente la coincidencia prevista; no se añadieron hallazgos ni desaparecieron otros inesperadamente. Las 395 coincidencias restantes y las siete de Services tienen clasificación documentada como metadatos, expresiones o datos sintéticos. La copia filtrada de API conserva su verificación previa de cero coincidencias. Estos números describen las copias revisadas, no los repositorios remotos actuales ni una garantía universal de ausencia de secretos.

## Lo que sigue pendiente

El reintento real de CI documentado en 41 no ejecutó pasos por el bloqueo de facturación/límite de gasto de GitHub. Debe habilitarse una vía operativa de CI antes de publicar y certificar la composición local.

Las copias filtradas no se han aplicado a GitHub. Una aplicación remota requiere coordinar las referencias, los PRs y la migración de clones, y volver a preparar los cambios locales sobre el historial elegido. La limpieza local no elimina referencias o copias conservadas por terceros o por GitHub. No se cambió visibilidad ni se ejecutaron merges o reescrituras remotas.

El SCRUM permanece en **61/63**, con **8.4 y 8.5 abiertas**. Las pruebas locales previas siguen siendo evidencia local; esta revisión documental no las convierte en CI ni certifica una nueva composición remota.

Evidencias: `Evidencias/release-finish/history-review-2026-11-18.json`, `history-example-redaction.json` y `history-example-rescan.json`. No contienen los valores detectados ni perfiles privados.

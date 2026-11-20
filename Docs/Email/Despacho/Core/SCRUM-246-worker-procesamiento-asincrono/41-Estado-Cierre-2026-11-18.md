# SCRUM-246: comprobaciones de cierre del 18 de noviembre de 2026

Estado: 61 de 63 tareas completas. Las tareas 8.4 y 8.5 siguen pendientes; no se declara publicación, merge, aprobación de arquitectura ni cierre de Jira.

## Validación local disponible

La composición local preparada cuenta con 274 pruebas Email aprobadas, cero fallidas y dos omitidas. La integración DA/WF, el perfil manual del Worker y los adjuntos comunes tienen evidencias independientes en los documentos 36 a 40. El Worker no quedó ejecutándose permanentemente. Las pruebas locales no certifican los commits remotos ni reemplazan CI.

## Comprobación real de GitHub Actions

Se solicitó un reintento de la ejecución 43987157185, sobre el commit remoto 6d9a9d347c4badfc6e5e2ac27ffac634098ead0c. El intento 2 terminó en fallo sin ejecutar pasos. GitHub informa pagos recientes fallidos o necesidad de aumentar el límite de gasto. No es un resultado de compilación ni de pruebas del backend.

Ejecución: https://github.com/miguelurueta/DocuArchiCore/actions/runs/43987157185

No se modificaron facturación, visibilidad, referencias remotas ni se realizaron merges. Los cambios locales posteriores todavía requieren materialización remota y sus propias validaciones.

## Revisión del historial

Se examinaron todos los blobs históricos de los seis repositorios respaldados buscando 32 representaciones del material de credenciales actualmente conocido: no se encontraron coincidencias. Este resultado tiene alcance limitado a esas credenciales; no demuestra ausencia de otros secretos históricos.

La revisión de coincidencias del escáner se redujo de 161 a 40 pendientes, todas en Core. Services no tiene coincidencias pendientes en esa clasificación. No se cambiaron reglas del escáner ni se concede aprobación para exposición pública. Las copias filtradas del historial siguen siendo propuestas locales, sin aplicar a los remotos.

## Pasos restantes

1. Resolver las 40 coincidencias históricas antes de considerar un cambio de visibilidad. Las credenciales retiradas y las referencias de PR también deben contemplarse en cualquier saneamiento remoto.
2. Habilitar una vía de CI utilizable: corregir el bloqueo de facturación de GitHub o completar una alternativa de publicación segura y validada. No se omiten gates ni se aumenta gasto automáticamente.
3. Publicar la composición preparada, obtener revisión vigente y CI satisfactorio sobre sus SHAs reales; ejecutar 8.4.
4. Integrar los PRs en orden, verificar el resultado y entonces cerrar Jira y archivar el cambio; ejecutar 8.5.

Evidencias públicas resumidas: `Evidencias/release-finish/status-2026-11-18.json`. Los perfiles, valores de credenciales y reportes privados permanecen fuera de este documento.

# Entrega revisada de SCRUM-431

API, DTOs, Models, Repository y Services integrados con CI individual success; Core pendiente de reconstrucción del snapshot final y merge de PR 817. La evidencia de CI incluye SHA, ejecuciones, jobs, plan y atestación. Los primeros resultados exitosos se conservan como historia; el fallo del gate final por tasks.md requiere una nueva unidad y no se oculta.

Archivos de producción: endpoint y frontera HTTP/DI en DocuArchi.Api; contratos en MiApp.DTOs; fila de contexto en MiApp.Models; consulta en MiApp.Repository; resolución, autorización e inventario en MiApp.Services. Rutas y firmas exactas en ../../04-Funciones-Resumen.md y flujo en ../../Diagramas/Flujo-Tecnico-Operacion.txt. Core incorpora pruebas, runner E2E existente adaptado y corrección acotada del clasificador de inventario, con sus regresiones en la suite remota.

Verificación local separada: 132 pruebas aprobadas; 11 intercambios E2E reales con datos existentes y snapshots seleccionados antes/después; Swagger Production; 9 casos específicos y 11 regresiones del guard; revisión DOC, LEG y ERR. No se necesita DDL. Los dos archivos personales de configuración de API conservan sus hashes.

Límites: metadata partial/empty; OCR, texto preparado y lectura de originales quedan fuera de esta fase. Los snapshots seleccionados no son una auditoría global de la base. Se conservan 319 advertencias históricas de la compilación local. Archivo/Jira solo después de verificación remota y entrega local nativas.

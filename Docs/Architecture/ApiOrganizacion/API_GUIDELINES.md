# API_GUIDELINES

## 1. Dominios oficiales
- Radicacion
- Workflow
- GestorDocumental
- GestionCorrespondencia

## 2. Convencion de rutas nuevas
- usar minusculas
- usar kebab-case
- usar sustantivos/plurales consistentes
- evitar verbos legacy en rutas nuevas (solicita*, guarda*)
- mantener semantica REST (GET lectura, POST creacion/consulta compleja, PUT actualizacion, DELETE eliminacion)

## 3. Reglas de compatibilidad legacy
- no romper rutas existentes en produccion
- no renombrar campos JSON existentes
- cambios de normalizacion se hacen por coexistencia (ruta actual + ruta canonica) y retiro gradual
- cualquier migracion de frontend debe ser incremental y medible

## 4. Envelope estandar
Toda API nueva debe mantener AppResponses<T>:
- success
- message
- data
- meta
- errors

## 5. Seguridad y claims
- preferir [Authorize] en endpoints de negocio
- validar explicitamente claims requeridos por dominio (defaulalias, usuarioid, defaulaliaswf, IdUsuarioWorkflow)
- documentar claim minimo por endpoint en inventario

## 6. Versionado y deprecacion
- en este sprint no se introduce versionado nuevo
- rutas canonicas se definen en matriz; implementacion futura requiere compatibilidad temporal
- marcar endpoints legacy como legacy-estable, pending-documentar o candidato-futuro

## 7. Ejemplos reales
Correctos (alineados a convencion actual/canonica):
- GET /api/gestion-correspondencia/firmas/permitidas-por-solicitud
- GET /api/workflow/ruta-trabajo/tareas/{idTareaWorkflow}/gabinete
- POST /api/gestor-documental/editor/document/full-save

Incorrectos para rutas nuevas (se mantienen por compatibilidad legacy):
- POST /api/accout/ValidaUserAplicacion (typo + PascalCase)
- GET /api/tramite/tramites/solicitaFechaLimiteRespuesta (verbo legacy)
- GET /api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea (mayusculas + verbo)

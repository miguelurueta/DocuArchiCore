# Inventario incremental y evidencia

Repositorio DocuArchiCore. Sin clases/interfaces/constructores ni métodos C# afectados. PS/JS revisados manualmente; retornos observados donde no hay anotación. No aplicar renombrado histórico ni atribuir certificación Roslyn. Parámetros exactos y hashes en inventario AST complementario.

| Tipo | Ruta bajo Tools/administracion-local | Nombre exacto | Parámetros/tipos | Retorno observado | Propósito/dependencias |
|---|---|---|---|---|---|
| Función PS nueva | src/PaquetesSql.ps1 | Obtener-IdentidadEjecucionSqlRbac | Plan: sin tipo declarado | string | Vincula plan/revisión/fingerprint para ambos scripts |
| Función PS nueva | src/PaquetesSql.ps1 | Formatear-ListaSqlRbac | Elementos: string[], PorLinea: int=4 | string | Formatea valores/columnas previamente codificados en grupos legibles |
| Función PS nueva | src/PaquetesSql.ps1 | Crear-SqlPrevalidacionRbac | Plan: sin tipo | string | Transacción/contexto, condiciones existentes y aprobación; sin DML |
| Función PS modificada | src/PaquetesSql.ps1 | Crear-SqlEnsayoRbac | Plan: sin tipo | string | Control mínimo de paquete y DML solicitado; limpieza y ROLLBACK, sin schema/verificación posterior |
| Función PS modificada | src/PaquetesSql.ps1 | Exportar-PaqueteRbac | Estado, Sesion, Solicitud: sin tipo | diccionario | Agrega prevalidación al paquete atómico y manifiesto v2 |
| Función PS modificada | src/ServidorLocal.ps1 | Resolver-PeticionAsistente | Estado, Contexto: sin tipo | Escribe HTTP | Selector prevalidacion adicional con misma sesión/hash |
| Función PS modificada | src/PlanRbac.ps1 | Crear-ModeloPlanRbac | Solicitud, Snapshot: sin tipo | diccionario | Retira reordenamiento automático del preset OCR |
| Constante PS modificada | src/ConfiguracionRbac.ps1 | script:PermisosMenuBase | No aplica | string[] | OCR previo requiere raíz y su capacidad propia, no capacidades vecinas |
| Función PS modificada | src/InformesHtml.ps1 | Crear-InformeHtmlRbac | Plan: sin tipo | string HTML | Instrucciones 00 + 02 misma conexión y 03 separado |
| Función JS modificada | asistente.html | cargarCatalogos | Ninguno | Promise | Lista dos permisos pertinentes al OCR en el modo previo |
| Texto JS/HTML | plantillas.js / asistente.html | IIFE principal / casosOperacion | No aplica | DOM/metadatos | Ayudas de ejecución separada y sin reordenamientos por defecto |
| Catálogo modificado | catalogo/administracion-ocr.json | modulo.version, permisos, ordenExistente | No aplica | Datos JSON | Versión 1.1.0, raíz/OCR, sin ordenExistente automático |

Contexto intacto: AlcancePlanRbac.ps1, Crear-CondicionesSnapshotSql, referencias/valores seguros, modelos portables y diagnóstico. La lectura inicial mantiene límites/validación de esquema existentes. Orden explícito avanzado y perfiles/asignaciones expresos siguen soportados: no se elimina intención de un JSON importado ni se revocan accesos.

## Pruebas ejecutadas

Runner `node Tools/administracion-local/tests/aceptacion.mjs` con ASISTENTE_QA_PORTABILIDAD=1, ASISTENTE_QA_SQL_ACOTADO=1 y ASISTENTE_QA_SQL_SEPARADO=1: 29 casos generales, 19 de portabilidad/browser, 14 de alcance y 10 específicos del protocolo separado. MySQL Docker 5.7.44 con DDL de fixture real; DML únicamente dentro del contenedor propio.

Los diez casos específicos comprueban cinco archivos/hashes/manifiesto v2; principal sin information_schema/START/UPDATE automático y cinco INSERT; principal solo no escribe; otra conexión no sirve; prevalidación de otro paquete no sirve; misma conexión ensaya/revierte; aprobación limpiada; aplicación/replay conservan IDs/auditoría; descarga privada; archivo alterado rechaza hash. El principal y la prevalidación se miden por separado en aceptacion-archivos-separados.json. Los ejemplos exportados son sintéticos.

Regresiones adicionales: 28 componentes PS, 8 de navegador/archivo, 8 causas HTTP Production portables, 4 previas y 3 suites generales. Causas conocidas/desconocidas, resultado fallido sin excepción y secundaria, sanitización antes de recorte, correlación y envelope existente siguen observados. Comandos/resultados/hashes vigentes en revision-local.json y ocho requisitos ERR en architecture-review.json. Ningún PASS de compilación/OpenSpec sustituye estas pruebas.

## MySQL real 5.1.37-community

`tests/compatibilidad-select-real.ps1` leyó el esquema mediante la conexión local ya autorizada y ejecutó **SELECT IF(condiciones,1,0)** generado desde el modelo validado: resultado correcto, precondicionesOk=true. No ejecutó scripts del paquete ni DML; el lector existente abre/cierra su transacción breve de lectura. No guarda SQL con datos reales, DSN, credenciales o logins en evidencia; reporta versión/resultado/alcance. Esto verifica el SELECT de precondiciones en 5.1, no certifica aplicación DML 00+02 en ese servidor. La aplicación/replay transaccional se verificó en Docker 5.7.44.

## Normas y límites

ERR-01..08 aplican al contrato de archivos/descarga; misma semántica de message y códigos/estados. LEG C# no aplica; nombres/SYNOPSIS PS revisados por miembro. DOC manual incremental: fuentes/contexto/exclusiones, firmas, casos/autorización, cuatro vistas y evidencias con SHA256, sin certificación Roslyn/DOC v1.

Se requiere conexión/ventana DBA controlada y cliente que aborte al primer error. 00 deja transacción abierta; debe seguir 02 o ROLLBACK. Principal aislado no crea nada. No se cambia una transacción previa de trabajo ajeno: usar conexión dedicada. No se promete atomicidad si el cliente ignora errores y fuerza COMMIT. Paquetes anteriores se regeneran y no se mezclan. Sin cambios en bases reales/Downloads/API principal/C#/CI, ni commit/merge/publicación. Las mediciones sintéticas no se presentan como bytes del archivo privado del operador.

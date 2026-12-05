# Inventario incremental, pruebas y límites

Repo DocuArchiCore. Clases/interfaces/constructores C#: no aplica. Firmas PS observadas, sin tipo estático salvo donde se indica. Revisión manual incremental PS, no certificación Roslyn/DOC v1. Contexto: modelos PlanRbac/DesplieguesRbac, ConsultasRbac, dispatcher/diagnóstico y consumidores HTML/JS, que no cambian sus contratos.

| Tipo | Ruta bajo Tools/administracion-local | Nombre exacto | Parámetros/tipos | Retorno observado | Propósito/dependencias |
|---|---|---|---|---|---|
| Función PS nueva | src/AlcancePlanRbac.ps1 | Obtener-SnapshotAlcancePlanRbac | Plan, Snapshot: sin tipo declarado | diccionario | Cierre de filas, esquema, códigos y conjuntos de miembros; usa Obtener-RegistrosPlan |
| Función PS nueva | src/AlcancePlanRbac.ps1 | Crear-CondicionesEsquemaAcotadoSqlRbac | Alcance: sin tipo, VersionServidor: string | string[] | Comparación agrupada de columnas, InnoDB, EXTRA/auto e índices; usa Convertir-ValorSqlRbac |
| Función PS nueva | src/AlcancePlanRbac.ps1 | Crear-CondicionesRelacionesSqlRbac | Plan, Alcance: sin tipo, Registros: object[] | string[] | Cierra relaciones por dueño, miembros y rutas; usa referencias/predicados existentes |
| Función PS modificada | src/PaquetesSql.ps1 | Convertir-ValorSqlRbac | Valor: sin tipo, VersionServidor: string | string | ASCII sin barra: comillas duplicadas; resto: hexadecimal seguro |
| Función PS modificada | src/PaquetesSql.ps1 | Crear-CondicionesSnapshotSql | Plan: sin tipo, Registros: object[] | string[] | Filas del alcance, previas/posteriores equivalentes y nuevos helpers; retira conteos/filas globales |
| Función PS modificada | src/PaquetesSql.ps1 | Comparar-PlanAplicadoRbac | Estado, Sesion, Solicitud: sin tipo | diccionario | Clasifica pendiente por alcance cuando faltan registros esperados |
| Función PS modificada | src/PaquetesSql.ps1 | Exportar-PaqueteRbac | Estado, Sesion, Solicitud: sin tipo | paquete público | Revalida alcance conservando contrato, confirmaciones y publicación atómica |

Nuevo módulo se carga desde PaquetesSql.ps1 antes de declarar funciones; no ejecuta DML ni queries al importar. No se modifican campos productivos C#, interfaces ni proyectos/build. El inventario AST complementario enumera fuentes completas como contexto; la aprobación semántica corresponde solo a este alcance.

## Pruebas ejecutadas

| Comando | Resultado/alcance |
|---|---|
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/plantillas-componentes.ps1 | 28 regresiones de modelos/componentes |
| node Tools/administracion-local/tests/aceptacion.mjs | 29 regresiones Docker/HTTP/navegador, con ASISTENTE_QA_PORTABILIDAD=1 agrega 19 casos; ASISTENTE_QA_SQL_ACOTADO=1 agrega 14 pruebas específicas |
| node Tools/administracion-local/tests/errores-portables-http.mjs | 8 causas HTTP serializadas Production: conocida/desconocida, resultado fallido sin excepción, secundaria, sanitización/correlación |
| node Tools/administracion-local/tests/errores-http.mjs | 4 causas Production de ruta previa |
| node Tools/administracion-local/tests/componentes.mjs | Sintaxis, preservación de causa en memoria y exportación atómica |

Las 14 pruebas específicas verifican: un menú sin catálogo/perfiles ajenos; mismo tamaño al añadir 300 perfiles ajenos; cambio ajeno permitido por HTTP/SQL; ancestro alterado bloqueado; vínculo extra del padre bloqueado; ruta ocupada bloqueada; aplicación/replay con apóstrofes y NO_BACKSLASH_ESCAPES; fila divergente no sobrescrita; perfil compartido sin datos personales ajenos; miembro extra; intercambio de miembros con mismo total; permiso extra del perfil; aplicación/replay/verificación compartida; responsable modificado bloqueado. SQL se ejecuta únicamente en el Docker exclusivo con DDL real de fixture y datos sintéticos.

Resultados y medición exacta en evidencias/aceptacion-alcance-docker.json. El ejemplo-un-menu.sql es sintético y no es un paquete listo para el destino del operador. No comparar sus bytes como si fueran la regeneración del archivo privado OCR: son operaciones distintas. La prueba de crecimiento compara exactamente la misma operación antes/después de 300 filas ajenas.

ERR-01..08 aplicados con inspección de código/consumidores y evidencia runtime propia en architecture-review.json. No se declara cumplimiento por prompt-review, inventario o compilación. LEG C# no aplicable. DOC manual: alcance/exclusiones, inventario/firmas, cuatro vistas, casos/autorización y evidencia con hashes actuales; no adopción ficticia de certificación Roslyn. Tests y generadores AST son contexto, no producción.

## Límites

Se mantiene lectura inicial de catálogos y límite de 20000 filas por tabla del runtime existente. La reducción del archivo no promete una nueva estrategia de paginación/consulta DB. Las membresías de perfiles afectados sí pueden aumentar el tamaño, porque son dependencias pertinentes; no se copia auditoría/logins de esos miembros. La ventana DBA, cliente que aborta ante error y aislamiento de destino siguen siendo requisitos. Guards no sustituyen locks contra escrituras simultáneas ajenas a esa ventana.

MySQL probado 5.7.44; no acredita otros motores/versiones, login/React o API OCR. El ensayo conserva ROLLBACK. No se cambia selección de catálogo/intención. Procesos/paquetes anteriores deben regenerarse; no se reescribe el archivo de Downloads ni se aplica DML sobre bases reales. Sin CI, API principal, commit, merge o publicación.

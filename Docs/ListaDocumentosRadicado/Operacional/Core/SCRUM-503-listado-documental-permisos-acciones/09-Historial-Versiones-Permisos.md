# SCRUM-503 — Historial documental, identidad de versión y permisos

Estado: exploración y diseño candidato, sin implementación de API de historial o ejecutores de versiones. Investigación solicitada por el usuario el 2026-11-25. Se ejecutaron siete consultas de metadatos DA/WF, sin leer registros de negocio ni ejecutar login, E2E, escrituras SQL/XML o archivos documentales.

Esquema real: [009](Evidencias/009-esquema-historial-versiones.json). Fuentes/hashes: [010](Evidencias/010-fuentes-historial-versiones.json). Antecedentes: [contrato candidato](05-Contratos-Api.md), [plan de pruebas](07-Pruebas.md) y [exploración original](../../../../Architecture/ListaDcoumentosRadicado/Exploracion/2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md). Los resultados de esta revisión no certifican comportamiento runtime.

## Tablas verificadas y responsabilidades

| Tabla existente DA | Responsabilidad acreditada |
|---|---|
| `ra_ver_version_documento` | Registro de cada versión: identidad, gabinete/documento, número, fecha, creador/propietario registrado, estado activo/eliminado/firma y referencias físicas. |
| `ra_ver_control_version_documento` | Control del contador por gabinete/documento; no es el historial ni la identidad de una versión. |
| `ra_ver_log_version_documento` | Auditoría de operaciones sobre versiones; no sustituye la lista de versiones ni acredita permisos. |
| `system1` | Catálogo de gabinete: `id_gabinete` es PK y `NOMBRE` es único; resolver por servidor su correspondencia. No exponer rutas de almacenamiento. |

Las cuatro tablas están en InnoDB en la captura actual. La tabla de control tiene índice único `(system1_id_gabinete, id_imagen)`. La tabla de versiones tiene PK `id_registro_version` y FK de gabinete; no aparece una restricción única que garantice una sola versión activa por documento. La auditoría referencia la versión por `ra_ver_ver_docu_id_registro_version`.

No se propone crear otra tabla de historial, sustituir el almacenamiento ni añadir índices como efecto lateral de esta investigación. No se consultaron filas para evaluar cardinalidad o calidad de datos existente.

## Identidad y pertenencia

| Dato | Interpretación y tratamiento propuestos |
|---|---|
| `id_registro_version` | PK `BIGINT UNSIGNED`: identidad única de la versión. No usar el número de versión como ID. En el nuevo puerto/JSON candidato, transportar `IdRegistroVersion` como cadena decimal positiva para conservar precisión en JavaScript y todo el rango unsigned de MySQL. No cambia contratos existentes que usan long. |
| `system1_id_gabinete` + `ID` | Identidad del documento al que pertenece la versión: gabinete canónico y documento del gabinete. La selección debe acreditar ambos, además del acceso original al documento/radicado. |
| `nombre_gabinete` | Referencia redundante que debe concordar con `system1`; una contradicción no se corrige confiando en el texto del cliente. |
| `id_version_doc` | Número de versión del documento, no identidad global ni orden temporal garantizado después de restauraciones. |
| `id_usuario_gestion` | Identidad de Gestión registrada en la versión; el legado la compara con el actor de Gestión para restaurar/eliminar. No sustituirla por el asignatario WF o el propietario del radicado. |
| `id_usuario_da` / `USER_DA` | Referencias DA registradas en esa versión; no son automáticamente el propietario actual del documento ni una concesión al actor. No incluirlas en motivos públicos. |
| `ID_REGISTRO_VERSION` / `ID_VERSION_DOC` del gabinete | Referencias de la representación actual. Contrastar con versión activa cuando se determine elegibilidad; no elegir silenciosamente la fila de mayor ID. |

El acceso a una versión se acredita en el orden: actor/contexto permitido → documento canónico y relación autorizada → versión que pertenece exactamente a ese gabinete/documento → permiso de operación → restricciones vigentes. Un ID válido de versión de otro documento no habilita acceder a él.

## Lectura del historial

El [lector legado](../../../../../../../Gestion/Class_ra_ver_version_documento.vb) (`Solicita_lista_versiones_de_documentos`, línea 437) consulta `ra_ver_version_documento` por documento y gabinete, excluyendo `ESTADO_ELIMINA_VERSION=1`. Devuelve ID, número, fecha, activo, tipo y firma. No define ORDER BY ni exige en ese método un permiso de lectura. El [servicio legado](../../../../../../../webservice/WebServiceVersionDocumento.asmx.vb) publica ese listado; no adoptarlo como prueba de autorización moderna.

La búsqueda en Models/Repository/Services/Controllers modernos localiza una lectura de versiones dentro de [restricciones de firma de SCRUM-500](../../../../../../MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/RestriccionesFirmaTipologiaRepository.cs), no un proveedor moderno de historial/restauración/eliminación. Los modelos de versiones del editor y tokens de concurrencia de expedientes no son este historial.

Contrato interno candidato para el puerto de historial:

- Entrada: contexto canónico acreditado, gabinete/documento y paginación acotada; sin propietario, permiso, ruta física o identidad de versión de editor como autoridad del cliente.
- Salida por versión: `IdRegistroVersion` decimal, `NumeroVersion`, `FechaRegistro`, `EsActual`, `EstadoFirmaDigital`, `TipoArchivo` y capacidades de operaciones aplicables. Referencias redundantes solo si son necesarias para selección/reconciliación.
- La fecha procede de DATETIME sin zona. No etiquetarla como UTC ni añadir `Z` sin acreditar la zona/conversión del origen. La representación definitiva de fecha queda en el contrato final.
- Orden estable propuesto: `fecha_registro_version DESC, id_registro_version DESC`. Filas y total usan la misma pertenencia y exclusión de eliminadas; no filtrado posterior que rompa la paginación.
- Documento autorizado sin filas de versión: historial vacío; no fabricar una versión inicial, no insertar control ni llamar escritores. Documento inexistente o relación no acreditada no equivale a historial vacío.
- El lector normal no expone versiones eliminadas. Una consulta administrativa de eliminadas sería otro alcance, no una concesión implícita del maestro.
- Para elegibilidad de mutación, verificar estados válidos y representación actual inequívoca; no inferir unicidad del esquema. Cualquier política pura que se extraiga de SCRUM-500 debe conservar sus pruebas y no reutilizar su lector `ForUpdate` para pintar menús.
- `restaurar_version` / `eliminar_version` permanecen `selection_required` hasta acreditar una versión concreta; el permiso del documento no certifica elegibilidad de todas sus versiones.
- La condición de versionamiento habilitado debe proceder de una fuente verificada del contexto/proveedor. La llamada legacy de configuración inspeccionada solo obtiene el ID de gabinete para listar; no acredita un flag específico de habilitación. No derivarlo de que exista la tabla ni inventar un campo. Caracterizar esta disponibilidad antes del contrato final; separarla de la concesión y de un historial vacío.

No se define una URL ejecutora inexistente ni se invoca ASMX desde la nueva API. El puerto se prepara dentro del alcance SCRUM-503; la conexión al ejecutor real y sus efectos físicos requieren su integración correspondiente, conservando la instrucción de no modificar almacenamiento.

## Permisos de consulta aprobados

Q-04 difiere la [alternativa RBAC](10-Propuesta-Permisos-Documentales-Rbac.md) a una segunda versión; SCRUM-503 mantiene los perfiles actuales. Q-05 aprueba los seis campos siguientes y su SQL ([014](Evidencias/014-decision-historial-sql.json)). Tras el reporte «aplicados» del usuario, [015](Evidencias/015-verificacion-metadatos-permisos-aplicados.json) confirma ocho campos en DA y uno WF contando firma/historial, todos INT NOT NULL DEFAULT 0. No se leyeron concesiones ni se implementó lectura/JWT; los valores predeterminados no acreditan permisos efectivos de usuarios.

La consulta actual de metadatos de los perfiles revisados no encuentra flags dedicados a leer el historial documental. Sí encuentra `PermisoHistorialCorrespodencia` y permisos de indexación histórica de Correspondencia: no equivalen a este historial. Los flags normales y maestros de mutación tampoco conceden lectura por arrastre. Abrir un documento conserva la excepción funcional ya aprobada; consultar su historial exige permiso propio.

Se aprueba reutilizar la ubicación de los permisos de versiones de cada módulo, con seis campos nuevos `INT NOT NULL DEFAULT 0`, concedidos solo cuando valgan 1:

| Ámbito | Tabla existente | Nuevo campo aprobado | Claim candidato |
|---|---|---|---|
| WF | `permisos_usuario_workflow` (alias WF) | `UTIL_VER_WF_CONSULTA_VERSION_DOCUMENTO` | `wf.ver.version.consultar` |
| RA | `remit_dest_interno_perfil_produccion` (alias DA) | `UTIL_VER_RA_CONSULTA_VERSION_DOCUMENTO` | `ra.ver.version.consultar` |
| COR | Misma tabla GD | `UTIL_VER_COR_CONSULTA_VERSION_DOCUMENTO` | `gcor.ver.version.consultar` |
| PR | Misma tabla GD | `UTIL_VER_PR_CONSULTA_VERSION_DOCUMENTO` | `gd.produccion.ver.version.consultar` |
| DA | Misma tabla GD | `UTIL_VER_DA_CONSULTA_VERSION_DOCUMENTO` | `da.ver.version.consultar` |
| MIG | Misma tabla GD | `UTIL_VER_MIG_CONSULTA_VERSION_DOCUMENTO` | `gd.mig.ver.version.consultar` |

SQL de historial aprobado: [03 base documental DA](Sql/03-agregar-permisos-historial-documental-mysql51.sql) y [04 base Workflow WF](Sql/04-agregar-permiso-historial-workflow-mysql51.sql). La [consulta 02](Sql/02-verificar-permisos-firma.sql) ahora verifica firma e historial; ejecutarla antes y después en cada base. No repetir un ALTER si sus columnas ya existen; ante aplicación parcial, ajustar a las ausentes. No aplicar nuevamente el script 01 de firma si ya se ejecutó. El SQL solo agrega columnas, no concede permisos a usuarios. La ubicación RA de versiones sigue el perfil GD existente, distinta de su firma propia en perfil radicador. Mantener relaciones/identidades de servidor y emisión desde los inicios utilizados; no importar todo el perfil GD al iniciar WF.

CONSULTA aplica únicamente lectura y el permiso del ámbito de origen acreditado, sin inventar un séptimo permiso de mutación/consulta global ni habilitar acciones de escritura. El ámbito no se obtiene de un SourceModule enviado libremente por el cliente.

## Normales, propiedad y maestros: caracterización del legado

Las familias existentes `UTIL_VER_{WF|RA|COR|PR|DA|MIG}_*` conservan sus fuentes. En la nueva composición se deben emitir/resolver códigos específicos por módulo, manteniendo compatibles los agregados históricos `gd.ver.version.*` sin usarlos como concesión transversal.

| Operación | Autoridad normal / alternativa general | Propiedad comparada en el legado | Restricciones observadas que el maestro no elimina |
|---|---|---|---|
| Reemplazar documento | Normal del módulo o `UTIL_VER_MASTER_REMPLAZA_VERSION_DOCUMENTO` | Propietario del archivo actual del gabinete (`USER` frente al login DA), no dueño de una versión histórica. Maestro general exceptúa propiedad sin normal; excepción WF requiere normal WF para autorizar la acción. | Contexto, documento y demás restricciones del ejecutor. H03 de reemplazo PDF sigue separado. |
| Restaurar versión | Normal del módulo o `UTIL_VER_MASTER_RESTAURA_VERSION_DOCUMENTO_GABINETE` | `id_usuario_gestion` de la versión frente al actor Gestión. El maestro general exceptúa propiedad. En WF, `UTIL_VER_WF_MASTER_REMPLAZA_VERSION_DOCUMENTO` también exceptúa esa comparación, pero no concede restauración sin normal WF. | No restaurar la versión ya activa; cuando existe expediente, comprobar estado y representación requerida. El legado rechaza expediente cerrado y XML requerido ausente; no exige inventar un expediente cuando no existe. |
| Eliminar versión | Normal del módulo o `UTIL_VER_MASTER_ELIMINA_VERSION_DOCUMENTO` | `id_usuario_gestion` de la versión frente al actor Gestión; solo el maestro general de eliminar exceptúa esta comparación en el método revisado. | Versión activa o firmada rechazada; no es eliminación del documento principal. |

Los tres maestros generales ya existen en el perfil GD: no necesitan nuevas columnas. Códigos candidatos separados: `gd.ver.master.version.reemplazar`, `gd.ver.master.version.restaurar`, `gd.ver.master.version.eliminar`. Los builders actuales mezclan estas fuentes con normales en los agregados; añadir la distinción exige implementación y pruebas JWT, no concesiones nuevas.

La excepción WF de restauración es una excepción de propiedad, no un permiso para restaurar. El maestro de reemplazo general no concede restauración ni eliminación. No extender la excepción WF a la eliminación de versiones ni a otros módulos por analogía. El DELETE documental es otra operación y conserva la implementación moderna de su pipeline; la comparación histórica P-07 no exige redefinir su regla WF ni trasladar maestros entre estas operaciones.

La restauración de una versión firmada tiene ramas específicas en el legado; no copiar automáticamente la prohibición de eliminación como regla de restauración. El ejecutor integrado debe acreditar sus reglas completas antes de anunciar `CanExecute=true`. No se implementan ni cambian escritores físicos, archivos, inventario o XML en esta investigación.

## Verificación requerida antes de cerrar implementación

- SQL real aislado: pertenencia por gabinete/documento, PK de versión distinta del número, mismo ID de documento en dos gabinetes, orden/paginación/total, historial vacío, eliminadas excluidas y estados contradictorios.
- Precisión: IDs de versión mayores de `Number.MAX_SAFE_INTEGER` y rango unsigned, cadena decimal positiva, rechazo de formatos no canónicos sin conversión JavaScript a Number.
- Permisos: cada módulo aislado, perfil ausente, 0/1, maestros sin normal y negativos entre operaciones; consulta del historial sin conceder mutaciones y apertura sin requisito de historial.
- Propiedad: archivo actual, versión, radicado y tarea con propietarios distintos; excepción WF en restaurar con normal obligatorio y sin autorización de eliminar.
- Consulta pura: no crear versión inicial/control, no abrir transacciones de escritura ni ejecutar restaurar/eliminar para conocer capacidades; evidenciar llamadas y estado.
- Contratos/puertos: selección de versión, rechazo de referencias cruzadas, capacidades, errores serializados/sanitización/correlación/Production; sin URL externa inventada.
- E2E real supervisada solo para APIs integradas y casos acordados; los puertos sin ejecutor se acreditan mediante contratos/dobles identificados. No hay ejecución de estos escenarios todavía.

Resultado de P-05/P-06: estructura y semántica caracterizadas por esquema y código; quedan implementación, contrato serializado y pruebas. P-04 tiene tablas/campos aprobados y esquema verificado en 015 tras aplicación por el usuario; lectura de perfiles, concesiones, claims y pruebas pendientes. No se declara el historial listo por existir sus columnas.

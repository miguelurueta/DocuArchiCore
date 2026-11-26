# Refinamiento SCRUM-503

Estado: en curso. Q-01 aprobada: resolución propia de Producción, DocuArchi y Migración. Q-02 aprobada: conservar la regla actual de eliminación en Radicación. Q-03 aprobada: permisos propios de firma RA, MIG y COR, denegados por defecto y sin herencia WF/GD. Las decisiones no certifican implementación ni comportamiento HTTP.

## Foco vigente de la entrega

El usuario precisa: «estamos actualizando la api de lista documentos». SCRUM-503 actualiza la API de listado existente y la respuesta de contexto/capacidades/descriptores por fila. Los permisos se investigan porque determinan las acciones que devuelve el listado; no se construye un sistema de administración de permisos distinto.

La eliminación documental es una dependencia ya implementada: reutilizar su pipeline para CanDelete y conservar la acción/contrato actuales. No crear esquemas o tablas de eliminación, redefinir su política, reimplementar DELETE ni modificar almacenamiento. La exploración de versiones, firma y otros orígenes documenta sus fuentes y puertos para el listado; no convierte sus ejecutores o los módulos completos en alcance de esta entrega. Los únicos campos SQL incorporados hasta ahora son los nueve de firma/historial aprobados y verificados en 015.

La pregunta adicional sobre cambiar a documento individual frente a conjuntos no se toma como una decisión funcional bloqueante ni como una nueva API. Se retira esa bifurcación de alcance: preservar el componente de listado compartido y documentar los contextos aprobados dentro de él. No se revocan Q-01..Q-05 ni se declara implementado un módulo inexistente. Continúa la exploración sin código de producción.

## Fuentes y resultado de descubrimiento

- Fuente funcional: `Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md` y las 827 líneas de su exploración consolidada, incluidas las aclaraciones posteriores a las matrices.
- Antecedente: SCRUM-405, listado operacional existente; SCRUM-500, tipología WF/RA ya incorporada a los checkouts principales. El documento 26 de SCRUM-500 conserva GR como propuesta dependiente.
- Evidencia de fuentes/HEAD: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Evidencias/001-descubrimiento-fuentes.json`.
- Desarrollo frontend separado: `D:/imagenesda/React/DocuArchiCore.react`, main `4ae555098f169dceaef1b5899045f59ca12c327c`; se registra un cambio local ajeno y se conserva sin editar.
- La API principal conserva dos archivos locales modificados de configuración/IDE; se registran solo sus hashes para preservación.

## Decisiones ya establecidas

1. Actualizar las fronteras actuales de consulta/operacional y el contrato Dynamic UI; no crear otro listado.
2. Apertura sin permiso funcional adicional, propietario, firma o estado como barrera. Conservar autenticación y resolución técnica.
3. Contexto/origen independientes de CanDelete; cada acción obtiene su propia decisión de servidor.
4. Maestro general de reemplazo desde su flag GD: transversal, permite propiedad ajena sin exigir normal del módulo y conserva restricciones. No concede otras acciones.
5. Propiedad, actor, permiso y selección de versión se acreditan en backend. Los propietarios de archivo, versión, radicado y tarea no son intercambiables.
6. Tipología conserva permisos y contrato WF/RA de SCRUM-500. No añadir WorkflowAccessMode al PATCH ni forzar Radicación para GR.
7. Evaluación de acciones exclusivamente de lectura. No invocar PATCH, preparadores SQL/XML ni escritores para pintar el menú.
8. Sin React, almacenamiento físico, concesiones reales o DDL aplicado en este refinamiento. H03 del ejecutor PDF sigue como dependencia para conectarlo.
9. Q-01 aprobada por instrucción del usuario: «aprobada la resolucion de los otros modulos», referida a Producción, DocuArchi y Migración. Implementar sus resolutores sobre la API compartida con acceso y referencias propios; no tratarlos como aliases de Radicación. CONSULTA conserva su modo de solo lectura.

## Decisiones funcionales consultadas

| ID | Decisión | Estado y efecto |
|---|---|---|
| Q-01 | Resolutores propios de Producción, DocuArchi y Migración | Aprobada. Incluidos en SCRUM-503; fuentes, identidad y contrato por caracterizar antes de implementar. No equivale a que ya estén disponibles. |
| Q-02 | Eliminación de archivos ajenos en RA | Aprobada por el usuario: «conserva, regla». Conservar la política actual de la API: permiso existente y demás restricciones, sin añadir comprobación de propiedad ni importar el maestro WF legado. |
| Q-03 | Firma RA/COR/MIG: permisos propios | Aprobada. A la propuesta de permiso propio COR, denegado por defecto y sin heredar WF/GD, el usuario respondió «si», completando el mismo criterio RA/MIG. Diseñar `ra.firma.digital`, `mig.firma.digital` y `gcor.firma.digital` independientes. Fijar columnas/fuentes y SQL antes de implementar; no concederlos automáticamente. La revisión 006 conserva los antecedentes legados. |
| Q-04 | Normalización de permisos documentales sobre RBAC | Diferida por el usuario a una segunda versión del sistema nuevo, por complejidad administrativa. SCRUM-503 mantiene perfiles/administración actuales y separación de permisos por módulo/acción. No migrar concesiones ni ampliar el proveedor RBAC en este cambio. Evidencia 013. |
| Q-05 | Seis campos propios de consulta de historial | Aprobados por el usuario; SQL preparado (014). El usuario informa «aplicados» y la verificación actual de metadatos 015 confirma los nueve campos nuevos de firma/historial: ocho DA y uno WF, INT NOT NULL DEFAULT 0. El agente no aplicó DDL ni leyó concesiones de usuarios; integración backend pendiente. |

## Permisos propios de firma RA, MIG y COR

Decisión vigente posterior a la exploración: Q-04 difiere la normalización RBAC a una segunda versión por complejidad administrativa. `10-Propuesta-Permisos-Documentales-Rbac.md` se conserva como antecedente futuro. Para SCRUM-503 siguen vigentes la firma propia y las tablas/campos ya aprobados abajo; no se sustituyen por catálogo/asignaciones RBAC. El SQL previo no se ejecutó por el agente. Se continúa solo en exploración, sin código de producción.

La propuesta expuesta al usuario define `ra.firma.digital` para Radicación. Su instrucción posterior «lo mismo para migracion» incorpora el mismo criterio para Migración (`mig.firma.digital`); su respuesta «si» aprueba también el permiso independiente para Correspondencia. El código candidato COR es `gcor.firma.digital`, consistente con la familia propuesta `gcor.ver.version.*`. Son permisos nuevos por diseñar/implementar, no claims actualmente emitidos.

- Concesión explícita por ámbito, valor inicial denegado y emisión del claim únicamente desde fuente confiable con valor 1; no copiar permisos WF/GD ni usar sus claims como alternativa automática.
- Tablas/campos aprobados por el usuario («aprobado»): `perfilar_usuario_radicador.FIRMA_DIGITAL_DOCUMENTO_RA` y `remit_dest_interno_perfil_produccion.FIRMA_DIGITAL_DOCUMENTO_MIG` / `FIRMA_DIGITAL_DOCUMENTO_COR`. Reutilizar perfiles; no crear tablas paralelas. Los modelos y repositorios actuales confirman esas tablas; la evidencia histórica DA registra MySQL 5.1.37. Las tres columnas se proponen `INT NOT NULL DEFAULT 0`. Verificar emisión en los inicios de sesión realmente utilizados, incluido Workflow cuando sirve Gestión de Respuesta.
- SQL entregado para ejecución por el usuario: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Sql/01-agregar-permisos-firma-mysql51.sql`, con consulta de verificación `02-verificar-permisos-firma.sql` en la misma carpeta. No ejecutado por el agente; no conceder permisos a usuarios concretos. Revisar columnas presentes antes de repetir un ALTER, especialmente si hubo ejecución parcial.
- Integrar modelo, lectura del perfil, builder, metadata administrativa y pruebas de aislamiento entre módulos/JWT, perfil ausente y valores sin concesión.
- La evaluación del menú sigue siendo de lectura; una concesión exige además acceso al documento y restricciones de firma. La preparación del puerto no certifica una API ejecutora de firma integrada.
- El permiso COR es independiente de la configuración que exige firmar una respuesta. Esa configuración no se transforma en concesión general sobre archivos ni el claim WF habilita automáticamente la acción COR.

## Cierres técnicos necesarios durante el diseño

- P-04: fuente/tablas/campos aprobados por Q-05 y esquema aplicado por el usuario. La verificación 015 confirma seis flags de lectura y tres de firma, todos INT NOT NULL DEFAULT 0, mediante dos consultas de metadatos DA/WF. Pendientes lectura/claims/metadata/pruebas; no se leyeron valores de concesiones de usuarios ni se acredita funcionalidad de la API por existir las columnas. No inferir consulta desde mutaciones, maestros o historial de correspondencia.
- P-05: esquema y código acreditan `ra_ver_version_documento` (PK unsigned, gabinete/documento, dueño de versión), tabla de control y auditoría, todas InnoDB. El documento 09 caracteriza pertenencia, precisión decimal en JSON candidato, historial vacío sin inserciones, paginación y selección; proveedor moderno/contrato/pruebas siguen pendientes. No usar versiones del editor ni fabricar un historial.
- P-06: caracterizados maestros generales existentes e independientes de reemplazar/restaurar/eliminar, sin nuevas columnas. Restaurar/eliminar comparan dueño Gestión de la versión; reemplazar compara archivo actual. Excepción WF de propiedad en restaurar exige normal WF y no concede eliminar. Documento 09 conserva fuentes/límites; implementación y pruebas pendientes. El maestro general de reemplazo no concede otras acciones.
- P-07: reutilizar la implementación vigente del repo nuevo como autoridad de eliminación documental, sin abrir una nueva decisión funcional por diferencias con el legado. El listado operacional y `EliminarDocumentoUseCase` ya consumen `IStorageDeleteRestrictionPipeline`; `DeleteOwnershipRule` aplica el recorrido WF actual. La comparación histórica explica fuentes anteriores, no prescribe reemplazar la política moderna. Verificar regresión e identidades con el pipeline existente y conservar ámbitos DA; cualquier defecto concreto que aparezca se registra con evidencia propia, no como regla nueva supuesta ni modificación automática de almacenamiento.
- P-08: propuesta 12 incorporada como base técnica del refinamiento por instrucción de adelantar estas tareas. D-01..D-12 y RQ-01..RQ-17 fijan negociación, contexto/capacidades y compatibilidad; tareas atómicas y aceptación en documento 13, integración frontend en 06. Los ejemplos siguen siendo ficticios y 018 conserva las fuentes revisadas; 019 acredita preparación/validación estática, no implementación. Validación HTTP y adaptación FE continúan pendientes, sin pedir al usuario decidir nombres técnicos para poder planificar.
- P-09: resuelto por Q-04: normalización RBAC fuera de SCRUM-503, propuesta para una segunda versión. Conservar exploración 10 y evidencias 011/012 como antecedentes, sin ampliar proveedor ADM_* ni migrar concesiones. La integración de permisos sigue los perfiles actuales, incluidos los seis flags de historial aprobados por Q-05.
- P-10: fuentes PR/DA/MIG caracterizadas en `11-Exploracion-Resolutores-Produccion-DocuArchi-Migracion.md`, con cuatro consultas de metadatos (016), sin negocio ni código. La investigación sirve a los resolutores/contexto del listado aprobados en Q-01; no exige construir sus módulos, otra API o políticas completas de operaciones ajenas. Mantener los hallazgos de referencias/radicado/clave compuesta y las fuentes de acceso como límites técnicos del contrato. La bifurcación propuesta documento individual/conjunto se retira como decisión bloqueante; no ampliar el alcance del listado ni suponer autorizaciones desde metadatos/creador.

## Puerta para implementación/publicación

La instrucción «creo que estas tareas las puedes adelantar tu» autoriza completar diseño, escenarios y desglose ahora. Se adelantan esos entregables sin marcar una nueva aprobación funcional del usuario ni iniciar código de producción. Las tareas documentales 3.1–3.3 se cierran con evidencia 019; el estado `done` de los artefactos OpenSpec significa que existen, no que el producto esté implementado. La siguiente actividad técnica independiente queda identificada en 1.2/2.2; no se exige otra confirmación para la documentación autorizada.

El estado nativo inicial marca los cinco repositorios hermanos `traceability_only`; eso no refleja aún el impacto funcional del prompt. El diseño prevé modificaciones en API, DTOs, Services, Repository y Models: Q-01 exige ampliar el catálogo/modelo de contexto existente. Nuevos modelos de tablas o columnas siguen sujetos a estructura real y aprobación específica. Reconciliar PR Plan, sync y estado nativo después de cerrar el alcance, sin fabricar PRs vacíos ni adelantar acceptance.

No se registra arquitectura aprobada, ERR/LEG/DOC PASS ni tareas runtime completadas. Q-01..Q-05 están resueltas; esquema de firma/historial aplicado por el usuario y verificado en 015, sin implementación backend certificada. Proveedor/contrato de historial/versiones, disponibilidad de versionamiento y caracterización de nuevos resolutores siguen abiertos como trabajo técnico. La eliminación WF se reutiliza desde el pipeline moderno, sin redefinición funcional pendiente. Las evidencias conservan cada decisión sin reescribir checkpoints históricos; continúa la restricción de explorar sin código de producción.

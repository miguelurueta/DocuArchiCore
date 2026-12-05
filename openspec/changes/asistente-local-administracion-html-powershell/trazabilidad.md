# Trazabilidad del cambio

25 requisitos, nueve decisiones y 48 tareas. Esta matriz vincula requisitos y tareas;
el estado está en tasks.md y la evidencia ejecutada en la carpeta documental propia.

## Requisitos

| Requisito | Especificación | Escenarios | Tareas |
|---|---|---:|---|
| RQ-01 | [Inicio autónomo y dependencias explícitas](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.2, 7.1 |
| RQ-02 | [Sesión local y acceso desde el navegador](specs/admin-assistant-local-runtime/spec.md) | 2 | 2.1, 2.2, 2.3, 6.1, 7.2 |
| RQ-03 | [Frontera de lectura y ausencia de ejecución SQL](specs/admin-assistant-local-runtime/spec.md) | 3 | 2.3, 3.1, 7.1 |
| RQ-04 | [Errores locales observables y sanitizados](specs/admin-assistant-local-runtime/spec.md) | 3 | 2.5, 2.6, 6.1, 7.3, 8.3 |
| RQ-05 | [Límites, expiración y cierre](specs/admin-assistant-local-runtime/spec.md) | 2 | 2.1, 2.2, 2.4, 3.1, 5.6, 7.2 |
| RQ-06 | [Conexión aprobada y aislamiento verificable](specs/admin-assistant-rbac-planning/spec.md) | 2 | 1.3, 3.2 |
| RQ-07 | [Esquema compatible y fallo cerrado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.3, 7.5 |
| RQ-08 | [Identidades de Gestión y motivo del cambio](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.4, 4.1, 4.5 |
| RQ-09 | [Alta de nodo administrativo personalizado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.5, 4.2 |
| RQ-10 | [Permisos y asociaciones explícitas](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.5, 4.3 |
| RQ-11 | [Composición e impacto del perfil](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.6, 4.4, 6.3, 7.5 |
| RQ-12 | [Asignaciones, equivalencia y revocaciones](specs/admin-assistant-rbac-planning/spec.md) | 3 | 3.4, 3.6, 4.5, 5.2, 5.3, 7.5 |
| RQ-13 | [Revisión ligada al estado consultado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 4.6, 5.6, 6.4, 7.5 |
| RQ-14 | [SQL completo para filas y relaciones necesarias](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.1, 5.2, 5.3, 7.4 |
| RQ-15 | [IDs reservados y borradores no aplicables](specs/admin-assistant-sql-packages/spec.md) | 2 | 4.7, 5.4 |
| RQ-16 | [Ensayo, aplicación manual y precondiciones](specs/admin-assistant-sql-packages/spec.md) | 3 | 5.4, 7.4 |
| RQ-17 | [Exportación confinada, segura y coherente](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.5, 5.6, 5.7, 7.6 |
| RQ-18 | [Reporte y comprobación posterior a la aplicación](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.7, 5.8, 6.5 |
| RQ-19 | [Recorrido íntegramente HTML](specs/admin-assistant-html-workflow/spec.md) | 1 | 6.1, 6.2, 7.7 |
| RQ-20 | [Preguntas según la operación y el estado](specs/admin-assistant-html-workflow/spec.md) | 2 | 4.1, 6.2, 7.7 |
| RQ-21 | [Revisión, edición y árbol sin pérdida de contexto](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.3, 6.4, 7.7 |
| RQ-22 | [Visibilidad y funcionalidad diferenciadas](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.5, 7.7 |
| RQ-23 | [Accesibilidad y presentación adaptable](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.4, 6.6, 7.7 |
| RQ-24 | [Evidencia propia y límites de aceptación](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.1, 7.1, 7.3, 7.4, 8.1, 8.2, 8.3 |
| RQ-25 | [Independencia de compilación y publicación de la API](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.4, 7.8 |

## Decisiones

| Decisión | Diseño | Tareas |
|---|---|---|
| D-01 | Entrega autónoma y dependencias comprobadas | 1.2, 1.4, 3.1, 7.1, 7.8 |
| D-02 | Host local y sesión de operador | 2.1, 2.2, 2.3, 2.4, 6.1, 7.2 |
| D-03 | Conexiones y consultas estrictamente de lectura | 1.3, 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 7.1 |
| D-04 | Plan del cambio separado del transporte | 3.4, 3.5, 3.6, 4.1, 4.2, 4.3, 4.4, 4.5, 5.3, 6.2, 6.3, 7.5 |
| D-05 | Snapshot, equivalencia y prevención de duplicados | 4.6, 4.7, 6.3, 6.4, 7.5 |
| D-06 | Paquete SQL completo, cerrado y ejecutado por el DBA | 4.7, 5.1, 5.2, 5.3, 5.4, 5.5, 7.4, 7.6 |
| D-07 | Reportes, archivos y comprobación posterior | 5.6, 5.7, 5.8, 6.4, 6.5, 7.6 |
| D-08 | HTTP local y diagnóstico ERR-01..08 | 2.3, 2.5, 2.6, 6.1, 7.2, 7.3, 8.3 |
| D-09 | Pruebas y documentación propia | 1.1, 6.6, 7.1, 7.4, 7.7, 8.1, 8.2, 8.3 |

Complejidad relativa: 7 S y 41 M; sin promesa de horas. La revisión arquitectónica
vincula ERR-01..08 con fuentes y pruebas HTTP reales. La evidencia histórica de
planificación se conserva sin presentarla como prueba de implementación.

## Extensión integrada Perfiles y permisos — 4 de diciembre de 2026

D-10 y RQ-26..31 amplían la misma aplicación sin debilitar plantillas v1 ni reinterpretar RQ-12 usuario–perfil. Tareas 9.1/9.2 formalizan contrato y auditoría; 10.1..10.8 implementan consulta/planificación/impacto/vigencia; 11.1..11.6 integran SQL/eventos/verificación/formulario/ayuda; 12.1..12.8 aportan pruebas y documentación propia.

POST /local/perfiles/consultas y POST /local/perfiles/planes consumen el envelope existente y se integran con /local/paquetes y /local/verificaciones. No son BE-04 productivo ni ejecutan DML. Fuente de eventos: DDL propuesto adm_rbac_evento instalado manualmente, validado sin autorreparación. request_id del evento identifica la petición HTTP que construyó el plan; cada par cambiado tiene UUID estable propio para replay SQL. Esperar estado final para replay de un evento existente impide reaplicar un paquete antiguo tras una reactivación posterior.

La evidencia nueva se guarda en `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-perfiles-independientes/`, enlazando antecedentes. El estado de cada tarea y la revisión API/documental debe actualizarse con resultados vigentes, sin atribuir estos casos a los PASS históricos.

## Extensión UX aprobada — D-11 / RQ-32..35

D-12/RQ-36 y tareas14 corrigen el caso del video114900/SQL02-ensayo(6): casillas sin acción no pueden pasar a revisión. Guard compartido antes de HTTP, aviso en cabecera y botón explícito de lote; mantiene creación vacía y Map de acciones anteriores. Evidencia y documentación propias en `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-seleccion-permisos-sin-preparar/`. Solo frontend/ayuda; sin modificación de API, SQL ni base real.

Tareas13.1..13.8: catálogo SQL por página/filtros sin snapshot completo, tabla por estados y selección/acciones por lote, límite100 atómico local, pendientes/deshacer/descarte, continuidad de revisión/auditoría. Ruta nueva POST /local/perfiles/catalogo; consultas y planes anteriores conservados. Documentación/evidencia propia en `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil/`. Sin nueva aplicación, tablas, APIs productivas ni DML HTTP. ERR-01..08 aplica a esta frontera y se contrasta con respuestas/logs Production; LEG C# no aplica.

## Modos SQL explícitos — D-13 / RQ-37..39

Tareas15.1..15.5 agregan02-aplicacion.sql al paquete y descarga enum aplicacion, templateVersion3/seis archivos. La alternativa de ensayo se conserva con ROLLBACK y la definitiva usa COMMIT desde un generador tipado común; ambas exigen00 del mismo plan y la misma conexión. Se conservan revisión, snapshot, auditoría/replay y límites. Tres consumidores, ayuda y reporte offline actualizados sin edición manual; ERR aplica al contrato HTTP aditivo. Documentación/evidencia propias SCRUM-PENDIENTE-sql-ensayo-aplicacion. Sin nuevas tablas/API productiva/C#/CI ni bases reales.

## Personas variables en SQL — D-15 / RQ-43..45

Tareas17.1..17.4: proyección tipada solo SQL, configuración y usuarios activos en00, sellos de valores en02-ensayo/aplicación y consulta de auditoría/destinatario en03. Modelo/UI/API y auditoría histórica conservados; verificador HTTP ligado al plan original. Evidencia propia SCRUM-PENDIENTE-variables-personas-sql:25 casos de perfiles/variables,28 de regresión de menús/OCR y15 de componentes, más sintaxis. No tablas, DML HTTP, C#, CI ni bases reales.

## Selector de perfiles en plantillas — D-14 / RQ-40..42

Tareas16.1..16.4 agregan instalación de consulta/búsqueda/selector de candidatos para definir o requerir, copia de textos a borrador y preservación de descripción importada. Reutilizan /local/consultas sin modificar contrato/rutas/errores; el backend vigente sigue revalidando equivalencia y extras en cada destino. Elegir no declara ni asigna personas. Evidencia propia SCRUM-PENDIENTE-selector-perfil-existente: DB Docker, navegador, más de200 perfiles, fallos/paginación/contexto y regresión de ayuda33 campos/perfil opcional. Sin cambios de API/SQL/C#/CI/bases reales.

## D-16 — SQL autonomo

| Origen | Tareas | Fuentes | Verificacion y evidencia |
|---|---|---|---|
| D-16/RQ-46 |18.1/18.2/18.4| PaquetesSql.ps1, generadores00/02/03 y manifiesto4 | SQL autonomo Docker, personas por archivo y transacciones cerradas |
| D-16/RQ-47 |18.2/18.4| Crear-ComprobacionesSqlRbac, Crear-CondicionesEsquemaAcotadoSqlRbac | Conflicto tras00, esquema, auditoria, replay y codigos de fallo |
| D-16/RQ-48 |18.3/18.5| Tres interfaces, informe y ayuda | Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/README.md y evidencias/revision-local.json |

RQ-16/RQ-37..39/RQ-43..45 se actualizan para sustituir sellos y transaccion entre archivos. Evidencias previas conservadas por fecha/hash.

## D-17/RQ-49..51

| Origen | Tareas | Fuentes/evidencia |
|---|---|---|
| RQ-49/50 |19.1/19.2| PaquetesSql.ps1, AlcancePlanRbac.ps1; Docker y comparacion de40 salidas |
| RQ-51 |19.3/19.4| SCRUM-PENDIENTE-sql-compacto/README.md, evidencias/revision-local.json, SELECT real y reinicio |

La evidencia D-16 es historica para sus hashes; no se reutiliza como aceptacion actual.

## D-18/RQ-52..54

| Origen | Tareas | Fuentes/evidencia |
|---|---|---|
| RQ-52 |20.1/20.2/20.3| Operandos binarios de PaquetesSql/AlcancePlanRbac; cliente5.1 latin1/utf8 |
| RQ-53 |20.2/20.3| Contador de comprobaciones; error ignorado, omision, NULL y DML Docker |
| RQ-54 |20.1/20.4/20.5| Log/estado real sin DML; SCRUM-PENDIENTE-sql-collations/evidencias/revision-local.json |

El SELECT global de D-17 no probo los SET de acumulacion: sus resultados quedan historicos, sin reutilizarse como aceptacion actual.

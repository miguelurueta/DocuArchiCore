# Cierre técnico previo — SCRUM-500

Fecha: 2026-11-20. Alcance: inspección de fuentes locales y consultas autorizadas de metadatos/recuentos; no ejecución del legado ni modificación de bases de datos por el agente. Los commits y hashes iniciales están en [01-fuentes-previas.json](Evidencias/01-fuentes-previas.json); las fuentes de acceso/restricciones en [18-fuentes-acceso-restricciones.json](Evidencias/18-fuentes-acceso-restricciones.json).

## Alcance y responsabilidades

El endpoint de este ticket atiende exclusivamente Workflow/Radicación. Incluye tres permisos nuevos independientes (Workflow, Radicación y Producción), preserva el permiso existente de Migración y prepara componentes compartidos. SCRUM-501 y SCRUM-502 implementarán sus propias APIs y pruebas.

Aclaración posterior D-13: el archivo puede tomar tipologías de otras series/subseries. Su clasificación actual no es un filtro excluyente. Se conserva D-03 para aplicar la clasificación de destino en WF/RA. El origen ya está definido en D-03 y las secciones 4.1/8 de la exploración: reglas de lista de chequeo del trámite/dirección acreditados. PROMPT-04 lo exige expresamente; no se reabre una selección del catálogo completo. No se ha aprobado rechazar por HTTP 409 una selección por pertenecer a otra clasificación.

| Área | Ruta confirmada, relativa a cada repositorio | Responsabilidad |
|---|---|---|
| DocuArchi.Api | Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/WorkflowRadicacion/ | Frontera HTTP y autorización |
| MiApp.DTOs | DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ | Contrato base y solicitud/respuesta WF/RA |
| MiApp.Models | Models/GestorDocumental/TipologiasDocumentales/Actualizacion/ | Modelos internos solo si resultan necesarios; ampliar perfiles existentes en su ruta actual |
| MiApp.Services | Service/GestorDocumental/TipologiasDocumentales/Actualizacion/ | Resolución, autorización, planificación y orquestación, separadas según responsabilidad |
| MiApp.Repository | Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ | Lecturas y escrituras parametrizadas con DapperCrudEngine/QueryOptions |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/ y Tools/e2e-agent/ | Pruebas e integración; documentación en esta carpeta |

Ruta HTTP confirmada por el usuario el 2026-11-20: `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`, junto con las carpetas de la tabla. El endpoint no existe todavía en el código revisado. La petición, DTO de respuesta y catálogo HTTP están definidos técnicamente en [06-Contrato-HTTP.md](06-Contrato-HTTP.md), por encargo del usuario conforme a las normas de las tareas. Distingue WORKFLOW/RADICACION, gabinete acreditado, selección presente con positivo/null y referencias específicas de tarea/radicado.

Producción y Migración conservan las rutas candidatas de sus prompts y dependerán de interfaces internas verificadas en este ticket. No se fijan aquí sus DTOs completos ni se inventa la política de `null` de Migración.

## Verificaciones V-01 a V-10

| ID | Evidencia local y conclusión | Pendiente antes de implementar |
|---|---|---|
| V-01 | SCRUM real 500; PR 792 y rama del coordinador creados. Ruta HTTP y carpetas confirmadas por el usuario el 2026-11-20. | Resuelta para rutas y responsabilidad por repositorio; contrato detallado sigue en V-09. |
| V-02 | Evidencias 14..17/19 verifican columnas, motores, claves, índices y relaciones del alcance documentado; tablas documentales y 40 gabinetes observados InnoDB. Tres permisos verificados independientemente int(11), NOT NULL, DEFAULT 0. | Inspección completada para el alcance declarado en 02-Acceso-Restricciones-Y-Relaciones.md. Revalidar metadatos al implementar; no repetir altas ni extrapolar otros ambientes. |
| V-03 | Consultas reales 11/12/13: 277 reglas con ID/catálogo/serie; 195 con subserie y referencias de tipo coincidentes; ninguna multiplicidad por trámite/dirección/ID ni ID de catálogo repetido. PK de catálogo compuesta; no hay clave única de regla por trámite/tipología. Se observaron 63 diferencias de subserie entre regla y catálogo. | Resolución definida por trámite/dirección/ID público, conservando PK de regla y clasificación de D-03. Validar catálogo por ID/serie y revalidar cardinalidad/referencias al escribir. No crear ID/índice nuevo ni rechazar por la diferencia de subserie por sí sola. Falta implementar y probar esas comprobaciones. |
| V-04 | Política verificada: 18 configuraciones con 0 y 31 con 1, sin multiplicidades observadas. Matriz exige una configuración válida; ausencia/ambigüedad/error no equivalen a false. | Predicados de refinamiento documentados; implementar y probar sin reutilizar el default permisivo de SolicitaPoliticaGlobalAsync. |
| V-05 | Fuentes digitales, certificados y versiones inspeccionadas. Hay 54 certificados ligados a versión: 12 activos y 42 históricos. El lector actual no conserva identidad de versión; no se identificó marca de retirada de firma del archivo. | Predicados documentados: correlacionar versión actual y ambas firmas; desconocido bloquea. Implementar lectura interna suficiente sin cambiar el GET. No inferir retirada por revocación del certificado. |
| V-06 | Matriz de acceso en 02-Acceso-Restricciones-Y-Relaciones.md: identidad canónica, propietario efectivo, estado, documento y revalidación. Se distinguen lectores seleccionados/no seleccionados. Hashes en evidencia 18. | Entregable de refinamiento completo; implementar y probar autorización de escritura por módulo, sin suponer que el GET la acredita. |
| V-07 | D-14 exige inventario y registro del documento. D-15 confirma que la ausencia de expediente relacionado no bloquea. Se observaron 3.209 inventarios sin expediente y 6.030 índices sin referencias rotas. | Regla funcional resuelta; implementar y probar existencia/vínculos y revalidación. Sin expediente no se crean expediente/índice/XML; si hay asociación, validar estado y coordinar representaciones. El agregado no acredita cada documento en gabinete. |
| V-08 | Almacenamiento revisado sin modificarlo. 07-Recuperacion-Propia-Tipologia.md concreta un candidato propio: auditoría existente/PK, manifiesto/respaldos, reemplazos previos al commit y recuperación por auditoría/hashes. | P-06 pendiente de condición de escritores simultáneos en destino y verificación del protocolo. No declarar exclusión frente al legado/almacenamiento ni ejecutar sus compensadores. No hay tabla nueva decidida. |
| V-09 | Contrato técnico definido en 06-Contrato-HTTP.md conforme a las normas de las tareas: petición por contexto, selección presente/null, AppResponses, catálogo HTTP, misma asignación y errores. GET/consumidores y serialización inspeccionados. | Entregable de diseño cerrado; implementar y probar JSON/HTTP real, causa/Production y compatibilidad V1/V2. No alterar almacenamiento ni su normalización global. |
| V-10 | DDL de los tres permisos verificado. RadicacionPermissionMetadata.Table contiene permisos_usuario_radicacion; PerfilarUsuarioRadicadorR consulta perfilar_usuario_radicador. El metadato de gd.mig.update.tipologia usa UTIL_MIGRA_FORMATO_ARCHIVO y su constructor usa UTIL_MIGRA_UPDATE_TIPOLOGIA. | Implementar conexión/corrección de modelos, asignación administrativa, claims, catálogo y renovación con pruebas por módulo; las columnas por sí solas no conceden capacidades. |

## Compatibilidad, consumidores y puntos de pérdida de causa

Fuentes modernas inspeccionadas:

- `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`: GET existente; no modificar su semántica ni atribuirle autorización de escritura.
- `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`: `AddGestorDocumental` llama a `AddTipologiasDocumentales`; ampliar el registro modular existente. La instrucción histórica de registros individuales en Program.cs queda desplazada por el prompt específico.
- `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs`: `EnsureSuccess` transforma un QueryResult fallido en InvalidOperationException a partir de ErrorMessage. Revisar pérdida de código/etapa del proveedor y resultados sin excepción.
- `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`: el catch V2 responde con RepositoryFailed y ex.Message a la factoría. No demuestra propagación íntegra ni diagnóstico seguro para la API nueva.
- `TipologiasDocumentalesErrorCatalog.cs`: catálogo, descriptor y factoría actuales. Evaluar extensión compatible para diagnóstico controlado; no duplicar el patrón ni cambiar message del GET sin pruebas.
- `D:/imagenesda/GestorDocumental/DocuArchiCore.react/src/modules/gestionCorrespondencia/services/tipologiasDocumentalesWorkflow.service.ts`: consume GET V1, data como arreglo y cada Id/Descripcion; no acepta convertirlo sin versionado en otro DTO.
- `D:/imagenesda/GestorDocumental/DocuArchiCore.react/src/modules/radicacion/services/radicacionUploadDocumental.service.ts`: también consume el catálogo existente. No se encontró en estos servicios un contrato de actualización ya implementado.

Estos hallazgos identifican recorridos y riesgos; no certifican un incidente resuelto ni cumplimiento runtime de ERR-01..08.

Los antecedentes SCRUM-309 y SCRUM-408 establecen que la ruta Workflow se resuelve desde la tarea, el hint positivo debe coincidir y los IDs no reclasifican el contexto. El consumidor React que actualmente exige ruta no impone convertir ese hint en autoridad de escritura. El contrato nuevo debe respetar la resolución canónica y acreditar acceso al recurso por separado.

## Traspasos y evidencia exigida

En cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository incluir explícitamente el [AGENTS.md del coordinador](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No se heredan automáticamente.

Registrar commits revisados y evidencia ejecutada por requisito en architecture-review.json.apiErrorReview; conservar el contrato del GET, sanitizar antes de truncar y probar respuesta HTTP serializada y correlación en Production. Métodos afectados requieren XML útil, nombres descriptivos en español y revisión semántica por miembro/hash. No ordenar renombrados históricos generales ni agregar tareas a CI.

El estado inicial traceability_only de los satélites fue generado por la configuración del orquestador. El prompt requiere cambios de implementación en ellos; no se interpreta ese estado como autorización para publicar solo documentación y cerrar el ticket. No se editó manualmente orchestration-state.json ni se crearon PR vacíos.

## Estado de la etapa

La inspección queda conservada en evidencias y validaciones por etapa. V-01 tiene rutas confirmadas; V-02/V-03 cuentan con lecturas reales; V-04..V-06 tienen matrices/fuentes; V-09/P-04 tiene contrato técnico definido. P-05 está resuelta por D-14/D-15; D-16 excluye modificar almacenamiento. PR Composition Strategy está definida y su check OPSXJ pasó; el estado indica completar tasks.md. Hay un mapa propuesto sin aplicar, condicionado al cierre de P-06 y la reconciliación del impacto persistido. No se declaran implementadas ni probadas las comprobaciones de la API nueva.

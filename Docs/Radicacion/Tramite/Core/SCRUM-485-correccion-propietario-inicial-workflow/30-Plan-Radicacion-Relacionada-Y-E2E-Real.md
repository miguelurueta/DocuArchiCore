# Plan de radicación relacionada y E2E real — D-27 / RQ-27

Estado original: **plan registrado para implementación posterior**. Actualización vigente: backend y E2E corregida implementados/verificados, con detalle en [32 — implementación y E2E](32-Implementacion-Y-E2E-Radicacion-Relacionada.md). Nuevo radicado2600576700118 comparado con0116:37 comprobaciones y178 columnas con diferencias explícitas. El fixture erróneo0117 se envió a pendiente con autorización del usuario. El usuario aprobó el resultado presentado del0118;29.14 queda registrada en la evidencia de aceptación enlazada desde32, sin atribuir una observación de pantalla no descrita. Los cinco pendientes globales siguen abiertos.

Antecedentes del componente: [alta y contratos](03-Cambios-Tecnicos.md), [expediente relacionado](26-Expediente-Relacionado-Obligatorio-Y-Validado.md) y [continuidad Workflow implementada](29-Implementacion-Traspaso-Automatico-Workflow.md). La ampliación pertenece al mismo SCRUM; las evidencias previas se conservan separadas.

## Hallazgos contrastados

| Área revisada | Fuente | Hallazgo actual |
|---|---|---|
| Legado entrante | `GestorDocumental/radicador/ClassRadicador.vb`, validación alrededor de1278 y escritura alrededor de1696 | Anexo2 exige expediente; relacionado3 exige una lista. Ambos generan nuevo consecutivo. En relacionado, el nuevo radicado es padre y los existentes son hijos. Guarda el consecutivo completo del padre; usa plantilla actual e ID documental hijo0. |
| Contrato backend | MiApp.DTOs / `DTOs/Radicacion/Tramite/RegistrarRadicacionEntranteDtos.cs` | `radicadoRelacionados` contiene consecutivo, ID documental y plantilla del hijo; no requiere una API nueva para insertar relaciones durante el alta. |
| Normalización backend | MiApp.Services / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | Recorta texto y filtra objetos vacíos; no confirma la identidad del radicado relacionado en DA ni deduplica referencias. |
| Persistencia Q04 | MiApp.Repository / `Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs` | Recibe contador `nuevoConsecutivo` como padre, en vez del consecutivo completo ya disponible. Para IDs hijo no positivos prepara NULL. La escritura sí pertenece a la transacción del alta. |
| Esquema local inspeccionado | `ra_entr_relacion_radicados` | InnoDB; seis columnas de relación NOT NULL, consecutivos varchar120 y clave única por plantillas/consecutivos padre e hijo. Cero filas en la lectura de exploración; no demuestra casos históricos ni una E2E. |
| React como consumidor | `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts` y `components/RadicacionForm.tsx` | Consulta Previa puede preparar la lista y el mapper elimina repetidos. El mapper reutiliza `tipoRadicadoId` para `TipoPlantillaRadicado`; el checkbox de relación no determina explícitamente3. No confundir ese campo con interna/externa. |
| Consulta Previa posterior al alta | MiApp.Repository / `Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs` | Tiene otra operación para relacionar documentos ya existentes, con consecutivos completos e identidades consultadas. Revisar reutilización de lectura; no reemplazar Q04 por un segundo POST no atómico. |
| Pruebas actuales | `tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteRepositoryTransactionTests.cs` | Dos casos de commit/rollback pasaron durante exploración. El doble no reproduce las seis columnas del esquema real ni acredita el contenido del vínculo. |

## Alcance futuro y compatibilidad

Completar el POST existente `POST /api/radicacion/registrar-entrante` y la etapa Q04, sin nuevo endpoint ni migración general. Resolver las referencias con el alias DA autenticado. Aceptar selección por consecutivo sin exigir nuevos IDs obligatorios al cliente: completar identidades omitidas y contrastar las positivas informadas. Rechazar referencias inexistentes, ambiguas o cruzadas antes de consumir consecutivos. No corregir silenciosamente IDs positivos que pertenezcan a otro documento.

Normalizar referencias repetidas a un único vínculo, conservando la restricción única como protección de base. Rechazar modalidad relacionado3 sin referencias válidas. La regla exacta de compatibilidad entre lista no vacía y `TipoPlantillaRadicado` recibido queda como primera tarea: inspeccionar configuración efectiva y payloads React, resolver la copia canónica antes de consultar la configuración correspondiente y probar que no se confunde con `TipoRadicado` interna/externa. No imponer un nuevo campo requerido ni forzar3 a solicitudes sin relación. Una discrepancia de este contrato debe quedar resuelta antes de las tareas dependientes.

Q04 debe escribir las seis columnas con identidades coherentes y el consecutivo completo del nuevo padre, en la misma transacción que documento/general/consecutivos. No omitir silenciosamente columnas obligatorias ni confirmar éxito sin guardar los vínculos solicitados. Un error de Q04 debe revertir su alta DA y evitar la creación Workflow posterior; no simular atomicidad distribuida.

Conservar nuevo1, expediente/anexo2 y sus reglas ya implementadas; no ampliar aquí la obligatoriedad del anexo ni migrar registros históricos. La referencia de expediente sigue validándose por su política existente y no se hereda automáticamente de un radicado relacionado. Las modalidades `util_tipo_modulo_envio`1/2/3 son independientes: conservar propietario autenticado, actividad/nodo, fechas, políticas de respuesta y expediente, exclusión del activo, estados DA y marcadores de cada recorrido. No añadir restricciones por cierre de un radicado de referencia sin una regla implementada que las sustente.

React se revisa como consumidor y recibe un traspaso con ejemplos de contrato y discrepancias. Esta planificación no autoriza editar su repositorio ni incorpora carga documental, toma/terminación Workflow o cambios del módulo Consulta Previa posterior al alta.

## Prueba E2E real exigida

La aceptación no se satisface con mocks, compilación, lectura de código ni un PASS documental.

1. **Preflight sin escrituras:** identificar trámite activo tipo_tramite1, plantilla, configuración para relacionado3, modalidad backend, permisos y actor real. Consultar el radicado existente y su identidad completa; tomar instantáneas de las referencias y de los contadores. Si hay otro activo incompatible, registrar el bloqueo sin enviarlo a pendiente ni cerrarlo automáticamente.
2. **Referencia legacy comparable:** disponer de un radicado creado realmente desde el legado como relacionado, con uno o más radicados de referencia e inputs documentados. Referencia ya suministrada y comprobada: **2600576700116 → 2600576700082**, documentada en [31 — referencia legacy](31-Referencia-Legacy-Relacionado-0116.md). Usar los parámetros persistidos: TUTELAS3 y vencimiento2026-11-04; la captura muestra otro trámite y vencimiento, con motivo no comprobado. La comparación contra una nueva alta moderna sigue pendiente.
3. **Caso negativo por API real:** enviar una referencia inexistente o identidades positivas cruzadas; comprobar HTTP/error controlado, RequestId y ausencia de cambios en consecutivos, documentos, relaciones y Workflow. No modificar una referencia real para fabricar el error.
4. **Caso positivo por API real:** autenticar el actor y ejecutar una única alta relacionada. Verificar consecutivo nuevo completo, `Tipo_radicado_plantilla=3`, identidad del documento padre, seis columnas por vínculo y una relación por hijo único. El radicado existente y sus tareas/documentos deben permanecer intactos. No repetir el POST de alta para recuperar un fallo parcial.
5. **Contraste tabla por tabla:** plantilla documental, `ra_registro_general_radicacion`, `ra_entr_relacion_radicados`, respuesta/auditoría cuando apliquen, estados DA cuando apliquen, cabecera/estado/datos dinámicos Workflow cuando apliquen y contadores. Explicar diferencias legítimas frente al legado, incluido ID hijo0 histórico frente a identidad resuelta, sin reproducir un defecto antiguo por paridad aparente.
6. **Resultado conservado:** registrar IDs reales, entradas privadas, hashes, HTTP, conteos y diferencias sanitizadas; dejar el nuevo radicado disponible para revisión conjunta, sin cargas, pendiente ni cierre automáticos. Si no se puede ejecutar o comparar, indicar bloqueo y mantener pendiente la aceptación correspondiente.
7. **Comprobación manual:** pedir al usuario verificar la relación en el módulo que la muestre; registrar su confirmación como evidencia manual separada. No atribuir al usuario una validación que todavía no haya realizado.

La futura implementación debe dejar un arnés reproducible en `Tools/e2e-agent`, con habilitación explícita de escrituras y una sola alta positiva por ejecución. Usar la base actual de pruebas del equipo, sin Docker ni CI nuevo. No volver a ejecutar arneses anteriores que crean radicados para preparar esta prueba.

## Pruebas de regresión y normas

Pruebas SQL con esquemas propios y el esquema real de relaciones: consecutivo completo, IDs omitidos resueltos, IDs cruzados, varios hijos, repetidos, clave única y rollback de Q04. Añadir regresión del alta normal, expediente obligatorio/opcional y modalidades1/2/3, incluidos ruta y flujo, sin alterar0114/documento10054 ni0115/tarea1102. No prometer ausencia universal de regresiones.

**ERR-01..08 aplica** a las nuevas validaciones y ramas de error del POST existente. Antes de implementar, fijar contrato/consumidores/puntos de pérdida de causa; reutilizar diagnóstico actual. Exigir pruebas HTTP serializadas Production con causas conocidas, desconocidas y fallo sin excepción, sanitización antes de truncado, correlación con logs y causa principal separada de rollback. Conservar códigos/estados anteriores y documentar los nuevos de forma controlada. Al cerrar, actualizar exactamente los ocho requisitos de `architecture-review.json.apiErrorReview` con fuentes, pruebas y resultados de hashes vigentes; el PASS anterior de RQ-26 no acredita RQ-27.

**LEG-01..08 aplica** a funciones C# nuevas o modificadas: nombres descriptivos en español con Async cuando corresponda, XML útil encima de cada miembro/interfaz/constructor, parámetros reales y retorno. Excepciones de nombre únicamente por contrato compatible, identificadas y justificadas por miembro. Revisar semánticamente los hashes actuales, sin renombrar funciones históricas intactas.

**DOC-01..08 se ejecuta localmente** al cierre: actualizar documentación implementada, inventario, firmas, cuatro diagramas requeridos y caso de uso real; no agregar símbolos o comportamientos futuros a los diagramas actuales para simular cobertura. La comprobación estructural no prueba por sí sola el comportamiento ni todos los casos de uso.

En traspasos a MiApp.Services, MiApp.Repository y cualquier otro hermano afectado, incluir enlaces explícitos a las normas del coordinador: [ERR](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), las rutas de evidencia y los commits revisados cuando existan. No atribuir commits a esta planificación.

## Tareas y estado

Desglose ejecutable: tareas **29.1..29.15** de `openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/tasks.md`, trazadas a D-27/RQ-27. Implementación, comparación automática y revisión incremental respaldadas por documento32;29.14 cerrada por aprobación del usuario del resultado presentado. Publicación y cierre global siguen pendientes. Los criterios originales de este plan se conservan como origen de las verificaciones y no acreditan configuraciones ajenas al caso ejecutado.

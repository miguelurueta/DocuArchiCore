# Integración del ciclo de respuesta con contexto histórico

Fecha: 2026-10-24. Diagnóstico estático y tarea aprobada; no acredita ejecución/configuración productiva.

## Evidencia inspeccionada

Raíz backend: D:/imagenesda/GestorDocumental/DocuArchiCore/.

| Fuente | Comportamiento observado | Brecha |
|---|---|---|
| MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalIncrementalSourceRepository.cs:234,278 | Incremental y reconciliación filtran FECHA_RESPUETA IS NOT NULL; modo por ID usa ID_RESPUESTA_RADICADO > checkpoint. | Limpiar la fecha no invalida índice ya existente; otra formalización con mismo ID puede quedar fuera del modo por ID. |
| MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Incremental/IRespuestaHistoricalIncrementalService.cs:211,233 | Omite sin fecha y puede omitir fila cuando documentos mantienen hash. | Un cambio de vigencia sin nuevo contenido requiere señal propia. |
| MiApp.Repository/.../ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs:147 | Consulta ra_context_history_context_index y ra_context_history_document_index; no se encontró filtro explícito de reversión/version vigente en métodos inspeccionados. | Persistir estado fuente no garantiza excluir contenido indexado del agente. |
| MiApp.Services/.../ContextoHistorico/Indexacion/RespuestaHistoricalContextIndexacionAdminService.cs | Invoca reconciliación desde administración. | Reutilizable; no prueba activación automática tras formalización. |
| Búsqueda de RunIncrementalBatchAsync en API/Services | Se encontró declaración/implementación sin invocación productiva en esa búsqueda. | No afirmar inexistencia absoluta de scheduler externo ni disponibilidad de alimentación automática. |

## Regla de integración aprobada

Formalización confirmada -> obligación durable de indexar versión -> extracción/OCR e indexación en segundo plano -> contexto disponible según calidad/permisos/vigencia.
Reversión -> exclusión efectiva de versión como respuesta vigente -> obligación durable de actualizar índice/cachés -> preservar historia.
Nueva formalización con mismo radicado/ID -> nueva versión y obligación identificable -> publicar únicamente versión elegible como vigente, conservando relación histórica.

No construir otro núcleo OCR/indexador. Reutilizar histórico, extracción y DocumentProcessing/OCR de almacenamiento según capacidades realmente implementadas. OCR no se ejecuta dentro del request de formalización ni de consulta del agente.

La protección ante reversión debe ser efectiva aunque el índice tarde en actualizarse. Revalidar vigencia de fuentes antes de entregar contexto/generación/validación y no servirlas como vigentes desde caché o snapshot atrasado. Preservar citas históricas para auditoría; no convertir automáticamente borradores o decisiones anteriores en aprobados por retirar una fuente. No se autoriza borrar la historia.

## Límites de entrega

BE-06 persiste formalización y obligación durable; no exige terminar OCR para formalizar/cerrar. Un fallo de indexación conserva formalización y obligación recuperable, nunca informa histórico disponible sin evidencia.
BE-14 no puede habilitarse mientras una versión reversada pueda ser servida como vigente. No esperar OCR para excluirla: asegurar barrera de vigencia/versión en escritura y lectura. Si distintos recursos no permiten atomicidad, usar coordinación durable y bloquear disponibilidad de la versión mientras se reconcilia.
BE-16 implementa consumidor, vigencia en lectura, recuperación, reconciliación y pruebas del contexto efectivamente recibido por el agente. BE-13 verifica circuito completo.

Primero acordar contrato de versión/evento/estado y barrera de lectura; luego productores 06/14 y consumidor 16. Preparación 06A/11A permanece independiente. Se puede implementar formalización con obligación pendiente, pero no declarar integración histórica entregada antes de 16 ni habilitar reversión sin exclusión verificada.

## Alcance de este corte documental

Crear 16-BE en carpeta propia; actualizar 06,13 y14 sin mover fuentes publicadas. No reescribir prompts históricos genéricos ni tickets de OCR/EMAIL-SERVICE: se integran mediante mecanismos existentes. Los nombres físicos de persistencia, endpoints y códigos nuevos se deciden tras inventario; no se declaran ya implementados. Normas ERR-01 a ERR-08 aplican a APIs nuevas o contratos/errores explícitamente modificados.

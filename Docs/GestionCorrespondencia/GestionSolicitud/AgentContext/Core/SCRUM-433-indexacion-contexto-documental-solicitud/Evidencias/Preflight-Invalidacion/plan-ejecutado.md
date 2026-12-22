# Preflight de invalidación con restricciones reales

Continuación de9.9 tras el caso31. La autorización de mutación anterior se limita aCONTABIL16166 y no se extiende a otros originales. Se buscan candidatos con referencias existentes y contexto completo de hasta200documentos; las decisiones se contrastan con el pipeline real antes de proponer nuevas mutaciones.

Se reutilizan el host/login y el driver existentes con `--preflight-invalidation`: consulta HTTP del contexto actual, JWT normal validado y `AddStorageEngine` productivo para resolver `IStorageDeleteRestrictionPipeline`. Se ejecutan únicamente sus lecturas/evaluación. No se invoca el caso de uso de eliminación, la transacción ni la fase física, ni se genera un índice nuevo o una extracción. La matriz evalúa el módulo correspondiente al contexto y conserva causas/códigos reales; no selecciona un módulo alternativo para eludir restricciones.

Fuente inicial: CORRESPO10077,contextoWorkflow1142/9,radicado2600466700160 yactor136. Tiene una fila documental y asociaciones con fragmentos en el índice existente. Las condiciones actuales y el resultado del pipeline aún deben acreditarse. La presencia de inventario/producción impide dar por aprobada la eliminación solo por su pequeño contexto.

Se añade el contexto real Workflow832/9,radicado2300466700003,documentos9701/9702. Las consultas HTTP deben acreditar un documento en el primer contexto y dos en el segundo. La matriz de restricciones usa los JWT normales de136 y141,máximo tres documentos/seis evaluaciones,con SourceModule=WORKFLOW. La eventual operación administrativa y la lectura del contexto pueden corresponder a actores distintos; ambos deben conservar sus permisos actuales. No se emiten tokens sintéticos ni se suplanta una cuenta.

Comando: `node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --preflight-invalidation`.

Estado inicial: preparado, ejecución pendiente. Esta aceptación de diagnóstico no acredita borrado,desvinculación,reemplazo ni revocación reales.

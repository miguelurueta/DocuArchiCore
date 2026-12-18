# Cambios técnicos

Controller/frontera/autorización propia y DI modular en DocuArchi.Api; contratos en MiApp.DTOs; proyección de lectura de ra_respuesta_radicado en Models; consulta parametrizada en Repository; orquestación, adaptador y errores en Services. Program solo invoca la extensión del módulo. No se agregaron paquetes ni tablas.

La respuesta autorizada se resuelve antes del listado. Si contiene Workflow, se acredita esa tarea; si falta gabinete sin Workflow, se reutiliza Radicación acreditada. Gabinete e imagen pueden ser null en la tabla. La referencia positiva de imagen se contrasta contra inventario completo; los campos *_RESPUESTA nunca sustituyen los de origen.

Se corrigió la pérdida de Cause/ErrorCode en el repositorio de contexto y de excepción en identidad Workflow, conservando firmas, constructor del record y message raíz. Se retiró el AppError.Message crudo de ese catch. La causa queda privada JsonIgnore; el diagnóstico público usa códigos/descripciones controlados y mecanismos existentes.

ACL antes de identidades/conteos, inventario máximo 200 y salida máxima 100; revalidación antes de entregar. El campo de relación es ENLASE acreditado por metadatos. Las dependencias históricas sin token no garantizan cancelar SQL ya en vuelo.

El control de publicación confundía el nombre cancellationToken con una credencial en el campo parameters del inventario Roslyn. Se ajustó únicamente Test-HighConfidenceSecretLine en Tools/jira-open/workspace-guard.ps1 para reconocer esa anotación de tipo pública y continuar escaneando el resto de la línea. Pasaron 9 casos específicos, 11 regresiones existentes y escaneo estricto, sin baseline nuevo. [Evidencia](Evidencias/Control-Publicacion/resultado.json). No cambia la API ni añade CI.

Por indicación vigente del usuario, CI remoto es obligatorio en todos los repos con código. Se reutilizan los workflows y el manifiesto de reconstrucción; los nueve casos del clasificador se incluyen en test-opsxj-orchestrated-suite.ps1 para que CI ejercite la corrección del control. DOC conserva su validación local.

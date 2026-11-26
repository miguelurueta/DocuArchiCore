# SCRUM-503 — Traspaso de implementación del primer bloque

Autorización de fase: el usuario pregunta si, con este refinamiento, se puede empezar la implementación; se interpreta como instrucción para iniciarla conforme a openspec-apply-change. Queda sustituida la restricción de explorar sin código para este trabajo autorizado. Se mantienen los límites de datos/almacenamiento/React y supervisión E2E.

## Alcance concreto

- MiApp.DTOs: ampliar ListaDocumentosRadicadosTreeQueryRequestDto con DocumentActionsVersion opcional, sin matriz de permisos ni cambios globales Dynamic UI.
- MiApp.Services: negociación/menú plano de cinco acciones, contexto conservado y sin alta simulada; cada módulo mantiene autorización/ejecución. Añadir ContratoMenuDocumental.cs en Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ y ampliar ambos Services existentes.
- MiApp.Repository: proteger ENLASE frente a filtros/casing usando el repositorio y QueryOptions existentes. Filas/total conservan ámbito.
- Core: pruebas focales/serialización y evidencia propias. API/Models y nuevos resolutores se abordan en bloques dependientes; no atribuir implementación de esas partes a este bloque.

No modificar DELETE, almacenamiento, perfiles/concesiones reales, configuración/IDE de API ni React. CONSULTA conserva lectura y apertura existente fuera del menú. No inventar URLs para firma/versiones/reemplazo. E2E real solo con supervisión y casos acordados.

## Normas obligatorias de traspaso

No se presume herencia de AGENTS entre repos. Aplicar explícitamente [AGENTS del coordinador](../../../../../AGENTS.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ_BACKEND_RULES](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md).

Para C# nuevo/modificado: nombres descriptivos en español, XML útil en métodos/interfaces/constructores con parámetros/retorno reales y excepciones de compatibilidad justificadas; revisión semántica por miembro/hash. No renombrado general del histórico intacto.

Para contrato/errores: conservar HTTP/Code/message y causa disponible, sanitizar antes de truncar, correlacionar por requestId y verificar Production con respuesta HTTP serializada; pruebas de causa conocida/desconocida, fallos sin excepción y sanitización. Registrar resultados reales por ERR-01..08 en architecture-review.json.apiErrorReview, con código/prueba/resultado, comandos, hashes y commits revisados. No declarar cumplimiento por build/prompt-review.

La evidencia de implementación se conserva bajo Evidencias/ propia del SCRUM; los hashes iniciales y patch preparados del bloque se identifican en .tmp/scrum503-block1/baseline.json hasta su aplicación/verificación. Completar commits de cada repo y resultados en el informe antes de publicar. DOC se valida localmente al cierre, sin agregar CI.


## Primer bloque aplicado

Ver [021](Evidencias/021-implementacion-bloque1-pruebas.json): ramas locales SCRUM-503 en DTOs/Repository/Services, cinco archivos productivos y pruebas focales. No hay commits/publicación ni cierre de SCRUM-503. Próximas dependencias: resolutores PR/DA/MIG (1.2 y 4.9–4.12), destinos de módulo/traspaso (2.2/2.3), ERR/HTTP/MySQL/DI/documentación y E2E supervisadas. No se declara implementado ese trabajo por este bloque.

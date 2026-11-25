# Revisión ERR y conservación de causa JSON — SCRUM-500

Tipo: API nueva. Alcance: `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`, su binding y diagnóstico propios. Se contrastaron código, consumidores, serialización y aserciones; se ejecutaron **345 pruebas del módulo, 97 de compatibilidad y 25 focalizadas de binding**, sin fallos ni omitidas en los resultados finales. Las 25 focalizadas están incluidas en la suite completa; no se suman como casos únicos adicionales.

La revisión por requisito se registra en `architecture-review.json.apiErrorReview`, con ocho entradas ERR-01..08, explicación y hashes de código/prueba/resultado/comando. Su aceptación no equivale a aprobación arquitectónica global, integración de commits finales o E2E real supervisada. [Contrato HTTP](06-Contrato-HTTP.md), [integración React](30-Integracion-Frontend-Workflow-Radicacion.md) y [revisión LEG](31-Revision-Semantica-LEG.md) conservan responsabilidades distintas.

## Incidente detectado y corrección

La suite anterior de 339 casos pasó en 269/270, pero no observaba el código técnico de los fallos JSON de binding. Tres casos nuevos en 271 comprobaron dos fallos: JSON mal formado y un identificador enviado como string devolvían 400 con `TechnicalCode=null`; el caso de body ausente sí conservaba correctamente una causa desconocida.

El primer cambio pasó la primera excepción disponible de ModelState a la factoría existente (272). No bastó: 273 pasó 340 de 342 casos y mantuvo los dos fallos nuevos. Se conserva ese intento y su resultado; no se declara aprobado por compilación.

El [formateador System.Text.Json de MVC](https://github.com/dotnet/aspnetcore/blob/v10.0.0/src/Mvc/Mvc.Core/src/Formatters/SystemTextJsonInputFormatter.cs) envuelve por defecto JsonException para exponer un mensaje de ModelState. La opción [AllowInputFormatterExceptionMessages](https://github.com/dotnet/aspnetcore/blob/v10.0.0/src/Mvc/Mvc.Core/src/JsonOptions.cs) permite conservar la excepción original cuando se desactiva. La inspección de los contratos instalados .NET 10 y las regresiones locales comprobaron el punto de pérdida; no se infiere la corrección solo de la documentación del framework.

La solución final, registrada en 274, afecta únicamente al parámetro de este comando:

1. `SolicitudActualizacionTipologiaDesdeJsonAttribute` hereda de FromBodyAttribute y declara el BinderType. Conserva el origen Body y selecciona `EnlazadorSolicitudActualizacionTipologia`.
2. El enlazador reutiliza BodyModelBinder y SystemTextJsonInputFormatter de MVC con opciones privadas del comando, `AllowInputFormatterExceptionMessages=false` y la política de nombres publicada. No sustituye el convertidor estricto del DTO ni crea un parser propio.
3. El formatter usa NullLogger para no registrar mensajes crudos del parser. La factoría propia mantiene el evento seguro y correlacionado.
4. El filtro recoge la excepción que ahora permanece en ModelState y la entrega a la factoría, sin reconstruirla desde ErrorMessage.
5. La factoría conserva Code/UserMessage/HTTP y publica `JSON_INVALID` cuando conoce esa causa. Si no hay excepción, como en body ausente rechazado antes del binding, conserva null; no inventa causa.

No se cambian opciones/formatters globales, esquema, permisos ni almacenamiento. El Controller conserva ruta, tipos de parámetros y respuesta. UTF-8 y UTF-16 siguen usando la implementación MVC y están cubiertos con JSON válido e inválido. El cuerpo sin tipología, los duplicados, tipos/rangos y campos desconocidos conservan el convertidor específico y sus rechazos.

## Evidencia por requisito

| Requisito | Comprobación observada |
|---|---|
| ERR-01 | Respuesta serializada con message=Code estable, errors[].Code/UserMessage, RequestId y data=null en error; éxitos 200 conservan su contrato |
| ERR-02 | Etapa/operación de allowlists y código técnico disponible; conocido/desconocido y JSON_INVALID contrastados; detalle de descriptor controlado |
| ERR-03 | Error MySQL 1054 provocado en esquema desechable atraviesa Dapper/Repository/Service/HTTP con correlación; causa JSON conservada antes de perderse en binding; secundarios separados |
| ERR-04 | Sentinelas ficticios de SQL/secretos/rutas/datos y texto largo no aparecen en respuesta/eventos; proyección segura antes del límite de 300 caracteres y sin logger crudo del formatter propio |
| ERR-05 | Respuesta/evento comparten RequestId y contexto Stage/Operation/ErrorCode/MetaStatus/DurationMs/UsuarioId; fallo del logger no reemplaza el resultado |
| ERR-06 | Hosts en Production con observación del JSON HTTP y logs capturados; dos integraciones Kestrel/MySQL/archivos desechables; sin depender de Development ni stdout |
| ERR-07 | Normalización exclusiva del endpoint/parámetro; se inspecciona el cliente React y sus helpers de error. GET V1/V2, mapping y almacenamiento pasan 97 regresiones; rutas ajenas conservan su challenge previo |
| ERR-08 | Asunciones contrastadas con código y aserciones ejecutadas: contrato, causa, resultado fallido sin excepción, sanitización, secundarios, compatibilidad y correlación. Se conservan los dos intentos fallidos |

Las pruebas clave son `HTTP_Production_expone_diagnostico_controlado_y_correlaciona_log_sin_causa_cruda`, `Resultado_fallido_sin_excepcion_conserva_su_diagnostico_privado_y_no_inventa_codigo`, `Causa_primaria_y_secundaria_privadas_no_se_serializan_en_Production`, el caso Kestrel RA con fallo 1054 y las regresiones `Binding_JSON…` de `TipologiasDocumentalesActualizacionHttpTests`. La guía no sustituye sus aserciones ni resultados TRX.

## Comandos, fuentes y reportes

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-verificar-http.ps1 -EvidencePrefix 275 -TestFilter FullyQualifiedName~TipologiasDocumentalesActualizacionHttpTests.Binding_
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-verificar-http.ps1 -EvidencePrefix 276 -RegresionCompatible
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum500-verificar-http.ps1 -EvidencePrefix 277 -TestFilter FullyQualifiedName~TipologiasDocumentalesActualizacion
```

- 271/273: resultados fallidos conservados; 272/274: causas, cambios acotados y hashes de las correcciones.
- [275](Evidencias/275-resultados-http/): 25 pruebas focales correctas, incluidos JSON conocido/desconocido y UTF-8/UTF-16.
- [276](Evidencias/276-resultados-http/): 97 regresiones compatibles correctas.
- [277](Evidencias/277-resultados-http/): 345 pruebas del módulo correctas, incluyendo los seis casos nuevos respecto de 339.
- [278](Evidencias/278-checkpoint-fuentes-tras-causa-binding.json): fuentes y resultados vigentes. Son 61 archivos productivos; respecto de 151 cambian frontera y atributo del Controller, y se incorpora un archivo de enlace. Las 20 fuentes de almacenamiento permanecen intactas. El guard de las herramientas reales se actualiza a esta referencia, sin ejecutar ninguna prueba real nueva.
- [279](Evidencias/279-verificacion-leg-tras-enlace-json.json): revisión LEG renovada de 230 miembros/41 archivos, con 17 excepciones justificadas; las evidencias de 228 miembros se conservan como historia.
- [280](Evidencias/280-integridad-nativa-evidencia-err.json): control nativo de ocho entradas y sus archivos/hashes/comandos. Este control no interpreta aserciones ni ejecuta tests; la revisión anterior sí las inspeccionó.
- [281](Evidencias/281-validacion-documental-final-err.json): revalidación DOC de 1.263 símbolos, cinco diagramas y seis casos sobre el sourceDigest vigente.
- [282](Evidencias/282-checkpoint-aceptacion-err-leg-doc.json): checkpoint de aceptación y límites, sin publicación.

La prueba local de documentación usa las fuentes actuales y referencias fijadas por hash; el inventario inicial exportado no se presenta como PASS. Los reportes anteriores quedan ligados a sus versiones, no al código corregido. Las revisiones se deben verificar de nuevo contra los commits finales antes de publicar.

## Límites y traspaso

Los hosts con JWT y datos de fixture son automatización; aunque usen Kestrel y MySQL, no certifican una E2E real bajo supervisión. No se ejecutaron nuevos PATCH contra los radicados del usuario ni pruebas React. Las matrices reales 6.14/6.15, el cierre administrativo 4.28, la integración final y la publicación conservan sus gates. Gestión Respuesta sigue como propuesta para un ticket dependiente.

Aplicar explícitamente en los traspasos a hermanos [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), junto con fuentes/commits y rutas de evidencia realmente revisadas. No atribuir aceptación a prompt-review, compilación o presencia de campos, ni añadir tareas de CI.

# SCRUM-427: validaciones y recorrido real backend

## Cambio implementado

| Campo o comportamiento | POST de registro | PUT de edición |
|---|---|---|
| Nombre del expediente | Opcional, máximo 70; ausente/null/vacío/espacios usa generación existente | Máximo 70; permite renombrar por ID y versión; omitido conserva; null/vacío/espacios explícitos se rechazan |
| Nombres repetidos | Admitidos con IDs distintos | Admitidos; no cambian la identidad |
| Tema, asunto y observación | Se guardan por separado en sus columnas existentes | Se pueden modificar; omitidos conservan; null limpia; cadena vacía se conserva |
| Solicitante | Nombre e identificación; identificación máximo 60 | Mismas reglas; omitidos conservan, null limpia |
| Alias, responsable y demás opcionales | Conservan las validaciones existentes | Se distingue propiedad omitida de null; un texto histórico omitido conserva incluso sus espacios |
| Folios | No negativo; ausencia/null equivale a cero | Omitido conserva; null explícito equivale a cero; negativo se rechaza |
| Contadores digital/electrónico | Calculados, inicializados a cero | Solo lectura; no se aceptan como campos de escritura |
| Fechas | Se rechazan años inferiores a 1000, orden inválido y desbordamiento de retención | Además se valida la fecha final conservada contra una nueva fecha inicial |
| Propiedades desconocidas | HTTP 400 | HTTP 400 |
| Concurrencia | No aplica versión previa | Se mantiene `rowVersion`; versión antigua produce 409 sin escritura ni auditoría |

No hay migración ni cambio de columnas. Se conserva la generación del consecutivo y `CODIGO_LARGO`, las reglas de clasificación/autorización y el índice XML. React no se modificó ni se probó.

El PUT sigue requiriendo los identificadores obligatorios de clasificación y la fecha inicial; la conservación de opcionales no lo convierte en un PATCH genérico. Para borrar fondo, subserie o unidad se debe enviar null explícito y superar las reglas de compatibilidad existentes.

## Implementación

- `MiApp.DTOs`: contratos de escritura/lectura, límites y presencia de propiedades JSON.
- `MiApp.Services`: validación, composición del cambio conservando omitidos y tratamiento del desbordamiento de fechas.
- `MiApp.Repository`: columnas existentes para descripciones/solicitante, lectura de esos campos y renombrado transaccional con ID/versión.
- `DocuArchiCore`: pruebas .NET/MySQL y adaptación de `Tools/e2e-agent`, reutilizando autenticación, HTTP, configuración y helper SQL.

Compatibilidad: los clientes deben construir el payload de escritura con los campos del DTO. Reenviar todo el objeto de detalle, incluidos contadores o propiedades desconocidas, ahora se rechaza en lugar de ignorarse silenciosamente. La actualización de contrato para el agente React está en `Docs/Architecture/Expediente/PROMPT-18-FE-CORRECCION-CREACION-EDICION-NOMBRE-Y-CAMPOS.md`.

## Revisión de identidad y referencias

Consulta de lectura en `INFORMATION_SCHEMA.KEY_COLUMN_USAGE` del esquema autorizado: las 11 referencias entrantes a `expediente_archivo` apuntan a `ID_EXPEDIENTE`; ninguna apunta a `CODIGO_UNICO`. Resultado local: `.tmp/scrum427-references.json`.

El autocomplete de radicación retorna `idValue = ID_EXPEDIENTE` y agrupa por ID; usa el código como texto y el alias como descripción. Los repositorios de almacenamiento, descriptor e índices de radicación revisados resuelven el expediente por ID. El inicializador XML usa el ID tanto para el nombre del archivo como para `identicacionexpediente`. Esto respalda el renombrado conservando identidad en los consumidores backend revisados; no acredita el funcionamiento visual del selector React ni consumidores externos.

## Validación

Estado de verificación final: **APROBADO**, 2026-10-20. No confundir los resultados históricos de IDs 612–620 con esta implementación.

La compilación final y las 137 pruebas .NET pasaron, sin fallos ni omitidos, incluyendo MySQL aislado y conservación exacta de textos históricos. Evidencia: `.tmp/scrum427-final/scrum427-final.trx` y `.tmp/scrum427-final-build.log`. Las 13 pruebas del oráculo pasaron; detectan pérdidas de campos, renombrados incorrectos, borrado por omisión, null ignorado y escrituras/auditoría indebidas tras conflicto.

La corrida intermedia `SCRUM427-1792527073262-c75d0b` aprobó 11 escenarios en aproximadamente 523 segundos y conservó los IDs 621–629. La corrida final `SCRUM427-1792527972160-60837e` aprobó 11 escenarios en aproximadamente 421 segundos: un E2E real aprobado, cero fallos y cero omitidos, 84 peticiones HTTP y 30 instantáneas SQL de 68 columnas. Incluye el ajuste de textos históricos, las instantáneas por etapa y la comprobación de duplicados coexistentes en registro y renombrado.

| ID real | Caso de registro y edición posterior | Resultado |
|---|---|---|
| 630 | Con subserie; renombrado, omisión, vacío/null explícitos y diez rechazos de edición | Aprobado |
| 631 | Sin subserie; renombrado al nombre ya existente del 630 | Aprobado |
| 632 | Registro con el nombre ya existente del 630/631 | Aprobado |
| 633 | Nombre omitido: autogeneración, luego renombrado | Aprobado |
| 634 | Nombre null: autogeneración, luego renombrado | Aprobado |
| 635 | Nombre vacío: autogeneración, luego renombrado | Aprobado |
| 636 | Nombre con espacios: autogeneración, luego renombrado | Aprobado |
| 637 | Nombre de 70 e identificación de solicitante de 60 en POST y PUT | Aprobado |
| 638 | Recorte de espacios del nombre informado y edición posterior | Aprobado |

Los siete intentos de registro inválidos no insertaron filas. Cada una de las nueve ediciones rechazadas por versión antigua conservó todas las columnas, auditoría y XML. Las diez ediciones inválidas adicionales tampoco escribieron ni auditaron.

Directorio de evidencia final:

```text
Tools/e2e-agent/reports/scrum-427-expediente-lifecycle/SCRUM427-1792527972160-60837e/
```

`assemblies.json` contiene SHA-256 y coincidencia de las DLL DTOs/Repository/Services de la API local con la compilación validada. El registro 630 termina con alias/asunto/observación/solicitante/responsable/fecha final en null, tema vacío y folios cero, por el caso de borrado explícito; no representa pérdida por omisión. Su instantánea anterior acredita que omitir los opcionales conservó los valores.

El E2E backend real usa LUZ.AGUILERA, usuario 141, empresa 2, API local `http://localhost:5022`, alias DA y base docuarchi. Crea nueve expedientes sintéticos, consulta cada uno, lo edita y vuelve a consultar antes de crear el siguiente. Comprueba las 68 columnas, catálogos, auditoría y hash del XML. En el primer registro comprueba además omisión, borrado y diez rechazos de edición; al terminar comprueba siete rechazos de registro sin inserción.

Los registros QA se conservan para revisión. `summary.json` guarda los IDs y estados; `snapshots.jsonl` guarda las filas de cada etapa; la exportación final incluye `persisted-after-edit.json`, `audit.json` y `review.sql`. Son artefactos locales ignorados por Git y no contienen secretos de autenticación.

La exportación SQL independiente coincide con las últimas instantáneas de los nueve registros en las 68 columnas (`review-verification.json`). La auditoría contiene nueve creaciones y once ediciones: tres para el ID 630 y una para cada ID restante. El helper SQL también aprobó comprobación de null, vacío, tabulación, salto de línea, Unicode, fecha y número.

## Límites de la evidencia

Es un E2E de backend por HTTP, MySQL y sistema de archivos; no es una prueba de navegador React. Las pruebas no acreditan publicación, despliegue remoto, merge ni cierre Jira. La revisión ligada a commits consta en architecture-review.json; la publicación y el cierre se verifican por separado en sync.md y orchestration-state.json.

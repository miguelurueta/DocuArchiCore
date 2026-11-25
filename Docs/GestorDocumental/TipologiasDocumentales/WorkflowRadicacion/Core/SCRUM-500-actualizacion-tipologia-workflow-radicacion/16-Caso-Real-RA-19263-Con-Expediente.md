# Caso real de Radicación con expediente — Contabil / 19263

Estado: **caso positivo real ejecutado y verificado — PASS técnico**. El usuario seleccionó el radicado/documento y pidió cambiar de Factura a Cuenta de Cobro con expediente. Se presentaron la regla, la reclasificación y el alcance XML antes de enviar un único PATCH. La revisión del usuario de estos resultados y los otros casos reales quedan separados.

## Resultado observado

| Registro / campo | Antes | Después |
|---|---|---|
| Radicado / gabinete | 2600496700167 / CONTABIL | Conservados |
| Documento 19263 | 44 / Factura | **45 / Cuenta De Cobro** |
| Inventario 26393 | 44 / Factura | **45 / Cuenta De Cobro** |
| Área / serie / subserie | 46 / 2 / 2 | **49 / 5 / NULL** |
| Índice 7986, expediente 575 | Factura | **Cuenta De Cobro** |
| XML del expediente 575, nodo Id=26393 | Factura | **Cuenta De Cobro** |
| Documentos existentes en el XML | 700 | **700** |
| Metadatos del expediente 575 | Estado disponible, electrónico | Conservados íntegramente |
| Auditorías de inventario para 26393 | 0 | 1; nueva PK **12710** |
| Auditorías de documento para 19263 | 1 | 2; nueva PK **57369** |

HTTP **200 OK**, success=true, CambioAplicado=true; duración observada del PATCH **489 ms**. RequestId **0HNQ9E3GGV4D3:00000001**. Operación de ambas auditorías: **cf538f63-da8b-45aa-9923-49c80ce6f22c**. Login real: Gestión 141, radicador 27, alias DA y permiso RA activo; nunca se almacenó el JWT en las evidencias.

La clasificación se aplica desde la regla **371**, correspondiente a Cuenta De Cobro 45: área 49 ADMINISTRACION, serie 5 COMPROBANTES, sin subserie. Es la variante WF/RA acordada, no una conservación de la clasificación previa. El nombre anterior de serie del gabinete, COMPRABANTES, se reemplazó por el nombre canónico de la regla. No se modificó la clasificación ni ningún otro metadato del propio expediente.

## Comprobación independiente

La lectura posterior usa conexiones nuevas a la base real. Confirma tipología y clasificación persistidas, un solo incremento de auditoría por tabla y payloads idénticos de la misma operación: actor 141, contexto RADICACION, regla 371, anterior 44/nuevo 45, índice previo 7986/575/Factura y CambiaXml=true. El RequestId coincide con el log de aplicación en persistence/ok.

Se compararon **41 campos ajenos a la clasificación del documento** y **45 del inventario**, mediante hashes de sus nombres/valores, sin volcar datos personales en el informe. Coinciden antes y después. Del índice se excluye únicamente Tipologia_documental al comparar el resto de campos. Del expediente se comparan todos sus campos: sin cambios.

El XML se leyó antes y después con DTD prohibida y sin copiar su contenido al informe. Se encontró un solo DocumentoIndizado con Id 26393 y una única Tipologia_Documental. La comparación del documento XML completo excluye únicamente el texto de esa tipología y confirma que todos los demás nodos/atributos/valores se conservan, incluidos los **699 documentos restantes** y los otros campos del nodo seleccionado. No se agregó ningún DocumentoIndizado ni otro documento de negocio. Los hashes brutos cambian por la actualización prevista; no se exige identidad de codificación de la serialización.

Las 20 fuentes de almacenamiento cotejadas conservan sus hashes, también en el worktree API. No se cambiaron Program.cs, registros DI ni opciones de almacenamiento. La API completa se levantó temporalmente en modo Production con las mismas 60 fuentes y ensamblados comprobados en 150/151. Conexiones privadas y clave de firma local efímera se suministraron solo al proceso; el token lo emitió el login productivo. Tras la verificación se detuvo exclusivamente ese host, conservando Cuenta De Cobro en los datos reales y en el XML.

## Evidencias y reproducción

- [162: preflight SQL/XML real, solo lectura](Evidencias/162-preflight-real-ra-19263-expediente.json).
- [165: host completo en Production](Evidencias/165-host-real-scrum500-expediente-arranque.json).
- [166: login real y revalidación SQL/XML](Evidencias/166-login-real-ra-19263-expediente.json).
- [167: petición/respuesta HTTP y SQL/XML antes/después](Evidencias/167-e2e-real-ra-19263-expediente-resultado.json).
- [168: auditorías y verificación independiente](Evidencias/168-e2e-real-ra-19263-expediente-verificacion.json).
- [169: cierre del host temporal](Evidencias/169-host-real-expediente-detenido-tras-verificacion.json).

El runner específico es Tools/e2e-agent/run-scrum500-real-ra-expediente.cjs. Su modo predeterminado check realiza login y lecturas, sin PATCH; execute requiere la selección supervisada, preflight válido y marcador exclusivo de intento, sin reintentos automáticos. Tools/e2e-agent/verify-scrum500-real-ra-expediente.cjs solo verifica. El lector XML de evidencia no realiza escrituras. Las rutas absolutas XML y sus contenidos no se publican en las respuestas ni en el informe.

No se repitió el PATCH ni se ensayaron retirada, negativos o recuperación mediante fallos artificiales sobre este expediente real. Los casos pendientes de 6.14/6.15 y las revisiones LEG/ERR/DOC mantienen sus gates; este resultado técnico de un caso no los cierra automáticamente.

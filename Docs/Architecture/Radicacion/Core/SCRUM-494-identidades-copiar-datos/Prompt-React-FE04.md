# Prompt FE-04 — Consumo de referencias corregidas al copiar datos

Fecha: 2026-11-17. Backend relacionado: SCRUM-494. Estado: traspaso frontend autocontenido; no asigna un SCRUM frontend ni acredita implementación o E2E visual de React. Este archivo incluye los contratos y criterios necesarios para su responsabilidad y puede utilizarse individualmente.

## ROL ESPERADO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript en el workspace React donde se ejecute este prompt. Lee sus AGENTS.md, package.json, convenciones, configuración de pruebas y documentación local. Todas las rutas de código mencionadas son relativas a ese workspace; localizar los símbolos por nombre si cambiaron de carpeta. Registrar la rama/commit y preservar trabajo ajeno.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. El alcance es consumo React/TypeScript y documentación local. Las rutas y respuestas del servidor sólo definen el contrato consumido; no se crean ni modifican APIs, controllers, servicios C# o bases de datos desde este prompt.

## OBJETIVO Y ALCANCE

Corregir el consumo React de Copiar datos para aplicar nombre e ID de remitente/destinatario como una unidad coherente y conservarlos hasta el request del alta. Mantener la preparación, snapshot, confirmación y contratos públicos existentes.

## INSPECCIÓN LOCAL Y CONDICIÓN DE INTEGRACIÓN

En src/modules/radicacion localizar useCopiarDatosRadicado.ts, RadicacionFormCopyAdapter.ts, CopiarDatosPreviewDialog.tsx, applyConsultaPreviaCopyPreview de RadicacionForm, RadicacionTabs, controles de personas y radicacionRegistroRequest.mapper.ts. Verificar el flujo activo; no corregir solo el mapper antiguo de detalle si no participa en la copia.

El servicio debe entregar IDs ya resueltos y acreditados por rol/plantilla/dirección. Exigir como entrada de integración cuerpos HTTP sanitizados y la semántica de las combinaciones rol/tipo/campo aceptadas en la versión del servicio utilizada. Esa información es un contrato de consumo, no una dependencia de archivos de otro proyecto. Si falta, preparar tareas independientes y registrar el pendiente concreto.

## CONTRATO DE PREPARACIÓN DE COPIA

POST /api/radicacion/consulta-previa/copiar-datos

Ejemplo de request existente:
~~~json
{
  "radicadoOrigen": "RAD-EJEMPLO-001",
  "idPlantillaOrigen": 67,
  "idPlantillaDestino": 67,
  "tipoDestino": "entrante",
  "modo": "remplaza",
  "camposDestinoActuales": {}
}
~~~

modo conserva los valores publicados remplaza o agrega. camposDestinoActuales es el snapshot normalizado del formulario, no una fuente para fabricar referencias. Los IDs origen/destino provienen de sus plantillas vigentes y tipoDestino es dirección acreditada; no derivarla de interna/externa ni modalidad.

Ejemplo ilustrativo de forma de respuesta:
~~~json
{
  "success": true,
  "message": "OK",
  "data": {
    "RadicadoOrigen": "RAD-EJEMPLO-001",
    "IdPlantillaOrigen": 67,
    "IdPlantillaDestino": 67,
    "TipoDestino": "entrante",
    "Modo": "remplaza",
    "Campos": [
      {
        "NombreCampoOrigen": "DESTINATARIO",
        "NombreCampoDestino": "DESTINATARIO",
        "NombreCanonico": "destinatario",
        "Etiqueta": "Destinatario",
        "Valor": "Destinatario de ejemplo",
        "Referencia": {
          "Rol": "destinatario",
          "Tipo": "remitente_interno",
          "Id": 7001,
          "NombreCampoIdDestino": "Remit_Dest_Interno_id_Remit_Dest_Int"
        },
        "Estrategia": "copiar",
        "SobrescribeValorExistente": false
      }
    ],
    "CamposNoMapeados": [],
    "RequiereConfirmacionSobrescritura": false,
    "RequestId": "ejemplo-copia-001"
  },
  "meta": {
    "Status": "ok",
    "RequestId": "ejemplo-copia-001",
    "ResponseVersion": "1.0"
  },
  "errors": []
}
~~~

El contrato verificado conserva las dos combinaciones lógicas: remitente/tercero_externo/Destinatario_Externo_id_Dest_Ext y destinatario/remitente_interno/Remit_Dest_Interno_id_Remit_Dest_Int. Son claves del formulario destino, no columnas físicas del origen. No invertirlas por nombre ni ampliar la whitelist. El ejemplo anterior es ilustrativo; el fragmento verificado y anonimizado al final concreta esta versión.

Dentro de data: RadicadoOrigen, IdPlantillaOrigen, IdPlantillaDestino, TipoDestino, Modo, Campos, CamposNoMapeados, RequiereConfirmacionSobrescritura y RequestId. Campos es lista de NombreCampoOrigen, NombreCampoDestino, NombreCanonico, Etiqueta, Valor, Estrategia, SobrescribeValorExistente y Referencia opcional.

CamposNoMapeados contiene NombreCampoOrigen, NombreCanonico, Etiqueta y Motivo. Estrategia admite copiar, sugerir o ignorar: aplicar automáticamente solo los campos permitidos con estrategia copiar y conservar el comportamiento existente de los otros. No copiar identificadores operativos del documento como si fueran datos de una persona.

Referencia contiene Rol, Tipo, Id y NombreCampoIdDestino. Roles admitidos por el contrato actual: remitente y destinatario; tipos: tercero_externo y remitente_interno. El nombre remitente_interno del tipo también se utiliza para el destinatario interno. Id debe ser entero positivo válido del dominio correspondiente, no ID de radicado, plantilla, usuario de otro sistema ni identificador de workflow.

La ausencia de referencia se expresa omitiendo la propiedad según el contrato publicado. No confundir una referencia omitida con una referencia presente malformada. Si una versión real entrega null, acreditar su compatibilidad explícitamente antes de tratarlo como ausencia; no convertirlo a ID cero.

Normalizar el casing real en la frontera de consumo. Puede mantenerse compatibilidad camelCase/PascalCase ya soportada localmente, pero los tests deben incluir los cuerpos PascalCase reales. errors[].Code/UserMessage y meta.RequestId conservan sus nombres; mantener tratamiento central de errores/autenticación.

## PROBLEMA A EVITAR

El texto del destinatario y su ID pueden venir por caminos distintos. Un ID externo puede coincidir numéricamente con otro interno activo y parecer válido. React no debe corregir esto intercambiando números por nombres físicos ni buscando personas por etiqueta: la identidad corresponde al contrato del servicio.

Ejemplo sintético: destinatario esperado 7001, remitente externo 8002. El nombre del destinatario debe terminar con ID 7001 en el selector/request; no con 8002, aunque exista un interno activo con ese número.

## TAREAS

1. Acreditar la semántica real de Rol/Tipo/Id/NombreCampoIdDestino para las plantillas/direcciones soportadas y registrar la versión de servicio consumida.
2. Revisar normalizadores, referenciaInvalida, whitelists y alias. Si cambia NombreCampoIdDestino, actualizar de forma conjunta las combinaciones permitidas y sus destinos; una cadena corregida no debe ser descartada por una whitelist antigua.
3. Aplicar cada persona como par atómico de label/ID con la metadata que requiera su selector local. No cambiar solo el nombre ni dejar un ID anterior asociado al texto nuevo.
4. Conservar referencias auxiliares legítimas y claves de validación según el control; no confundir ID documental, interno, externo y workflow.
5. Definir un tratamiento compatible para texto sin referencia válida: omitir copia del par o exigir selección válida según el flujo acordado. Mantener el texto como información no confirmada si corresponde, nunca como identidad válida. Cerrar esta decisión antes de aceptar el caso dependiente.
6. Mantener snapshot, detección de cambios, confirmación de sobrescritura y modos publicados. No aplicar un preview si cambió el formulario/contexto/selección antes de confirmar.
7. Comprobar aplicación programática de valores y re-render del selector; la opción correcta y su ID deben persistir sin sustitución por una opción stale.
8. Conservar IDs al construir el alta: Destinatario.id_Remit_Dest_Int es el interno correcto; Remitente.id_Dest_Ext es el tercero externo correcto. No cambiar esos nombres del request ni permitir que un alias auxiliar suplante el objeto canónico.
9. Separar error técnico de ausencia/inactividad de referencia; un fallo del servicio no se presenta como copia exitosa con IDs vacíos.
10. Mantener el preview como lectura; aplicar datos al formulario no realiza un alta ni una modificación del documento origen.

## PRUEBAS OBLIGATORIAS

Ejecutar las pruebas focales del workspace y distinguir respuestas reales, dobles controlados y recorrido visual.

## CRITERIOS DE ACEPTACION

- Preview normalizado → adaptador → form.setFieldsValue → selector → mapper final: comprobar nombre e ID en cada frontera.
- IDs internos/externos distintos, colisión numérica entre dominios, mismo nombre con IDs distintos y el ejemplo 7001/8002.
- Referencia omitida, null de una versión compatible si existe, malformada, inactiva y respuesta técnica fallida: ningún nombre nuevo queda unido a un ID anterior o fabricado.
- Cambios de NombreCampoIdDestino/whitelist acordados con el servicio no pierden referencias válidas ni escriben el campo equivocado.
- Snapshot modificado, cancelación y cambio de contexto antes de confirmar no sobrescriben el formulario.
- Probar ambos roles y direcciones realmente soportadas. Las expectativas se basan en identidades conocidas del fixture, no en el mismo mapping que se quiere corregir.
- Probar el mapper sin enviar altas reales. Un recorrido persistente se ejecuta solo en ambiente y fixtures autorizados, con evidencia separada.

## RESTRICCIONES CRITICAS

Tipo: frontend. Cambiar únicamente React/TypeScript y documentación local de esta responsabilidad. Mantener tipos estrictos, clientes HTTP, autenticación y helpers existentes. Las APIs son fronteras de consumo: cualquier corrección servidor necesaria se comunica mediante contrato, caso reproducible y respuesta HTTP, sin editar servidor desde esta implementación.

Distinguir éxito vacío, error HTTP, success=false, respuesta incompatible y cancelación. Mostrar errors[].UserMessage funcional, conservar errors[].Code y meta.RequestId y usar un mensaje seguro de respaldo si el cuerpo falta. No decidir comportamiento por comparación de textos de message. No registrar ni mostrar excepciones crudas, SQL sensible, rutas, stack traces, tokens, passwords, connection strings o contenido documental. El diagnóstico técnico seguro sirve a soporte; no prometer salida automática en Console.

Reutilizar componentes, estado y normalizadores del módulo. Conservar trabajos ajenos y contratos públicos del detalle y alta. Cambios en controles compartidos deben ser compatibles u opt-in y verificarse sobre sus consumidores. No crear mocks de producción ni identidades a partir de texto.

## DOCUMENTACION TECNICA

Ubicar y actualizar documentación existente del componente dentro del propio workspace React, o solicitar ruta si sus convenciones no fijan una ubicación. Mantenerla con el cambio, contratos consumidos, decisiones, pruebas y límites. Si hay SCRUM asignado, crear su carpeta técnica propia según convenciones locales y enlazar la documentación previa sin acumular tickets distintos en la implementación original ni reescribir evidencias históricas. No inventar un ticket.

Documentar componentes/hooks/funciones afectados, parámetros, retornos, estados y errores reales, así como flujos y diagramas que correspondan al cambio. Mantener documentación y evidencia junto al proyecto frontend según sus instrucciones locales; no exigir herramientas, rutas o archivos que no existan allí.

Leer package.json y la configuración de pruebas del workspace. Ejecutar pruebas unitarias/componentes focales de los archivos afectados, build con el script local y recorrido de navegador cuando exista el entorno autorizado. Usar los comandos reales del proyecto; por ejemplo, npm test -- --run <archivos> y npm run build si esos scripts están declarados. Adaptar la invocación a la shell. No instalar dependencias ni crear scripts de validación solo para suplir convenciones inexistentes.

Registrar comandos efectivamente ejecutados, resultados, omisiones y bloqueos, junto con versión/commit frontend y versión del servicio integrada cuando estén disponibles. Ejemplos y fixtures incluidos en el prompt no son capturas reales. Las pruebas con mocks no acreditan funcionamiento del servidor. No declarar aceptación de integración solo por build ni por una revisión textual.

## ENTREGABLE FINAL

Entregar archivos cambiados, comportamiento final, contratos utilizados, pruebas/evidencia y pendientes. Conservar autonomía entre documento de instrucciones e implementación: este prompt no acredita que el código o las pruebas ya estén realizados.


## CONTRATO Y EVIDENCIA DEL BACKEND SCRUM-494

Se ejecutaron 14 casos con API completa Production, login real y MySQL local, sin escribir documentos. El documento entrante de prueba 1049 acreditó externo 7/interno 136; el documento 1024 acreditó externo 190/interno 32, con colisión recíproca entre catálogos. El documento 957 no acreditó las referencias y devolvió sugerir sin Referencia. Estos identificadores son resultados del entorno local, no IDs para fabricar selecciones en otros ambientes.

Referencia ausente, inválida, inactiva, no representable o sin mapeo acreditado: Referencia se omite, Estrategia=sugerir y el texto queda informativo sin aplicación automática. Un nombre contradictorio o renombrado de catálogo también conserva sugerencia, sin buscar otro ID por nombre. Los campos ordinarios siguen siendo copiables. Fallo técnico: success=false, código funcional/HTTP del catálogo y diagnóstico controlado; nunca se trata como ausencia compatible.

La captura obtiene sus campos de GET /api/PlantillaRadicado/listaPlantilla. Usar esos campos reales en el adaptador y su snapshot; no construir camposPlantilla a partir de NombreCampoDestino del preview. Por ejemplo, el preview puede publicar REMITENTE/DESTINATARIO mientras la captura usa REMITENTE_COR/Destinatario_Cor y registra controles canónicos remitente/destinatario. Preservar equivalencias e IDs hasta el request tipado; no permitir que un alias anterior suplante el objeto canónico.

La normalización existente acepta PascalCase/camelCase. Con referencia válida, el request que sólo se construye en memoria debe contener Remitente.id_Dest_Ext y Destinatario.id_Remit_Dest_Int correctos y sus nombres coherentes. Con sugerir, conservar el par anterior completo u ofrecer selección explícita según la UX existente, sin combinarlo con texto nuevo. No enviar un alta real para acreditar este paso.

Primero verificar qué requisitos ya cumple React. Conservar lo que ya funciona y proponer cambios sólo ante un caso reproducido. Este prompt no autoriza al coordinador backend a editar React. El recorrido visual real de selector/re-render sigue siendo responsabilidad del frontend y debe reportarse separado del puente puro en memoria.

Fragmento de respuesta HTTP con nombres y consecutivo anonimizados; sólo se muestran los dos campos de persona y no la totalidad de campos de la respuesta:

~~~json
{
  "success": true,
  "message": "OK",
  "data": {
    "RadicadoOrigen": "RAD-EJEMPLO-001",
    "IdPlantillaOrigen": 67,
    "IdPlantillaDestino": 67,
    "TipoDestino": "entrante",
    "Modo": "agrega",
    "Campos": [
      {
        "NombreCampoOrigen": "REMITENTE",
        "NombreCampoDestino": "REMITENTE",
        "NombreCanonico": "remitente",
        "Etiqueta": "REMITENTE",
        "Valor": "Remitente anonimizado",
        "Referencia": {
          "Rol": "remitente",
          "Tipo": "tercero_externo",
          "Id": 7,
          "NombreCampoIdDestino": "Destinatario_Externo_id_Dest_Ext"
        },
        "Estrategia": "copiar",
        "SobrescribeValorExistente": false
      },
      {
        "NombreCampoOrigen": "DESTINATARIO",
        "NombreCampoDestino": "DESTINATARIO",
        "NombreCanonico": "destinatario",
        "Etiqueta": "DESTINATARIO",
        "Valor": "Destinatario anonimizado",
        "Referencia": {
          "Rol": "destinatario",
          "Tipo": "remitente_interno",
          "Id": 136,
          "NombreCampoIdDestino": "Remit_Dest_Interno_id_Remit_Dest_Int"
        },
        "Estrategia": "copiar",
        "SobrescribeValorExistente": false
      }
    ],
    "CamposNoMapeados": [],
    "RequiereConfirmacionSobrescritura": false,
    "RequestId": "scrum494-ejemplo"
  },
  "errors": [],
  "meta": {
    "Status": "ok",
    "RequestId": "scrum494-ejemplo",
    "ResponseVersion": "1.0"
  }
}
~~~

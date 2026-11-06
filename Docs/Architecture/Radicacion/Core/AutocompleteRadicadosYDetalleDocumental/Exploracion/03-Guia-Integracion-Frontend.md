# Guía frontend de autocomplete y detalle de radicados

Fecha: 2026-11-06. Estado: guía de diseño compartida para los prompts React FE-01 a FE-05, redactados en [prompt/Frontend](../prompt/README.md), sin SCRUM asignado. No acredita implementación ni pruebas ejecutadas de sus funcionalidades.

Referencia normativa del endpoint nuevo: [contrato de autocomplete v1](02-Contrato-Autocomplete-Radicados.md). Antecedente y decisiones todavía abiertas: [exploración consolidada](01-Exploracion-Consolidada.md). Los ejemplos JSON se mantienen en el contrato para evitar dos definiciones divergentes.

Distribuir las responsabilidades según el [listado consolidado de prompts](01-Exploracion-Consolidada.md#121-listado-consolidado-de-prompts-por-responsabilidad): FE-01 integra autocomplete, FE-02 presentación/relaciones, FE-03 detalle, FE-04 referencias de copia y FE-05 concurrencia/accesibilidad. Esta guía se comparte; no agrupa todo el frontend en un único prompt ni exige duplicar control, estado o normalizadores.

## 1 Fronteras de integración

| Capacidad | API | Responsabilidad React |
|---|---|---|
| Buscar sugerencias | POST /api/radicacion/radicados/autocomplete, nueva | Enviar idPlantilla seleccionada, texto, tipo de dirección y limite. Consumir el contrato v1. |
| Consultar detalle | GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=..., existente | Consumir el JSON existente corregido internamente por backend. Normalizar Campos como lista. |
| Preparar copia de datos | POST /api/radicacion/consulta-previa/copiar-datos, existente | Consumir preview con referencias semánticas corregidas; aplicar nombre e ID coherentes hasta el request final del alta. Alcance incorporado en 6.5 de la exploración. |
| Guardar la relación | Alta de radicación existente | Mantener mapper público de relaciones y conservar ambos IDs. |

El nuevo autocomplete no utiliza query de Consulta Previa ni su autocomplete de campos. Solicitar detalle es una acción explícita después de seleccionar; no es requisito para relacionar ni una búsqueda disparada al escribir. Seleccionar solo modifica estado del formulario; la persistencia ocurre al radicar por el flujo existente.

La tabla documental se resuelve en backend a partir de idPlantilla y contexto autenticado. React envía el ID seleccionado y nunca nombres de tablas, columnas ni alias de base de datos.

## 2 Request y respuesta del autocomplete nuevo

Origen de `idPlantilla` aprobado por el usuario: usar `plantilla.IdPlantillaRadicado` de la selección vigente. RadicacionTabs ya pasa el mismo objeto como `plantilla` a RadicacionForm y su ID como `plantillaId` al workbench de Consulta Previa. El nuevo request toma ese valor; no usar 67 fijo, otro identificador del trámite ni inferir la plantilla desde el consecutivo. Backend valida el ID y resuelve la tabla documental.

Obtener `tipo` como dirección acreditada `entrante` o `saliente`; no derivarlo del selector interna/externa ni de Nuevo/Anexo/Relacionado. Si falta esa dirección, resolver el contexto con la integración backend antes de habilitar búsquedas; no usar un valor por defecto para ocultar la ausencia. Su fuente real permanece pendiente de acreditar en backend.

Enviar el request y leer los nombres exactos del contrato. `success`, `message`, `data`, `meta`, `errors`, `items`, `hasMore` y los campos de cada item usan camelCase; `meta.RequestId`, las demás propiedades de AppMeta y `errors[].Code/UserMessage` conservan PascalCase. No aplicar un conversor global a Axios ni intentar reutilizar los tipos del detalle como tipos del autocomplete.

Tipos de consumo orientativos alineados con el contrato; no son código incorporado al repositorio React:

```ts
type DireccionRadicacion = "entrante" | "saliente";

type AutocompleteRadicadosRequest = {
  idPlantilla: number;
  texto: string;
  tipo: DireccionRadicacion;
  limite?: number;
};

type RadicadoSugerido = {
  idRadicado: number;
  idPlantilla: number;
  radicado: string;
  label: string;
  tipo: DireccionRadicacion;
  asunto: string | null;
  remitente: string | null;
  fechaRadicacion: string | null; // YYYY-MM-DD; fecha civil, sin hora.
};

type AutocompleteRadicadosData = {
  items: RadicadoSugerido[];
  hasMore: boolean;
};
```

Usar el tipo AppResponses y los helpers locales de mensajes/correlación que correspondan; la envoltura completa y sus estados se definen en el contrato. Comprobar en la frontera HTTP que un éxito contenga data/items y que los IDs sean enteros seguros positivos, la plantilla corresponda al request y la dirección coincida. Una respuesta incompatible es error de integración; no transformarla en Sin coincidencias ni completar IDs con cero.

Conservar el consecutivo como string, incluidos ceros iniciales. `label` es el consecutivo; el contexto visual se renderiza por separado. La fecha no se interpreta como instante UTC: mostrar el mismo día en formato DD/MM/YYYY usando parsing de fecha civil. No desplazarlo por zona horaria del navegador.

## 3 Presentación de las opciones

```text
2600496700123                         06/11/2026
Solicitud de certificación laboral para realizar
trámite ante una entidad financiera…
Remitente: María Pérez · Entrante
```

Consecutivo destacado; asunto de máximo dos líneas según ancho disponible, con puntos suspensivos solo al desbordar; remitente y fecha como contexto secundario. Adaptar el ancho a computador y móvil. El asunto completo permanece en los datos; el recorte es visual, sin substring por cantidad fija de caracteres.

| Valor ausente | Presentación v1 |
|---|---|
| asunto=null | Sin asunto. |
| remitente=null | Remitente no disponible. |
| fechaRadicacion=null | Fecha no disponible. |

Estos textos solo se presentan en UI: no enviarlos al alta ni tratarlos como datos reales. Tipo puede mostrarse si aporta claridad; la plantilla seleccionada ya identifica el alcance. Renderizar texto escapado mediante React, sin interpretar asunto o remitente como HTML. El asunto completo se consulta mediante Ver detalle del seleccionado.

`hasMore=true` muestra una indicación para refinar el texto. No habilitar una página siguiente: v1 no ofrece cursor ni parámetro de página.

## 4 Búsqueda, selección y concurrencia

1. Con menos de dos caracteres después de trim, sin plantilla/dirección o con el campo bloqueado, no consultar. Con entrada válida esperar 300 ms desde el último cambio y enviar el límite 10; validar también el máximo de 60 definido por la API.
2. Distinguir esperando debounce, consultando, resultados, Sin coincidencias y error funcional. Cancelar timer y petición cuando cambie texto/contexto, se seleccione, se limpie o se desmonte el componente. Usar señal de cancelación y comprobación de generación/contexto para descartar respuestas obsoletas.
3. Confirmar relación únicamente mediante selección explícita de una opción vigente con identidad completa. Teclado y mouse deben pasar por la misma operación. Escribir, pegar, Enter sin opción activa o blur no crean relaciones; Enter de búsqueda tampoco debe enviar accidentalmente el formulario.
4. Guardar en radicadoRelacionados: value, label y radicado con el consecutivo, más idRadicado e idPlantilla. Conservar el contexto de la selección, incluido tipo, para pedir detalle; no suponer que la estructura pública de relacionados del alta debe ampliarse con los campos visuales.
5. Aplicar la misma actualización compartida desde Consulta Previa: guardar IDs, mostrar consecutivo, cerrar sugerencias, calcular Relacionado y bloquear el campo con readOnly y apariencia gris. El bloqueo se deriva de relaciones confirmadas y también responde a cambios programáticos del formulario.
6. Preservar la capacidad de varias relaciones del modelo/mappers y conectar eliminación individual/todos del control existente. Mientras quede alguna, el campo permanece bloqueado. Al retirar la última, vaciar/habilitar Buscar Radicado y reutilizar resolveModalidadRadicacion: Anexo si hay expediente válido, Nuevo en otro caso. Los checkboxes manuales ya fueron retirados; conservar el indicador calculado existente. El workbench inicia en replace y no expone el cambio a append: queda por concretar el acceso de usuario para acumular, sin dar esa interacción por implementada ni imponer selección única.
7. Al cambiar de plantilla, invalidar sugerencias y detalle pendientes y evitar que una respuesta anterior se aplique a la nueva selección. El tratamiento de relaciones ya confirmadas debe seguir la política de cambio de contexto del formulario, que debe verificarse y documentarse antes de integrar; no trasladarlas silenciosamente ni eliminarlas como supuesto nuevo.
8. En reset completo vaciar relaciones, texto, sugerencias, errores, loading y detalle. Si hay caché, incluir contexto de sesión pertinente, idPlantilla, tipo y texto normalizado; invalidarla cuando cambien sesión o contexto.

Alcance aprobado de reutilización en la [sección 10.6 de la exploración](01-Exploracion-Consolidada.md#106-alcance-aprobado-reutilizar-e-integrar-controles-react-existentes): usar AppInputTags, que ya admite opciones con metadata, selección simple/múltiple, onSelectOption, onRemoveTag, onRemoveAll e inputReadOnly. Buscar Radicado aún renderiza Input, por lo que corresponde integrar ese control con el endpoint nuevo y radicadoRelacionados, conservando los IDs y el contexto de cada opción. La lectura bloqueada debe permitir retirar relaciones sin habilitar entradas libres; conservar disabled para los estados que realmente impiden toda interacción.

Reutilizar el indicador y resolveModalidadRadicacion ya compartido por UI/request, independiente de interna/externa. Adaptar el renderer de sugerencias para asunto/remitente/fecha y evitar temporizadores de debounce duplicados. No reconstruir modalidad, checkboxes ni un segundo gestor de etiquetas. Los cambios del componente compartido deben conservar compatibilidad de sus otros consumidores.

AppInputTags permite actualmente confirmar por Enter una opción cuyo texto coincide exactamente, aunque no esté activa. allowCustomValue=false no elimina por sí solo ese recorrido. Ajustar la integración o una extensión compatible para cumplir selección explícita, conservando teclado/accesibilidad; no crear relaciones desde onSearch/onAddTag sin acreditar la opción y sus IDs. Verificar este requisito con pruebas del control conectado, sin atribuir cumplimiento al mero uso del componente existente.

## 5 Consumo del detalle existente

Alcance frontend aprobado, recogido en la [sección 4.1 de la exploración](01-Exploracion-Consolidada.md#41-alcance-frontend-aprobado-interpretación-y-prioridad-del-detalle): interpretar Campos como lista, conservar sus metadatos y dar prioridad al detalle vigente sobre el listado, revisando únicamente consumidores activos. Backend conserva el contrato público del detalle y corrige por separado su resolución documental; la corrección de IDs al copiar datos corresponde al alcance coordinado de 5.1.

Con la selección vigente, invocar el GET actual usando consecutivo, idPlantilla y tipo conservados. No enviar nombre de tabla ni sustituir la ruta por una API nueva de detalle. Los tipos del servidor son `ConsultaPreviaRadicadoDetalleDto` y `ConsultaPreviaRadicadoDetalleCampoDto`; el casing actual conserva `Radicado`, `IdRadicado`, `IdPlantilla`, `Tipo`, `NombrePlantilla`, `Campos`, `AccionesDisponibles` y `RequestId` dentro de data.

Cada elemento de `Campos` contiene `NombreCampo`, `NombreCanonico`, `Etiqueta`, `Valor`, `TipoDato`, `Orden`, `Destacado` y `Visible`. Es una lista, no un diccionario. Normalizarla una vez en la frontera del módulo, manteniendo sus metadatos y tipos, y usar ese resultado en los consumidores. Las pruebas/mocks frontend deben reproducir el JSON real y no inventar data.campos camelCase como contrato backend.

Revisar `consultaPreviaRadicado.mapper.ts` para el render del detalle y contrastar los usos reales del mapper anterior `consultaPreviaRadicacionForm.mapper.ts`, que también expande detail.campos como objeto. La inspección posterior solo encontró usos de consultaPreviaRadicadoToRadicacionFormValues en sus pruebas; la copia activa usa el recorrido de 5.1. Para el render del detalle, sus valores confirmados tienen prioridad sobre los valores anteriores del listado; conservar null explícito sin sustituirlo silenciosamente por un dato viejo. Usar los valores de listado como respaldo solo antes de contar con detalle válido para esa identidad. Respetar Etiqueta, Orden, Visible y TipoDato, sin ordenar todos los campos alfabéticamente ni mostrar índices de la lista como nombres.

La corrección de consumo no amplía el conjunto de campos que backend permite ver ni modifica contratos del flujo de copiar datos. Si un consumidor necesita un diccionario interno, derivarlo del resultado normalizado por nombre canónico y conservar la lista para presentación. Identificar duplicados de nombre antes de resolverlos; no perder valores por un spread accidental.

Loading/error/cancelación del detalle tienen estado propio. Descartar la respuesta de un documento anterior al cambiar selección o cerrar. Un fallo de lectura conserva la relación y permite reintentar. La corrección de tabla corresponde al backend y debe estar disponible antes de aceptar este recorrido integrado.

### 5.1 Alcance incorporado: identidad al copiar remitente y destinatario

Corregir el recorrido activo `useCopiarDatosRadicado → RadicacionFormCopyAdapter → applyConsultaPreviaCopyPreview → selector → radicacionRegistroRequest.mapper`, coordinado con el backend de copiar-datos. La [sección 6.5 de la exploración](01-Exploracion-Consolidada.md#65-alcance-incorporado-identidad-de-destinatario-y-remitente-al-copiar-datos) documenta la inversión de IDs respecto al almacenamiento del alta entrante y la reproducción sintética del nombre correcto con ID cruzado.

Backend debe entregar referencias cuyo ID corresponda al rol y al documento origen según el mapeo real de plantilla/dirección. React no puede corregirlas intercambiando IDs por el nombre físico del campo ni buscando una persona por su etiqueta. Revisar de forma coordinada el significado de NombreCampoIdDestino, su normalización y las combinaciones permitidas por isAllowedReference: cambiar solo el valor devuelto por backend puede hacer que el adaptador omita una referencia legítima.

Aplicar nombre e ID como una unidad; al preparar el alta, Destinatario.id_Remit_Dest_Int debe conservar el interno correcto y Remitente.id_Dest_Ext el tercero externo correcto. Si falta referencia válida, no combinar el nombre nuevo con un ID anterior ni presentar texto como selección confirmada; definir y probar el tratamiento compatible con el flujo de preview y confirmación. La reproducción actual demuestra rechazo del request cuando el selector contiene solo un nombre sin ID válido.

Esta corrección incorpora compatibilidad de referencias del endpoint de copiar-datos existente; mantiene las estructuras públicas del detalle y alta. Cualquier modificación explícita del contrato o manejo de errores de copiar-datos requiere coordinación backend y pruebas ERR; no queda autorizada una migración general de APIs. La corrección del renderer de detalle es un trabajo distinto y no resuelve por sí sola esta identidad.

## 6 Errores y autenticación

Usar helpers existentes de AppResponses para mostrar errors[].UserMessage funcional y conservar meta.RequestId para soporte. No mostrar TechnicalDetail como mensaje principal ni registrar contenido documental, SQL, stack traces, rutas, tokens o conexiones. El diagnóstico seguro permanece en la respuesta de red y puede consumirse mediante los mecanismos existentes; no prometer salida en Console sin verificarla.

Tratar HTTP 4xx/5xx y success=false como error, mantener Sin coincidencias exclusivamente para HTTP 200/success=true/items vacío, y separar cancelación de fallo funcional. La cancelación por una búsqueda nueva no muestra error. Los 401/403 mantienen el flujo central de seguridad y admiten cuerpo vacío; no intentar extraer data.items ni fabricar un AppResponse en esos casos.

## 7 Entrega backend requerida y verificación frontend

Antes de cerrar integración, backend debe entregar el contrato v1 implementado, evidencia HTTP real sanitizada de éxito/vacío/validación/fallo y evidencia del detalle con su JSON existente. React puede preparar tipos y UI con fixtures fieles al documento, pero esos fixtures no certifican el endpoint. Registrar las versiones/commits efectivamente integrados.

Para el alcance de copia, exigir además preview HTTP con referencias acreditadas contra el documento origen y evidencia de almacenamiento → preview → formulario → request. Probar ID interno y externo distintos, colisión numérica entre dominios, referencias ausentes/inactivas y compatibilidad de las listas permitidas. La reproducción sintética de la exploración evidencia el defecto actual, no la aceptación de la solución futura.

Pruebas futuras requeridas: debounce con temporizadores controlados; ausencia de peticiones con texto inválido/campo bloqueado; idPlantilla y dirección vigentes; respuestas obsoletas; datos null; fecha civil sin cambio de día; asunto largo en móvil/escritorio; teclado; selección explícita y ambos IDs hasta el request del alta; modalidad independiente de interna/externa; relaciones desde Consulta Previa y eliminación de última; detalle PascalCase/lista/etiquetas/orden/prioridad; error de detalle sin pérdida de relación; 401/403 y success=false; cero llamadas al query/autocomplete de campos de Consulta Previa al escribir.

## 8 APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend, guía documental de consumo. No implementa ni modifica APIs ni el manejo de errores del servidor. La futura revisión del delta exclusivamente React declarará apiErrorReview.scope=not_applicable con razón concreta y referencia a la evidencia ERR del backend, sin atribuir pruebas runtime a esta guía o a mocks.

Traspaso explícito: leer AGENTS y convenciones del repositorio React; aplicar [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) al consumo/compatibilidad y [DOC-01..08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) según alcance de la futura implementación. [LEG-01..08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) corresponde a C# nuevo/modificado del backend; no impone un renombrado general de TypeScript. Las instrucciones del coordinador no se heredan automáticamente en repos hermanos.

Cada implementación debe tener su propia carpeta técnica identificada por SCRUM y enlazar estos antecedentes. Pendientes de integración: fuente real de dirección; longitudes compatibles con detalle; acceso visible a acumulación de relaciones, compatibilidad de eventos del control y cambio de plantilla con vínculos confirmados. Modalidad y control de etiquetas existentes se reutilizan; los checkboxes retirados no requieren una política nueva. Mantener los pendientes explícitos hasta resolverlos.

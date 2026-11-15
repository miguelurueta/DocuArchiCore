# Prompt FE-06 — Operadores de selección en Consulta Previa

Fecha: 2026-11-14. Estado: prompt preparado; implementación frontend pendiente en un trabajo separado. No tiene ticket frontend asignado. La creación de este documento no autoriza ejecutar cambios en React desde SCRUM-492 ni acredita una integración vigente.

## ROL Y ENTORNO DE TRABAJO

Actúa como desarrollador senior React/TypeScript en el workspace frontend donde se invoque este prompt. Lee sus instrucciones locales, package.json, configuración de pruebas y documentación del módulo. Las rutas siguientes son relativas a ese workspace; localiza los símbolos si se movieron.

Registra rama y commit iniciales. Preserva archivos, cambios sin commit, staging y configuraciones ajenos. Implementa en una rama propia del trabajo frontend asignado; no reutilices ni cambies la rama de otro SCRUM. No apliques ni publiques el antiguo experimento de esta corrección: fue revertido por instrucción del usuario. Inspecciona de nuevo las fuentes y prepara un cambio propio y revisable.

## OBJETIVO Y ALCANCE

Corregir la serialización de filtros simples de Consulta Previa para que respete el operador publicado por la estructura. Afecta directamente a Tipo de Población y Tipo de Recepción: la API publica select/equals, pero el mapper actual sustituye el operador por contains y provoca HTTP 400 al aplicar esas selecciones.

Limitar el cambio al adaptador de requests, la transmisión de metadata desde su hook y las pruebas necesarias. Mantener las rutas, autenticación, cliente HTTP, tipos públicos, respuestas y comportamiento de los demás filtros. No modificar backend, base de datos, visor documental, copia/relación de radicados ni otros módulos. No cambiar campos de la tabla ni otros filtros para compensar este defecto.

## INSPECCIÓN OBLIGATORIA

Revisar estos archivos o sus equivalentes:

- `src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.filters.ts`: `mapConsultaPreviaEstructura` conserva el operador del backend; el `id` del campo es el nombre canónico y `nombre` es el nombre físico.
- `src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.mapper.ts`: `mapConsultaPreviaQueryRequest`, su contexto y la conversión de filtros simples, rangos y filtros estructurados.
- `src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicado.ts`: carga de estructura y composición/memoización del mapper con los filtros aplicados.
- `src/modules/radicacion/consulta/types/consultaPreviaRadicado.types.ts`: contratos de campos, valores, operadores y request.
- `src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.tsx`: selects, claves utilizadas al actualizar valores y acciones Consultar/Limpiar.
- Pruebas existentes de esos adaptadores, hook, componente y servicio.

Confirmar el recorrido estructura → metadata local → estado de filtros → mapper → request HTTP antes de editar. No asociar filtros por etiqueta visible ni por nombre físico cuando el contrato exige nombre canónico.

## CONTRATO HTTP EXISTENTE

Consumir el cliente HTTP y JWT ya configurados. Resolver el prefijo/base URL con la configuración existente, sin fijar host, puerto o ruta IIS en el adaptador.

Estructura: `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo={entrante|saliente}`.

Fragmento ilustrativo de `data.Campos`; no es una respuesta completa ni un fixture de aceptación:

```json
[
  {
    "NombreCampo": "GRUPOSOCIAL",
    "NombreCanonico": "tipoPoblacion",
    "Control": "select",
    "Operador": "equals",
    "Visible": true,
    "Opciones": [{ "Value": "12", "Label": "NO APLICA" }]
  },
  {
    "NombreCampo": "MEDIORECEPCION",
    "NombreCanonico": "tipoRecepcion",
    "Control": "select",
    "Operador": "equals",
    "Visible": true,
    "Opciones": [{ "Value": "6", "Label": "CORREO ELECTRONICO" }]
  }
]
```

Las opciones proceden del catálogo configurado de cada plantilla, no de los valores distintos del listado. Los IDs y etiquetas anteriores son ejemplos de una configuración observada: no codificarlos como constantes ni asumir que existen en otras plantillas. El backend acredita las equivalencias históricas y agrupa opciones; el frontend envía el Value publicado, sin reconstruir esa política.

Consulta: `POST /api/radicacion/consulta-previa/query`.

Ejemplo de request para las opciones ilustradas:

```json
{
  "IdPlantilla": 67,
  "Tipo": "entrante",
  "Page": 1,
  "PageSize": 10,
  "Filtros": [
    { "NombreCanonico": "tipoPoblacion", "Operador": "equals", "Valor": "12" },
    { "NombreCanonico": "tipoRecepcion", "Operador": "equals", "Valor": "6" }
  ]
}
```

Conservar los demás campos que ya emita el mapper, como búsqueda, orden e IncludeConfig. `IdPlantilla` se obtiene del contexto real. `Tipo` es dirección documental, no modalidad. `Valor` conserva la representación recibida; no convertir IDs string a números, eliminar ceros iniciales ni enviar Label en lugar de Value. No enviar tabla, columna SQL ni alias de base de datos.

La respuesta mantiene AppResponses (`success`, `message`, `data`, `meta`, `errors`) y la tabla existente, con `data.Pagination.Total`. Respetar el casing real y los mappers existentes. Un select con contains no es una alternativa compatible a equals; no relajar el servidor para admitirlo.

## COMPORTAMIENTO REQUERIDO

1. Transportar al mapper los operadores de los campos de estructura mediante un contexto interno tipado y compatible con sus consumidores existentes. Resolverlos por nombre canónico (`id` en la metadata local observada).
2. En filtros simples con metadata, emitir el operador publicado. Para ambos selects de este contrato debe ser equals. No introducir una lista fija de dos nombres para decidir el operador.
3. Cuando falte metadata, mantener el fallback contains existente. Conservar la omisión de valores vacíos, los rangos Desde/Hasta y la conversión previa de operadores de filtros estructurados.
4. Actualizar la composición/memoización del hook cuando llegue o cambie la metadata. Verificar la carga asíncrona, cambio de plantilla y conservación de los filtros aplicados; evitar requests con un operador anterior y bucles de refetch.
5. Mantener renderizado, selección, reapertura y limpieza de los controles. No habilitar pestañas mediante manipulación del DOM ni terminar una radicación activa para preparar la prueba.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Se consume una API existente; este trabajo no crea endpoints ni modifica su manejo de errores y no incluye funciones C#.

Conservar el tratamiento actual de estados HTTP, `message` y `errors[].Code/UserMessage`. Mantener `meta.RequestId` para correlacionar fallos y, cuando el consumidor ya lo soporte, `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail`. No convertir un 400/500 en éxito vacío ni inventar diagnóstico. No alterar Axios globalmente.

No registrar JWT, credenciales, cabeceras de autorización, SQL, contenido documental ni datos personales. Las evidencias de Network y capturas deben estar sanitizadas. No prometer salida en Console por el solo hecho de que exista metadata técnica en el body.

## PRUEBAS Y ACEPTACIÓN

- Reproducir primero el fallo: estructura con equals y filtros simples de ambos selects se serializan como contains en la versión previa.
- Verificar ambos canónicos, Values string y equals; texto con metadata contains y fallback sin metadata; filtros vacíos, rangos Desde/Hasta y filtros estructurados con sus operadores previos.
- Probar que el hook transmite la metadata cargada asíncronamente y no conserva un mapper anterior al cambiar estructura/plantilla. Reutilizar las pruebas y dobles existentes sin poner mocks en producción.
- Ejecutar regresión focal de adaptador, estructura, hook, filtros y servicio; ejecutar la comprobación TypeScript disponible en el repo. Registrar fallos/omisiones reales y el alcance comprobado.
- Ejecutar E2E de navegador sobre la aplicación React completa y API/auth/base local reales autorizadas. Observar opciones reales, seleccionar una de cada campo, aplicar y comprobar Network: canónicos, Values string, equals y HTTP 200. Contrastar filas/total contra una consulta SQL independiente de sólo lectura o un oráculo backend autorizado; no fijar conteos de una ejecución anterior.
- Verificar reapertura con selección conservada, limpieza de ambos selects y recuperación del total sin filtros. Comprobar por separado los demás filtros afectados.
- Preservar datos, catálogos y secuencias. No crear, terminar ni corregir documentos para producir un resultado positivo. Si no existe cuenta/dato disponible, registrar el caso pendiente; no sustituir E2E real por un arnés sintético ni declarar aprobación.
- Conservar capturas recortadas donde realmente aparezcan los selects, request/respuesta sanitizados, comandos, entorno, commits y hashes. Detener los hosts propios y preservar procesos ajenos. No usar Docker para sustituir la base local autorizada.

## DOCUMENTACIÓN Y ENTREGA

Crear documentación técnica propia del ticket frontend que se asigne, enlazando la documentación previa local del componente. Describir el defecto, el contrato consumido, los archivos cambiados, las pruebas, la evidencia y los límites. No acumular evidencia nueva en la carpeta de otro SCRUM ni declarar que el build .NET comprueba React.

Entregar diff y commit propios revisables, resultados de pruebas/TypeScript y E2E real vigente. No afirmar integración, despliegue, merge o cierre por una prueba aislada. Publicar o mergear sólo conforme a las instrucciones del trabajo frontend expresamente invocado; no heredar una autorización de implementación del SCRUM backend.

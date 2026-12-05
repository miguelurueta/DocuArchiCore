# Contrato incremental e inventario

## Alcance y exclusiones

Repositorio DocuArchiCore. Fuentes documentadas: miembros modificados/nuevos de `Tools/administracion-local/plantillas.js`, texto Punto de partida/botones de `ayuda-campos.js` y ejemplo de módulo nuevo/existente de `ayuda-perfiles.html`. Contexto leído: `src/PlantillasRbac.ps1` (normalización y mínimo un menú), `tests/servidor-bloqueo-sql.ps1` (snapshot aislado), pruebas de ayuda/perfil/selector/bloqueo y sus documentos previos enlazados en README. Exclusiones: otros miembros JS sin cambios, módulos PowerShell sin cambios, DB real, React, C# y repositorios hermanos. Motivo: corrección en la UI consumidora; no se modifican contratos HTTP, errores de servidor, generador SQL ni tablas.

ERR-01..08: no aplicable, sin APIs nuevas ni cambios explícitos de contrato/manejo de errores. LEG-01..08: no aplicable, sin C# productivo nuevo/modificado. DOC-01..08 guía la revisión manual acotada; sin marcador de certificación automatizada Roslyn, que no analiza estos miembros JS. Comandos, hashes y límites constan en evidencias/revision-local.json; resultados solo valen para esas fuentes y pruebas.

## Inventario de miembros afectados

Rutas abreviadas relativas a Tools/administracion-local. Propietario JS: IIFE, sin clase/interfaz/constructor. Tipos son descriptivos de ejecución, no firmas C# ni garantías de binding. Obligatoriedad funcional: descarga/avance comprueban borradores; cada campo conserva sus validadores locales y validación existente del servidor.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|---|
| DocuArchiCore | Estado nuevo | plantillas.js | No aplica | catalogoCargado, opcionIncorporada, camposOpcion | No aplica | string, string/null, array de string | Último origen cargado; huella de incorporación válida; IDs de ocho campos |
| DocuArchiCore | Función modificada | plantillas.js | No aplica | cargarCatalogo | Ninguno | Promise de undefined | Carga selección, restaura origen en fallo, reinicia huella tras carga; mostrarDefinicion, nueva, fetch |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | huellaOpcion | Ninguno | string | JSON de ocho valores normalizados con trim; camposOpcion, el |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | hayOpcionPendiente | Ninguno | boolean | Hay nombre/código/ruta/permiso y huella distinta de última incorporación; huellaOpcion |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | hayPerfilPendiente | plantilla:objeto=definicion | boolean | Modo/código/nombre del formulario no corresponden a perfil incorporado; ninguno siempre permite omitir |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | actualizarBorradores | Ninguno | undefined | Texto accesible de pendientes, sin insertar HTML; hayOpcionPendiente, hayPerfilPendiente |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | comprobarBorradores | Ninguno | undefined o excepción controlada de campo | Bloquea omisión del borrador antes de validar/descargar/continuar; desdeEditor, rechazarCampo |
| DocuArchiCore | Función nueva | plantillas.js | No aplica | descartarCamposOpcion | Ninguno | undefined | Limpia solo constructor y marcador; mantiene definición/editor; sincronizarSelectorPadres, sincronizarCondiciones |
| DocuArchiCore | Función modificada | plantillas.js | No aplica | sincronizarCondiciones | Ninguno | undefined | Añade refresco de pendientes; controles existentes conservados |
| DocuArchiCore | Callback nuevo | plantillas.js | No aplica | portableCatalogo.onchange | Ninguno | Promise de undefined | Ejecutar carga serializada, misma función que botón |
| DocuArchiCore | Callback nuevo | plantillas.js | No aplica | portableDescartarOpcion.onclick | Ninguno | Promise de undefined | Ejecutar descarte con limpieza de errores |
| DocuArchiCore | Callback modificado | plantillas.js | No aplica | portableAgregar.onclick | Ninguno | Promise de undefined | Validar copia y registrar huella solo en éxito; editor anterior conservado en fallo |
| DocuArchiCore | Callback modificado | plantillas.js | No aplica | portableAgregarPerfil.onclick | Ninguno | Promise de undefined | Copia atómica y descripción genérica de navegación; sin texto OCR fijo |
| DocuArchiCore | Callback modificado | plantillas.js | No aplica | portableArchivo.onchange | Ninguno | Promise de undefined | Validar texto antes de cambiar editor; origen importada tras éxito, preserva campos como borrador |
| DocuArchiCore | Callbacks modificados | plantillas.js | No aplica | portableDescargar.onclick, portableContinuar.onclick | Ninguno | Promise de undefined | comprobarBorradores antes de cualquier POST o descarga; flujo existente al pasar |
| DocuArchiCore | Callbacks modificados | plantillas.js | No aplica | host.addEventListener('input'), host.addEventListener('change') | e:Event | undefined | Limpiar error del campo y refrescar pendientes |
| DocuArchiCore | DOM nuevo | plantillas.js | No aplica | portablePendientes, portableDescartarOpcion | No aplica | Elementos DOM | Aviso role=status/aria-live y botón explícito; sin campos obligatorios adicionales |
| DocuArchiCore | Texto modificado | ayuda-campos.js | No aplica | campos:portableCatalogo; acciones Cargar/Agregar/Descartar | No aplica | Texto | Ejemplo independiente de OCR y propósito real de cada acción |
| DocuArchiCore | HTML modificado | ayuda-perfiles.html | No aplica | ejemplo-modulo-nuevo, ejemplo-modulo-existente | No aplica | HTML | Selección automática, resumen, incorporación/descarte y perfil pendiente |

Revisión semántica: una huella exitosa permite conservar los campos para iniciar otra opción sin obligar a agregar dos veces. Cambiar un campo significativo vuelve a exigir decisión. Cambiar solo ubicación sin escribir nombre/código/ruta/permiso no supone una opción nueva. Cambiar catálogo o importar invalida esa huella: los campos conservados ya no se consideran incorporados en la plantilla nueva. Una edición avanzada JSON es explícita y se valida con el mecanismo existente. Un módulo vacío no es exportable porque el servidor exige al menos un menú; cargarlo vacío es un punto de construcción válido. Un perfil no se incorpora automáticamente ni se amplía automáticamente con menús añadidos después, como explica la ayuda previa.

## Casos de uso

| Caso | Actor/precondiciones | Principal/resultado | Alternativas/errores | Símbolos y evidencia |
|---|---|---|---|---|
| UC-01 Seleccionar origen | Persona con sesión iniciada | Seleccionar nuevo carga cero opciones sin OCR; seleccionar OCR conserva su catálogo | Fallo de carga restaura origen/JSON anterior; importación válida tiene origen propio | cargarCatalogo, portableArchivo.onchange; casos 1,8,9,10 |
| UC-02 Resolver borrador | Persona con campos de opción o perfil pendientes | Agregar/Incluir y revisar resumen permite continuar | Descartar limpia campos sin quitar menús; ninguno omite perfil; pendiente bloquea sin POST/descarga | comprobarBorradores, descartarCamposOpcion; casos 2,3,4,6 |
| UC-03 Validar incorporación | Persona con propuesta válida | Validar copia incorpora solo tras éxito | Padre propuesto que es pantalla produce HTTP400 y conserva editor/campos; importación inválida también conserva propuesta | portableAgregar.onclick, validarEditor existente; casos 5,9 |
| UC-04 Exportar módulo propio | Persona con grupo/pantalla incorporados y conexión QA autorizada | Destino, responsable101 QA, motivo; plan201; revisión explícita; cinco archivos | Ensayo contiene solo códigos QA esperados, ningún OCR/perfil omitido; final ROLLBACK. No se aplica | portableContinuar.onclick y flujo de planes/paquetes existente; caso7 |

Se consumen sin cambios POST /local/plantillas/validaciones, /local/despliegues/planes, /local/paquetes y consultas existentes con sesión local/CSRF. No endpoints nuevos ni DTOs/autorizaciones globales alterados. Estos ensayos no acreditan acceso React, ejecución SQL ni todos los permisos runtime del backend.

## Diagramas requeridos

Cuatro vistas incrementales exigidas para esta revisión, independientes de haber encontrado diagramas previos. No hay clases nuevas; la vista estructural modela miembros reales de la IIFE, no inventa interfaces. Nombres code_* identifican símbolos del inventario; external_* representa usuario/servicios existentes fuera de esta corrección; concept_* representa intención o estados explicados.

```mermaid
flowchart TD
  external_persona["Persona [external]"] --> code_selector["portableCatalogo.onchange [code]"]
  code_selector --> code_carga["cargarCatalogo() [code]"]
  code_carga --> concept_vacia["Nuevo: cero opciones [concept]"]
  external_persona --> code_agregar["portableAgregar.onclick [code]"]
  code_agregar --> concept_propuesta["Opciones incorporadas [concept]"]
  concept_propuesta --> code_comprobar["comprobarBorradores() [code]"]
  code_comprobar --> external_planes["Planes y paquetes existentes [external]"]
```

```mermaid
sequenceDiagram
  actor external_persona as Persona [external]
  participant code_guardia as comprobarBorradores() [code]
  participant code_opcion as hayOpcionPendiente() [code]
  participant code_perfil as hayPerfilPendiente(plantilla=definicion) [code]
  participant external_validar as Validación HTTP existente [external]
  external_persona->>code_guardia: Descargar o continuar
  code_guardia->>code_opcion: hayOpcionPendiente()
  alt Opción pendiente
    code_guardia-->>external_persona: Agregar o descartar; no HTTP
  else Sin opción pendiente
    code_guardia->>code_perfil: hayPerfilPendiente(desdeEditor())
    alt Perfil pendiente
      code_guardia-->>external_persona: Incluir perfil o elegir ninguno
    else Sin borradores
      code_guardia-->>external_persona: Continuación permitida
      external_persona->>external_validar: Flujo existente de validación
    end
  end
```

```mermaid
flowchart LR
  code_guardia["comprobarBorradores() [code]"] --> code_menu["hayOpcionPendiente() [code]"]
  code_menu --> code_huella["huellaOpcion() [code]"]
  code_huella --> code_campos["camposOpcion [code]"]
  code_menu --> code_incorporada["opcionIncorporada [code]"]
  code_guardia --> code_perfil["hayPerfilPendiente(plantilla=definicion) [code]"]
  code_aviso["actualizarBorradores() [code]"] --> code_menu
  code_aviso --> code_perfil
```

```mermaid
flowchart LR
  concept_borrador["Campos pendientes [concept]"] -->|Agregar y validar éxito| concept_incorporado["Opción incorporada [concept]"]
  concept_incorporado -->|Modificar campos| concept_borrador
  concept_borrador -->|Descartar| concept_limpio["Campos vacíos, propuesta conservada [concept]"]
  concept_borrador -->|Validación fallida| concept_borrador
  concept_incorporado -->|Cambiar catálogo o importar| concept_borrador
  concept_incorporado -->|Descargar o continuar sin perfil pendiente| concept_exportable["Definición para validar [concept]"]
```

Revisión documental manual: firmas/nombres contrastados con JS, rutas y enlaces existentes; cuatro vistas e inventario anteriores cubren únicamente el incremento. La prueba funcional aporta evidencia adicional separada. El archivo revision-local.json fija fuentes y documentos por SHA256; no se emite PASS automatizado de Roslyn ni cobertura global del repositorio.

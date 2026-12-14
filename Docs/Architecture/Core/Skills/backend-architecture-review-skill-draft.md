# Backend Architecture Review Skill - Draft Persistente

## Estado

- Nombre candidato: `backend-architecture-review`
- Proposito: validar implementaciones backend .NET enterprise antes de mergear.
- Estado del documento: exploracion viva, no es aun el `SKILL.md` final.
- Ubicacion final probable del skill: `.codex/skills/backend-architecture-review/`.

## Objetivo Del Skill

Validar que una implementacion de APIs, servicios, repositorios y repositorios Git cumple las reglas arquitectonicas del proyecto antes de aprobar, publicar o mergear cambios.

El skill debe producir una revision accionable, orientada a riesgos, deuda tecnica, contratos, pruebas y documentacion.

## Alcance Inicial

- APIs / Controllers.
- DTOs.
- Models.
- Services / Use cases.
- Mapping.
- Repositories.
- Dependency Injection.
- Multi-repo.
- Contratos HTTP / JSON / AppResponses.
- Pruebas.
- Observabilidad.
- Documentacion tecnica.
- OpenSpec / opsxj cuando aplique.

## Principios Base

Para APIs nuevas o cambios explícitos al contrato/manejo de errores, revisar [ERR-01 a ERR-08](../REGLA-DIAGNOSTICO-ERRORES-API.md). Exigir evidencia de código, compatibilidad y pruebas; el PASS de prompt-review solo acredita revisión textual. No ordenar migración general de APIs existentes.

Aplicar la norma desde el diseño y durante la implementación. Antes de aprobar, inspeccionar las aserciones y resultados de pruebas sobre respuesta serializada, sanitización, causa y correlación, incluyendo configuración Production y consumidores existentes. Registrar `architecture-review.json.apiErrorReview` con alcance justificado y evidencia por requisito conforme al formato de la norma. Verificar que cada archivo y resultado corresponde al código revisado; los hashes solo acreditan integridad. Incluir estas obligaciones en traspasos a repos hermanos. No aprobar implementación con evidencia exclusivamente textual del prompt.

- No cambiar comportamiento funcional observable durante una revision.
- No aprobar deuda estructural nueva sin explicitar riesgo y correccion.
- No mezclar responsabilidades entre capas.
- No romper contratos publicos sin evidencia y aprobacion.
- No asumir que una compilacion exitosa equivale a cumplimiento arquitectonico.
- Priorizar hallazgos por severidad y con referencias concretas a archivos.

## Parte 1 - Estandar General De Rutas Por Componente

### Problema A Resolver

El agente ha creado componentes nuevos en rutas inconsistentes entre repos, obligando a ejecutar SCRUM completos para corregir estructura. El skill debe validar que cada nuevo componente cae en la ruta canonica del repo correcto antes de aprobar el cambio.

### Repos Y Responsabilidad Canonica

| Repo | Rol | Debe contener | No debe contener |
|---|---|---|---|
| `DocuArchi.Api` | Frontera HTTP y composicion | Controllers, DI modular, middleware/configuracion API | Reglas de negocio, SQL, modelos de persistencia |
| `MiApp.DTOs` | Contratos externos | Requests, responses, DTOs publicos por modulo | Servicios, repositorios, logica de negocio |
| `MiApp.Models` | Modelos internos/dominio/datos | Modelos de tabla, modelos internos, modelos de negocio | Controllers, servicios, dependencias hacia API |
| `MiApp.Services` | Casos de uso y orquestacion | Interfaces/implementaciones de servicios, mapping, validadores de aplicacion | SQL directo, controllers |
| `MiApp.Repository` | Persistencia | Interfaces/implementaciones repository, queries, comandos DB | Reglas de negocio, DTOs HTTP como contrato de salida |
| `DocuArchiCore.Abstractions` | Abstracciones compartidas | Contratos transversales estables | Implementaciones concretas |
| `DocuArchiCore` | Coordinador/core/tests/docs | Tests, docs, OpenSpec, tooling, solucion | Codigo funcional satelite que pertenece a otros repos |

### Opciones De Estandar

#### Opcion A - Estandar Por Bounded Context

Cada repo replica la misma ruta funcional:

```text
<Repo>/<LayerRoot>/<Dominio>/<Subdominio>/<Componente>/
```

Ejemplo:

```text
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
```

Ventajas:

- Facil de entender por agentes y humanos.
- Simetria multi-repo.
- Reduce componentes fuera de lugar.
- Encaja con la estructura actual del proyecto.

Riesgos:

- Puede crecer mucho si no se exige subestructura interna por responsabilidad.
- Puede mezclar demasiadas clases dentro del mismo componente si el skill no valida carpetas internas.

#### Opcion B - Estandar Por Feature Vertical Con Subcarpetas Internas

Cada modulo mantiene una raiz funcional, pero dentro se separa por tipo:

```text
<Repo>/<LayerRoot>/<Dominio>/<Subdominio>/<Componente>/
  Commands/
  Queries/
  Validators/
  Mapping/
  Options/
  Physical/
  Compensation/
  Repositories/
```

Ejemplo en services:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/
  UseCases/
  Orchestration/
  Validation/
  Mapping/
  Compensation/
```

Ventajas:

- Escala mejor para componentes grandes.
- Evita carpetas planas.
- Permite reglas mas finas por subresponsabilidad.

Riesgos:

- Mas compleja para componentes pequenos.
- Si se aplica sin criterio puede generar sobreestructura.

#### Opcion C - Estandar Hibrido Recomendado

Usar Bounded Context obligatorio como raiz y subestructura interna solo cuando el componente lo justifique.

Regla:

```text
Ruta funcional obligatoria siempre.
Subcarpetas internas obligatorias solo cuando exista mas de una responsabilidad tecnica dentro del mismo componente.
```

Ejemplo para componente pequeno:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/
MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/
```

Ejemplo para componente grande:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/
  Core/
  Validation/
  Mapping/
  TemporaryUpload/
  CabinetIndex/
  Physical/
  Compensation/
```

Ventajas:

- Respeta la estructura actual.
- Evita deuda tecnica por rutas improvisadas.
- No obliga a sobredisenar componentes pequenos.
- Permite crecimiento ordenado.

Riesgos:

- El skill debe decidir cuando una subcarpeta es obligatoria.

### Decision Arquitectonica

Adoptar la Opcion A como estandar del skill.

La estructura canonica sera por bounded context/ruta funcional simple, replicada por repo. Para nuevos componentes no se debe crear una jerarquia tecnica profunda salvo que ya exista una convencion local consolidada en ese modulo.

El skill debe bloquear:

- Componentes creados fuera del repo responsable.
- Controllers fuera de `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- DTOs fuera de `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`.
- Models fuera de `MiApp.Models/Models/<Dominio>/<Componente>/`.
- Services fuera de `MiApp.Services/Service/<Dominio>/<Componente>/`.
- Repositories fuera de `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`.
- Mapping fuera de la ruta oficial definida para Services.
- DI nuevo registrado directamente en `Program.cs` si pertenece a un modulo con extension method.
- Documentos tecnicos dejados en la raiz del repo o en la raiz de `Docs`.
- Nuevas carpetas o archivos con nombres en ingles cuando exista equivalente claro en espanol.

### Regla De Documentacion

No se deben dejar documentos nuevos en la raiz del repo ni directamente en la raiz de `Docs`.

Toda documentacion tecnica nueva debe ubicarse dentro de una carpeta `Core` o dentro de la ruta funcional del modulo documentado.

Rutas validas:

```text
Docs/Architecture/Core/<Tema>/
Docs/<Dominio>/<Componente>/
Docs/<Dominio>/<Componente>/Core/
```

Rutas no validas:

```text
Docs/MiDocumento.md
Docs/Architecture/MiDocumento.md
MiDocumento.md
```

### Regla De Idioma

Para métodos C# de producción nuevos o modificados prevalece [LEG-01 a LEG-08](../REGLA-LEGIBILIDAD-METODOS.md): verbo en español y objeto/finalidad, XML útil sobre métodos, firmas de interfaz y constructores, parámetros reales y retornos. La excepción histórica de componentes que sigue abajo no dispensa los nombres de métodos nuevos. Revisar significado contra el código y registrar evidencia por miembro/hash en `architecture-review.json.codeReadabilityReview`. No aprobar por presencia de etiquetas XML ni por prompt-review. Incluir la norma en los traspasos a repos hermanos.

Para nuevos componentes, carpetas y documentos, usar nombres en espanol cuando exista un equivalente claro y natural.

Permitido conservar ingles cuando:

- El framework lo exige: `Controllers`, `Program.cs`, `Properties`, `appsettings.json`.
- El proyecto ya tiene una convencion historica con ese nombre.
- El termino tecnico no tiene traduccion clara o la traduccion reduce precision.

Preferencias:

```text
Contratos
Modelos
Servicios
Repositorios
Mapeo
Validaciones
Configuracion
Documentacion
Arquitectura
```

Evitar en nuevos nombres:

```text
Contracts
Models
Services
Repositories
Mapping
Validation
Settings
Docs sueltos
```

### Decision Cerrada

- Estandar seleccionado: Opcion A.
- Documentos nuevos: nunca en raiz; usar carpeta `Core` o ruta funcional del modulo.
- Idioma: preferir espanol en nuevos nombres, respetando convenciones tecnicas existentes.

## Parte 2 - Estandar De Documentacion Tecnica Por SCRUM

### Estado Observado En `Docs`

- Existen 861 archivos dentro de `Docs`.
- Hay 4 documentos sueltos directamente en la raiz de `Docs`.
- Los nucleos mas grandes estan en:
  - `Docs/GestorDocumental/AlmacenamientoDocumental`
  - `Docs/Radicacion/Tramite`
  - `Docs/GestorDocumental/EliminarDocumento`
  - `Docs/Architecture/Almacenamiento`
  - `Docs/GestorDocumental/Documentos`
- Hay mezcla de nombres en ingles y espanol.
- Hay documentos por SCRUM, prompts, reportes, manuales, arquitectura, pruebas e integracion en las mismas zonas.
- Algunos SCRUM tienen varios documentos separados por tipo, por ejemplo arquitectura, implementacion, frontend, observabilidad y pruebas.
- Otros SCRUM tienen documentos por funcion individual.

### Problema A Resolver

Cada cambio de SCRUM debe dejar documentacion tecnica suficiente para entender:

- Que cambio se hizo.
- Por que se hizo.
- Que repos fueron tocados.
- Que rutas de codigo fueron modificadas.
- Que funciones, servicios, repositorios, DTOs y modelos fueron agregados o modificados.
- Que parametros recibe cada funcion relevante.
- Que retorna cada funcion relevante.
- Que validaciones y pruebas cubren el cambio.
- Que riesgos o restricciones quedan.

El agente no debe dejar documentacion incompleta, dispersa, en raiz o con nombres improvisados.

### Estandar Obligatorio De Organizacion

No hay opciones para implementaciones nuevas. Cada SCRUM con cambios de codigo debe crear documentacion tecnica formal en la carpeta `Core` del modulo afectado:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  03-Funciones.md
  04-Contratos.md
  05-Pruebas.md
  06-Observabilidad.md
```

Ejemplo:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-270-gobernanza-di-storage-engine/
```

Reglas:

- No se permiten documentos nuevos sueltos en `Docs`.
- No se permiten documentos nuevos sueltos en la carpeta del modulo.
- No se permite documentar un SCRUM solo con un archivo `Documento-Tecnico.md`.
- No se permite crear carpetas de SCRUM sin resumen del asunto.
- No se permite ubicar documentacion tecnica formal fuera de `Core`.
- Los documentos se separan siempre por responsabilidad para facilitar revision y validacion.

Estructura obligatoria:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
```

### Nombre Canonico De Carpeta Por SCRUM

La carpeta del SCRUM debe incluir el identificador y un resumen corto del asunto.

Formato:

```text
SCRUM-000-resumen-del-asunto
```

Reglas:

- Usar el ID exacto del ticket al inicio.
- Agregar resumen corto del asunto despues del ID.
- Usar minusculas en el resumen.
- Usar guiones medios.
- Evitar tildes, caracteres especiales y espacios.
- Longitud recomendada: maximo 80 caracteres.
- El resumen debe permitir reconocer el cambio sin abrir el documento.
- El detalle completo del asunto debe ir dentro del documento, no en el nombre de carpeta.

Ejemplos validos:

```text
SCRUM-270-gobernanza-di-storage-engine
SCRUM-269-independencia-modelos-dtos-almacenamiento
SCRUM-274-optimizacion-workflow-git
SCRUM-271-ci-multirepo-github-actions
```

Ejemplos no validos:

```text
SCRUM-270
SCRUM-270-final
SCRUM-270-documentacion
SCRUM-270-este-es-un-asunto-demasiado-largo-con-detalles-que-deben-ir-dentro-del-documento
```

### Plantilla Minima Obligatoria Por SCRUM

Todo SCRUM debe documentar como minimo:

```text
SCRUM:
Modulo:
Objetivo:
Repos impactados:
Rutas de codigo modificadas:
Contratos afectados:
Funciones agregadas/modificadas:
Servicios agregados/modificados:
Repositorios agregados/modificados:
Modelos/DTOs afectados:
DI afectado:
Flujo funcional:
Validaciones:
Pruebas ejecutadas:
Pruebas no ejecutadas y motivo:
Riesgos residuales:
```

### Plantilla Minima Por Funcion

Cada funcion nueva o modificada relevante debe documentar:

```text
Nombre:
Ruta:
Repo:
Namespace:
Clase:
Firma:
Responsabilidad:
Parametros:
Retorno:
Errores/excepciones:
Validaciones:
Dependencias:
Observabilidad:
Pruebas que la cubren:
Notas de compatibilidad:
```

### Reglas Que El Skill Debe Validar

- Cada SCRUM con cambios de codigo debe tener documentacion en `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.
- La carpeta del SCRUM no debe llamarse solo `SCRUM-000`; debe incluir resumen corto del asunto.
- No se permiten documentos nuevos directamente en `Docs`.
- No se permiten documentos nuevos directamente en `Docs/Architecture` salvo que esten bajo `Docs/Architecture/Core`.
- Cada documento debe usar nombres en espanol salvo convencion tecnica existente.
- Cada funcion nueva o modificada debe aparecer en la documentacion de funciones.
- Si se toca un contrato HTTP/JSON, debe existir seccion de contratos.
- Si se toca repositorio o SQL, debe existir seccion de persistencia.
- Si se toca DI, debe existir seccion de composicion.
- Si se agregan pruebas, deben listarse con comando y resultado.
- Si no se ejecutan pruebas, debe quedar motivo explicito.

### Decision Cerrada

El estandar obligatorio para documentacion tecnica nueva es:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

El skill debe bloquear cualquier estructura alternativa en cambios nuevos.

### Regla Para Cambios Tipo FIX O Actualizacion

Si el SCRUM corresponde a un FIX, ajuste, correccion, deuda tecnica o actualizacion de un componente existente, el agente no debe crear documentacion nueva sin antes ubicar la documentacion tecnica existente del componente.

Flujo obligatorio:

1. Buscar documentacion existente por modulo, componente, endpoint, servicio, repositorio, funcion y SCRUM relacionado.
2. Identificar el documento o carpeta tecnica vigente que describe la arquitectura afectada.
3. Actualizar esa documentacion existente si el cambio modifica comportamiento, estructura, flujo, contratos, DI, repositorios, servicios, modelos, pruebas u observabilidad.
4. Crear carpeta nueva de SCRUM solo para el detalle puntual del cambio y enlazarla con la documentacion existente actualizada.
5. Si no se puede ubicar la documentacion existente, detener la validacion y solicitar al usuario la ruta correcta antes de crear documentacion nueva.

Comandos de busqueda sugeridos:

```powershell
rg "<Componente>|<Servicio>|<Funcion>|<Endpoint>|<SCRUM>" Docs -g "*.md"
Get-ChildItem Docs -Recurse -Directory | Where-Object { $_.Name -match "<Componente>|<Dominio>" }
```

El skill debe bloquear:

- FIX que crea documentacion nueva pero no actualiza la documentacion tecnica existente afectada.
- FIX que no demuestra busqueda previa de documentacion existente.
- FIX que duplica arquitectura en una carpeta nueva sin enlazar ni actualizar la fuente vigente.
- FIX que no solicita ruta al usuario cuando no logra ubicar la documentacion existente.

### Regla Para Implementacion De API O Proceso End To End

Si el SCRUM implementa una API nueva, modifica una API existente con impacto funcional, o culmina un proceso end to end, la documentacion tecnica debe ser mas amplia que la documentacion minima de un FIX.

Ruta obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Estructura obligatoria:

```text
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/
  01-Casos-De-Uso.md
  02-Secuencia.md
  03-Estados.md
  04-Clases.md
```

Los diagramas deben tener representacion grafica en Mermaid cuando aplique. No basta describirlos en texto.

Los cambios nuevos de `opsxj:orchestrate:new` deben aplicar la política obligatoria `radiografia-v1` de [la norma documental local](../REGLA-VALIDACION-DOCUMENTAL-LOCAL.md#calidad-obligatoria-para-cambios-nuevos-radiografia-v1). Exigir resumen con rutas, clases con miembros reales y secuencia principal por API; incluir filtros, middleware y helpers consumidos, callbacks y llamadas directas, errores y cortocircuitos en el orden del código. Entregar visor con zoom, SVG/PNG y revisión semántica/visual vigente. Documentar contratos JSON, entradas/salidas/tablas reales si se declara E2E ejecutado y SQL cuando corresponda. El gate local de publicación comprueba la política y sus artefactos; el PASS estructural no certifica fidelidad completa ni ejecución E2E.

Para cambios que adoptan la política documental local, aplicar [DOC-01 a DOC-08](../REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al cierre: revisión del código, alcance explícito, inventario independiente, diagramas requeridos y validación local de firmas/casos. Exigir evidencia vigente antes de publicar; conservar CI sin tareas nuevas. Un PASS de docs-review textual no acredita correspondencia estructural ni fidelidad completa del comportamiento.

#### Modelo De Requerimientos

Debe documentar:

```text
Objetivo funcional
Actores
Precondiciones
Postcondiciones
Reglas de negocio
Casos de uso
Flujos principales
Flujos alternos
Validaciones
Restricciones
Criterios de aceptacion
Dependencias
Fuera de alcance
```

#### Cambios Tecnicos

`03-Cambios-Tecnicos.md` debe permitir entender el cambio sin abrir el codigo. Para APIs, procesos end to end o cambios multi-repo, el documento debe iniciar con una tabla general de cambios.

Tabla obligatoria:

```text
| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
```

Cada fila debe describir una pieza tecnica relevante:

- Controller/API.
- Extension DI o registro de composicion.
- DTO request/response.
- Model interno o modelo de persistencia.
- Service/use case.
- Repository.
- Mapper/profile.
- Error catalog/factory.
- Observabilidad.
- Tests.
- Documentacion/OpenSpec cuando aplique.

Despues de la tabla, el documento debe ampliar cada pieza con detalle suficiente:

```text
Nombre:
Repo:
Ubicacion dentro del repo:
Namespace:
Clase/interfaz:
Funcion o metodo principal:
Firma:
Responsabilidad:
Parametros:
Retorno:
Errores/excepciones:
Validaciones:
Dependencias:
Observabilidad:
Alcance:
Fuera de alcance:
Pruebas que lo cubren:
```

Reglas:

- No basta listar nombres de archivos.
- No basta decir "se agrega service/repository/DTO".
- Cada funcion publica nueva o modificada debe indicar parametros y retorno.
- Cada repository debe indicar tabla, columnas relevantes, filtros y mecanismo de acceso.
- Cada controller debe indicar metodo HTTP, ruta, claims/permisos, request, response y codigos HTTP.
- Cada extension DI debe indicar interfaces registradas, implementaciones y lifetime.
- Si una pieza no tiene pruebas ejecutadas, debe indicarse el motivo y el riesgo residual.
- Si el cambio es multi-repo, la tabla debe incluir todos los repos tocados o justificar los repos sin cambio de codigo.

#### Diagramas Obligatorios

Casos de uso:

- Actores.
- Capacidades del sistema.
- Relaciones principales.

Secuencia:

- Controller/API.
- Service/UseCase.
- Mapping.
- Repository.
- Base de datos o integracion externa.
- Respuesta final.

Estados:

- Estados relevantes del proceso.
- Transiciones.
- Condiciones de entrada/salida.
- Estados de error o compensacion si aplican.

Clases:

- DTOs publicos.
- Models internos.
- Services/UseCases.
- Repositories.
- Mappers.
- Dependencias principales.

#### Contratos API

Debe documentar:

```text
Metodo HTTP
Ruta
Controller
Accion
Autenticacion/autorizacion
Claims requeridos
Feature flags
Headers relevantes
Request JSON
Response JSON
AppResponses
Codigos HTTP
Codigos de error funcional
Validaciones
Ejemplos success
Ejemplos error
Compatibilidad hacia atras
```

#### Documento Tecnico Para Frontend

Debe explicar con suficiente detalle para que frontend pueda integrar sin leer codigo backend.

Usar como referencia de calidad documental:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md
```

Para flujos con UI, APIs consumidas por frontend, formularios, listados, asistentes paso a paso o procesos asincronos, `06-Documento-Tecnico-Frontend.md` debe incluir como minimo:

```text
1. Objetivo Frontend
2. Alcance Funcional Para UI
3. Seguridad Y Permisos
4. Tabla De Flujo Frontend
5. Contratos Por Endpoint
6. Tabla General De Campos
7. Relacion Entre Pasos
8. Valores Que Frontend Debe Conservar
9. Reglas De Validacion Y Negocio
10. Estados De UI Recomendados
11. Manejo De Errores
12. Ejemplos End To End
13. Tipos/Helpers Frontend
14. Checklist De Integracion Y Debug
15. Compatibilidad Y Restricciones
```

La tabla de flujo frontend es obligatoria cuando exista mas de un paso, mas de un endpoint o un dato de una respuesta alimente una solicitud posterior:

```markdown
| Paso | Accion UI | Endpoint/Funcion | Entrada | Salida | Alimenta A | Estado UI |
|---|---|---|---|---|---|---|
```

Cada contrato por endpoint debe documentar:

```text
Metodo
Ruta
Controller/accion backend
Autenticacion requerida
Claims/permisos esperados
Feature flags
Headers
Content-Type
Path params
Query params
Body completo
Campos obligatorios
Campos opcionales
Tipos de dato
Longitudes/formato
Valores permitidos
Reglas condicionales
Ejemplo request success
Ejemplo response success
Ejemplo response empty/no data cuando aplique
Ejemplo response error
Codigos HTTP
Codigos funcionales/AppResponses
Mensajes esperados
```

La tabla general de campos es obligatoria y debe permitir que frontend sepa de donde sale cada dato y como usarlo:

```markdown
| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
```

Cuando el flujo sea multi-paso, agregar una tabla de relacion entre pasos:

```markdown
| Dato | Producido En | Debe Conservarse | Consumido En | Riesgo Si Falta |
|---|---|---|---|---|
```

La seccion de estados de UI debe cubrir, segun aplique:

```text
Loading inicial
Loading por accion
Success
Datos vacios
Validacion cliente
Error funcional recuperable
Error funcional bloqueante
Error tecnico
Sin permisos
Feature deshabilitada
Reintento
Cancelacion
Procesos asincronos/en progreso
```

La seccion de errores debe incluir una matriz:

```markdown
| Codigo HTTP | Codigo Funcional | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
```

Cuando frontend consuma directamente la API, agregar ejemplos TypeScript o equivalentes:

```text
Tipos de request
Tipos de response
Tipo de error funcional
Helper HTTP o ejemplo de consumo
Ejemplo de mapeo response -> estado UI
```

Cuando el response alimente componentes visuales, agregar mapeo de UI:

```text
Formulario
Tabla/listado
Modal
Wizard/pasos
Botones habilitados/deshabilitados
Mensajes inline
Mensajes globales
Permisos visibles/no visibles
```

La seccion de compatibilidad y restricciones debe declarar explicitamente:

```text
Campos que no deben duplicarse
Campos que frontend debe preservar
Campos que backend calcula y frontend no debe enviar
Datos sensibles que no deben persistirse ni loguearse
Compatibilidad con payloads existentes
Cambios breaking o confirmacion de no breaking change
```

#### Reglas De Bloqueo Del Skill

El skill debe bloquear implementaciones de API o cierre end to end cuando:

- No existe `02-Modelo-De-Requerimientos.md`.
- No existe tabla general de cambios en `03-Cambios-Tecnicos.md` para APIs, procesos end to end o cambios multi-repo.
- `03-Cambios-Tecnicos.md` solo lista archivos sin describir funciones, parametros, retornos, ubicacion por repo y alcance.
- No existen diagramas de casos de uso, secuencia, estados y clases.
- Los diagramas no tienen representacion grafica Mermaid o equivalente textual claramente renderizable.
- No existe `05-Contratos-Api.md`.
- No existe `06-Documento-Tecnico-Frontend.md`.
- El documento frontend no incluye ejemplos success y error.
- El documento frontend no incluye objetivo frontend, alcance UI o secuencia de consumo.
- El documento frontend no incluye tabla de flujo cuando hay multiples pasos, multiples endpoints o dependencias entre respuestas y requests posteriores.
- El documento frontend no incluye tabla general de campos con tipo/formato, obligatoriedad, fuente, regla, uso y comportamiento UI.
- El documento frontend no documenta headers, claims/permisos, feature flags o autenticacion requerida.
- No se documentan codigos HTTP y `AppResponses`.
- No se documentan posibles errores funcionales.
- No existe matriz de errores con codigo HTTP, codigo funcional, escenario, mensaje UI sugerido y accion UI.
- No se documentan parametros/campos obligatorios y opcionales.
- No se documentan estados UI para loading, success, datos vacios, validacion, errores, permisos y reintentos cuando apliquen.
- No se documentan valores que frontend debe conservar entre pasos o campos que backend calcula y frontend no debe enviar.
- No se incluyen tipos TypeScript, helper HTTP o ejemplo de consumo cuando frontend consume directamente la API.
- No se documenta el mapeo response -> formulario, tabla, modal, wizard, botones o mensajes cuando el response alimenta componentes visuales.
- No se declaran restricciones de datos sensibles, logging, persistencia local y compatibilidad/no breaking change.
- No se documentan rutas de funciones, services, repositories y DTOs/modelos afectados.

### Patron Base De Manejo De Errores Para APIs

Toda API nueva o actualizada que exponga contrato HTTP debe separar el error tecnico del mensaje visible para UI.

El minimo obligatorio para cualquier API es:

```text
AppResponses<T>
try/catch controlado
Code funcional
UserMessage seguro para UI
requestId en meta o errors[]
Sanitizacion de mensaje tecnico
No exponer ex.Message crudo al frontend
No exponer SQL, rutas, stack traces, tokens, secretos ni connection strings
```

La respuesta publica de error debe mantener:

```text
success = false
message = mensaje tecnico sanitizado o resumen tecnico no sensible
data = null o valor compatible
meta.RequestId o requestId equivalente
errors[] con Code y UserMessage
```

El skill debe bloquear cualquier API nueva o actualizada cuando:

- No devuelve `AppResponses<T>`.
- No incluye `Code` funcional.
- No incluye `UserMessage`.
- No incluye `requestId` o equivalente de trazabilidad.
- Expone `ex.Message` crudo al frontend.
- No exige sanitizacion de SQL, rutas, secretos o stack trace.
- No documenta response success y response error.
- No tiene pruebas de contrato de error.

### Patron Recomendado De Manejo De Errores Para APIs Criticas

Referencia analizada:

```text
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageErrorCatalog.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageErrorResponseFactory.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Observability/StorageStageTimer.cs
```

El patron de `AlmacenamientoDocumental` debe tomarse como referencia adicional para APIs criticas porque separa:

- Validacion de claims.
- Validacion de feature flag.
- Ejecucion del caso de uso.
- Catalogo de errores.
- Construccion uniforme de `AppResponses`.
- Mapeo de codigo funcional a HTTP status.
- Sanitizacion de detalles tecnicos.
- Observabilidad por fase.
- Pruebas de controller y catalogo.

Toda API critica nueva debe definir o reutilizar:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Observabilidad por fase
```

El descriptor de error debe contener:

```text
Code
Type
Phase
TechnicalMessage
UserMessage
ProbableCause
SuggestedAction
HttpStatus
MetaStatus
```

La respuesta publica debe mantener:

```text
success = false
message = mensaje tecnico sanitizado con code y requestId
data = null o valor compatible
meta.Status
meta.RequestId
errors[] con AppError
```

El `AppError` debe contener:

```text
Type
Code
Message
UserMessage
Field
```

#### Sanitizacion Obligatoria

El factory de errores no debe exponer:

```text
rutas fisicas Windows
rutas UNC
rutas Unix
stack traces completos
SQL
passwords
tokens
authorization headers
bearer tokens
cookies
connection strings
contenido documental
```

#### Status HTTP

El controller no debe decidir todos los status manualmente. Debe resolverlos desde el catalogo/factory cuando existan codigos funcionales.

Regla:

```text
Errores de validacion -> 400
Errores de negocio/conflicto -> 409 cuando aplique
Errores de infraestructura -> 500
Errores inesperados -> 500
Feature flag deshabilitado -> status definido por catalogo
```

#### Observabilidad Obligatoria

Para APIs criticas se debe medir por etapa:

```text
api.total
api.claims
api.featureFlag
api.useCase
```

Campos recomendados:

```text
requestId
stage
durationMs
nombreGabinete o modulo equivalente
usuarioId
idAlmacen o identificador funcional equivalente
idExpediente o identificador funcional equivalente
```

#### Tests Obligatorios Del Patron

El skill debe exigir pruebas equivalentes a:

```text
Controller devuelve codigo catalogado cuando falta claim obligatorio.
Controller devuelve codigo catalogado cuando usuario no se resuelve.
Controller devuelve codigo catalogado cuando feature flag esta deshabilitado.
Controller devuelve status 500 cuando el use case retorna error de infraestructura.
Controller devuelve OK cuando el use case retorna success.
Catalogo tiene codigos unicos.
Catalogo tiene descriptores completos.
Factory genera AppResponses seguro.
Factory sanitiza SQL, rutas, secretos y stack trace.
```

#### Reglas De Bloqueo Del Skill

El skill debe bloquear APIs criticas cuando:

- Construyen errores manualmente en varios puntos sin factory.
- Usan strings de error sin catalogo.
- Exponen `ex.Message` crudo al frontend.
- No incluyen `requestId` en `meta`.
- No incluyen `Code` funcional en `errors[]`.
- No tienen `UserMessage`.
- No documentan causa probable y accion sugerida.
- No tienen pruebas de sanitizacion.
- No tienen pruebas de mapeo codigo a HTTP status.
- No registran observabilidad por fase.

## Entradas Esperadas

- Jira/SCRUM ID.
- Ruta del repo coordinador.
- Repos impactados.
- PR, rama o diff.
- Modulo funcional.
- Archivos modificados.
- Contratos publicos afectados o confirmacion de que no cambian.
- Comandos de build/test esperados.
- Restricciones del cambio.

## Salida Esperada

La salida del skill debe organizarse asi:

1. Veredicto arquitectonico: aprobar, aprobar con observaciones, bloquear.
2. Hallazgos por severidad.
3. Riesgos de contrato.
4. Riesgos multi-repo.
5. Pruebas faltantes o insuficientes.
6. Documentacion faltante.
7. Correcciones recomendadas.
8. Evidencia de comandos ejecutados.

## Parametros De Validacion Por Capa

### API / Controller

Estado observado en:

```text
DocuArchi.Api/Controllers/
```

Dominios actuales:

```text
Account
GestionCorrespondencia
GestorDocumental
Radicacion
UI
Workflow
WorkflowInboxGestion
```

La estructura predominante es:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Controller>.cs
```

Ejemplos correctos:

```text
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs
DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs
```

Deuda observada que el skill debe evitar en APIs nuevas:

- Controllers sueltos en la raiz de `Controllers`.
- Helpers o mappers internos dentro de `Controllers` si no son controllers.
- Controllers ubicados fisicamente bajo un dominio pero con ruta HTTP de otro dominio sin justificacion.
- Comentarios de autorizacion/claims deshabilitados.
- Validaciones y errores manuales sin catalogo/factory en APIs criticas.

### Alternativas Para Crear APIs Nuevas

#### Alternativa A - Controller Por Componente

Un controller principal por componente funcional:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Componente>Controller.cs
```

Ejemplo:

```text
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
```

Ventajas:

- Simple.
- Menos archivos.
- Facil de ubicar.
- Encaja con componentes que tienen pocos endpoints.

Riesgos:

- Puede crecer demasiado si el componente acumula muchos flujos.
- Puede mezclar operaciones distintas dentro de un mismo controller.

#### Alternativa B - Controller Por Caso De Uso

Un controller por capacidad o caso de uso:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<CasoDeUso>Controller.cs
```

Ejemplo:

```text
DocuArchi.Api/Controllers/GestorDocumental/Editor/InitialContentEditorController.cs
DocuArchi.Api/Controllers/GestorDocumental/Editor/ResolveEditorDocumentController.cs
```

Ventajas:

- Controllers pequenos.
- Responsabilidad mas clara.
- Menos riesgo de controllers gigantes.

Riesgos:

- Muchos archivos.
- Puede fragmentar demasiado si cada endpoint crea un controller sin criterio.

#### Alternativa C - Controller Por Recurso HTTP

Organizar por recurso expuesto:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Recurso>Controller.cs
```

Ejemplo:

```text
DocuArchi.Api/Controllers/GestorDocumental/Editor/DocumentosEditorController.cs
DocuArchi.Api/Controllers/GestorDocumental/Editor/ImagenesEditorController.cs
DocuArchi.Api/Controllers/GestorDocumental/Editor/PlantillasEditorController.cs
```

Ventajas:

- Muy alineado con REST.
- Facil documentar contratos por recurso.
- Bueno para APIs con varias operaciones sobre una entidad.

Riesgos:

- Requiere disciplina de nombres.
- Puede chocar con nombres historicos ya existentes.

#### Alternativa D - Hibrido Controlado

Usar una regla simple:

```text
Componente pequeno -> controller por componente.
Componente mediano/grande -> controller por caso de uso o recurso.
```

La ruta fisica siempre se mantiene:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Ventajas:

- Respeta lo existente.
- Evita controller gigante.
- Evita fragmentacion innecesaria.
- Permite crecer ordenadamente.

Riesgos:

- El skill debe validar criterio de division.

### Recomendacion Para APIs Nuevas

Adoptar la Alternativa D con ruta obligatoria.

Regla:

```text
Toda API nueva debe ubicarse en DocuArchi.Api/Controllers/<Dominio>/<Componente>/.
```

Seleccion de controller:

```text
1 a 3 endpoints del mismo flujo -> <Componente>Controller.cs
Mas de 3 endpoints o flujos diferentes -> separar por caso de uso o recurso.
```

Ejemplo componente pequeno:

```text
DocuArchi.Api/Controllers/GestorDocumental/PermisosVisorPdf/PermisosVisorPdfController.cs
```

Ejemplo componente grande:

```text
DocuArchi.Api/Controllers/GestorDocumental/Editor/DocumentosEditorController.cs
DocuArchi.Api/Controllers/GestorDocumental/Editor/ImagenesEditorController.cs
DocuArchi.Api/Controllers/GestorDocumental/Editor/PlantillasEditorController.cs
```

### Reglas Obligatorias Para Controller Nuevo

- Debe estar en `DocuArchi.Api`.
- Debe estar bajo `Controllers/<Dominio>/<Componente>/`.
- Debe tener namespace equivalente a la ruta fisica.
- Debe usar `[ApiController]`.
- Debe definir `[Route(...)]` coherente con dominio y componente.
- Debe usar `[Authorize]` salvo endpoint publico justificado.
- No debe acceder a repository directamente.
- No debe contener SQL.
- No debe contener reglas de negocio.
- No debe crear DTOs internos.
- No debe registrar DI.
- No debe dejar comentarios de claims, usuarios hardcodeados o autorizacion deshabilitada.
- No debe dejar helpers/mappers no-controller dentro de `Controllers` salvo excepcion documentada.
- Debe delegar a service/use case.
- Debe devolver `AppResponses<T>`.
- Si es API critica, debe usar patron de catalogo/factory de errores.

El skill debe bloquear:

- Controllers nuevos en la raiz de `Controllers`.
- Controllers en dominio fisico incorrecto.
- Rutas HTTP que no correspondan al dominio/componente sin justificacion.
- Controllers con mas de 3 endpoints de flujos distintos sin separacion.
- Controllers que llamen repositories.
- Controllers con `ex.Message` crudo hacia frontend.
- Controllers con `[Authorize]` comentado sin justificacion.

### Organizacion Swagger / OpenAPI

Estado observado:

Swagger se configura en:

```text
DocuArchi.Api/Program.cs
```

Documentos actuales:

```text
v1 = DocuArchi.Api (Legacy)
radicacion = Radicacion
workflow = Workflow
gestor-documental = GestorDocumental
gestion-correspondencia = GestionCorrespondencia
cross-cutting = CrossCutting
```

La inclusion en cada documento Swagger no depende de la carpeta fisica del controller. Depende de la ruta HTTP calculada desde `api.RelativePath` mediante `ResolveSwaggerDomain(...)`.

Prefijos reconocidos:

```text
api/gestor-documental/ -> gestor-documental
api/gestordocumental/ -> gestor-documental
api/gestion-correspondencia/ -> gestion-correspondencia
api/gestioncorrespondencia/ -> gestion-correspondencia
api/workflow/ -> workflow
api/workflowinboxgestion/ -> workflow
api/radicacion/ -> radicacion
api/tramite/ -> radicacion
api/plantillaradicado/ -> radicacion
api/configuracionplantilla/ -> radicacion
otros -> cross-cutting
```

Regla obligatoria:

```text
La carpeta fisica del controller y la ruta HTTP deben pertenecer al mismo dominio funcional.
```

Ejemplo correcto:

```text
Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
[Route("api/gestor-documental/almacenamiento")]
Swagger doc: gestor-documental
```

Ejemplo riesgoso:

```text
Controllers/Radicacion/Tramite/SolicitaGabineteRadicadoWorkflowController.cs
[Route("api/workflow/ruta-trabajo")]
Swagger doc: workflow
```

Ese caso puede existir por legado, pero una API nueva no debe repetir esa ambiguedad sin justificacion.

#### Tags Swagger

Swagger usa `TagActionsBy(...)`.

Regla actual:

- `GestorDocumental.Editor.Imagenes` para rutas editor con imagenes.
- `GestorDocumental.Editor.Documento` para otras rutas editor.
- Dominio general para `Radicacion`, `Workflow`, `GestorDocumental` y `GestionCorrespondencia`.
- Operaciones transversales con etiquetas específicas para RBAC, almacenamiento, trabajos documentales, cuentas, menús, seguridad, tablas dinámicas, correo, exportación Workflow y utilidades. El [ajuste de agrupación de 2026-12-12](../../ApiOrganizacion/SIN-TICKET-2026-12-12-agrupacion-swagger/README.md) conserva los documentos y las rutas existentes; `CrossCutting` queda como reserva para rutas sin clasificación específica.

Regla para APIs nuevas:

- Si el endpoint pertenece a un componente grande, debe tener tag especifico por componente o recurso.
- No debe caer en `CrossCutting` por accidente.
- Si se crea nuevo dominio HTTP, debe actualizarse `ResolveSwaggerDomain(...)`, `SwaggerDoc(...)` y `SwaggerUI(...)`.
- Si se crea nuevo subcomponente grande dentro de un dominio existente, debe evaluarse agregar tag especifico en `TagActionsBy(...)`.

#### Contratos Swagger Obligatorios

Toda API nueva debe documentar correctamente:

```text
Metodo HTTP
Ruta
Parametros route/query/body
Request body
Response success
Response error
Content-Type
Autenticacion Bearer si aplica
Codigos HTTP esperados
AppResponses<T>
```

Si el endpoint usa `application/octet-stream`, multipart, archivo, stream o headers especiales, debe agregar o reutilizar `OperationFilter`.

Referencia existente:

```text
DocuArchi.Api/Infrastructure/Swagger/UploadTemporalChunkOperationFilter.cs
```

#### Reglas De Bloqueo Swagger

El skill debe bloquear APIs nuevas cuando:

- La ruta HTTP cae en `cross-cutting` sin ser transversal.
- La carpeta fisica del controller y el dominio Swagger no coinciden.
- Se crea un dominio nuevo sin registrarlo en `SwaggerDoc`, `DocInclusionPredicate` y `SwaggerUI`.
- Se crea endpoint con archivo/stream/header especial sin `OperationFilter` o documentacion equivalente.
- No se documentan response success y response error.
- No se documentan codigos HTTP.
- No se documenta `AppResponses<T>`.
- Se usa ruta legacy/camelCase nueva cuando existe convencion kebab-case por dominio.

### DTOs

Pendiente de revisar con el usuario.

### Models

Pendiente de revisar con el usuario.

### Services / Use Cases

Pendiente de revisar con el usuario.

### Mapping

Pendiente de revisar con el usuario.

### Repositories

Regla obligatoria:

```text
Todo repositorio nuevo debe usar DapperCrudEngine + QueryOptions.
```

El agente no debe crear repositorios con SQL improvisado, conexiones manuales o patrones paralelos si el caso puede resolverse mediante `DapperCrudEngine + QueryOptions`.

El repositorio debe:

- Vivir en `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`.
- Exponer interfaz e implementacion en la ruta canonica del componente.
- Usar `DapperCrudEngine` como mecanismo estandar de acceso.
- Usar `QueryOptions` para parametrizacion, filtros, paginacion, ordenamiento o configuracion de consulta cuando aplique.
- Mantener SQL parametrizado.
- No contener reglas de negocio.
- No construir respuestas HTTP.
- No devolver `AppResponses` si el patron del componente espera modelos internos o resultados de persistencia.
- No depender de Controllers ni de Services concretos.
- No introducir Entity Framework.

Excepcion permitida solo si:

- `DapperCrudEngine + QueryOptions` no soporta tecnicamente el caso.
- La razon queda documentada en `Cambios-Tecnicos`.
- Se documenta el riesgo.
- Se agregan pruebas especificas.
- El usuario o arquitecto aprueba explicitamente la excepcion.

El skill debe bloquear:

- Repositorios nuevos que no usen `DapperCrudEngine + QueryOptions`.
- SQL concatenado con valores de entrada.
- Uso directo de conexiones sin justificacion.
- Repositorios con logica de negocio.
- Repositorios que devuelven DTOs publicos si rompe la separacion del modulo.
- Repositorios que crean contratos HTTP o `AppResponses` sin ser convencion existente del componente.

### Dependency Injection

Pendiente de revisar con el usuario.

### Multi-Repo

Pendiente de revisar con el usuario.

### Contratos

Pendiente de revisar con el usuario.

### Pruebas

Regla general:

```text
Todo cambio debe tener pruebas proporcionales al riesgo funcional.
```

Para cambios pequenos o estructurales:

- Build.
- Tests unitarios/focales.
- Tests de mapping si toca DTO/Model.
- Tests de DI si toca composicion.
- Tests de contrato si toca API/JSON.

Para cambios sobre modulos que pueden modificar el funcionamiento de una funcion grande, flujo critico o proceso end to end, debe ejecutarse prueba E2E.

Ruta oficial del agente E2E:

```text
Tools/e2e-agent/
```

El agente no debe inventar otra ubicacion para E2E.

Casos donde E2E es obligatorio:

- Implementacion grande.
- API nueva con impacto frontend.
- Modificacion de API existente con impacto funcional.
- Cambio en flujo de almacenamiento documental.
- Cambio en eliminacion documental.
- Cambio en workflow.
- Cambio en radicacion.
- Cambio en seguridad, claims o permisos.
- Cambio en contratos usados por frontend.
- Cambio en transacciones, compensaciones o persistencia critica.
- Cambio que pueda alterar estados, rutas, anexos, expedientes, inventario o gabinete.

El documento `07-Pruebas.md` debe incluir:

```text
Comando ejecutado
Ruta del agente E2E
Escenario probado
Datos de prueba
Resultado esperado
Resultado obtenido
Evidencia
Pruebas no ejecutadas y motivo
Cobertura alternativa si E2E no se pudo ejecutar
```

El skill debe bloquear:

- Implementaciones grandes sin prueba E2E o justificacion formal.
- Cambios en funciones grandes sin evaluar necesidad de E2E.
- E2E creado fuera de `Tools/e2e-agent/`.
- Documentacion de pruebas que no indique comando, escenario y resultado.
- Omision de E2E sin motivo tecnico concreto.

### Observabilidad

Pendiente de revisar con el usuario.

### Documentacion

Pendiente de revisar con el usuario.

## Checks Candidatos

```powershell
dotnet build DocuArchiCore.sln
dotnet test
rg "MiApp.DTOs" MiApp.Models -g "*.cs"
rg "AddScoped|AddTransient|AddSingleton" DocuArchi.Api/Program.cs
rg "SELECT|INSERT|UPDATE|DELETE" MiApp.Services -g "*.cs"
rg "Controller" MiApp.Repository -g "*.cs"
openspec validate <change> --strict
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot <root> -SyncMode none
```

## Decisiones Abiertas

- Si el skill debe solo revisar o tambien corregir bajo autorizacion.
- Si el skill debe ejecutar comandos pesados como reconstruct por defecto o solo cuando aplique.
- Si debe tener scripts deterministas para validar reglas de arquitectura.
- Si debe ser skill local del repo o skill personal global.
- Si debe integrarse con GitHub PR review, OpenSpec y Jira.

## Historial De Revision

- 2026-06-15: Se crea documento persistente de exploracion para no perder decisiones durante el diseno del skill.

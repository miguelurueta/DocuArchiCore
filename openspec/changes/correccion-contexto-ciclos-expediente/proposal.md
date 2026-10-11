## Why

`GET /api/gestion-expedientes/create-model` y `GET /api/gestion-expedientes/{idExpediente}/edit-model` reutilizan `CicloArchivoDto`, pero actualmente sólo asignan `idCiclo` y `nombreCiclo`; por ello publican `idInstrumento: 0`, `idTipoInstrumento: 0` y `tipoInstrumento: ""`, aunque esos campos forman parte del contrato tipado. El frontend rechaza correctamente esas respuestas HTTP 200 porque los identificadores sin contexto no permiten relacionar de forma segura un ciclo con el instrumento seleccionado.

## What Changes

- Contextualizar cada ciclo incluido en `create-model` y `edit-model` con un instrumento visible y autorizado.
- Resolver `idTipoInstrumento` desde `ra_registro_instrumento_archivistico` y consultar ciclos mediante la regla legacy `ra_de_tipos_ciclos_archivo.estado_ciclo_archivo = idTipoInstrumento`.
- Devolver `idInstrumento`, `idTipoInstrumento` e `tipoInstrumento` con valores reales; ningún ciclo exitoso podrá contener identificadores cero o negativos ni un tipo vacío.
- Establecer `(idInstrumento, idCiclo)` como identidad contextual del elemento, ya que un mismo ciclo configurado por tipo puede aplicar a varios instrumentos.
- Conservar la ruta y envoltura `AppResponses<T>` actuales; no hay DDL ni cambios en el repositorio legado.
- Corregir documentación y pruebas que hoy aceptan o describen los valores predeterminados `0`, `0` y `""`.
- No reproducir dos defectos legacy: confundir `idTipoInstrumento` con `idCiclo` durante la precarga y resolver el ciclo únicamente por nombre sin considerar su contexto.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `jira-scrum-400`: el modelo de creación debe entregar ciclos contextualizados, autorizados y contractualmente válidos.
- `jira-scrum-402`: el modelo de edición debe entregar ciclos contextualizados y preservar el ciclo persistido del expediente sin confundirlo con el tipo de instrumento.

## Impact

- API afectada: `GET /api/gestion-expedientes/create-model` y `GET /api/gestion-expedientes/{idExpediente:int}/edit-model`.
- Repositorios afectados:
  - `DocuArchiCore`: coordinación OpenSpec, documentación y pruebas de contrato/integración.
  - `MiApp.Services`: composición de ciclos por instrumento para los modelos de creación y edición.
  - `MiApp.Repository`: exposición correcta del discriminador de tipo almacenado en `estado_ciclo_archivo`, si la composición lo requiere.
  - `MiApp.DTOs`: sólo si se necesita reforzar semántica/documentación del contrato existente; no se agregan campos nuevos.
  - `DocuArchi.Api`: verificación del contrato HTTP; no se requieren rutas nuevas.
- Fuentes de datos existentes: `ra_registro_instrumento_archivistico`, `ra_de_tipos_ciclos_archivo` y `expediente_archivo`.
- Sin cambios de esquema, migraciones, dependencias externas ni modificaciones en `D:\imagenesda\DocuachiNet\DocuArchiNet`.
- Gobierno aplicable: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.

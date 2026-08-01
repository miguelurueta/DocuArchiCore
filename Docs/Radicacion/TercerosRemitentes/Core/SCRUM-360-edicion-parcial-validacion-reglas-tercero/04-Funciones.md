# Funciones

## TercerosPlantillaValidacionService.ActualizarAsync

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Responsabilidad esperada:

- Cargar el registro actual.
- Construir valores efectivos.
- Detectar campos realmente modificados.
- Enviar contexto de edicion al motor de reglas.
- Persistir solo si validaciones aplicables pasan.

Parametros relevantes:

- request de edicion
- id de registro actual
- idScript/plantilla
- usuario/requestId

Retorno:

- `AppResponses<TerceroOperacionResponseDto>` o resultado interno compatible con el contrato existente.

Errores:

- Campo invalido
- Registro inexistente
- Duplicidad fuerte
- Homonimia requiere revision
- Confirmacion de homonimia invalida
- Error tecnico sanitizado

Dependencias:

- metadata de plantilla/campos
- repository de terceros dinamicos
- `ITercerosDuplicidadValidacionService`
- servicio de permisos

Observabilidad:

- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- conteo de campos modificados
- `metaStatus`

Pruebas:

- edicion solo correo
- payload completo con campos no modificados
- edicion de nombre homonimo
- edicion de identificacion duplicada

## Detector De Campos Modificados

Responsabilidad esperada:

- Comparar valores actuales vs valores efectivos.
- Aplicar normalizacion compatible por tipo cuando corresponda.
- No marcar campo como modificado si solo cambia representacion equivalente.

Salida:

- conjunto de ids/nombres de campos modificados.

Dependencias:

- valores actuales
- valores efectivos
- metadata de campos y normalizadores aplicables

Observabilidad:

- cantidad de campos modificados
- fase `detectar_campos_modificados`
- duracion de comparacion

Pruebas:

- campo enviado con mismo valor no se marca como modificado
- campo omitido en payload parcial no se marca como modificado
- valor realmente distinto se marca como modificado

## TercerosDuplicidadValidacionService

Responsabilidad esperada:

- Recibir contexto de edicion.
- Omitir reglas sin campos participantes modificados.
- Evaluar reglas aplicables con valores efectivos completos.
- Excluir el id del registro actual.

Dependencias:

- reglas activas de duplicidad/homonimia
- repository de candidatos
- normalizadores/comparadores existentes

Observabilidad:

- reglas evaluadas
- reglas omitidas
- codigo de regla
- fase `filtrar_reglas_edicion`

Pruebas:

- regla sin campo modificado se omite
- regla con campo participante modificado se evalua
- regla compuesta usa valores efectivos

## Repository De Lectura Actual

Si se requiere:

- Cargar valores actuales desde tabla dinamica validada por metadata.
- Usar `DapperCrudEngine` y `QueryOptions`.
- Parametrizar valores.
- No devolver DTO HTTP.

Dependencias:

- metadata validada
- conexion configurada
- `DapperCrudEngine`
- `QueryOptions`

Observabilidad:

- fase `cargar_registro_actual`
- duracion de consulta
- errorCode sanitizado si falla

Pruebas:

- consulta por idRegistro existente
- tabla/campo invalido bloqueado por metadata
- valores parametrizados

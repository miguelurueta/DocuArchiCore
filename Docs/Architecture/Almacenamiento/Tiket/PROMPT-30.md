# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - Paridad legacy NUMPAG_CARP en eliminacion StorageEngine

## ROL ESPERADO

Actua como arquitecto backend senior especializado en migracion legacy VB.NET/VB6 a .NET moderno, integridad transaccional, StorageEngine documental, Dapper/QueryOptions y pruebas de regresion.

Debes corregir solo el comportamiento de eliminacion documental que hoy bloquea por `NUMPAG_CARP`, manteniendo paridad con legacy y sin alterar el flujo de almacenamiento.

## CONTEXTO

Existe un bug funcional en eliminacion de documentos del StorageEngine nuevo.

El sistema moderno esta restando `disco_detalle.NUMPAG_CARP` durante eliminacion y bloquea con `DELETE_DB_INCONSISTENT_STATE` cuando ese valor queda negativo.

Ese comportamiento no es compatible con legacy.

En legacy, `NUMPAG_CARP` controla la carpeta fisica activa durante almacenamiento, pero no participa como contador bloqueante durante eliminacion.

## COMPORTAMIENTO LEGACY

Legacy hace lo siguiente durante eliminacion:

1. Lee `NUMERO_IMAGENES` desde `disco_detalle`.
2. Si `NUMERO_IMAGENES > paginasDocumento`, resta paginas.
3. Elimina del gabinete.
4. Actualiza solo `disco_detalle.NUMERO_IMAGENES`.
5. No actualiza `disco_detalle.NUMPAG_CARP`.
6. No bloquea eliminacion por `NUMPAG_CARP`.

Codigo legacy relevante:

```vb
select NUMERO_IMAGENES
from disco_detalle
where disco = ...
  and gabinete = ...
for update

If IncreNumPage > Val(Matri_Dat_Sistema(2)) Then
    IncreNumPage = IncreNumPage - Val(Matri_Dat_Sistema(2))
End If

Update disco_detalle
set NUMERO_IMAGENES = IncreNumPage
where disco = ...
  and gabinete = ...
```

## NUMPAG_CARP EN LEGACY

Archivo legacy de referencia:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\workflow\ClassAlmacenamiento.vb
```

Uso observado:

```vb
Valor_Suma_Imagen = Numero_Pag + Numero_Pagina_Carp

If Valor_Suma_Imagen > 230 Then
    numcarpvar = numcarpvar + 1
    Numero_Pagina_Carp = Numero_Pag
Else
    Numero_Pagina_Carp = Valor_Suma_Imagen
End If
```

Conclusion arquitectonica:

- `NUMPAG_CARP` representa paginas acumuladas en la carpeta fisica activa.
- Se usa para decidir avance de carpeta durante almacenamiento.
- No debe usarse para bloquear eliminacion.
- No debe decrementarse durante eliminacion.

## OBJETIVO

Corregir el StorageEngine nuevo para que la eliminacion sea compatible con legacy:

- En eliminacion, no restar `disco_detalle.NUMPAG_CARP`.
- En eliminacion, no actualizar `disco_detalle.NUMPAG_CARP`.
- En eliminacion, no bloquear con `DELETE_DB_INCONSISTENT_STATE` por `NUMPAG_CARP` negativo.
- Mantener la resta legacy-compatible de `disco_detalle.NUMERO_IMAGENES`.
- Aplicar esta regla para todas las funciones de eliminacion que usen el coordinador transaccional, no solo anexos de respuesta.
- No cambiar almacenamiento: `NUMPAG_CARP` debe seguir usandose en almacenamiento para calcular carpeta activa.

## RESTRICCIONES CRITICAS

Estas restricciones son obligatorias:

1. No modificar el comportamiento de almacenamiento.
2. No modificar el incremento de `NUMPAG_CARP` usado para calcular carpeta activa.
3. No cambiar contratos publicos de API salvo que una prueba demuestre que es estrictamente necesario.
4. No introducir SQL manual si ya existe una ruta con `DapperCrudEngine` y `QueryOptions`.
5. No eliminar `UpdateDiskFolderPagesAsync` si otros flujos lo usan.
6. No ocultar el problema con `try/catch` silencioso.
7. No devolver success si falla la eliminacion real del gabinete.
8. No convertir el warning de `NUMPAG_CARP` en bloqueo funcional.
9. No cambiar codigos de error existentes salvo para eliminar el falso bloqueo por `NUMPAG_CARP`.
10. No ampliar alcance hacia las deudas legacy listadas en este prompt.
11. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni datos binarios de archivos en logs.
12. No exponer trazas tecnicas al usuario final.

## API / CONTROLLER

Este ticket no requiere crear un endpoint nuevo.

Si durante la implementacion se toca algun controller existente, debe cumplir obligatoriamente:

- Toda API o controller nuevo debe ubicarse en la ruta fisica canonica `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- Ruta fisica canonica bajo el proyecto API correspondiente, por ejemplo:

```text
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/
```

- Usar `[ApiController]`.
- Usar `[Authorize]`.
- Retornar `AppResponses<T>`.
- No ejecutar SQL.
- No acceder directamente a repositorios.
- Delegar a service/use case.
- Mantener Swagger/OpenAPI actualizado.

Si no se toca controller, dejar constancia en la documentacion tecnica:

```text
No hubo cambios de controller/API; el ajuste fue interno de StorageEngine delete.
```

## PATRON DE ERRORES API

Si el cambio toca capa API o respuestas expuestas, debe respetar el patron existente:

- `ErrorCatalog`
- `ErrorDescriptor`
- `ErrorResponseFactory`
- Sanitizacion de errores
- `UserMessage` en errores o metadata funcional

Para este bug, el resultado esperado es que `DELETE_DB_INCONSISTENT_STATE` no se emita por `NUMPAG_CARP`; no crear un codigo nuevo si no es estrictamente necesario.

## REGLA OBLIGATORIA PARA NUMERO_IMAGENES

La regla debe replicar legacy:

```csharp
var nuevoNumeroImagenes = lockedDisk.NumeroImagenes;
if (lockedDisk.NumeroImagenes > paginasLiberadas)
{
    nuevoNumeroImagenes = lockedDisk.NumeroImagenes - paginasLiberadas;
}
```

No usar resta incondicional:

```csharp
// Incorrecto para paridad legacy
var nuevoNumeroImagenes = lockedDisk.NumeroImagenes - paginasLiberadas;
```

Si `lockedDisk.NumeroImagenes <= paginasLiberadas`, la eliminacion no debe fallar solo por ese contador. Debe conservar el valor actual y registrar warning operativo.

## REGLA OBLIGATORIA PARA NUMPAG_CARP

Eliminar o desactivar la logica equivalente a:

```csharp
var nuevoNumPagCarp = lockedDisk.NumPagCarp - paginasLiberadas;

if (nuevoNumPagCarp < 0)
{
    return StorageDeleteTransactionResult.Fail(
        "DELETE_DB_INCONSISTENT_STATE",
        "NUMPAG_CARP no puede quedar negativo");
}
```

Durante delete:

- No calcular `nuevoNumPagCarp`.
- No validar negativo.
- No llamar `UpdateDiskFolderPagesAsync`.
- No esperar filas afectadas para `NUMPAG_CARP`.
- Registrar `LogWarning` si `lockedDisk.NumPagCarp <= 0` o si `lockedDisk.NumPagCarp < paginasLiberadas`, pero continuar la eliminacion.

## ARCHIVOS MODERNOS A REVISAR

Servicio:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Transaction\StorageDeleteTransactionCoordinator.cs
```

Repositorio:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\EliminarDocumento\IStorageDeleteWriteRepository.cs
```

El repositorio debe conservar el patron existente con `DapperCrudEngine`, `QueryOptions`, transaccion explicita y validacion de conexion. Si se requiere ajustar una consulta o mutacion, debe hacerse con el motor estructurado ya usado por el repositorio, no con SQL ad hoc.

Tests:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\StorageDeleteTransactionCoordinatorTests.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\StorageDeleteWriteRepositoryTests.cs
```

## CAMBIOS ESPERADOS

1. En `StorageDeleteTransactionCoordinator`, eliminar la resta de `NUMPAG_CARP` durante delete.

2. En `StorageDeleteTransactionCoordinator`, no llamar `UpdateDiskFolderPagesAsync` durante delete.

3. En `StorageDeleteTransactionCoordinator`, ajustar el reporte de mutacion:

   - `RowsAffected["update_disk_folder_pages"]` debe ser `0`, o no debe incluirse si el patron local lo permite.
   - No reportar filas afectadas de una actualizacion que no se ejecuto.

4. En `StorageDeleteTransactionCoordinator`, aplicar regla legacy de `NUMERO_IMAGENES`:

   - Si `NumeroImagenes > paginasLiberadas`, restar.
   - Si `NumeroImagenes <= paginasLiberadas`, conservar valor y registrar warning.

5. En `IStorageDeleteWriteRepository` / `StorageDeleteWriteRepository`:

   - No borrar `UpdateDiskFolderPagesAsync` si otros flujos o pruebas lo usan.
   - El metodo puede permanecer disponible, pero no debe ser invocado por eliminacion.

6. Ajustar pruebas existentes que esperaban update de `NUMPAG_CARP` en delete.

7. Agregar pruebas nuevas para el caso real del 409.

## PRUEBA OBLIGATORIA DEL BUG ACTUAL

Agregar una prueba unitaria en:

```text
tests\TramiteDiasVencimiento.Tests\StorageDeleteTransactionCoordinatorTests.cs
```

Escenario:

Dado:

```text
NumeroImagenes = 32361
NumPagCarp = 0
Paginas = 861
```

Cuando:

```text
Se elimina el documento
```

Entonces:

```text
result.Success == true
result.Code == DELETE_DB_OK
NUMERO_IMAGENES queda 31500
NUMPAG_CARP no se actualiza
No retorna DELETE_DB_INCONSISTENT_STATE
```

Verificaciones obligatorias:

```csharp
writeRepo.Verify(x => x.UpdateDiskUsageAsync(
    "GAB1",
    2,
    31500,
    conn.Object,
    tx.Object),
    Times.Once);

writeRepo.Verify(x => x.UpdateDiskFolderPagesAsync(
    It.IsAny<string>(),
    It.IsAny<int>(),
    It.IsAny<int>(),
    It.IsAny<IDbConnection>(),
    It.IsAny<IDbTransaction>()),
    Times.Never);
```

## PRUEBA OBLIGATORIA DE PARIDAD NUMERO_IMAGENES

Agregar prueba para la regla legacy:

Dado:

```text
NumeroImagenes = 3
Paginas = 8
```

Cuando:

```text
Se elimina el documento
```

Entonces:

```text
result.Success == true
NUMERO_IMAGENES queda 3
No retorna DELETE_DB_INCONSISTENT_STATE por NUMERO_IMAGENES
Se registra warning operativo
```

Esta prueba reemplaza cualquier expectativa moderna que asuma que `NUMERO_IMAGENES` debe fallar cuando quedaria negativo por resta incondicional.

## PRUEBAS A AJUSTAR

Revisar y actualizar mocks existentes que actualmente hacen:

```csharp
writeRepo.Setup(x => x.UpdateDiskFolderPagesAsync(...)).ReturnsAsync(1);
```

En pruebas de eliminacion exitosa, esa configuracion ya no debe ser necesaria.

Agregar verificacion:

```csharp
writeRepo.Verify(x => x.UpdateDiskFolderPagesAsync(
    It.IsAny<string>(),
    It.IsAny<int>(),
    It.IsAny<int>(),
    It.IsAny<IDbConnection>(),
    It.IsAny<IDbTransaction>()),
    Times.Never);
```

Mantener pruebas del repositorio `UpdateDiskFolderPagesAsync_ShouldUpdateNumPagCarp` si validan el metodo aislado, porque el metodo puede seguir existiendo para otros usos. Lo que cambia es que delete no debe invocarlo.

## OBSERVABILIDAD OBLIGATORIA

Agregar warning estructurado cuando `NUMPAG_CARP` no alcanza para las paginas liberadas, sin bloquear:

```text
Delete legacy parity warning: NUMPAG_CARP is not decremented during delete
```

Campos minimos:

- `RequestId`
- `UsuarioId`
- `IdAlmacen`
- `NombreGabinete`
- `Disco`
- `NumPagCarp`
- `PaginasLiberadas`
- `NumeroImagenes`
- `DurationMs`
- `ErrorCode` cuando aplique
- `MetaStatus` cuando aplique

Agregar warning estructurado cuando `NUMERO_IMAGENES <= paginasLiberadas` y por paridad legacy no se resta.

Los logs no deben incluir:

- Tokens
- Passwords
- Connection strings
- Contenido documental
- SQL sensible
- Payloads completos con datos personales
- Bytes/base64 de archivos

## DOCUMENTACION DE FUNCIONES OBLIGATORIA

Si se agrega o modifica una funcion auxiliar, debe documentarse de forma concreta:

- Funciones, parametros, retorno y errores.
- Funciones.
- Parametros.
- Retorno.
- Errores.
- Proposito.
- Razon de paridad legacy cuando aplique.

No llenar el codigo con comentarios obvios. La documentacion debe estar donde ayude a entender la decision de paridad:

- Por que `NUMPAG_CARP` no se decrementa en delete.
- Por que `NUMERO_IMAGENES` solo se resta cuando `NumeroImagenes > paginasLiberadas`.
- Por que el warning no bloquea la transaccion.

## DOCUMENTACION TECNICA

Actualizar o crear documentacion tecnica obligatoria del cambio en esta ruta:

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

```text
Docs/GestorDocumental/EliminarDocumento/Core/SCRUM-000-paridad-legacy-numpag-carp-delete/
```

Archivos minimos esperados:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
```

Contenido minimo:

### 01-Resumen.md

- Descripcion del bug 409.
- Diferencia entre comportamiento moderno actual y legacy.
- Decision arquitectonica: `NUMPAG_CARP` no bloquea delete.
- Alcance y fuera de alcance.

### 02-Cambios-Tecnicos.md

- Archivos modificados.
- Flujo antes/despues.
- Regla final de `NUMERO_IMAGENES`.
- Regla final de `NUMPAG_CARP`.
- Impacto en `RowsAffected`.
- Riesgos controlados.

### 05-Pruebas.md

- Pruebas unitarias agregadas.
- Pruebas ajustadas.
- Comandos ejecutados.
- Resultado de build.
- Evidencia de que almacenamiento no fue modificado funcionalmente.

### 05-Contratos-Api.md

- Indicar si hubo o no cambios de API.
- Si no hubo cambios, declarar que el contrato HTTP permanece igual.
- Si hubo cambios, documentar endpoint, request, response, errores, `AppResponses<T>` y Swagger/OpenAPI.

### 06-Documento-Tecnico-Frontend.md

- Indicar si el frontend debe cambiar.
- Para este bug, lo esperado es que no cambie el request del front.
- Documentar que la correccion es backend y no exige nuevo payload.

## DIAGRAMAS OBLIGATORIOS

Crear o actualizar diagramas en:

```text
Docs/GestorDocumental/EliminarDocumento/Core/SCRUM-000-paridad-legacy-numpag-carp-delete/Diagramas/
```

Archivos esperados:

```text
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Contenido minimo:

- Cada diagrama debe tener Mermaid o representacion renderizable.
- Caso de uso de eliminacion exitosa con `NUMPAG_CARP = 0`.
- Secuencia controller/service/coordinator/repository si aplica.
- Estados de resultado: success, concurrency conflict, inconsistent state real.
- Clases principales tocadas o verificadas.

Ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.

Flujo obligatorio para este FIX/actualizacion:

1. Buscar documentacion existente de `EliminarDocumento`, `StorageDeleteTransactionCoordinator`, `StorageDeleteWriteRepository`, `NUMPAG_CARP` y `NUMERO_IMAGENES`.
2. Actualizar la documentacion tecnica existente afectada si describe el flujo de eliminacion.
3. Crear o actualizar la carpeta `Docs/GestorDocumental/EliminarDocumento/Core/SCRUM-000-paridad-legacy-numpag-carp-delete/`.
4. Enlazar la carpeta nueva con la documentacion existente actualizada.
5. Si no se encuentra documentacion existente, solicitar al usuario la ruta correcta antes de duplicar arquitectura.

Si ya existe documentacion tecnica previa de eliminacion StorageEngine, debe ubicarse, actualizarse y referenciarse. Si no se encuentra, crear la ruta anterior solo despues de registrar la busqueda y la solicitud de ruta.

## FUERA DE ALCANCE

No cambiar el flujo de almacenamiento.

No cambiar la logica que incrementa `NUMPAG_CARP` durante almacenamiento.

No cambiar `StorageIdentityAllocator`, `StorageTransactionCoordinator` ni politicas de carpeta activa salvo que una prueba demuestre acoplamiento directo con delete.

No implementar en este ticket las siguientes deudas, solo dejarlas documentadas si el tiempo alcanza:

- Legacy elimina del gabinete con:

```sql
Delete From {Gabinete}
where id = Id_Documento
   or dbt = Id_Documento
```

  El nuevo parece borrar solo por `ID`.

- Legacy para anexos de respuesta elimina `ra_anexos_respuesta` por `id_anexo_respuesta`, no por `id_imagen_gabinete + nombre_gabinete`.

- Legacy tiene modulos de eliminacion que el catalogo nuevo no reconoce:

```text
GESTIONCORRESPONDENCIA
DOCUMENTOCOMPARTIDO
PRODUCCIONDOCUMENTAL
ENLACERADICADO
CONSULTARADICADO
```

- Legacy recalcula filas posteriores de `ra_cert_indice_expediente` cuando elimina un indice intermedio.

## CRITERIOS DE ACEPTACION

El cambio se acepta solo si:

1. La eliminacion con `NUMPAG_CARP = 0` y `Paginas = 861` no falla.
2. La eliminacion no ejecuta update de `disco_detalle.NUMPAG_CARP`.
3. `disco_detalle.NUMERO_IMAGENES` se actualiza con regla legacy.
4. No aparece `DELETE_DB_INCONSISTENT_STATE` por `NUMPAG_CARP`.
5. No se rompe almacenamiento.
6. Las pruebas focales de delete pasan.
7. Las pruebas de almacenamiento relacionadas con incremento de `NUMPAG_CARP` siguen pasando.

## COMANDOS DE VALIDACION ESPERADOS

Ejecutar build segun impacto:

```powershell
dotnet build
```

Ejecutar pruebas focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteTransactionCoordinatorTests|StorageDeleteWriteRepositoryTests" -nologo
```

Ejecutar regresion de almacenamiento si el cambio toca clases compartidas:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Delete" -nologo
```

## ENTREGABLE FINAL

El agente debe entregar:

- Resumen de archivos modificados.
- Explicacion puntual de por que `NUMPAG_CARP` ya no bloquea delete.
- Evidencia de pruebas ejecutadas.
- Confirmacion de que almacenamiento no fue modificado.
- Deudas legacy documentadas, si aplica.

## INSTRUCCION FINAL

Prioridad absoluta:

Corregir primero `NUMPAG_CARP` en eliminacion, porque es el bug que causa el 409 actual.

No ampliar alcance hacia almacenamiento ni hacia las otras deudas legacy salvo para documentarlas.

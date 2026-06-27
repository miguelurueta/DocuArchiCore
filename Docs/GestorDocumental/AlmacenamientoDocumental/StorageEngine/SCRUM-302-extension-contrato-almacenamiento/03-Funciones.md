# Funciones

## `AlmacenarDocumentoUseCase.ExecuteAsync`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`

Responsabilidad: ejecutar el flujo de almacenamiento y devolver `AppResponses<AlmacenarDocumentoResponse?>`.

Cambio: reemplaza el armado plano de `AlmacenarDocumentoResponse` por `BuildResponse(result)` y agrega `meta.ResponseVersion = "1.1"`.

Parametros relevantes: `AlmacenarDocumentoRequest request`, `defaultDbAlias`, `usuario`, `usuarioId`, `ipTrans`.

Retorno: `AppResponses<AlmacenarDocumentoResponse?>` con `data.Documento`, bloques opcionales y `meta`.

## `AlmacenarDocumentoUseCase.BuildResponse`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`

Responsabilidad: mapear `AlmacenarDocumentoResult` al contrato 1.1.

Retorno: `AlmacenarDocumentoResponse`.

## `DocumentStorageOrchestrator.ExecuteAsync`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs`

Cambio: agrega al `AlmacenarDocumentoResult` la evidencia ya disponible: reporte anexo, provider de indice, `SourceTrace`, log workflow e identificadores workflow.

## `StorageAnexoRespuestaMutationReportBuilder.Build`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaMutationReportBuilder.cs`

Cambio: recibe `idAnexoRespuesta` para reportarlo en la salida cuando el insert ya lo devolvio.

## `StorageTransactionCoordinator.TryInsertAnexoRespuestaAsync`

Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`

Cambio: pasa `existing.IdAnexoRespuesta` en duplicado y `idAnexoRespuesta` en insert exitoso al builder. No altera la persistencia.

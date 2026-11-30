# Secuencia — GET /api/document-processing/storage/search

Autorizar y comprobar versión antes de total/página. %, _ y ! se escapan literalmente. Rechazar presupuesto completo sin total parcial. total cuenta fragmentos, no documentos; diagnostics puede coexistir con total0.

[Guía individual](../../11-GET-Busqueda-Texto.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingTextQueryService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_P2 as StorageProcessingReadAuthorizationRepository [code]
  participant code_P3 as StorageProcessingTextQueryRepository [code]
  participant code_P4 as StorageProcessingTextVersionService [code]
  participant external_Fisico as Intenciones y verificador fisico previos [external]
  participant code_P5 as StorageProcessingResultService [code]
  external_Cliente->>code_Api: BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>
  code_Api->>code_Servicio: BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>
  code_Servicio->>code_Servicio: ResolverContextoAsync(cabinet: string, documentId: long?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura>
  code_Servicio->>code_P2: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
  code_P2->>external_DB: Metadatos activos y CONSULTA_IMAGEN con precedencia grupo o usuario [external]
  external_DB-->>code_P2: Resultado de persistencia o causa interna preservada [external]
  code_Servicio->>code_P3: ConsultarCandidatosAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate>>
  code_P3->>external_DB: Ultima intencion por documento dentro del scope y gabinete [external]
  external_DB-->>code_P3: Resultado de persistencia o causa interna preservada [external]
  loop Cada candidato dentro del presupuesto y con permiso
    code_Servicio->>code_P2: PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    code_Servicio->>code_Servicio: LeerDocumentoAsync(context: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.ContextoLectura, candidate: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryCandidate, fileId: long?, literal: string?, budget: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.PresupuestoLectura, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextQueryService.LecturaDocumento>
    code_Servicio->>code_P4: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    code_P4->>external_Fisico: LatestAsync DocumentExistsAsync y VerifySetAsync puro [external]
    code_Servicio->>code_P5: InspectFileAsync(claim: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim, file: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingManifestFile, publishLinks: bool = true, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult>
    Note over code_P5: publishLinks=false mantiene lectura de jobs y artefactos sin reconciliar enlaces
    code_Servicio->>code_P3: ContarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<long>
    code_Servicio->>code_P3: ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
    code_P3->>external_DB: Joins de identidad job archivo y artefacto y LIKE literal si search [external]
  end
  loop Cada lectura apta para entrega
    code_Servicio->>code_P2: PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    code_Servicio->>code_P4: VerificarVersionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intent: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
    loop Cada chunk coincidente
      code_Servicio->>code_Servicio: CrearExtracto(text: string, literal: string): string
    end
  end
  code_Servicio->>code_P2: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
  Note over code_Servicio: Solo ahora total exacto y pagina con diagnosticos autorizados
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 200 coincidencias autorizadas y total de fragmentos con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-11 histórico, sin nueva ejecución por diagramar.

# Documentos: ACL, identidad y revalidación

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_StorageProcessingReadAuthorizationRepository as StorageProcessingReadAuthorizationRepository [code]
participant code_StorageProcessingIdentityResolver as StorageProcessingIdentityResolver [code]
participant code_StorageProcessingCanonicalIdentity as StorageProcessingCanonicalIdentity [code]
participant code_ContextoDocumentalRadicadoService as ContextoDocumentalRadicadoService [code]
code_SolicitudDocumentalContextService->>code_StorageProcessingReadAuthorizationRepository: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
Note over code_StorageProcessingReadAuthorizationRepository: CONSULTA_IMAGEN y metadatos, gabinete canónico acreditado. Sin permiso ->403.
loop primeras 200 filas, ID positivo y ENLASE igual al radicado
code_SolicitudDocumentalContextService->>code_StorageProcessingReadAuthorizationRepository: PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
Note over code_SolicitudDocumentalContextService: Solo autorizados cuentan, duplicados/relación incorrecta ->500, total consistente define inventario completo.
end
loop autorizados distintos hasta maxDocuments
code_SolicitudDocumentalContextService->>code_StorageProcessingIdentityResolver: ResolveAsync(serverAlias: string, cabinet: string, documentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity>
code_SolicitudDocumentalContextService->>code_StorageProcessingCanonicalIdentity: Document(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingCanonicalKey
Note over code_StorageProcessingCanonicalIdentity: Digest storage-identity-v1, BaseScopes exacto del servidor, sin clave nueva/prefijo local.
end
loop todos los documentos contados antes de entregar
code_SolicitudDocumentalContextService->>code_StorageProcessingReadAuthorizationRepository: PuedeLeerDocumentoAsync(daUserId: long, cabinet: string, documentId: long, alias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
end
Note over code_SolicitudDocumentalContextService: Si hubo respuesta: relee ResolverRespuestaAutorizadaAsync y ResolverGabineteRespuestaAsync, cambio de fila/contexto ->409.
opt origen RA o WF
code_SolicitudDocumentalContextService->>code_ContextoDocumentalRadicadoService: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult>
end
code_SolicitudDocumentalContextService->>code_StorageProcessingReadAuthorizationRepository: ConsultarGabineteVisibleAsync(alias: string, daUserId: long, cabinet: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string?>
code_StorageProcessingReadAuthorizationRepository->>code_StorageProcessingReadAuthorizationRepository: ConsultarFilasAsync<T>(query: MiApp.Repository.DataAccess.QueryOptions, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<T[]>
Note over code_StorageProcessingReadAuthorizationRepository: Helper de sus lecturas de permiso, no paso SQL adicional tras la revalidación. Métodos/accesos reales en inventario y TXT.
Note over code_SolicitudDocumentalContextService: Empty solo si inventario completo sin autorizados, si no partial + missingData. Sin fragments, summary/version/extraction null, warnings/truncated por límites observados.
```

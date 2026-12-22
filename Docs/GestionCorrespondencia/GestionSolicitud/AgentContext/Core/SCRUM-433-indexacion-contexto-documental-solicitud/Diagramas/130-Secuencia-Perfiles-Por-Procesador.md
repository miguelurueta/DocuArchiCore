# Preparación y perfil por formato

Detalle interno, sin endpoint nuevo. Firmas y rutas completas en [04-Funciones.md](../04-Funciones.md). Las notas resumen condiciones reales y no equivalen a llamadas.

```mermaid
sequenceDiagram
participant code_StorageProcessingBackfillPreparation as StorageProcessingBackfillPreparation [code]
participant code_SeleccionPerfilProcesamientoAlmacenamiento as SeleccionPerfilProcesamientoAlmacenamiento [code]
participant code_StorageProcessingPolicyResolver as StorageProcessingPolicyResolver [code]
participant code_StorageProcessingCanonicalIdentity as StorageProcessingCanonicalIdentity [code]
Note over code_StorageProcessingBackfillPreparation: PrepareAsync acredita identidad, ruta, archivo original y XML antes de resolver el perfil
code_StorageProcessingBackfillPreparation->>code_SeleccionPerfilProcesamientoAlmacenamiento: ResolverPoliticaPorFormatoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, extension: string, politicaBase: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, politicaGabinete: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, perfilesOcr: MiApp.Repository.Repositorio.DocumentProcessing.Ocr.Configuration.IOcrConfigurationRepository, perfilesOffice: MiApp.Repository.Repositorio.DocumentProcessing.Office.Configuration.IOfficeConfigurationRepository?, politicas: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingPolicyResolver, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>
alt Política deshabilitada
code_SeleccionPerfilProcesamientoAlmacenamiento->>code_StorageProcessingPolicyResolver: Resolve(basePolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, profile: MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?, engine: MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy
Note over code_StorageProcessingPolicyResolver: Sin consultar catálogos ni crear jobs
else Formato Office
Note over code_SeleccionPerfilProcesamientoAlmacenamiento: Catálogo Office existente por alias, extensión y clave explícita, después motor del perfil
alt Falta repositorio o clave, o conversión legacy requerida deshabilitada
code_SeleccionPerfilProcesamientoAlmacenamiento-->>code_StorageProcessingBackfillPreparation: STORAGE_PROCESSING_PROFILE_INVALID [concept]
else Consultas permitidas
code_SeleccionPerfilProcesamientoAlmacenamiento->>code_StorageProcessingPolicyResolver: ResolverPoliticaOffice(politicaBase: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, politicaGabinete: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, perfil: MiApp.Models.Models.DocumentProcessing.Office.OfficeProfileConfig?, motor: MiApp.Models.Models.DocumentProcessing.Office.OfficeEngineConfig?): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy
code_StorageProcessingPolicyResolver->>code_StorageProcessingPolicyResolver: ResolverHerenciaPolitica(politicaBase: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, politicaGabinete: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy
alt Perfil/motor nulos, inactivos o relación, clave, extracción, MaxChars o cupo inválidos
code_StorageProcessingPolicyResolver-->>code_StorageProcessingBackfillPreparation: STORAGE_PROCESSING_PROFILE_INVALID [concept]
else Configuración válida
code_StorageProcessingPolicyResolver->>code_StorageProcessingCanonicalIdentity: CalcularVersionPerfilOffice(perfil: MiApp.Models.Models.DocumentProcessing.Office.OfficeProfileConfig, motor: MiApp.Models.Models.DocumentProcessing.Office.OfficeEngineConfig, maximoBytes: ulong?, maximoPaginas: int?): string
code_StorageProcessingPolicyResolver-->>code_StorageProcessingBackfillPreparation: Política OFFICE con huella propia [concept]
end
end
else PDF o imagen
Note over code_SeleccionPerfilProcesamientoAlmacenamiento: Catálogo OCR histórico por sourceKind, extensión y clave, después motor
code_SeleccionPerfilProcesamientoAlmacenamiento->>code_StorageProcessingPolicyResolver: Resolve(basePolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, profile: MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?, engine: MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy
Note over code_StorageProcessingPolicyResolver: Mantiene ProfileVersion y límites OCR históricos, sin serializar ProcessorType nulo
end
Note over code_StorageProcessingBackfillPreparation: Admisión y recuperación llaman al mismo selector. Sin fallback ni motor nuevo
```

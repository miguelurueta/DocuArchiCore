# Secuencia — PUT /api/document-processing/storage/policy

Guardar política conserva la pausa anterior. La revisión se comprueba antes de validar y otra vez en SaveAsync. Conflicto no genera una auditoría ganadora. El modo base nunca inherit.

[Guía individual](../../02-PUT-Politica.md) · [Índice de diagramas](README.md). La secuencia muestra el camino principal y decisiones críticas, no todos los helpers/ramas. JWT y binding preceden al action según la frontera común. Las llamadas code llevan firma exacta y propietario real; participantes external identifican DB/cliente o dependencias previas fuera de26 fuentes, con motivo en diagram-contract.json. Las selecciones/joins y transacciones se describen junto a su repositorio, sin prometer conexión distribuida con el físico.

```mermaid
sequenceDiagram
  actor external_Cliente as Consumidor autenticado [external]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant external_Politicas as StorageProcessingPolicyRepository previo450 [external]
  participant code_P2 as StorageProcessingAdministrativeReadRepository [code]
  participant external_ResolverPolitica as StorageProcessingPolicyResolver previo450 [external]
  external_Cliente->>code_Api: ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
  code_Api->>code_Servicio: ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, requestId: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  code_Servicio->>external_Politicas: GetAsync de politica base y override cuando procede [external]
  external_Politicas->>external_DB: SELECT ra_docproc_storage_policy por scope y cabinet [external]
  external_DB-->>external_Politicas: Resultado de persistencia o causa interna preservada [external]
  Note over code_Servicio: Comprobar revision observada y conservar pausa antes de resolver politica deseada
  code_Servicio->>code_Servicio: ResolverPoliticaAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>
  opt Politica habilitada y profileKey disponible
    code_Servicio->>code_P2: ConsultarPerfilConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>
    code_P2->>external_DB: SELECT ra_ocr_profile_config por clave configurada [external]
    opt Perfil existente
      code_Servicio->>code_P2: ConsultarMotorConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>
      code_P2->>external_DB: SELECT ra_ocr_engine_config del perfil [external]
    end
  end
  code_Servicio->>external_ResolverPolitica: Resolve herencia pausa y limites efectivos [external]
  Note over code_Servicio: Si politica habilitada comprobar tambien limites solicitados contra perfil configurado
  code_Servicio->>external_Politicas: SaveAsync con expectedRevision actor y requestId [external]
  external_Politicas->>external_DB: CAS de policy y policy_audit en transaccion unica con rollback [external]
  external_DB-->>external_Politicas: Resultado de persistencia o causa interna preservada [external]
  code_Servicio->>code_Servicio: ProyectarPolitica(cabinet: string, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, effective: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>external_Cliente: 200 politica confirmada y nueva revision con AppResponses y correlacion [concept]
  Note over code_Api,code_Servicio: Rechazos del action usan filtro local y catalogo seguro descritos en el contrato
```

Errores/alternativas completas y respuestas: documento individual. Evidencia de comportamiento: E2E-02 histórico, sin nueva ejecución por diagramar.

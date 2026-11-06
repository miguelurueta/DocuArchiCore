# 04-Clases — SCRUM-485 ampliado

Convención: [code] identifica un tipo real y sus llamadas se resuelven por firma exacta; [external] identifica un actor externo; [concept] identifica un resultado o estado funcional, sin resolución como símbolo.

```mermaid
classDiagram
  class code_reg["RegistrarRadicacionEntranteService [code]"]
  class code_repo["RegistrarRadicacionEntranteRepository [code]"]
  class code_pending["TomarRadicadoPendienteService [code]"]
  class code_pendingrepo["TomarRadicadoPendienteRepository [code]"]
  class code_due["FechaLimiteRespuestaService [code]"]
  class code_bind["RaRadEstadosModuloRadicacionR [code]"]
  class code_tpl["RegistroPlantillaBuilder [code]"]
  class code_general["RegistroGeneralBuilder [code]"]
  class code_resp["RegistroSolicitudRespuestaBuilder [code]"]
  class code_log["RegistroLogRespuestalBuilder [code]"]
  class code_state["RegistroEstadoIniciallBuilder [code]"]
  class code_ireg0["IRegistrarRadicacionEntranteService [code]"]
  class code_irepo1["IRegistrarRadicacionEntranteConDiagnostico [code]"]
  class code_ipending2["ITomarRadicadoPendienteService [code]"]
  class code_ipendingrepo3["ITomarRadicadoPendienteRepository [code]"]
  class code_idue4["IFechaLimiteRespuestaService [code]"]
  class code_ibind5["IConfirmacionVinculoRadicacionConDiagnostico [code]"]
  class code_ibind6["IRaRadEstadosModuloRadicacionR [code]"]
  class code_itpl7["IRegistroPlantillaBuilder [code]"]
  class code_igeneral8["IRegistroGeneralBuilder [code]"]
  class code_iresp9["IRegistroSolicitudRespuestaBuilder [code]"]
  class code_ilog10["IRegistroLogRespuestalBuilder [code]"]
  class code_istate11["IRegistroEstadoIniciallBuilder [code]"]
  class code_policy["RegistroRadicacionPolicyService [code]"]
  class code_ipolicy["IRegistroRadicacionPolicyService [code]"]
  code_policy ..|> code_ipolicy
  code_repo --> code_ipolicy
  code_reg ..|> code_ireg0
  code_repo ..|> code_irepo1
  code_pending ..|> code_ipending2
  code_pendingrepo ..|> code_ipendingrepo3
  code_due ..|> code_idue4
  code_bind ..|> code_ibind5
  code_bind ..|> code_ibind6
  code_tpl ..|> code_itpl7
  code_general ..|> code_igeneral8
  code_resp ..|> code_iresp9
  code_log ..|> code_ilog10
  code_state ..|> code_istate11
  class code_expRepo["ExpedienteRepository [code]"]
  class code_iExp["IExpedienteRepository [code]"]
  class code_iExpRead["IConsultaExpedienteRadicacionConDiagnostico [code]"]
  code_expRepo ..|> code_iExp
  code_expRepo ..|> code_iExpRead
  class code_wftransfer["RegistroRadicadoTareaWorkflowRepository [code]"]
  class code_iwftransfer["IRegistroWorkflowSinSeleccion [code]"]
  class code_idatransfer["ITraspasoAutomaticoWorkflowRadicacion [code]"]
  code_wftransfer ..|> code_iwftransfer
  code_bind ..|> code_idatransfer
  class code_irelated["IConsultaRadicadosRelacionados [code]"]
  code_repo ..|> code_irelated
```

Las implementaciones y sus interfaces directas se contrastan por Roslyn. Las capacidades diagnósticas amplían los contratos internos y conservan los miembros anteriores. No se añaden registros DI individuales ni interfaces HTTP. Los constructores y sus dependencias completas figuran en el inventario.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`, `MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs`, `MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs`, `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroGeneralBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs`, `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroEstadoIniciallBuilder.cs`. Trazabilidad y firmas: diagram-contract.json y 04-Funciones.md.

Dependencia adicional revisada: los dos constructores de RegistrarRadicacionEntranteService reciben IExpedienteRepository? opcional. Las firmas completas y su nulabilidad se verifican en 04-Funciones.md; este gráfico muestra las implementaciones de interfaces seleccionadas. El validador de aristas actual compara nombres de tipos sin admitir esa anotación nullable en la relación de constructor, por lo que esa arista se describe aquí y no se declara como verificada por el comprobador de aristas. Su existencia se contrastó en código y prueba real de API; no se altera el validador para esta implementación.

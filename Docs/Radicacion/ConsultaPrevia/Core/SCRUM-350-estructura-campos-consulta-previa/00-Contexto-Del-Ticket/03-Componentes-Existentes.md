# Componentes Existentes

Busqueda realizada:

```powershell
rg "ConsultaPrevia|consulta-previa|Panel_Val_Radicacion|estructura" Docs/Radicacion Docs/Architecture/Radicacion openspec/changes -g "*.md"
Get-ChildItem ..\DocuArchi.Api\Controllers\Radicacion -Recurse -File -Filter *.cs
Get-ChildItem ..\MiApp.Services\Service\Radicacion -Recurse -File -Filter *.cs
```

Patrones relevantes encontrados:

| Area | Evidencia |
|---|---|
| Controllers Radicacion | `DocuArchi.Api/Controllers/Radicacion/Tramite`, `PlantillaRadicado`, `Configuracion` |
| Services Radicacion | `MiApp.Services/Service/Radicacion/Tramite`, `PlantillaRadicado`, `PlantillaValidacion` |
| Documentacion Radicacion | `Docs/Radicacion/Tramite/Core/*`, `Docs/Radicacion/Validacion/Core/*`, `Docs/Radicacion/TercerosRemitentes/Core/*` |
| Errores catalogados | Patron existente en `MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors` |

No se encontro una carpeta tecnica vigente especifica para `ConsultaPrevia`, por eso este ticket crea `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-350-estructura-campos-consulta-previa/`.


## Context

- Jira issue key: SCRUM-256
- Jira summary: DESACOPLE-DOCUARCHICORE.WEB
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-256

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT IMPLEMENTACIÓN — DESACOPLE QUIRÚRGICO DE DOCUARCHICORE.WEB Y VALIDACIÓN DE DOCUARCHICORE.ABSTRACTIONS SCRUM-XXX — Multi-Repo Build Hygiene + Web Shell Decoupling + Session Contracts Assessment (ENTERPRISE FINAL — Build Principal Limpio + Sin Regresiones + Contratos de Sesión Protegidos) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Arquitecto Backend .NET + Maintainer Senior especialista en: Clean Architecture Multi-repo .NET workspaces Core MVC/API ProjectReference hygiene Solution hygiene Contratos compartidos Session boundary design Build/test validation Migraciones quirúrgicas sin regresión Documentación audit-ready ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Desacoplar quirúrgicamente DocuArchiCore.Web del build principal si no es dependencia runtime/productiva, y validar explícitamente que DocuArchiCore.Abstractions NO debe eliminarse todavía porque contiene contratos de sesión usados por capas productivas. Resultado esperado: ✔ solución principal sin DocuArchiCore.Web si aplica ✔ DocuArchi.Api sin impacto ✔ MiApp.Services sin impacto ✔ MiApp.Repository sin impacto ✔ DocuArchiCore.Abstractions preservado ✔ documentación técnica del análisis ✔ build/test validado ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO CONFIRMADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Proyecto legacy/web shell: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore.Web\\DocuArchiCore.Web.csproj Proyecto de contratos: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore.Abstractions\\DocuArchiCore.Abstractions.csproj Solución principal: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore\\DocuArchiCore.sln Hallazgos previos: DocuArchiCore.Web está listado en la solución principal. DocuArchiCore.Web no tiene ProjectReference desde DocuArchi.Api , MiApp.Services , MiApp.Repository , MiApp.Models ni MiApp.DTOs . DocuArchiCore.Web compila como app independiente net9.0 . DocuArchiCore.csproj tiene una referencia indirecta a: <None Include="..\DocuArchiCore.Web\_ViewImports.cshtml" Link="_ViewImports.cshtml" />

- DocuArchiCore.Abstractions sí está referenciado por proyectos productivos.
- DocuArchiCore.Abstractions contiene contratos ISesion* usados por API, MVC legacy, Services y Repository.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
RESTRICCIONES
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

✘ borrar físicamente DocuArchiCore.Web sin validación funcional explícita
✘ eliminar DocuArchiCore.Abstractions
✘ mover interfaces ISesion* en este cambio
✘ cambiar namespaces de sesión
✘ cambiar DI de sesión
✘ cambiar comportamiento de login/sesión
✘ cambiar endpoints
✘ cambiar contratos API
✘ tocar lógica de negocio
✘ hacer refactor masivo
✘ modificar proyectos no relacionados

PERMITIDO:

✔ quitar DocuArchiCore.Web de la .sln principal si no es dependencia requerida
✔ corregir/eliminar el link a _ViewImports.cshtml si es innecesario o reemplazable localmente
✔ documentar DocuArchiCore.Web como shell/UI independiente
✔ documentar DocuArchiCore.Abstractions como contrato compartido vigente
✔ crear plan futuro para migrar Abstractions a DocuArchi.Contracts o equivalente

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ANÁLISIS OBLIGATORIO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de editar, ejecutar y documentar:

dotnet sln DocuArchiCore.sln list
dotnet list ..\DocuArchi.Api\DocuArchi.Api.csproj reference
dotnet list ..\MiApp.Services\MiApp.Services.csproj reference
dotnet list ..\MiApp.Repository\MiApp.Repository.csproj reference
dotnet list ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj reference

Buscar referencias:

rg -n "DocuArchiCore\.Web|DocuArchiCore.Web.csproj"
rg -n "DocuArchiCore\.Abstractions|ISesionActual|ISesionWorkflow|ISesionRadicacion|ISesionGestionDocumental|ISesionDocuArchi|ISesionGeneral"

Excluir ruido de:

bin/
obj/
.tmp/
*.scrum*/
openspec/archive si solo es histórico

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DECISIÓN SOBRE DOCUARCHICORE.WEB
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Si se confirma que DocuArchiCore.Web solo está en la solución y no es dependencia runtime:

1. Quitar DocuArchiCore.Web de:

DocuArchiCore/DocuArchiCore.sln

2. Revisar este link en DocuArchiCore/DocuArchiCore.csproj:

<None Include="..\DocuArchiCore.Web\_ViewImports.cshtml" Link="_ViewImports.cshtml" />

Opciones permitidas:

- Si el archivo no existe o no aporta nada: eliminar el item.
- Si sí aporta imports Razor necesarios: crear _ViewImports.cshtml local dentro de DocuArchiCore y apuntar localmente.
- No dejar dependencia cruzada hacia DocuArchiCore.Web.

3. No borrar carpeta DocuArchiCore.Web.
4. Documentar que queda como:

optional frontend shell / legacy UI shell

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DECISIÓN SOBRE DOCUARCHICORE.ABSTRACTIONS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

No eliminar.

Debe quedar explícito que DocuArchiCore.Abstractions contiene contratos productivos:

ISesionActual
ISesionGeneral
ISesionDocuArchi
ISesionGestionDocumental
ISesionRadicacion
ISesionWorkflow

Y que se usa en:

DocuArchi.Api
DocuArchiCore
MiApp.Services
MiApp.Repository

Cualquier eliminación requiere cambio futuro separado:

DocuArchiCore.Abstractions → DocuArchi.Contracts

o contrato shared equivalente.

Este SCRUM solo debe documentar esa deuda, no ejecutarla.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRUEBAS OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

dotnet build DocuArchiCore.sln --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore

Si hay restore requerido:

dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln

Ejecutar tests disponibles:

dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore

Validar:

✔ solución compila sin DocuArchiCore.Web
✔ DocuArchi.Api compila
✔ MiApp.Services compila
✔ MiApp.Repository compila
✔ no se rompe DI de sesión
✔ no se rompe referencia a ISesion*
✔ no se elimina DocuArchiCore.Abstractions
✔ no aparecen referencias rotas a DocuArchiCore.Web

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DOCUMENTACIÓN TÉCNICA OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear/actualizar:

Docs/Architecture/MultiRepo/SCRUM-XXX-Desacople-DocuArchiCore-Web.md
Docs/Architecture/MultiRepo/SCRUM-XXX-Decision-DocuArchiCore-Abstractions.md
Docs/Architecture/MultiRepo/SCRUM-XXX-Build-Hygiene-Resultado.md

Documentar en tablas:

 Proyecto    Antes    Después    Motivo    Riesgo
━━━━━━━━━━  ━━━━━━━  ━━━━━━━━━  ━━━━━━━━  ━━━━━━━━

 Contrato    Usado por    Decisión    Motivo
━━━━━━━━━━  ━━━━━━━━━━━  ━━━━━━━━━━  ━━━━━━━━

Debe incluir:

✔ grafo de referencias antes/después
✔ decisión sobre DocuArchiCore.Web
✔ decisión sobre DocuArchiCore.Abstractions
✔ comandos ejecutados
✔ resultados build/test
✔ warnings relevantes
✔ riesgos residuales
✔ plan futuro para contratos shared

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CRITERIOS DE ACEPTACIÓN
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ DocuArchiCore.Web fuera del build principal si no es dependencia real
✔ no hay dependencia cruzada desde DocuArchiCore.csproj hacia DocuArchiCore.Web
✔ DocuArchiCore.Web no se borra físicamente
✔ DocuArchiCore.Abstractions permanece
✔ contratos ISesion* intactos
✔ DI de sesión intacto
✔ builds principales pasan
✔ documentación audit-ready creada
✔ no hay cambios funcionales

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REPORTE FINAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reportar:

- archivos modificados
- referencias eliminadas
- referencias preservadas
- build result
- test result
- warnings
- riesgos residuales
- recomendación futura sobre DocuArchiCore.Abstractions

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
INSTRUCCIÓN FINAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Realizar un desacople quirúrgico de DocuArchiCore.Web del build principal, sin eliminarlo físicamente, y preservar DocuArchiCore.Abstractions como contrato compartido
vigente.

No ejecutar migración de contratos ISesion* en este SCRUM.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-256-desacople-docuarchicore-web.
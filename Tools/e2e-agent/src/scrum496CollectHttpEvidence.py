"""Consolida resultados ya ejecutados; no inicia APIs ni accede a bases de datos."""
import hashlib
import json
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
DOCS = ROOT / "Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada"
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}


def archivo(ruta):
    contenido = (ROOT / ruta).read_bytes()
    return {"path": ruta, "sha256": hashlib.sha256(contenido).hexdigest()}


def consolidar():
    resultados = sorted((DOCS / "Evidencias/Http-production").glob("*.json"))
    casos = [json.loads(p.read_text(encoding="utf-8-sig")) for p in resultados]
    assert len(casos) == 72, "Se requieren los 72 resultados de esta revisión."
    assert all(c["result"] == "passed" and c["environment"] == "Production" for c in casos)
    for caso in casos:
        contenido = json.dumps(caso).lower()
        assert not any(p in contenido for p in ["private_sentinel", "secret-password", "secret-token", "private_table"])
    trx = ".tmp/scrum496-baseline/http-production-v4.trx"
    contadores = ET.parse(ROOT / trx).find("t:ResultSummary/t:Counters", NS).attrib
    assert int(contadores["passed"]) == 72 and int(contadores["failed"]) == 0
    rutas = []
    for verbo, ruta in sorted({(c["method"], c["route"]) for c in casos if c["scenario"] == "sin-activa"}):
        muestra = next(c for c in casos if c["method"] == verbo and c["route"] == ruta and c["scenario"] == "sin-activa")
        rutas.append({"method": verbo, "route": ruta, "configurationFailureStatus": muestra["httpStatus"],
            "publicCode": muestra["body"]["errors"][0]["Code"], "message": muestra["body"]["message"],
            "userMessage": muestra["body"]["errors"][0]["UserMessage"],
            "failureScenariosPassed": sum(c["method"] == verbo and c["route"] == ruta and c["scenario"] in
                {"sin-activa", "timeout", "desconocido", "sin-excepcion", "resultado-numerico"} for c in casos)})
    assert len(rutas) == 11 and all(r["failureScenariosPassed"] == 5 for r in rutas)
    fuentes = ["tests/TramiteDiasVencimiento.Tests/PlantillaPredeterminadaDireccionErrorHostingTests.cs",
        ".tmp/scrum496-workspaces/DocuArchi.Api/Infrastructure/Filters/FiltroDiagnosticoSeleccionPlantilla.cs",
        ".tmp/scrum496-workspaces/MiApp.Services/Service/Radicacion/PlantillaRadicado/Errors/ErroresSeleccionPlantilla.cs",
        ".tmp/scrum496-workspaces/MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.PredeterminadaPorDireccion.cs",
        ".tmp/scrum496-workspaces/MiApp.Repository/Repositorio/Radicador/DiagnosticoConsultasRadicacion.cs"]
    reporte = {"issueKey": "SCRUM-496", "recordedAtUtc": datetime.now(timezone.utc).isoformat(), "result": "passed",
        "scope": "http_integration_real_controllers_services_selector_with_data_doubles", "environment": "Production",
        "total": 72, "passed": 72, "failed": 0, "skipped": 0,
        "coverage": {"routeFailureCases": 55, "unauthorizedCases": 11, "legitimateEmptyCases": 4,
            "rollbackSecondaryCase": 1, "loggingSecondaryCase": 1},
        "command": "$env:SCRUM496_HTTP_EVIDENCE_DIR='D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore\\Docs\\Architecture\\Radicacion\\Core\\SCRUM-496-correccion-plantilla-predeterminada\\Evidencias\\Http-production'; dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore -p:SatelliteRoot=D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchiCore\\.tmp\\scrum496-workspaces --filter FullyQualifiedName~PlantillaPredeterminadaDireccionErrorHostingTests --logger 'console;verbosity=detailed' --logger 'trx;LogFileName=http-production-v4.trx' --results-directory .tmp/scrum496-baseline --verbosity quiet",
        "trx": archivo(trx), "log": archivo(".tmp/scrum496-baseline/http-production-v4.log"),
        "sources": [archivo(p) for p in fuentes], "routes": rutas,
        "cases": [archivo(str(p.relative_to(ROOT)).replace("\\", "/")) for p in resultados],
        "limitations": ["JWT sintético firmado y validado por JwtBearer; no ejecuta login real.",
            "Los servicios/controllers/selector son productivos; el motor de datos y otras dependencias están doblados.",
            "No demuestra E2E con persistencia ni baseline positivo de once pares; estas tareas continúan pendientes.",
            "La cobertura de errores se limita al selector/revalidación modificados; no aprueba todos los errores históricos de los controllers."]}
    (DOCS / "Evidencias/http-production.json").write_text(json.dumps(reporte, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print("HTTP Production: 72 aprobadas; 11 pares con cinco fallos cada uno, autorización, vacío válido y secundarias.")


if __name__ == "__main__":
    consolidar()

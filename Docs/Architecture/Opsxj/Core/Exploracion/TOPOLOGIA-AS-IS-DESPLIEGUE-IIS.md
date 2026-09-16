# Topología AS-IS de despliegue IIS

Fecha de verificación: 2026-09-16

## 1. Alcance

La verificación fue realizada sobre la máquina disponible mediante consultas de solo lectura a IIS, directorios publicados, configuración ASP.NET Core y sondeos HTTP locales. Confirma este servidor; no demuestra que otros ambientes sean idénticos.

## 2. Aplicación backend comprobada

```text
Cliente HTTP/HTTPS
        │
        ▼
Default Web Site
        │
        └── /DocuArchiApi
              ├── App Pool: DocuArchiApiPool
              ├── Ruta: C:\inetpub\DocuArchiApi
              ├── Hosting: in-process
              ├── Comando: dotnet .\DocuArchi.Api.dll
              └── Estado mutable: C:\AppData\DocuArchiApi
```

| Propiedad | Valor comprobado |
|---|---|
| Sitio IIS | `Default Web Site` |
| Aplicación | `/DocuArchiApi` |
| Ruta física | `C:\inetpub\DocuArchiApi` |
| App Pool | `DocuArchiApiPool` |
| Identidad | `ApplicationPoolIdentity` |
| Runtime administrado IIS | Vacío, apropiado para ASP.NET Core |
| Pipeline | Integrated |
| Start mode | OnDemand |
| Preload | `false` |
| Idle timeout | 20 minutos |
| Procesos máximos | 1 |
| Hosting model | `inprocess` |

Sondeos comprobados:

```text
GET http://localhost/DocuArchiApi/swagger/index.html
=> 200 OK

GET http://localhost/DocuArchiApi/swagger/v1/swagger.json
=> 200 OK, application/json
```

## 3. Contenido del artefacto

```text
DocuArchi.Api.dll
DocuArchiCore.Abstractions.dll
MiApp.DTOs.dll
MiApp.Models.dll
MiApp.Repository.dll
MiApp.Services.dll
```

No se encontró `DocuArchiCore.dll` ni `DocuArchiCore.exe` en los sitios inspeccionados. Core no forma parte del paquete operacional de API.

## 4. Estado mutable

```text
C:\AppData\DocuArchiApi
├── avatars
├── dataprotection-keys
├── exports
├── logs
├── temp
└── uploads
```

El despliegue debe tratar esta ruta como volumen persistente. Ningún `publish`, cutover o rollback puede borrarla, recrearla desde Git ni reemplazar su contenido.

## 5. Configuración

El `web.config` publicado configura conexiones, JWT, CORS, almacenamiento, Data Protection, workers OCR/Office, ejecutables externos, límites e intervalos. Se verificaron los nombres sin documentar valores sensibles.

Riesgo: el repositorio contiene un `web.config` con estructura ambiental. El objetivo debe separar plantilla no sensible de valores administrados por ambiente.

## 6. Workers en proceso

OCR, Office y limpieza temporal se ejecutan como hosted services de la API, no como servicios Windows independientes.

```text
Reciclaje o inactividad del App Pool
              ├── detiene HTTP
              ├── detiene OCR
              ├── detiene Office
              └── detiene cleanup
```

Con `OnDemand`, `preload=false` e idle timeout, no existe garantía de ejecución continua. La migración debe preservar el comportamiento; su endurecimiento será otra fase.

## 7. Publicación y rollback actuales

`Tools/iis-deploy/opsxdeploy.ps1` soporta `dotnet publish`, validación del paquete, saneamiento de secretos, generación/validación de `web.config`, permisos y copiado.

No se encontró un workflow que despliegue automáticamente a IIS. El CI compila, prueba y genera evidencia; el despliegue ocurre después.

Existe `C:\inetpub\DocuArchiApi-old`. Es un respaldo manual, no blue/green ni rollback probado.

## 8. Sitios excluidos

```text
DocuarchiOrchest:5092
├── DocuArchi.Orchestrator.OperationalApi
└── /dashboard → DocuArchi.Orchestrator.Dashboard
```

Es otro producto y queda fuera. Durante la inspección devolvió HTTP 500; debe gestionarse separadamente.

## 9. Topología objetivo compatible

```text
Repositorio backend único
        ├── build/test: solución completa
        └── publish: DocuArchi.Api.csproj únicamente
                       ▼
              paquete versionado
                       ▼
              opsxdeploy
                       ▼
              C:\inetpub\DocuArchiApi
                       └── conserva C:\AppData\DocuArchiApi
```

Core debe compilarse y probarse, pero no publicarse automáticamente sin identificar un destino operativo válido.

## 10. Gates de despliegue

1. `dotnet publish` exclusivo de `DocuArchi.Api.csproj`.
2. Paquete contiene los seis assemblies esperados.
3. Paquete no contiene `DocuArchiCore.dll`.
4. `web.config` conserva `inprocess` y el assembly correcto.
5. El artefacto base no contiene valores sensibles.
6. `C:\AppData\DocuArchiApi` no cambia.
7. Se mantienen permisos de `IIS AppPool\DocuArchiApiPool`.
8. Smoke test de Swagger y health check acordado.
9. Rollback ensayado desde paquete versionado.
10. `release-info.json` registra SHA, fecha, SDK y digest del paquete.

## 11. Conclusión

La topología comprobada es una API modular desplegada como una sola aplicación IIS. El monorepo no exige fusionar assemblies ni alterar IIS: la solución completa continúa siendo la unidad de build y `DocuArchi.Api` la unidad de publicación comprobada.

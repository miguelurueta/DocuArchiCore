# Contratos

No hay contrato HTTP, DTO, JSON público ni cambio de API.

El contrato interno de preflight añade una lista sanitizada de locks:

```json
{
  "lockFiles": [
    { "path": "packages.lock.json", "sha256": "<sha256-en-minúsculas>" }
  ]
}
```

Las rutas son relativas al repositorio materializado. No se incluyen tokens, feeds privados, credenciales, connection strings, rutas personales ni stack traces.

## Why

La carpeta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

contiene modelos ubicados directamente en la raíz que mezclan responsabilidades
internas del StorageEngine: core, validación, opciones, identidad, cuota de
disco, gabinete, índice electrónico, anexos de respuesta, workflow,
compensación, preindexación, XML y naming.

Ya existen subcarpetas claras que deben respetarse:

```text
CabinetIndexProviders
Enums
Exceptions
Expediente
ExpedienteXml
Inventario
Metadata
Physical
TemporaryUpload
```

SCRUM-268 busca ordenar únicamente los modelos raíz, reduciendo ruido de
exploración y dejando una convención clara para futuros modelos del
StorageEngine.

## What Changes

- Inventariar todos los archivos `.cs` ubicados directamente en la raíz de
  `AlmacenamientoDocumental`.
- Clasificar cada modelo raíz por subdominio funcional.
- Crear solo las nuevas subcarpetas necesarias:

```text
Core
Validation
Options
Identity
DiskQuota
Gabinete
IndiceElectronico
AnexosRespuesta
Workflow
Compensation
Preindex
Xml
Naming
```

- Mover modelos raíz a carpetas existentes cuando ya exista destino natural:

```text
Inventario
Metadata
Physical
Expediente
```

- Alinear namespaces con la ruta física salvo excepción documentada por
  reflection o lookup dinámico.
- Actualizar `using` afectados en proyectos consumidores.
- Validar reflection, serialización, AutoMapper y DI.
- Agregar pruebas contractuales de preservación de modelos críticos.
- Ejecutar build, pruebas focales StorageEngine y E2E con `Tools/e2e-agent`.
- Documentar estructura final, matriz de movimientos, política de namespaces y
  evidencias.

## Out Of Scope

- Crear endpoints.
- Modificar DTOs públicos de API.
- Cambiar contratos JSON.
- Cambiar repositories.
- Cambiar SQL.
- Cambiar servicios funcionales.
- Cambiar lógica de StorageEngine.
- Cambiar reglas de negocio.
- Cambiar nombres de clases.
- Cambiar nombres de propiedades.
- Cambiar constructores.
- Cambiar visibilidad.
- Eliminar modelos.
- Reorganizar carpetas existentes.
- Mover modelos que ya están correctamente ubicados en subcarpetas.
- Mezclar esta deuda técnica con tickets funcionales.

## Capabilities

### New Capabilities

- `jira-scrum-268`: Organización estructural de modelos raíz de
  `AlmacenamientoDocumental` por subdominio funcional, con gobierno de
  namespaces y validación de no regresión.

### Modified Capabilities

- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-268
- OpenSpec change path:
  `openspec/changes/scrum-268-organizar-modelos-almacenamiento/`
- Primary implementation repo: `MiApp.Models`
- Validation consumers: `MiApp.Services`, `MiApp.Repository`, `DocuArchi.Api`,
  tests.
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Acceptance Summary

- Carpetas existentes respetadas.
- Modelos raíz inventariados y clasificados.
- Namespaces alineados con ruta física o excepción documentada.
- Reflection, serialización, AutoMapper y DI validados.
- Sin cambios funcionales.
- Sin cambios de contratos JSON.
- Builds verdes.
- Pruebas focales verdes.
- E2E verde.
- Documentación completa.

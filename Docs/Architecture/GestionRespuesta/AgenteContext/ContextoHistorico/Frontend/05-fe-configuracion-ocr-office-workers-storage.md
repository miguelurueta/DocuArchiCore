# FE 05 - Configuracion OCR, Office, workers y storage

## Contexto

Los prompts backend `09` a `14` proponen APIs administrativas de configuracion efectiva, OCR, Office, workers, storage, retencion, chunking, calidad y limites.

## Objetivo

Implementar la tab `Configuracion` del modulo Administrador Contexto Historico, con sub-tabs internas:

- `General`;
- `OCR`;
- `Office`;
- `Workers`;
- `Storage`;
- `Politicas`.

## Componentes Esperados

```text
components/configuracion/ContextoHistoricoConfiguracionTab.tsx
components/configuracion/ConfiguracionGeneralPanel.tsx
components/configuracion/OcrConfigPanel.tsx
components/configuracion/OfficeConfigPanel.tsx
components/configuracion/WorkersPanel.tsx
components/configuracion/StoragePanel.tsx
components/configuracion/PoliticasPanel.tsx
hooks/useContextoHistoricoConfiguracion.ts
services/contextoHistoricoConfiguracion.service.ts
types/contextoHistoricoConfiguracion.types.ts
adapters/contextoHistoricoConfiguracionAdapter.ts
```

## Endpoints de Referencia

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/efectiva
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/ocr
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/configuracion/office
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/workers
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/configuracion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/politicas
```

## UI

Mostrar configuracion como matriz administrativa:

- categoria;
- key;
- valor efectivo;
- valor enmascarado;
- origen;
- mutable;
- requiere restart;
- riesgo;
- validacion;
- warnings.

Usar badges compactos para:

- `db-profile`;
- `db-engine`;
- `web.config`;
- `appsettings`;
- `default-code`;
- `hardcoded-limit`;
- `fallback`.

## Reglas de Seguridad

No renderizar:

- rutas fisicas completas;
- binarios con path completo;
- root paths;
- connection strings;
- tokens;
- passwords;
- SQL;
- contenido documental.

Para paths, mostrar solo:

- `configured`;
- nombre de archivo;
- root key;
- fingerprint si backend lo entrega.

## Mutacion

No implementar mutaciones de configuracion en esta fase.

Si el backend expone endpoints mutables en el futuro, crear prompt separado.

## Estados UI

- fallback activo;
- configuracion incompleta;
- worker deshabilitado;
- backlog pendiente;
- storage sin root key;
- politica de retencion riesgosa;
- limite hardcoded.

## Testing

Vitest:

- adapter enmascara valores sensibles;
- service llama endpoints correctos;
- UI no muestra paths completos;
- sub-tabs renderizan datos parciales.

Playwright:

- abrir Configuracion;
- revisar OCR/Office/Workers/Storage;
- validar ausencia de `C:\`, `/var/`, `password`, `connectionString`, `Bearer`.

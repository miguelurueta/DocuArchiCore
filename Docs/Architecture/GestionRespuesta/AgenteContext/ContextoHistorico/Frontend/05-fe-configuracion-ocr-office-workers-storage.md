# FE 05 - Configuracion OCR, Office, workers y storage

## Integración obligatoria con núcleo OCR — 2026-10-23

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md) antes de implementar. Forma parte de este prompt y debe acompañar cualquier traspaso o publicación en Jira.

Conservar tab de configuración de solo lectura. Mostrar alcance compartido y origen efectivo; separar perfil activo, worker Enabled y política por gabinete. No incorporar mutaciones aquí: FE-10 administra la política usando 453. No presentar configuración global como exclusiva del histórico.

Cerrar esta entrega con pruebas de su frontera y documentación por SCRUM; distinguir contrato propuesto, código implementado y comportamiento probado. No cambiar APIs/consumidores ajenos ni certificar integración por una revisión textual.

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

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.

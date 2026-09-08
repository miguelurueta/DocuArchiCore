# Modelo De Requerimientos

## Objetivo Funcional

Detectar el tramite activo estado 0 del usuario actual y devolver contexto minimo para reentrada documental.

## Actores

- Usuario autenticado de radicacion.
- Frontend `src/modules/radicacion`.
- API Radicacion.
- Base de datos de radicacion.

## Precondiciones

- JWT valido con claims `defaulalias` y `usuarioid`.
- Usuario de gestion relacionado con usuario radicador.
- Plantilla default de radicacion disponible.

## Reglas De Negocio

- `estado = 0` representa tramite activo asignado.
- Si hay activo, frontend debe navegar a Documentos.
- Si no hay activo, frontend inicia flujo normal en resumen.
- Documentos solo se habilita si `TieneTramiteDocumentalActivoEstado0=true`.
- Si hay multiples activos, se retorna el mas reciente y `meta.Status=multiple-active-warning`.
- Cuando hay tarea Workflow activa, su ruta efectiva se publica en `data.IdRutaWorkflow`;
  no se infiere desde la configuración documental.
- `ContextoDocumental.IdRutaWorkflowConfigurada` es solo configuración del tipo documental.
  El alias anidado `ContextoDocumental.IdRutaWorkflow` es temporal y no es el destino de
  nuevas integraciones.

## Fuera De Alcance

- Tomar pendiente.
- Enviar pendiente.
- Listar pendientes.
- Cargar documentos.
- Digitalizar.
- Crear workflow.
- Cambios frontend.

## Criterios De Aceptacion

- Endpoint protegido por `[Authorize]`.
- Contrato `AppResponses<RadicacionPendienteEstadoActivoDto>`.
- Consulta `ra_rad_estados_modulo_radicacion.estado = 0`.
- SQL parametrizado.
- Sin ASMX.
- Sin Session legacy.
- Errores sanitizados con `requestId`, `Code` y `UserMessage`.
- Consumidores nuevos de Workflow leen `data.IdRutaWorkflow` y no usan la ruta configurada
  como fallback.

# Modelo De Requerimientos

## Objetivo Funcional

Permitir que frontend consulte la configuracion de upload por proceso y reciba valores reales para `CORRESPO`.

## Actor

- Frontend Radicacion/Gestor Documental.

## Precondiciones

- JWT valido con claim `defaulalias`.
- Alias `DA` resuelve a la BD `docuarchi`.
- Tabla `ra_config_upload_gestion` contiene fila `NAME_PROCESO = CORRESPO`.

## Flujo Principal

1. Frontend llama `GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO`.
2. API valida JWT y claim `defaulalias`.
3. API valida `nameProceso`.
4. Service normaliza parametros y delega al repository.
5. Repository consulta `ra_config_upload_gestion` con aliases explicitos.
6. Service mapea modelo de persistencia a DTO publico.
7. API retorna `AppResponses<List<ConfiguracionUploadResponseDto>>`.

## Validaciones

- `defaulalias` requerido y no whitespace.
- `nameProceso` requerido y no whitespace.
- SQL parametrizado mediante `QueryOptions.Filters`.

## Criterios De Aceptacion

- Ruta publica no cambia.
- `nameProceso` sigue en query string.
- Respuesta real para `CORRESPO` no trae campos requeridos en `null`.
- Repository no usa `SELECT *`.
- E2E real persiste evidencia del retorno.

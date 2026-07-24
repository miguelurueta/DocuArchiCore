# Modelo De Requerimientos

## Objetivo Funcional

Endurecer la cobertura automatizada de la ubicacion condicional de terceros/remitentes sin cambiar el contrato productivo de SCRUM-347.

## Actores

- Backend API de radicacion.
- Service de terceros/remitentes.
- Repository de catalogos de ubicacion.
- Frontend consumidor del contrato documentado en SCRUM-347.

## Precondiciones

- SCRUM-347 esta implementado y archivado.
- Los endpoints de ubicacion existen en `TercerosPlantillaValidacionController`.
- Los DTOs modernos existen en `MiApp.DTOs`.

## Postcondiciones

- La suite focal de terceros/ubicacion falla si se rompe el contrato de ubicacion.
- La suite focal falla si se reintroduce deuda WebForms/drowlist en archivos productivos modernos.
- La documentacion de SCRUM-348 enlaza el endurecimiento de pruebas con SCRUM-347.

## Reglas De Negocio Bajo Prueba

- La ubicacion solo aplica cuando `Habilita_Ubicacion = 1`.
- Campos no visibles no se exponen como cascadas requeridas.
- `Departemento` se conserva solo como compatibilidad legacy de datos.
- La etiqueta publica debe ser `Departamento`.
- Valores historicos inexistentes no deben producir IDs inventados.

## Criterios De Aceptacion

- Pruebas focales de service, repository, controller, contrato y DI pasan.
- Guardas de deuda legacy bloquean WebForms/drowlist en codigo productivo moderno.
- Documentacion enlaza el alcance con SCRUM-347.

## Flujo

1. xUnit inspecciona por reflexion el controller y sus atributos HTTP/Swagger.
2. xUnit serializa `AppResponses<TerceroFormularioResponseDto>` para validar nombres modernos y compatibilidad legacy.
3. xUnit ejecuta el service con repositories mockeados para validar gate, errores y valores historicos.
4. xUnit escanea archivos productivos concretos para bloquear deuda legacy.
5. Build y tests focales dejan evidencia para publish.

## Fuera De Alcance

- Cambios de endpoints.
- Cambios de base de datos.
- Cambios frontend.
- Reejecucion obligatoria de E2E live cuando no hay diff productivo.

# PROMPT-01 Alcance Y Boundaries

## Intencion

Implementar el provider `RADICACION` dentro del flujo Cabinet Index sin modificar el almacenamiento base que ya funciona.

## Instrucciones base

- Actuar como senior y hacer cambios quirurgicos.
- No mover reglas RADICACION al orquestador transaccional.
- No cambiar upload temporal.
- No cambiar controllers, endpoints ni Swagger.
- No agregar propiedades raiz nuevas al contrato de almacenamiento.
- Usar `CabinetIndexSeed.Payload` solo para parametros especializados del provider.
- Mantener `CamposIndexacion=[]` como caso valido cuando el provider resuelve los campos.
- Validar contra metadata indexable del gabinete, no contra metadata visible UI.
- Recordar que `VISIBLE=0` significa "no mostrar al usuario", no "campo inexistente".

## Criterio de aceptacion

El provider debe ejecutarse despues de construir `StorageContext` y antes del orquestador. El orquestador debe recibir `StorageContext.CabinetIndexResolution` y `StorageContext.StorageEffectiveCamposIndexacion` ya resueltos.

Requests sin `CabinetIndexSeed` conservan el flujo tradicional.

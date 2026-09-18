# Modelo de requerimientos

## Objetivo

Crear un expediente a partir de un contrato público sin aceptar autoridad, alias de base de datos, consecutivo ni códigos generados desde el cliente.

## Actores

- Usuario autenticado con permiso `GA_REGISTRA_EXPEDIENTES`.
- API DocuArchi como frontera de seguridad.
- Base de datos documental y sistema de archivos como actores externos.

## Precondiciones

JWT válido; claims `usuarioid`/`uid`, `emp`, `login` y `defaulalias`; permiso efectivo; instrumento, clasificación, catálogos y ruta XML configurados.

## Postcondiciones

En éxito existen expediente, contador actualizado, log `CREA EXPEDIENTE` e XML inicial. En error no se confirma la transacción y se compensa el XML final conocido.

## Reglas

1. El backend calcula alcance, consecutivo, códigos y retención.
2. Un filtro enviado por el cliente nunca amplía autoridad.
3. La subserie prevalece para retención cuando está informada.
4. La reserva del consecutivo usa `FOR UPDATE` dentro de `ReadCommitted`.
5. IDs opcionales son `null` o positivos; fechas no pueden estar invertidas.

## Flujo

Cliente → Controller → `CrearExpedienteUseCase` → scope/retención → `ExpedienteWriteRepository` → DB/XML → `201` o error tipado. El detalle completo está en `Diagramas/02-Secuencia.md`.

## Criterios de aceptación

- `201 EXPEDIENTE_CREATED` con identidad generada exclusivamente en backend.
- `400/401/403/404/422/500` según el camino implementado.
- Cero filas creadas para cada petición rechazada.
- Contrato, log e XML comprobados mediante E2E live.

## Fuera de alcance

Código manual, relación padre, expediente de producción, unidad contenedora física, creación desde Radicación, ASMX/Session y un `409` especializado.

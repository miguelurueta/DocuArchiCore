# Documento Tecnico Frontend

## Objetivo

No aplica frontend. El cambio pertenece al CLI del orquestador.

## Seguridad

No se modifica UI ni almacenamiento de credenciales. El usuario de frontend no recibe cambios.

## Tabla De Flujo

| Paso | UI | Estado |
|---|---|---|
| Ejecutar status | No aplica | CLI |
| Ejecutar publish | No aplica | CLI |
| Ejecutar archive | No aplica | CLI |

## Request

No hay request desde navegador.

## Response

No hay response frontend. La salida es consola/JSON CLI.

## Estados UI

No aplica.

## Manejo De Errores

Los errores se reportan en consola con exit code del proceso PowerShell.

## Valores Que Frontend Debe Conservar

No aplica.

## Checklist

- No se cambia modulo React.
- No se cambia contrato API.
- No se requiere prueba visual.

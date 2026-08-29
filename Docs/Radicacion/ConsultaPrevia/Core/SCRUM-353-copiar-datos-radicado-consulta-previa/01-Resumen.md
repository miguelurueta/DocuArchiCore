# Resumen

## Extension compatible SCRUM-391

Cada elemento de `campos` puede incluir opcionalmente `referencia` para dos pares especiales: remitente externo y destinatario interno. El texto visible, los campos no mapeados y la confirmación de sobrescritura mantienen la semántica de SCRUM-353.

SCRUM-353 agrega la preparacion segura de datos para copiar un radicado consultado hacia el formulario de radicacion.

## Objetivo

Entregar a frontend un payload tipado con campos copiables, campos no mapeados y alertas de sobrescritura para que el usuario confirme la aplicacion en el formulario activo.

## Repos

| Repo | Rol |
|---|---|
| DocuArchi.Api | Endpoint HTTP y DI modular. |
| MiApp.DTOs | Contrato publico. |
| MiApp.Models | Modelos internos. |
| MiApp.Services | Caso de uso, fachada y errores. |
| MiApp.Repository | Reutilizado sin cambio por BE-01/BE-03. |
| DocuArchiCore | OpenSpec, pruebas, E2E y documentacion. |

La API recibe radicado origen, plantilla origen, plantilla destino, tipo y modo. Con esos datos carga el detalle real del radicado origen, carga la estructura visible de la plantilla destino, cruza campos por nombre canonico, excluye campos operativos y retorna un payload para que frontend lo aplique con confirmacion.

No hay persistencia ni mutacion de radicados en este endpoint.

# Resumen

## SCRUM

SCRUM-391 corrige el preview de copia de datos de Consulta Previa creado en
SCRUM-353.

## Objetivo

Entregar una referencia tipada opcional para los campos especiales `remitente`
y `destinatario`, sin cambiar el contrato de entrada ni el comportamiento de
los campos normales.

## Endpoint

`POST /api/radicacion/consulta-previa/copiar-datos`.

## Repos

`MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` y
`DocuArchiCore`. `DocuArchi.Api` conserva su controller y registros existentes.

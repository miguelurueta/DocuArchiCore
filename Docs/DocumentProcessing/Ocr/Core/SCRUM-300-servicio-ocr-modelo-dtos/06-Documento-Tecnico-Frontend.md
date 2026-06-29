# Documento Tecnico Frontend

No aplica consumo frontend directo.

Este SCRUM no crea endpoint HTTP ni modifica contratos UI. El frontend no debe enviar `id` de perfil OCR ni rutas de binarios. Cualquier seleccion funcional futura debe entrar por Document Processing, no por OCR directo.

## Impacto UI

- No hay formularios nuevos.
- No hay rutas nuevas.
- No hay permisos frontend nuevos.
- No hay ejemplos `fetch` porque no existe API publica para consumir.

## Restriccion

Si en un prompt posterior se expone administracion OCR, debera documentarse como API separada con permisos `RA_OCR_CONFIG_ADMIN` y contratos `AppResponses<T>`.

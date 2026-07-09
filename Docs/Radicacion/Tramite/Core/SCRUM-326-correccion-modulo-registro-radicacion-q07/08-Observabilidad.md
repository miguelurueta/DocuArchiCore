# Observabilidad

## Datos Permitidos

- `requestId`
- `idUsuarioGestion`
- `idPlantilla`
- `tipoPlantillaRadicado`
- `tipoModuloRadicacion`
- `moduloRegistro` normalizado: `RADICACION`
- `descripcionTipoRadicacion` como metadata funcional, no como modulo tecnico
- `errorCode`

## Datos Prohibidos

- JWT
- Passwords
- Connection strings
- SQL con valores sensibles
- Payload completo con datos personales
- Contenido documental

## Estado SCRUM-326

No se agregan logs nuevos. El cambio evita que el error tecnico Q07 se produzca por usar la modalidad funcional como modulo tecnico.


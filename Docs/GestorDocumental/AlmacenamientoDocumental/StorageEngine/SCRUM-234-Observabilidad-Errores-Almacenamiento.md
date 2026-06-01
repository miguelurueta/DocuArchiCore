# SCRUM-234 Observabilidad Errores Almacenamiento

## Objetivo

Correlacionar errores de almacenamiento por `requestId`, `errorCode`, fase y usuario sin exponer detalles sensibles en la respuesta HTTP.

## Campos obligatorios en logs

| Campo | Uso |
|---|---|
| `requestId` | Correlacion E2E |
| `usuarioId` | Usuario autenticado interno |
| `nombreGabinete` | Gabinete afectado |
| `fase` | Controller, Validation, Transaction, FileSystem, Xml, Compensation |
| `errorCode` | Codigo `STO-*` |
| `metaStatus` | Status usado por frontend |
| `durationMs` | Duracion hasta el fallo |

## Niveles

| Nivel | Evento |
|---|---|
| Information | Inicio y exito de almacenamiento |
| Warning | Validacion, feature flag, upload temporal invalido |
| Error | DB, FS, XML, compensacion, inesperado |

## Troubleshooting por codigo

| Codigo | Revision soporte |
|---|---|
| `STO-AUTH-*` | Revisar JWT, claims, sesion y usuario |
| `STO-VAL-*` | Revisar payload y validaciones de gabinete |
| `STO-TMP-*` | Revisar upload temporal, chunks y ownership del archivo |
| `STO-BIZ-*` | Revisar configuracion funcional: TRD, expediente, extension |
| `STO-DB-*` | Revisar logs DB/transaccion por requestId |
| `STO-FS-*` | Revisar permisos y disponibilidad de rutas |
| `STO-XML-*` | Revisar escritura XML/indice expediente |
| `STO-COMP-*` | Revisar auditoria/compensacion |
| `STO-UNEXPECTED-*` | Revisar excepcion completa en logs |

## Seguridad

Los logs pueden contener detalle tecnico completo. La respuesta HTTP solo puede contener diagnostico resumido, codigo, fase y `requestId`.

# REAL-02 — Resultado consolidado con datos reales

**Resultado: parcial; metadatos de validación dinámica pendientes.**

Empresa 2, módulo 12, alias DA, base docuarchi. API SCRUM-496 en proceso local propio.

| Verificación | Resultado |
|---|---|
| HTTP listaPlantilla | 200, success=true |
| Plantilla documental | 67 / RAD_GESTION |
| Controles devueltos | 13: ocho fijos y cinco dinámicos |
| Cinco campos dinámicos vs BD | Nombre, tipo, etiqueta y sección coinciden |
| Otras plantillas | No aparecen controles de otra plantilla |
| Metadato de destino dinámico | No coincide con la relación configurada |

## Hallazgo

El script activo 794, origen REMITENTE_COR, relaciona IDENTIFICACION con IDENTIFICACION_REMITENTE. La respuesta devuelve validacionDinamicaDestino=false, disable_campo=0 e idScriptOrigen=0 para ese destino.

Se localizó la condición que descarta el destino porque su nombre difiere del campo origen. El helper ConstruirMetadataDestinosValidacionDinamica es idéntico al commit base anterior a SCRUM-496; se registra como inconsistencia preexistente, sin cambiar código ni datos durante esta prueba.

TipoRadicado.ComportamientoCampo=null coincide con el baseline y con el tipo string|null de React. La primera aserción demasiado estricta y su arnés se conservan; no constituye un defecto nuevo de la API.

Configuración, consecutivos y conteos de documentos/estados permanecieron iguales durante los GET. No se sembraron filas.

[Respuesta proyectada y comprobaciones](02-listaPlantilla-2026-11-12T12-16-54-207Z.md).
[Relaciones de validación consultadas](02-metadatos-validacion-2026-11-12T12-19-26-085Z.json).
[Revisión de causa](02-revision-causa.json).
[Resumen JSON](02-Resultado-Consolidado.json).

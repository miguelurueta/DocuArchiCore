# REAL-02 — Resultado consolidado

**APROBADA para estructura y metadatos de la API.** HTTP200 en 157ms; 13 controles; 34 comprobaciones aprobadas. Empresa2, módulo12, aliasDA, base local docuarchi, plantilla67 RAD_GESTION. Login real y proceso propio de API completa en Production; no certifica IIS.

El mismo arnés reforzado reprodujo el fallo con el código anterior y pasó tras la corrección del servicio, commit `44e36128a77e8bb584fcbbaa0aae546ff0f67141`. Los dos reportes conservan el mismo SHA256 del arnés. Se retiró la igualdad incorrecta entre nombres de control origen y destino; se mantienen scripts activos, destinos vacíos omitidos y contrato HTTP.

| Metadato de IDENTIFICACION_REMITENTE | Antes | Después |
|---|---|---|
| validacionDinamicaDestino | false | true |
| validacionDinamicaOrigen | null | REMITENTE_COR |
| idScriptOrigen | 0 | 794 |
| disable_campo | 0 | 1 |

La relación real mapea la columna IDENTIFICACION de la plantilla de validación hacia IDENTIFICACION_REMITENTE. El control que la origina es REMITENTE_COR. El contraste independiente de BD y respuesta HTTP valida los tres papeles.

Configuración, relaciones, consecutivos y conteos de documentos/estados iguales antes/después. El arnés no ejecuta SQL de escritura ni crea fixtures. El login conserva sus efectos ordinarios de autenticación. El proceso propio se detuvo al finalizar.

- [Resultado posterior](02-listaPlantilla-2026-11-12T12-48-30-531Z.md) y [JSON](02-listaPlantilla-2026-11-12T12-48-30-531Z.json).
- [Fallo previo con el mismo arnés](02-listaPlantilla-2026-11-12T12-43-45-463Z.md).
- [Resultado histórico anterior](02-Resultado-Consolidado-antes-correccion.md).
- [Commit, compilación y binario](02-entrega-correccion-local.json).

Pendiente **FE-REAL-02**: seleccionar remitente real en navegador, verificar identificación asignada/bloqueada, limpiar o cambiar origen y verificar limpieza/desbloqueo. Las pruebas unitarias y este GET no cierran esa tarea. La API conserva disable_campo=1 en la metadata; el frontend deja inicialmente editable un destino dinámico y aplica bloqueo al asignar.

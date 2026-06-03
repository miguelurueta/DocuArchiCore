# SCRUM-249 Auditoria LogDocuArchi

## Operacion

Cuando `DescOp` no llega en el request, el servicio registra `AGREGA GRAFO PDF`.

## CAMPOS

El JSON de `logdocuarchi.CAMPOS` incluye:

- modo `REEMPLAZO_PAGINAS_PDF_ANOTADAS`
- paginas reemplazadas
- ids temporales por pagina
- `rutaTemporalId` raiz cuando llega por compatibilidad
- `rutaTemporalIds` distintos usados por las paginas
- ruta preparada
- ruta de respaldo
- hashes anterior y nuevo
- tamanos
- total de paginas
- `requestId`
- `passwordOriginalSuministrado`: booleano que indica si el request trajo password para abrir el PDF original protegido.
- `pdfFinalReencriptado`: booleano que indica si el PDF preparado/final fue escrito cifrado con la clave transitoria.
- anti-desfase: `sourceDocumentHashSuministrado`, `sourceDocumentHashValidated`, `sourcePageGeometryValidated` y `sourcePageFingerprintValidated` como booleanos derivados.
- `resumenUsuario`: texto corto en lenguaje funcional para soporte.
- `xmlResumen`: XML derivado, embebido como string dentro del JSON, para vistas de soporte o transformaciones posteriores.

El valor de `OriginalPdfPassword` nunca se registra en `logdocuarchi.CAMPOS`.

`pdfFinalReencriptado=true` significa que la API conservo funcionalmente la proteccion por password en el PDF final. No significa que se haya copiado byte a byte el diccionario de cifrado original ni sus permisos exactos.

La validacion anti-desfase no guarda imagenes renderizadas ni capturas de pagina en auditoria. Solo guarda indicadores derivados. El hash recibido por request se usa para comparar contra el archivo fisico actual, pero no se persiste en `CAMPOS`.

Decision de interpretacion:

- `CAMPOS` se conserva como JSON porque ya es la estructura persistida y consultable tecnicamente.
- No se reemplaza por XML completo para no romper lectores existentes.
- Para usuarios de soporte, `resumenUsuario` explica el cambio en lenguaje normal.
- Para consumidores que necesiten formato XML, `xmlResumen` contiene una representacion derivada y no sensible del mismo evento.

Ejemplo conceptual de `archivosTemporalesPdf`:

```json
[
  {
    "pageNumber": 2,
    "rutaTemporalId": "usr_141_page2",
    "archivoTemporalId": "af_page2.pdf"
  },
  {
    "pageNumber": 5,
    "rutaTemporalId": "usr_141_page5",
    "archivoTemporalId": "af_page5.pdf"
  }
]
```

## Fallas hibridas

Si el archivo fisico fue reemplazado pero falla la auditoria, el servicio registra log critico con `requestId`, documento, gabinete y fase.

## Evidencia E2E

La corrida real de SCRUM-249 para `Contabil / 16170`, paginas `2-14`, genero `requestId`:

```text
d894f21f64954fc5b47dafbdfb977f3f
```

La verificacion contra `logdocuarchi` encontro:

| Campo | Valor |
| --- | --- |
| Id_log_docuarchi | 53421 |
| id_tran | 16170 |
| desc_op | AGREGA GRAFO PDF |
| GABINETE | Contabil |
| MODULO_REGISTRO | DOCUARCHI |
| CAMPOS contiene requestId | true |

Evidencia completa: `SCRUM-249-Evidencia-E2E.md`.

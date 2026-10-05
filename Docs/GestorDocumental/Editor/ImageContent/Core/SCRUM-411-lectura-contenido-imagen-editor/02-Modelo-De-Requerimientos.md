# SCRUM-411 — Modelo de requerimientos

## Objetivo

Recuperar bytes de imágenes del editor sin convertir UID en URL pública.

## Actores

- Usuario autenticado de una empresa.
- Frontend Tiptap mediante cliente Axios autenticado.
- API, service, repository y base empresarial.

## Precondiciones

- JWT válido con `defaulalias` validable.
- UID GUID generado por upload.
- Imagen activa almacenada en DB para un éxito.

## Postcondiciones

- En éxito se entregan exactamente los bytes persistidos y MIME permitido.
- No se muta imagen, vínculo, documento ni estado.
- En error no se revela detalle técnico ni existencia en otra empresa.

## Reglas

- Sólo UID, empresa del claim, `DeletedAt IS NULL`, storage `db`, bytes no vacíos y PNG/JPEG/WebP.
- Cero filas/eliminada: 404; duplicidad/integridad: 500; storage no DB: 409; BD: 500.
- ETag no autoriza y se evalúa después de todas las validaciones.

## Flujo

Frontend envía UID y Bearer; controller valida claim; service normaliza UID; repository consulta la base empresarial; service valida integridad; controller devuelve binario/304 o error seguro.

## Criterios

- Ruta/verbo/autorización exactos.
- Bytes, MIME, longitud y headers exactos.
- Errores catalogados con requestId.
- Pruebas focales y regresión Editor en verde.

## Fuera De Alcance

Range, Base64, URL pública, filesystem/redirect, nueva tabla/índice, cambio de upload/full-save/resolve y autorización documental nueva.

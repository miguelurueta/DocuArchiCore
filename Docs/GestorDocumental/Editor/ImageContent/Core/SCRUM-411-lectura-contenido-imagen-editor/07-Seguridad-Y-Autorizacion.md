# SCRUM-411 — Seguridad y autorización

## Frontera

JWT válido + `defaulalias` validado + base de la empresa + UID opaco. El alias nunca se acepta desde route/query/body y no se buscan UIDs en otras empresas.

## Controles

- `[Authorize]` en el controller.
- Eliminada e inexistente son indistinguibles (`404`).
- ETag se evalúa sólo después de autenticar y validar la fila.
- Sólo storage `db` y MIME PNG/JPEG/WebP.
- `nosniff`, CSP sandbox y cache privada con revalidación.
- Errores sanitizados; logs sin bytes, token, alias, UID completo, SQL o rutas.

## Riesgo residual aceptado en v1

No se encontró una autorización por recurso reutilizable que permita el período entre upload y full-save. Dentro de una empresa, conocer el UID permite solicitar una imagen activa. Se recomienda diseñar por separado propietario/estado temporal y autorización documental antes de endurecer esta frontera.

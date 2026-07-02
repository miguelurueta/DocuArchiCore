# Modelo De Requerimientos

Objetivo funcional: permitir que Office Extraction genere salidas documentales y artefactos auditables por perfil.

Actores: Document Processing interno, operador tecnico, auditor.

Precondiciones:
- Document Processing resolvio ruta fisica segura.
- Existe `officeJobId`.
- Perfil Office define `output_document_mode`.

Postcondiciones:
- Si conversion aplica y es exitosa, existe archivo convertido y descriptor interno.
- Siempre que haya intento de conversion se conserva manifiesto.
- Fallos de conversion conservan logs diagnosticos.

Reglas de negocio:
- `none` no genera PDF/PDF-A.
- `pdf` requiere converter disponible.
- `pdfa` no puede marcar exito sin validador PDF/A.
- No se invoca OCR.
- No se ejecutan macros.

Casos de uso:
- Resolver conversion deshabilitada.
- Detectar LibreOffice no disponible.
- Registrar PDF/A no disponible.
- Resolver retencion de artefactos de fallo.

Fuera de alcance:
- API publica Office.
- OCRmyPDF, Tesseract u OCR.
- Persistencia adicional fuera de `ra_office_*`.

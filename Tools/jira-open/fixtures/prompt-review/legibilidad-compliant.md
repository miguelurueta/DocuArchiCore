## LEGIBILIDAD DE FUNCIONES
LEG-NORMA: Aplicar LEG-01 a LEG-08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.
LEG-NOMBRES: Exigir nombres descriptivos en espanol, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.
LEG-ALCANCE: Aplicar a funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del historico intacto.
LEG-XML: Documentar con XML util encima de metodos publicos y privados, interfaces y constructores incluidos primarios. Exigir summary del proposito, param reales no vacios y returns significativo cuando aplica; describir errores y efectos reales cuando pertinente.
LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio.
LEG-EVIDENCIA: Exigir inspeccion del codigo y registrar revision semantica por miembro y hash SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita el significado del codigo.

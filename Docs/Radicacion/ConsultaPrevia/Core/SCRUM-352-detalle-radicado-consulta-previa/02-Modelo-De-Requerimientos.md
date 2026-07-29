# Modelo De Requerimientos

Objetivo: permitir consultar el detalle completo vertical de un radicado de Consulta Previa.

Actores:
- Usuario autenticado de radicacion.
- Frontend React que consume la grilla SCRUM-351.

Precondiciones:
- JWT valido.
- Claims `defaulalias` y `usuarioid`.
- Plantilla con metadata visible.
- Radicado existente en `rad_gestion`.

Postcondiciones:
- El usuario obtiene campos visibles ordenados.
- No se modifica ningun dato.
- No se entregan documentos ni binarios.

Flujo principal:
1. Frontend toma `radicado`, `idPlantilla` y `tipo` desde la fila de SCRUM-351.
2. Llama el endpoint de detalle.
3. Backend valida claims y request.
4. Service obtiene estructura de campos.
5. Repository consulta `rad_gestion`.
6. Service retorna campos verticales y acciones disponibles.

Reglas:
- Campos dinamicos salen de metadata visible.
- Campos destacados solo se marcan si existen.
- No se devuelven documentos.
- No se ejecutan mutaciones.

Criterios:
- 200 para detalle exitoso.
- 400 para request invalido.
- 401 sin token.
- 404 para radicado inexistente.
- 500 sanitizado para errores tecnicos.

Fuera De Alcance:
- Documentos del radicado.
- Copiar datos.
- Anexar expediente.
- Relacionar radicados.

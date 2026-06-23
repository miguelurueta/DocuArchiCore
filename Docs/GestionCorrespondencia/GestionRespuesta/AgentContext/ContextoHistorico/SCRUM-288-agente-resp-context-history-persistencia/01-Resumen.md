# SCRUM-288 - Persistencia read model contexto historico

## Objetivo

Implementar la base de persistencia del read model de contexto historico para evitar consultas online sobre todo el historico de `ra_respuesta_radicado` y documentos asociados.

## Alcance

- Modelos internos para tablas `ra_context_history_*`.
- Repositorios de persistencia y consulta focal para contexto, documentos, fragmentos, eventos, operaciones y checkpoints.
- Registro DI en el modulo `RespuestaHistoricalContext`.
- Ajuste SQL para cumplir restricciones de no almacenar texto documental completo en indice documental y exigir `operation_id` en eventos.

## Fuera de alcance

- No se crea endpoint nuevo.
- No se cambia contrato JSON existente.
- No se ejecuta backfill real.
- No se almacenan bytes, paths fisicos, secretos ni respuestas generadas por IA.


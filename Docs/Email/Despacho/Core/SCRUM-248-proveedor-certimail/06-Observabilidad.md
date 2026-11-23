# Diagnostico y limites

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

Etapas internas controladas: claim-certified-outbox, check-existing-certified-evidence, insert-certified-evidence y commit-certified-preparation. Un fallo de rollback queda como causa secundaria, preservando el fallo principal. La respuesta publica conserva textos fijos.

No se registran destinatarios, cuerpos ni conexiones. Un commit interrumpido no autoriza reenvio: la futura integracion debe reconciliar resultados inciertos con el estado persistido y la proteccion existente. La primitiva por si sola no resuelve recuperacion ni resultados remotos.

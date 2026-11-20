# Estados

```mermaid
flowchart TD
concept_start["Validar entrada y cancelacion [concept]"]
concept_attach["Sin adjuntos: manifiesto vacio / con adjuntos: conteo y nombres validos [concept]"]
concept_options["Credenciales presentes y limites validos [concept]"]
concept_mapping["NORMAL, AZURE_ACS, sin certificado; traza, remitente, destinatarios y cuerpos validos [concept]"]
concept_reject["No: rechazo permanente antes del SDK [concept]"]
concept_send["Si: una invocacion SDK, timeout vinculado, retries cero [concept]"]
concept_result["Id presente, sin controles, maximo 150 [concept]"]
concept_accepted["Si: Success y ProviderMessageId; aceptacion solamente [concept]"]
concept_unknown["Excepcion o Id invalido: propagar; Worker ENVIO_INCIERTO [concept]"]
concept_start --> concept_attach
concept_attach -->|Valido| concept_options
concept_attach -->|Invalido| concept_reject
concept_options -->|Validas| concept_mapping
concept_options -->|Invalidas| concept_reject
concept_mapping -->|Valido| concept_send
concept_mapping -->|Invalido| concept_reject
concept_send --> concept_result
concept_send -->|Excepcion| concept_unknown
concept_result -->|Si| concept_accepted
concept_result -->|No| concept_unknown
```

Trazabilidad: nodos y firmas en `../diagram-contract.json`; rutas en el inventario.

# Secuencia

```mermaid
sequenceDiagram
  actor U as Cliente
  participant API
  participant S as Servicio
  participant R as Repositorio
  participant DB as MySQL
  U->>API: POST cierre y llave
  API->>S: Identidad confiable y solicitud
  S->>R: Comando y predicado puro
  R->>DB: BEGIN, topología, locks de usuario y estado
  R->>DB: Consultar intención bajo lock
  alt COMPLETED compatible y autorizado
    R->>DB: Liberar transacción de lectura
    R-->>S: Resultado original con Replayed
  else Cierre nuevo
    R->>DB: Lock tipo documental, revalidar y reservar
    R->>DB: UPDATE condicional, INSERT auditoría, COMPLETED
    R->>DB: COMMIT o ROLLBACK ante error
    R-->>S: Resultado o fallo tipado
  end
  S-->>API: AppResponses correlacionado
  API-->>U: HTTP y JSON
```

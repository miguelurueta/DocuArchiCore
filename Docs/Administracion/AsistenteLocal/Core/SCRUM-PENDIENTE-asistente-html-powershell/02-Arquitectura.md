# Arquitectura e integración local

Referencias de revisión: [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md),
[LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y
[ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md).
La revisión documental contrasta PS/HTML/JS con estas fuentes. No adopta el marcador
`documentation-local-policy: v1`, cuyo validador Roslyn no soporta estos lenguajes,
ni emite un PASS de ese validador. No se añade C# productivo. El dictamen manual
queda limitado a las fuentes, contratos y evidencia de esta herramienta.

## Componentes

```mermaid
flowchart LR
  O[Operador Windows] --> H[HTML y JavaScript nativo]
  H -->|JSON: sesión y CSRF| L[HttpListener 127.0.0.1]
  L --> V[Validación y diagnóstico seguro]
  V --> C[Catálogo SELECT parametrizado]
  C -->|MySql.Data aprobado| B[(MySQL: consultas SELECT)]
  V --> P[Plan y snapshot en memoria]
  P --> G[Generador SQL y reporte HTML]
  G --> F[Carpeta privada: paquete completo]
  F --> D[DBA: revisión y aplicación manual]
  D -->|Otra cuenta y otro cliente| B
```

No hay dependencia de la API, su DI, solución, configuración ni bin/obj. Las cuatro
exclusiones del SDK Web impiden que la herramienta viaje en el producto publicado.
Node, Docker y Playwright son herramientas opcionales de QA, nunca del operador.

La cuenta por defecto exige privilegios de lectura. La excepción root autorizada
en configuración privada solo aplica a loopback y a CURRENT_USER() root. El
servidor continúa usando el catálogo SELECT, sin DML/DDL ni scripts del cliente.
`readOnly` describe los permisos de la cuenta; `queryOnly` describe las operaciones
del asistente. Root no se presenta como una cuenta carente de escritura.

## Secuencia de planificación/exportación

```mermaid
sequenceDiagram
  actor Operador
  participant HTML
  participant Servidor as PowerShell local
  participant MySQL as MySQL SELECT
  participant Disco as Carpeta privada
  Operador->>HTML: Abrir enlace de un uso
  HTML->>Servidor: POST /local/session
  Servidor-->>HTML: Cookie HttpOnly y CSRF
  HTML->>Servidor: POST /local/planes
  Servidor->>MySQL: Privilegios, esquema y snapshot corto coherente
  MySQL-->>Servidor: Filas reales y metadatos
  Servidor-->>HTML: Plan, fingerprint, árbol e impacto
  Operador->>HTML: Revisar y confirmar
  HTML->>Servidor: POST /local/paquetes
  Servidor->>MySQL: Relectura de snapshot
  alt Estado cambiado
    Servidor-->>HTML: HTTP 409 y RequestId
  else Estado equivalente
    Servidor->>Disco: Staging, hashes y movimiento atómico
    Servidor-->>HTML: IDs de descarga, sin rutas locales
  end
```

## Flujo y decisiones

```mermaid
flowchart TD
  I[Conexión aprobada] --> R{Recorrido}
  R -->|Nuevo menú| M[Validar padre, ruta, permiso y perfil]
  R -->|OCR completo| O[Componer preset y reutilizar equivalentes]
  R -->|Asignar perfil| A[Resolver usuario y estado de asignación]
  R -->|Verificar| V[Consultar usuario y perfil sin propuestas]
  M --> P[Plan ligado a sesión y snapshot]
  O --> P
  A --> P
  P --> ID{Reservas completas}
  ID -->|No| B[Borrador con DML deshabilitado]
  ID -->|Sí| E[Paquete para revisión DBA]
  B --> D[Entrega manual de archivos]
  E --> D
  D --> T[Ensayo con ROLLBACK]
  T --> C[DBA repite copia completa con COMMIT si aprueba]
  C --> V
  V --> F[Pendiente, coincidente o divergente]
```

## Datos y relaciones

```mermaid
erDiagram
  remit_dest_interno ||--o{ adm_usuario_perfil : usuario
  adm_perfil ||--o{ adm_usuario_perfil : asignacion
  adm_perfil ||--o{ adm_perfil_permiso : concede
  adm_permiso ||--o{ adm_perfil_permiso : permiso
  adm_permiso ||--o{ adm_menu_permiso : entrada
  ra_menu_principal ||--o{ adm_menu_permiso : nodo
  ra_menu_principal ||--o{ ra_menu_principal : IdPadre_logico
```

Las auditorías `*_por` referencian identidades existentes. No se crean tablas ni
usuarios. Se comprueban PK, FK necesarias, códigos únicos, columnas, tipos y motores
InnoDB. `ValueNode` duplicado bloquea la lectura, aunque el esquema histórico no
tenga índice único. El snapshot incluye solo los campos de identidad de los dos
actores, no un volcado de usuarios ni datos personales adicionales.

## Contrato HTTP

| Método y ruta | Entrada | Salida/función |
|---|---|---|
| GET / | Sin datos | Único HTML fijo |
| POST /local/session | secretoInicio | csrfToken y cookie de sesión |
| GET /local/conexiones | Cookie | provider y connections con metadatos seguros |
| POST /local/consultas | connectionId, operation, parameters | Catálogo paginado; total real |
| POST /local/planes | Recorrido y campos definidos | Plan público con revision/fingerprint |
| POST /local/paquetes | Plan, revisión, fingerprint, confirmaciones | Paquete y cuatro IDs de archivos |
| GET /local/paquetes/{id}/archivos/{fileId} | Cookie y enums de descarga | Bytes con SHA256 comprobado |
| POST /local/verificaciones | planId y revision | Estado y diferencias posteriores |

Contrato completo: [contrato-local.md](../../../../../openspec/changes/asistente-local-administracion-html-powershell/contrato-local.md).
Solo existe `127.0.0.1`; no hay CORS, SQL libre, DSN HTTP, rutas elegidas por el
cliente o endpoint de aplicación. Los POST exigen Origin exacto, JSON y CSRF, salvo
el bootstrap que exige secreto de un uso. Los GET de datos exigen cookie; un Origin
presente siempre debe coincidir. Host también debe coincidir exactamente.

El límite de cuerpo es 64 KiB, consulta 15 s, página 200, snapshot 20 000 filas por
tabla, paquete 10 MiB, sesión 30 min y plan 15 min. Alcanzar un límite no se presenta
como catálogo completo. Las consultas usan una transacción corta RepeatableRead;
no bloquean filas para una sesión de planificación prolongada.

`success/message/data/errors/meta` es el envelope JSON. `meta.RequestId` coincide
con la cabecera `X-Request-Id` y el log. Los códigos y detalles técnicos proceden de
un catálogo cerrado; una causa desconocida deja esos campos en null. La excepción
original y los fallos secundarios se conservan separados en memoria, sin registrar
mensajes crudos. El comportamiento es igual bajo Production.

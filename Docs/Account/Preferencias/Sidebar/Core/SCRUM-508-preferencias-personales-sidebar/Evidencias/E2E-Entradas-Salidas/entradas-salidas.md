# SCRUM-508 — Entradas y salidas HTTP reales

Solicitudes y respuestas de una nueva ejecución del E2E backend. Contraseñas, tokens y cookies ocultos.

Intercambios HTTP registrados: 23. Resultado completo en resultado.json.

## 1. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:17.817Z. Duración: 89 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 401,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000001"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_UNAUTHORIZED",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPS5EH2RKB:00000001",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "auth",
        "Operation": "Autenticar",
        "TechnicalDetail": "Debe autenticarse para consultar o guardar sus preferencias."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_UNAUTHORIZED",
        "Message": "Debe autenticarse para consultar o guardar sus preferencias.",
        "UserMessage": "Debe autenticarse para consultar o guardar sus preferencias.",
        "Field": null
      }
    ]
  }
}
```

## 2. POST /api/accout/ValidaUserAplicacion

Inicio UTC: 2026-12-14T12:54:17.907Z. Duración: 347 ms.

**Entrada**

```json
{
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 1,
    "IdModulo": 1,
    "User": "scrum508_e2e_a",
    "Password": "[OCULTO]"
  }
}
```

**Salida observada**

```json
{
  "status": 400,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": false,
    "message": "Ups, esa contraseña no es válida.",
    "data": null,
    "meta": null,
    "errors": [
      {
        "Type": "Business",
        "Code": null,
        "Message": "Ups, esa contraseña no es válida.",
        "UserMessage": null,
        "Field": "User/Password"
      }
    ]
  }
}
```

## 3. POST /api/accout/ValidaUserAplicacion

Inicio UTC: 2026-12-14T12:54:18.255Z. Duración: 323 ms.

**Entrada**

```json
{
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 1,
    "IdModulo": 1,
    "User": "scrum508_e2e_a",
    "Password": "[OCULTO]"
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:14:18.5586844Z",
      "usuario": {
        "usuarioId": 1,
        "IdUsuarioWorkflow": 1,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 1,
        "IdUsuarioDa": 1,
        "login": "scrum508_e2e_a",
        "email": null,
        "nombre": "E2E 1",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "DA",
        "fechaLimiteAcceso": null,
        "claims": [],
        "permisos": []
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## 4. POST /api/accout/ValidaUserAplicacion

Inicio UTC: 2026-12-14T12:54:18.578Z. Duración: 275 ms.

**Entrada**

```json
{
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 1,
    "IdModulo": 1,
    "User": "scrum508_e2e_b",
    "Password": "[OCULTO]"
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:14:18.8512083Z",
      "usuario": {
        "usuarioId": 2,
        "IdUsuarioWorkflow": 2,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 2,
        "IdUsuarioDa": 2,
        "login": "scrum508_e2e_b",
        "email": null,
        "nombre": "E2E 2",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "DA",
        "fechaLimiteAcceso": null,
        "claims": [],
        "permisos": []
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## 5. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:18.853Z. Duración: 75 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 0,
      "updatedAt": null
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKB:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 6. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.272Z. Duración: 53 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "violet",
    "sidebarPattern": "school",
    "expectedRevision": 0
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000004"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "violet",
      "sidebarPattern": "school",
      "revision": 1,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 7. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.325Z. Duración: 24 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000004"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "violet",
      "sidebarPattern": "school",
      "revision": 1,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKB:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 8. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.350Z. Duración: 19 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000005"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 0,
      "updatedAt": null
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:00000005",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 9. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.369Z. Duración: 4 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "gray",
    "sidebarPattern": "none",
    "expectedRevision": 1,
    "usuarioId": 2
  }
}
```

**Salida observada**

```json
{
  "status": 400,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000005"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_INVALID",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPS5EH2RKB:00000005",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "request",
        "Operation": "ValidarSolicitud",
        "TechnicalDetail": "La solicitud de preferencias no es válida."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_INVALID",
        "Message": "La solicitud de preferencias no es válida.",
        "UserMessage": "La solicitud de preferencias no es válida.",
        "Field": null
      }
    ]
  }
}
```

## 10. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.374Z. Duración: 3 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "INVALID",
    "sidebarPattern": "none",
    "expectedRevision": 1
  }
}
```

**Salida observada**

```json
{
  "status": 400,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000006"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_INVALID",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPS5EH2RKA:00000006",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "request",
        "Operation": "ValidarSolicitud",
        "TechnicalDetail": "La solicitud de preferencias no es válida."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_INVALID",
        "Message": "La solicitud de preferencias no es válida.",
        "UserMessage": "La solicitud de preferencias no es válida.",
        "Field": null
      }
    ]
  }
}
```

## 11. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.377Z. Duración: 18 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000006"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "violet",
      "sidebarPattern": "school",
      "revision": 1,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKB:00000006",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 12. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.395Z. Duración: 27 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "lightBlue",
    "sidebarPattern": "geometry",
    "expectedRevision": 1
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000007"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "lightBlue",
      "sidebarPattern": "geometry",
      "revision": 2,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:00000007",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 13. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.423Z. Duración: 28 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "white",
    "sidebarPattern": "nature",
    "expectedRevision": 1
  }
}
```

**Salida observada**

```json
{
  "status": 409,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000007"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_CONFLICT",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPS5EH2RKB:00000007",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "transaction",
        "Operation": "GuardarPreferencia",
        "TechnicalDetail": "La preferencia cambió. Consulte su estado antes de guardar de nuevo."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_CONFLICT",
        "Message": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "UserMessage": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "Field": null
      }
    ]
  }
}
```

## 14. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.451Z. Duración: 22 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000008"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "lightBlue",
      "sidebarPattern": "geometry",
      "revision": 2,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:00000008",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 15. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.474Z. Duración: 42 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "sky",
    "sidebarPattern": "documents",
    "expectedRevision": 2
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000008"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKB:00000008",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 16. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.474Z. Duración: 41 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "gray",
    "sidebarPattern": "technology",
    "expectedRevision": 2
  }
}
```

**Salida observada**

```json
{
  "status": 409,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKC:00000001"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_CONFLICT",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPS5EH2RKC:00000001",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "transaction",
        "Operation": "GuardarPreferencia",
        "TechnicalDetail": "La preferencia cambió. Consulte su estado antes de guardar de nuevo."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_CONFLICT",
        "Message": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "UserMessage": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "Field": null
      }
    ]
  }
}
```

## 17. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.516Z. Duración: 21 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:00000009"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:00000009",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 18. PUT /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.537Z. Duración: 25 ms.

**Entrada**

```json
{
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "white",
    "sidebarPattern": "nature",
    "expectedRevision": 0
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKB:00000009"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "white",
      "sidebarPattern": "nature",
      "revision": 1,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKB:00000009",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 19. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:19.562Z. Duración: 20 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5EH2RKA:0000000A"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5EH2RKA:0000000A",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 20. POST /api/accout/ValidaUserAplicacion

Inicio UTC: 2026-12-14T12:54:20.621Z. Duración: 550 ms.

**Entrada**

```json
{
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 1,
    "IdModulo": 1,
    "User": "scrum508_e2e_a",
    "Password": "[OCULTO]"
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:14:21.1299784Z",
      "usuario": {
        "usuarioId": 1,
        "IdUsuarioWorkflow": 1,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 1,
        "IdUsuarioDa": 1,
        "login": "scrum508_e2e_a",
        "email": null,
        "nombre": "E2E 1",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "DA",
        "fechaLimiteAcceso": null,
        "claims": [],
        "permisos": []
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## 21. POST /api/accout/ValidaUserAplicacion

Inicio UTC: 2026-12-14T12:54:21.171Z. Duración: 220 ms.

**Entrada**

```json
{
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 1,
    "IdModulo": 1,
    "User": "scrum508_e2e_b",
    "Password": "[OCULTO]"
  }
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:14:21.3896762Z",
      "usuario": {
        "usuarioId": 2,
        "IdUsuarioWorkflow": 2,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 2,
        "IdUsuarioDa": 2,
        "login": "scrum508_e2e_b",
        "email": null,
        "nombre": "E2E 2",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "DA",
        "fechaLimiteAcceso": null,
        "claims": [],
        "permisos": []
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## 22. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:21.391Z. Duración: 84 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5FC218C:00000002"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5FC218C:00000002",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## 23. GET /api/account/me/preferencias/sidebar

Inicio UTC: 2026-12-14T12:54:21.476Z. Duración: 19 ms.

**Entrada**

```json
{
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

**Salida observada**

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPS5FC218B:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "white",
      "sidebarPattern": "nature",
      "revision": 1,
      "updatedAt": "2026-12-14T12:54:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPS5FC218B:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

# Diagramas del cambio

Alcance requerido: cuatro vistas manuales para sesión local. Los nombres de código se contrastaron con los archivos indicados en el inventario. Actor navegador externo: operador que inicia/recarga; conceptos: memoria de sesión y contrato HTTP, que no son clases. No representan llamadas a APIs productivas ni DB.

## Flujo de recarga

```mermaid
flowchart TD
  external_operador["Operador recarga F5 [external]"] --> code_inicio["inicioSesionLocal [code]"]
  code_inicio --> concept_fragmento{"¿Hay secreto en fragmento? [concept]"}
  concept_fragmento -->|Sí| code_inicio_post["solicitar /local/session con secretoInicio [code]"]
  concept_fragmento -->|No| code_recuperar_post["solicitar /local/session con reanudar true [code]"]
  code_inicio_post --> code_resolver["Resolver-PeticionAsistente [code]"]
  code_recuperar_post --> code_resolver
  code_resolver --> code_sesion["Obtener-SesionAsistente en recuperación [code]"]
  code_sesion --> concept_resultado{"Cookie vigente de ese puerto [concept]"}
  concept_resultado -->|Sí| code_validar["validarEditor espera inicialización [code]"]
  concept_resultado -->|No| concept_reiniciar["Mostrar que debe iniciar nuevamente [concept]"]
```

## Secuencia de recuperación

```mermaid
sequenceDiagram
  actor external_operador as Operador [external]
  participant code_inicio as inicioSesionLocal [code]
  participant code_solicitar as solicitar [code]
  participant code_resolver as Resolver-PeticionAsistente [code]
  participant code_sesion as Obtener-SesionAsistente [code]
  external_operador->>code_inicio: F5 sin fragmento
  code_inicio->>code_solicitar: solicitar('/local/session', {reanudar:true})
  code_solicitar->>code_resolver: Resolver-PeticionAsistente($Estado, $Contexto)
  Note over code_resolver: Host y Origin exactos, JSON cerrado
  code_resolver->>code_sesion: Obtener-SesionAsistente($Estado, $Peticion)
  code_sesion-->>code_resolver: sesión vigente o excepción controlada
  code_resolver-->>code_solicitar: HTTP JSON + Set-Cookie + X-Request-Id
  code_solicitar-->>code_inicio: data con mismo csrfToken o Error
  Note over code_inicio: validarEditor espera esta promesa
```

## Componentes y dependencias

```mermaid
flowchart LR
  code_html["asistente.html: inicioSesionLocal, solicitar [code]"] --> code_servidor["ServidorLocal.ps1: Resolver-PeticionAsistente [code]"]
  code_plantillas["plantillas.js: validarEditor [code]"] --> code_html
  code_servidor --> code_cookie["Obtener-NombreCookieSesionAsistente [code]"]
  code_servidor --> code_estado["Obtener-SesionAsistente [code]"]
  code_servidor --> code_diagnostico["Diagnostico.ps1: Crear-RespuestaAsistente y Registrar-OperacionAsistente [code]"]
```

## Estado y datos

```mermaid
flowchart LR
  external_cookie["Cookie HttpOnly por puerto del navegador [external]"] --> code_buscar["Obtener-SesionAsistente [code]"]
  concept_estado["Estado.sessions: id, csrf, expires en memoria [concept]"] --> code_buscar
  code_buscar --> concept_vigente{"¿Existe y no ha vencido? [concept]"}
  concept_vigente -->|Sí| concept_renovar["Renovar expires a UTC + 30 min [concept]"]
  concept_renovar --> code_respuesta["Crear-RespuestaAsistente: mismo CSRF [code]"]
  concept_vigente -->|No| code_fallo["Lanzar-FalloAsistente SESSION_REQUIRED [code]"]
  code_fallo --> code_error["Crear-RespuestaAsistente: 401 sanitizado [code]"]
```

Diagrama de estado y componentes sustituyen vistas de clases C# para este alcance PS/JS. Comprobación manual, sin atribuir certificación del validador DOC/Roslyn.

# Inventario y casos de interacción

Repositorio DocuArchiCore, fuente `Tools/administracion-local/asistente.html`, clases/interfaces C# no aplica. No cambios en plantillas.js o servidor. Contexto: solicitar, mostrarError/estado, sesionLista/csrf y POST /local/session actual. Tipos observados de JS dinámico, sin firma TypeScript.

| Tipo | Nombre exacto | Parámetros/tipos | Retorno observado | Finalidad/dependencias |
|---|---|---|---|---|
| Función nueva | registrarActividadSesion | evento: Event | undefined | Guarda Date.now solo con evento confiable y documento visible |
| Función async nueva | renovarSesionSiHayActividad | Ninguno | Promise | Comprueba actividad, intervalo, sesión e intento único; usa solicitar existente; maneja 401/red sin repetir operaciones |
| Estado nuevo | ultimaActividadSesion | No aplica | number | Última interacción confiable visible |
| Estado nuevo | ultimaRenovacionSesion | No aplica | number | Último inicio/intentona, limita frecuencia incluso ante fallo de red |
| Estado nuevo | renovacionSesionEnCurso | No aplica | boolean | Evita renovaciones concurrentes |
| Inicializador modificado | inicioSesionLocal (IIFE async) | Ninguno | Promise | Al iniciar correctamente guarda momento inicial de renovación; resto del contrato intacto |
| Callbacks nuevos | listeners document y setInterval | Evento en listener; ninguno en timer | undefined | Listener registra actividad; timer cada 60s llama función sin generar rechazos no manejados |

UC-01: operador con sesión activa edita formulario visible; se renueva con el mismo CSRF/cookie y campos. UC-02: ventana abandonada/oculta no renueva; puede vencer conforme a política existente. UC-03: servidor rechaza renovación 401; se detiene, conserva campos y explica nuevo inicio. UC-04: petición pendiente no se duplica; error de red mantiene servidor como autoridad y no dispara operaciones de negocio.

Autorización: se reutiliza cookie vigente y Origin/Host exactos del endpoint existente; no crea sesión anónima ni usa bootstrap consumido. Sin nuevos DTO/endpoints. Exclusiones: timeout/almacenamiento del servidor, credenciales/DB, SQL, otras funcionalidades y repos hermanos. Revisión semántica manual de estas funciones/estado, no de todo el repositorio.

## Flujo

```mermaid
flowchart TD
 code_timer["setInterval 60s [code]"] --> code_renovar["renovarSesionSiHayActividad [code]"]
 code_renovar --> concept_condicion{"Visible, activa, intervalo y sin petición pendiente [concept]"}
 concept_condicion -->|Sí| code_solicitar["solicitar /local/session reanudar [code]"]
 concept_condicion -->|No| concept_esperar["Sin tráfico [concept]"]
 code_solicitar -->|401| concept_reinicio["Detener y explicar reinicio, conservar campos [concept]"]
```

## Secuencia

```mermaid
sequenceDiagram
 actor external_operador as Operador [external]
 participant code_registrar as registrarActividadSesion [code]
 participant code_renovar as renovarSesionSiHayActividad [code]
 participant external_servidor as Servidor local existente [external]
 external_operador->>code_registrar: Evento confiable en documento visible
 code_renovar->>code_renovar: Comprobar intervalo y actividad
 code_renovar->>external_servidor: POST /local/session {reanudar:true}
 external_servidor-->>code_renovar: Mismo CSRF o error HTTP
```

## Componentes

```mermaid
flowchart LR
 code_actividad["registrarActividadSesion [code]"] --> code_estado["ultimaActividadSesion [code]"]
 code_estado --> code_renovar["renovarSesionSiHayActividad [code]"]
 code_renovar --> code_solicitar["solicitar [code]"]
 code_solicitar --> external_http["Endpoint existente, sin cambios [external]"]
```

## Estados

```mermaid
flowchart LR
 concept_lista["Sesión lista [concept]"] -->|Actividad elegible| concept_pendiente["Renovación pendiente [concept]"]
 concept_pendiente -->|200| concept_lista
 concept_pendiente -->|401| concept_inactiva["Sesión no lista, nuevo iniciador [concept]"]
 concept_lista -->|Sin actividad u oculta| concept_sintrafico["Sin renovación automática [concept]"]
 concept_sintrafico -->|Nueva actividad visible| concept_lista
```

Cuatro vistas requeridas y revisadas manualmente. code corresponde a símbolos reales; external representa actor/proceso fuera de la UI; concept son estados, no clases. Hashes del checkout y pruebas en evidencia propia.

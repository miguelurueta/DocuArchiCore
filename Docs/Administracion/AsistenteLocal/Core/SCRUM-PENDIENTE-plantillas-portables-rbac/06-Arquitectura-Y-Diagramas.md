# Arquitectura y diagramas de la extensión

Núcleo PowerShell, UI HTML/JavaScript nativo y MySQL de lectura. El asistente crea archivos privados; solo un DBA externo aplica el SQL. El futuro BE-04 pertenece a otro ticket.

## Flujo de componentes

```mermaid
flowchart TD
    external_operador[Operador local / navegador — external] --> code_ui[plantillas.js — code]
    code_ui --> code_http[Resolver-PeticionAsistente — code]
    code_http --> code_validar[Validar-PlantillaRbac — code]
    code_validar --> code_normal[Normalizar-PlantillaRbac — code]
    code_http --> code_plan[Crear-PlanDespliegueRbac — code]
    code_plan --> code_snapshot[Obtener-SnapshotRbac — code]
    code_snapshot --> external_mysql[MySQL destino / SELECT — external]
    code_plan --> code_modelo[Crear-ModeloDespliegueRbac — code]
    code_modelo --> code_comun[Crear-NodoMenuPropuesto — code]
    code_modelo --> code_topologia[Ordenar-NodosDespliegueRbac — code]
    code_http --> code_paquete[Exportar-PaqueteRbac — code]
    code_paquete --> code_sql[Crear-SqlEnsayoRbac — code]
    code_paquete --> code_reporte[Crear-InformeHtmlRbac — code]
    code_sql --> concept_archivos[Paquete privado de cuatro archivos — concept]
    code_reporte --> concept_archivos
    concept_archivos --> external_dba[DBA ejecuta ensayo/aplicación — external]
    external_dba --> external_mysql
```

Los símbolos code son funciones reales inventariadas en 08-Inventario.md. Operador/DBA/MySQL son actores externos. Paquete privado es un artefacto, no una clase C#.

## Secuencia: POST /local/plantillas/validaciones

```mermaid
sequenceDiagram
    participant external_ui as Navegador [external]
    participant code_http as Resolver-PeticionAsistente [code]
    participant code_lectura as Leer-CuerpoAsistente [code]
    participant code_validar as Validar-PlantillaRbac [code]
    participant code_normal as Normalizar-PlantillaRbac [code]
    participant code_respuesta as Crear-RespuestaAsistente [code]
    external_ui->>code_http: POST {plantilla}, sesión, Origin y CSRF
    code_http->>code_lectura: Leer-CuerpoAsistente($Peticion)
    Note over code_lectura: UTF-8, 64 KiB y claves JSON únicas
    code_http->>code_validar: Validar-PlantillaRbac($Solicitud)
    code_validar->>code_normal: Normalizar-PlantillaRbac($Plantilla)
    Note over code_normal: Contrato cerrado, límites, referencias y orden canónico
    code_normal-->>code_validar: Definición independiente del destino
    code_validar-->>code_http: plantillaNormalizada, plantillaHash, advertencias
    code_http->>code_respuesta: Crear-RespuestaAsistente($Datos,$SolicitudId,$Etapa,$Operacion,$Excepcion)
    code_respuesta-->>external_ui: HTTP 200 o error seguro correlacionado
    Note over external_ui,code_respuesta: No se abre conexión MySQL
```

La plantilla en texto pasa por Leer-JsonPlantillaRbac/Comprobar-ClavesJsonUnicas antes de ConvertFrom-Json. En un objeto, el cuerpo HTTP ya pasó por la comprobación de claves. Los fallos conservan causa interna y mensajes públicos controlados.

## Secuencia: POST /local/despliegues/planes

```mermaid
sequenceDiagram
    participant external_ui as Navegador [external]
    participant code_http as Resolver-PeticionAsistente [code]
    participant code_plan as Crear-PlanDespliegueRbac [code]
    participant code_cap as Comprobar-AsignacionPruebaRbac [code]
    participant code_snapshot as Obtener-SnapshotRbac [code]
    participant code_modelo as Crear-ModeloDespliegueRbac [code]
    participant code_publico as Obtener-PlanPublico [code]
    external_ui->>code_http: POST definición, destino, responsable, motivo, asignacion/null, reservas
    code_http->>code_plan: Crear-PlanDespliegueRbac($Estado,$Sesion,$Solicitud)
    Note over code_plan: Validación declarativa antes de consultar destino
    code_plan->>code_cap: Comprobar-AsignacionPruebaRbac($Estado,$ConexionId,$Asignacion)
    alt Asignación fuera de test
        code_cap-->>external_ui: 403 y ningún plan de asignación
    else Configuración sola o prueba habilitada
        code_plan->>code_snapshot: Obtener-SnapshotRbac($Estado,$ConexionId,$Identidades,$LoginExacto)
        code_snapshot-->>code_plan: Esquema, metadata y filas coherentes
        code_plan->>code_modelo: Crear-ModeloDespliegueRbac($Solicitud,$Plantilla,$Snapshot)
        Note over code_modelo: IDs del destino, equivalencia, jerarquía, perfiles e impacto
        code_modelo-->>code_plan: Modelo sin DML; nodos en orden de dependencias
        Note over code_plan: Sesión, fingerprint, revisión 1 y TTL 15 min
        code_plan->>code_publico: Obtener-PlanPublico($Plan)
        code_publico-->>external_ui: 201 borrador/revisable y árbol final
    end
```

El salto de error a UI representa la propagación hasta el catch común de Resolver-PeticionAsistente y su respuesta/log; no es una escritura directa desde la función de capacidad al socket. No confundir este transporte local con controladores C# aún no implementados.

## Estados de preparación

```mermaid
stateDiagram-v2
    [*] --> Definicion
    Definicion --> Validada: Formato/referencias/hash
    Validada --> Borrador: Sin reservas de IDs nuevos
    Validada --> Revisable: Destino compatible y reservas suficientes
    Borrador --> Revisable: Regenerar con reservas
    Revisable --> Conflicto: Estado cambia o plan vence
    Conflicto --> Validada: Regenerar contra destino
    Revisable --> Paquete: Confirmaciones y relectura coincidente
    Paquete --> Pendiente: Verificar antes de aplicar
    Paquete --> Coincidente: DBA aplica y filas coinciden
    Paquete --> Divergente: Filas distintas
```

Son estados conceptuales del proceso. estado del plan expone borrador/revisable; estado de verificación expone pendiente/coincidente/divergente. Conflicto se comunica por HTTP 409, no por una nueva enumeración de plan persistida.

## Modelo de datos del contrato

```mermaid
classDiagram
    class Plantilla_concept {
        version
        modulo
        menus
        permisos
        perfiles
        enlacesMenu
        ordenExistente
    }
    class Plan_concept {
        connectionId
        snapshot
        fingerprint
        expires
        model
    }
    class Modelo_concept {
        nodes
        permissions
        profiles
        assignment
        sharedImpact
        orderChanges
    }
    class Paquete_concept {
        packageId
        plantillaHash
        alcance
        files
    }
    Plantilla_concept --> Plan_concept : se liga al destino
    Plan_concept --> Modelo_concept : contiene
    Plan_concept --> Paquete_concept : exporta tras revalidar
```

Son diccionarios/JSON conceptuales, no tipos C# implementados. Las tablas físicas son las siete existentes del asistente; esta extensión no agrega tablas ni un ledger. Las referencias de FK del SQL se resuelven por código local; ordenar padres antes de hijos evita insertar un hijo antes de que exista su padre lógico.

# Arquitectura multi-motor V2 — Estados

## 1. Propósito

Esta vista separa cuatro máquinas de estado que no deben confundirse:

1. arranque del proveedor;
2. ciclo de vida de una sesión transaccional;
3. adopción de un módulo;
4. certificación de una versión.

Los estados son guía para validaciones, observabilidad, CI y operación.

## 2. Estado del host y proveedor

Trazabilidad: RF-001, RF-002, RF-019.

```mermaid
stateDiagram-v2
  [*] --> SinConfigurar
  SinConfigurar --> ResolviendoProveedor: configuración presente
  SinConfigurar --> ArranqueRechazado: motor ausente

  ResolviendoProveedor --> DetectandoVersion: proveedor registrado
  ResolviendoProveedor --> ArranqueRechazado: motor desconocido

  DetectandoVersion --> PerfilResuelto: 5.1 / 8 / SQL Server 2022
  DetectandoVersion --> ArranqueRechazado: versión no soportada

  PerfilResuelto --> ValidandoAliases
  ValidandoAliases --> ValidandoCapacidades: aliases disponibles
  ValidandoAliases --> ArranqueRechazado: alias inválido

  ValidandoCapacidades --> Ready: módulos activos compatibles
  ValidandoCapacidades --> ArranqueRechazado: capacidad o esquema ausente

  Ready --> Deteniéndose: shutdown
  Deteniéndose --> [*]
  ArranqueRechazado --> [*]
```

Invariantes:

- Sólo `Ready` permite servir tráfico.
- `ArranqueRechazado` no tiene transición a fallback.
- Cambiar proveedor o perfil exige reiniciar el proceso.
- La causa de rechazo se registra sanitizada.

## 3. Estado de una sesión transaccional

Trazabilidad: RF-005, RF-006, RNF-005.

```mermaid
stateDiagram-v2
  [*] --> Creando
  Creando --> Abierta: conexión abierta
  Creando --> Fallida: apertura falla

  Abierta --> EnTransaccion: BEGIN exitoso
  Abierta --> Dispuesta: sesión no transaccional finaliza
  Abierta --> Fallida: BEGIN falla

  EnTransaccion --> Confirmando: operación completa
  EnTransaccion --> Revirtiendo: error o cancelación

  Confirmando --> Confirmada: COMMIT exitoso
  Confirmando --> Revirtiendo: COMMIT falla y rollback es posible
  Confirmando --> Fallida: resultado del commit incierto

  Revirtiendo --> Revertida: ROLLBACK exitoso
  Revirtiendo --> Fallida: ROLLBACK falla

  Confirmada --> Dispuesta
  Revertida --> Dispuesta
  Fallida --> Dispuesta
  Dispuesta --> [*]
```

Reglas:

- `Confirmada` y `Revertida` son mutuamente excluyentes.
- Una sesión completada no permite nuevos comandos.
- Un commit con resultado incierto no se reporta como rollback exitoso.
- El fallo de rollback se observa sin ocultar el error original.
- Dispose no se interpreta como commit.

## 4. Estado de adopción de un módulo

Trazabilidad: RF-014, RF-018, RA-004 a RA-008.

```mermaid
stateDiagram-v2
  [*] --> Legacy
  Legacy --> Caracterizado: pruebas MySQL preservan comportamiento
  Caracterizado --> EnMigracion: límite aprobado
  EnMigracion --> V2MySqlParcial: aprueba una versión MySQL
  EnMigracion --> V2MySqlCompleto: aprueba MySQL 5.1 y 8
  V2MySqlParcial --> V2MySqlCompleto: completa versión pendiente
  V2MySqlCompleto --> V2CoberturaInicialCompleta: aprueba SQL Server 2022
  EnMigracion --> V2SqlServerParcial: aprueba SQL Server antes de ambas MySQL
  V2SqlServerParcial --> V2CoberturaInicialCompleta: completa MySQL 5.1 y 8
  V2CoberturaInicialCompleta --> V2MultiMotorAmpliado: certifica proveedor adicional

  EnMigracion --> MigracionRechazada: falla equivalencia o atomicidad
  V2MySqlParcial --> MigracionRechazada: regresión
  V2MySqlCompleto --> MigracionRechazada: regresión
  V2SqlServerParcial --> MigracionRechazada: regresión
  MigracionRechazada --> EnMigracion: corrección aprobada
```

No existe transición directa de `Legacy` a `V2CoberturaInicialCompleta` sin evidencia
de caracterización y certificación.

## 5. Estado de deuda legacy

Trazabilidad: O-01, RF-014, CA-010.

```mermaid
stateDiagram-v2
  [*] --> BaselineNoDefinido
  BaselineNoDefinido --> BaselineCongelado: inventario aprobado
  BaselineCongelado --> SinCrecimiento: diff no agrega deuda
  BaselineCongelado --> ViolacionDetectada: diff agrega deuda
  SinCrecimiento --> BaselineReducido: módulo migra y elimina acoplamiento
  BaselineReducido --> SinCrecimiento
  ViolacionDetectada --> SinCrecimiento: cambio corregido
  ViolacionDetectada --> ExcepcionTemporal: excepción arquitectónica aprobada
  ExcepcionTemporal --> SinCrecimiento: deuda retirada antes del vencimiento
  ExcepcionTemporal --> ViolacionDetectada: excepción vence
```

Toda excepción temporal debe registrar propietario, justificación y fecha de retiro.

## 6. Estado de certificación de un objetivo

Trazabilidad: RF-018, RNF-001, RNF-007.

```mermaid
stateDiagram-v2
  [*] --> NoEvaluado
  NoEvaluado --> PreparandoFixture
  PreparandoFixture --> EjecutandoContrato: versión/configuración verificadas
  PreparandoFixture --> BloqueadoPorAmbiente: fixture no reproducible

  EjecutandoContrato --> ContratoAprobado: suite base pasa
  EjecutandoContrato --> ContratoFallido: suite base falla

  ContratoAprobado --> EjecutandoModulo: pruebas funcionales
  EjecutandoModulo --> Certificado: equivalencia y NFR aprobados
  EjecutandoModulo --> ModuloFallido: diferencia detectada

  ContratoFallido --> PreparandoFixture: corregir proveedor o fixture
  ModuloFallido --> EjecutandoModulo: corregir adaptador
  BloqueadoPorAmbiente --> PreparandoFixture: ambiente disponible

  Certificado --> RevalidacionRequerida: driver, servidor, DDL o código cambia
  RevalidacionRequerida --> EjecutandoContrato
```

La certificación queda ligada a:

- commit;
- versión del driver;
- versión del servidor;
- configuración relevante;
- DDL;
- resultados de pruebas.

## 7. Estado de una capacidad

Trazabilidad: RF-003.

```mermaid
stateDiagram-v2
  [*] --> NoDeclarada
  NoDeclarada --> Soportada: implementación + prueba física
  NoDeclarada --> NoSoportada: limitación explícita
  Soportada --> Condicional: depende de versión o configuración
  Condicional --> Disponible: condición verificada
  Condicional --> NoDisponible: condición ausente
  Soportada --> Revalidacion: cambia driver o servidor
  Disponible --> Revalidacion: cambia configuración
  Revalidacion --> Soportada: evidencia renovada
  Revalidacion --> NoSoportada: regresión confirmada
```

Una capacidad `NoDeclarada` nunca se trata como soportada por defecto.

## 8. Estados operativos y respuestas

| Estado | Disponibilidad | Acción |
|---|---|---|
| Ready | Sí | Servir tráfico |
| ArranqueRechazado | No | Corregir configuración, versión, alias o capacidad |
| Fallida con rollback | Caso rechazado | Retornar error neutral y preservar trazabilidad |
| Commit incierto | Degradada/crítica | No reintentar ciegamente; alertar y reconciliar |
| Legacy | Según matriz MySQL | No declarar soporte SQL Server |
| V2 cobertura inicial completa | Tres objetivos | Puede habilitarse según despliegue |
| Revalidación requerida | Condicionada | Ejecutar nuevamente matriz antes de publicar |

## 9. Eventos de observabilidad

| Transición | Evento mínimo |
|---|---|
| DetectandoVersion → PerfilResuelto | proveedor, versión y perfil |
| ValidandoCapacidades → ArranqueRechazado | capacidad/módulo faltante |
| EnTransaccion → Confirmada | operación, alias, duración |
| EnTransaccion → Revertida | categoría de error y correlación |
| Confirmando → Fallida | alerta de commit incierto |
| Legacy → Caracterizado | módulo y commit baseline |
| EjecutandoModulo → Certificado | motor, versión, commit y evidencia |
| Certificado → RevalidacionRequerida | causa del cambio |

## 10. Transiciones prohibidas

- `SinConfigurar → Ready`.
- `ArranqueRechazado → Ready` sin reinicio y validación completa.
- `EnTransaccion → Dispuesta` sin commit o rollback intentado.
- `Revertida → Confirmada`.
- `Legacy → V2 cobertura inicial completa` sin pruebas.
- `NoDeclarada → Disponible` sin implementación y evidencia.
- `ViolacionDetectada → merge` sin corrección o excepción formal.


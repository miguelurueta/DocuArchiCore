# ADR-008 — Dapper como tecnología de acceso a datos de MultiMotor V2

## Estado

Aceptada para la primera versión de MultiMotor V2.

## Fecha

2026-09-06.

## Contexto

DocuArchi cuenta con una base considerable de persistencia construida con Dapper, `IDapperCrudEngine`, `QueryOptions` y SQL orientado principalmente a MySQL 5.1. MultiMotor V2 debe habilitar nuevas implementaciones y sostener inicialmente MySQL 5.1, MySQL 8 y SQL Server 2022, mientras el legado se migra gradualmente después del gate H1.

La elección no consiste en reutilizar el `DapperCrudEngine` actual como núcleo V2. Ese componente acumula demasiadas responsabilidades y una superficie amplia. La decisión consiste en conservar Dapper como micro-ORM interno, detrás de contratos neutrales nuevos y pequeños.

## Fuerzas de decisión

- Compatibilidad obligatoria con MySQL 5.1.
- Control explícito de SQL, dialectos, parámetros y transacciones.
- Migración incremental sin reescritura simultánea del acceso a datos y de la lógica funcional.
- Experiencia existente del equipo y dependencias ya incorporadas.
- Necesidad de verificar exactamente el comportamiento de cada motor.
- Evitar dos modelos de persistencia y dos modelos transaccionales durante la transición.
- Mantener dominio y aplicación independientes de la tecnología de acceso a datos.

## Opciones evaluadas

### Opción A — Dapper detrás de contratos V2

Permite reutilizar conocimiento y mecanismos probados, conservar control dialectal y reducir el número de variables de la migración. Exige diseñar correctamente executor, sesión, unidad de trabajo y adaptadores para no repetir el monolito actual.

### Opción B — Entity Framework para V2

Ofrece seguimiento de entidades, LINQ y migraciones, pero amplía sustancialmente el alcance, introduce un segundo modelo transaccional y agrega incertidumbre de proveedor para MySQL 5.1. Tampoco elimina la necesidad de SQL específico y pruebas físicas por motor.

### Opción C — ADO.NET directo

Maximiza el control y reduce abstracciones externas, pero aumenta código ceremonial, mapeo manual y costo de mantenimiento sin una ventaja proporcional frente a Dapper.

## Decisión

MultiMotor V2 utilizará **Dapper como micro-ORM y mecanismo interno de ejecución de comandos**.

Entity Framework queda fuera del alcance de V2 y no debe introducirse en el núcleo, adaptadores, pilotos ni migraciones derivadas de esta iniciativa sin una ADR posterior que reemplace explícitamente esta decisión.

La decisión queda sujeta a estas reglas:

1. Dapper solo puede existir dentro de infraestructura V2; dominio y aplicación dependen de puertos funcionales o contratos neutrales.
2. `DapperCrudEngine + QueryOptions` permanecen como infraestructura legacy durante la coexistencia, pero no constituyen el núcleo V2.
3. El executor V2 tendrá una superficie mínima; no copiará la API completa de `DapperCrudEngine`.
4. Conexiones, transacciones, excepciones, parámetros y tipos concretos del proveedor no atravesarán la frontera neutral.
5. Todo SQL será parametrizado y el SQL dialectal permanecerá en el adaptador o compilador correspondiente.
6. Los adaptadores iniciales serán certificados físicamente para MySQL 5.1, MySQL 8 y SQL Server 2022.
7. Una prueba de arquitectura impedirá referencias directas a Dapper desde dominio y aplicación.

## Modelo resultante

```mermaid
flowchart LR
    UC[Casos de uso] --> PF[Puertos funcionales]
    PF --> EX[IDatabaseExecutor / IUnitOfWork]
    EX --> DP[DapperDatabaseExecutor]
    DP --> MY[Adaptador MySQL]
    DP --> SS[Adaptador SQL Server]

    LEG[Repositorios legacy] --> DCE[DapperCrudEngine + QueryOptions]

    classDef legacy fill:#fff3cd,stroke:#9a6700
    class LEG,DCE legacy
```

## Consecuencias positivas

- Menor riesgo y esfuerzo para poner V2 disponible antes de migrar el legado.
- Control uniforme de transacciones y SQL por perfil.
- Posibilidad de caracterizar y migrar repositorios por frontera funcional.
- Incorporación futura de otros motores mediante adaptadores, sin cambiar casos de uso.

## Costos y riesgos aceptados

- El equipo seguirá siendo responsable del SQL y sus variantes.
- La portabilidad no será automática: exige dialectos, perfiles de capacidades y pruebas físicas.
- Una abstracción demasiado genérica podría recrear `DapperCrudEngine`; se mitiga limitando la superficie V2.
- Durante la transición convivirán dos infraestructuras Dapper, por lo que CI debe impedir nuevos consumidores del legado.

## Criterios de cumplimiento

- Existe `DapperDatabaseExecutor` o equivalente únicamente en infraestructura.
- No existen referencias a Dapper desde dominio o aplicación.
- No existe dependencia de Entity Framework incorporada por MultiMotor V2.
- Los tres perfiles ejecutan la misma suite contractual y sus pruebas físicas.
- La documentación y los prompts de implementación citan esta ADR.

## Condiciones para reconsiderar

La decisión solo deberá reevaluarse si desaparece el soporte de MySQL 5.1, un módulo nuevo demuestra beneficios cuantificados que compensan operar dos tecnologías, o Dapper deja de satisfacer requisitos verificables de seguridad, rendimiento o mantenibilidad. Cualquier cambio requiere una nueva ADR y no puede introducirse incidentalmente durante una migración.


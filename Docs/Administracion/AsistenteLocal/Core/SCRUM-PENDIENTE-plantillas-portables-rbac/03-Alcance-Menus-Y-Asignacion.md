# Alcance confirmado: menús y asignación separada

La prioridad funcional es construir y extender la navegación administrativa de forma reutilizable para distintos destinos. La actualización aún no está en producción. Esta decisión concreta el alcance tras el [análisis de alternativas](02-Alternativas-Arquitectura-Escalable.md); no exige construir una plataforma central para entregar la primera versión.

```text
Administrador
├── Contexto Histórico
├── Terceros
│   └── Índice de homonimia
└── Procesamiento documental             [nuevo]
    └── OCR de almacenamiento           [nuevo]
```

| Responsabilidad | Lugar y alcance |
|---|---|
| Definir menús/opciones, jerarquía, rutas, iconos y orden | Catálogo y asistente; OCR como definición reutilizable, sin personas ni IDs del origen |
| Preparar permisos de navegación y relaciones RBAC | Asistente, reutilizando el modelo existente. Vincular perfil-permiso afecta a sus miembros actuales y mantiene revisión de impacto |
| Resolver IDs y responsable de auditoría | Al preparar contra cada destino. El responsable no es el usuario que recibe acceso |
| Asignar/revocar perfiles a usuarios en producción | API independiente futura, con autorización de administrador, ámbito, auditoría y contratos/pruebas propios. Este cambio no crea esa API |
| Asignar usuario para probar la navegación | Opción desactivada por defecto, solo sobre base local de prueba habilitada expresamente en configuración |

La opción de pruebas utiliza adm_usuario_perfil de esa base: no requiere otra tabla paralela de usuarios ni incluye identidades en la plantilla portable. Sin asignación no se generan INSERT/UPDATE de esa tabla. La verificación de registros del menú no acredita que una persona tenga acceso hasta que exista asignación autorizada y se valide el consumidor.

La habilitación de prueba pertenece a la configuración confiable del servidor, no al cuerpo HTTP ni a un checkbox de «ambiente» que el operador pueda usar para cambiar el alcance. Campo previsto por conexión: purpose=test/deployment; ausencia equivale a deployment. Test también exige servidor local y aislamiento dedicado. El backend local debe bloquear solicitudes directas fuera de test y revalidar la capacidad al exportar, incluso si se utilizan recorridos antiguos. No se deduce test únicamente de localhost o root.

Conservar extensibilidad significa que nuevos menús se agreguen como datos del catálogo y no como nuevas ramas OCR en el motor. No implica incluir desde ahora administración productiva de personas, un portal central ni ejecución SQL arbitraria por HTTP.

La reformulación del catálogo/IDs señalada en el análisis anterior sigue pendiente; esta decisión fija la separación de responsabilidades y las condiciones de la asignación de prueba. Las tareas y especificaciones incorporan esta restricción. Este documento no declara implementación ni ejecución de pruebas nuevas.

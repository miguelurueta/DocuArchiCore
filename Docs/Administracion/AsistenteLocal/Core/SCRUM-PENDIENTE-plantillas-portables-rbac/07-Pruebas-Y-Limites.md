# Verificación y límites

La evidencia final se conserva en evidencias/ y se liga a fuentes/documentos mediante SHA256. Un PASS de OpenSpec valida estructura del plan, no implementación. Las pruebas nuevas no certifican las futuras APIs BE-04 ni un login/pantalla real de React.

## Comandos reproducibles

Desde la raíz, con Node/Docker/Playwright solo en QA:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/plantillas-componentes.ps1
node Tools/administracion-local/tests/componentes.mjs
node Tools/administracion-local/tests/errores-portables-http.mjs
node Tools/administracion-local/tests/errores-http.mjs
node Tools/administracion-local/tests/verificar-aislamiento-sdk.mjs
```

Para integrar catálogo/SQL/HTTP real y navegador en el fixture sintético existente:

```powershell
$env:ASISTENTE_QA_PORTABILIDAD='1'
$env:ASISTENTE_QA_PLAYWRIGHT='RUTA_LOCAL_APROBADA_AL_MODULO_PLAYWRIGHT'
$env:ASISTENTE_QA_CHROME='RUTA_LOCAL_APROBADA_A_CHROME'
node Tools/administracion-local/tests/aceptacion.mjs
```

No usar ASISTENTE_QA_SOLO_PORTABILIDAD en la aceptación final: esa bandera solo acota la depuración a fixture/seguridad inicial y casos nuevos. La suite de regresión incluye cuatro recorridos previos y solo permite asignaciones en conexiones de fixture purpose=test explícitas.

## Alcances separados

| Evidencia | Qué observa |
|---|---|
| componentes.json | Contrato cerrado, hash, privacidad de campos, ciclos, perfiles opcionales/múltiples, auditoría destino, topología e impacto 251/200 |
| aceptacion-docker.json | Dos bases con IDs distintos, HTTP Production real, reservas, SQL ensayo/aplicación DBA/replay, ausencia de asignación, revocación/impacto/stale y navegador |
| errores-http-production.json | Ocho combinaciones: dos rutas nuevas por causa conocida/desconocida/fallo sin excepción/secundario; HTTP/log correlacionados y sin señuelos sensibles |
| revision-local.json | Integridad, documentación/enlaces, fuentes revisadas, comandos y alcance |

La inyección de causas de errores vive exclusivamente en tests/servidor-errores-portables.ps1. No existe una operación de inyección en el iniciador ni una bandera en la API de producción. Las respuestas de negocio reales se cubren por la suite Docker; la prueba de causas comprueba el transporte común por separado.

## Límites operativos deliberados

- Motor/proveedor aceptados se verifican en la evidencia de cada ejecución. MySQL 5.7.44 de Docker no certifica MySQL 5.1, MariaDB ni otros proveedores automáticamente.
- El asistente sigue ejecutando SELECT y generando archivos. La aplicación y sus permisos son responsabilidad de un DBA externo. Root local autorizado no convierte la cuenta en read-only ni habilita un destino de prueba.
- Leer snapshot completo mantiene un límite de 20.000 filas por tabla; cambiar filas ajenas puede invalidar exportación. No se promete planificación ilimitada o sin conflictos en bases grandes.
- Hasta 1.000 conexiones configuradas; preparar una plantilla por destino no es un despliegue distribuido ni una operación atómica entre bases.
- Códigos/jerarquía se transportan; IDs de menús nuevos requieren reserva DBA del destino. No se agrega un asignador de IDs sin conocer todos los escritores legacy.
- Crear o conservar equivalentes es el alcance de versión 1. Una discrepancia se bloquea. modulo.version no es un historial instalado ni un mecanismo de migración automática.
- Las nuevas opciones pueden prepararse sin perfiles. Si se amplía un perfil existente, sus miembros siguen siendo parte del impacto aunque asignacion sea null.
- Seleccionar un responsable de Gestión para auditoría no autentica a esa persona. La sesión de operador es local con secreto de arranque, cookie HttpOnly y CSRF.
- Los archivos son privados. Los fixtures son sintéticos; no se copian DB, documentos ni credenciales reales a las evidencias.

LEG para C# no aplica porque no se modifican métodos C#. Se revisan manualmente nombres/ayuda y semántica PS/JS. DOC se aplica como contraste documental manual del componente; no se declara certificación Roslyn de PowerShell ni se adopta un marcador incompatible para obtener un PASS.

## Resultado final observado

28 casos de componentes nuevos, 18 casos de portabilidad Docker/navegador y 29 casos de regresión existentes aprobados. Ocho combinaciones de errores sobre dos rutas locales verificadas en Production; cuatro causas de la frontera anterior también pasan. La evaluación SDK de Compile/Content/EmbeddedResource/None y publish excluye la herramienta, sin compilar la API. MySQL del fixture: 5.7.44. Ver revision-local.json y architecture-review.json para hashes y comandos vigentes.

Para regenerar el inventario documental se incluyen tests/exportar-inventario-portable.ps1 y tests/generar-inventario-portable.mjs. Este último usa TypeScript solo en QA; ASISTENTE_QA_TYPESCRIPT permite indicar el módulo aprobado disponible localmente. No es una dependencia del operador ni de React en ejecución.

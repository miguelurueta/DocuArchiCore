# Selección mediante búsqueda real — tarea 9.9

El usuario pidió localizar los datos. Se consultó la base existente y se leyeron los archivos originales, sin ejecutar reemplazos, borrados, cambios de permisos, DDL ni otra E2E. Esta búsqueda no completa la aceptación 9.9 ni amplía por sí sola la autorización del runner.

## Documento seleccionado como candidato

**CONTABIL / 16166**, radicado `2600466700019`.

| Comprobación actual | Resultado |
|---|---|
| Fila del gabinete | Presente; disco 7, carpeta 97, una página |
| Archivo | `DIG00016166.pdf`, 231 bytes, cabecera PDF acreditada |
| SHA256 | `16eef7e6bb5d83119424fc3fc468d07872c4e763d504038e24dbe002b3474467` |
| XML | `FXL00016166.xml` presente, 772 bytes; hash conservado |
| Indicador de firma en gabinete/producción | 0; no sustituye la validación de firmas y versiones de la API |
| Inventario/registro de producción | 22983, vinculado al documento; no marcado eliminado |
| Expediente | 575, `ESTADO_EXPEDIENTE=1`; abierto según la condición real del eliminador |
| Anexo de respuesta | Sin fila para ese gabinete/documento en la consulta realizada |
| Log documental actual | Sin filas para ese gabinete/documento; no se fabricó una entrada histórica |

El origen de prueba está acreditado por [la E2E de SCRUM-243](../../../../../GestorDocumental/Auditoria/SCRUM-243-E2E-Evidence.md): almacenamiento normal exitoso el 2 de junio de 2026, documento 16166, expediente 575. El hash físico actual coincide con el `small.pdf` de los fixtures históricos. También existe el fixture `Tools/e2e-agent/fixtures/scrum-243-delete-16166-produccion.inputs.json`.

Se elige por ese origen y coincidencia física, no solo por nombre, tamaño o antigüedad. Sigue vinculado a radicado e inventario: **candidato no equivale a borrado autorizado ni garantizado**. El intento histórico de borrado fue rechazado con HTTP409. El siguiente recorrido debe respetar las restricciones actuales, permisos, inventario, compartidos, firmas/versiones y contexto; no se activan overrides ni se reparan relaciones para forzar un resultado positivo. La lectura de `ra_respuesta_radicado` no utiliza sus cuatro campos legacy descartados en433.

Como alternativa física también permanece CONTABIL/16167, con el mismo PDF de prueba y expediente575; su origen histórico es Workflow. CORRESPO10069/10068/10067 contienen PDF y XML, pero encontrar la palabra prueba en su contexto no acredita que sean descartables: no se seleccionan para borrado.

## Cuentas encontradas

La búsqueda por marcadores de prueba en login/nombre encontró dos cuentas activas de empresa2. No se consultaron columnas de contraseña ni se publicaron nombres personales.

| Usuario de gestión | Relación DA / WF / radicación | Registros de producción asociados | Con expediente | Respuestas asignadas encontradas |
|---|---|---|---|---|
| 194 | 55 / 182 / 76 | 40 | 16 | 0 |
| 196 | 57 / 184 / 78 | 3 | 1 | 0 |

Los registros asociados están activos y tienen almacenamiento vinculado; ninguno tiene marcador de prueba en los campos de asunto/tema/segundo nombre inspeccionados. No se encontraron membresías de estas cuentas en `adm_usuario_perfil`. Esto no demuestra ausencia de permisos legacy o tareas Workflow: no se declara esa cobertura ni se considera que RBAC administrativo controle toda autorización documental.

**No quedó acreditada una cuenta dedicada y descartable para revocación.** La196 tiene menos relaciones y sirve como candidato a revisar, pero no se desactiva ni se revocan sus permisos solo por esa razón. Su login normal tampoco fue verificado en esta búsqueda.136/141 siguen siendo los actores de E2E anteriores, sin convertirlos en cuentas exclusivas de esta tarea.

## Evidencia y siguiente paso

[Consultas y lectura física con hashes](Evidencias/Seleccion-Invalidaciones/manifest.json). Se conservaron los resultados de selección, vínculos, expediente, cuentas y archivos. Fechas UTC en cada archivo; ejecución local del21 de diciembre de2026.

La propuesta concreta es usar CONTABIL16166 como primer candidato del plan28, sujeto a sus restricciones actuales. Para revocación falta acreditar una cuenta exclusiva o preparar una cuenta temporal por el mecanismo existente con alcance definido. Esta búsqueda no ejecuta esas mutaciones ni declara la E2E de invalidaciones aprobada. El SCRUM permanece en57/65 tareas, con los mismos controles de publicación/CI pendientes.

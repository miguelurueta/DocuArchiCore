# Integración con OPSXJ

## Cambio mínimo

`Tools/jira-open/opsxj.ps1` mantiene la responsabilidad de crear y revisar artefactos. La tarea 6.5 generada para cambios grandes/end-to-end ahora solicita:

1. Ejecutar `e2e:inventory` por módulo o ticket.
2. Registrar decisión y evidencia: runner vivo, escenario declarativo, flow genérico, carga/concurrencia o justificación de no aplica.
3. Ejecutar E2E real solo cuando el ambiente sea autorizado.

El orquestador declara explícitamente que no ejecuta Node, login, API ni configuración local.

## Gate de prompts

El comando `opsxj:prompt-review` conserva el gate `E2E_REQUIRED` y agrega `E2E_EXPLORATION_REQUIRED` para prompts grandes/end-to-end que mencionan E2E pero no inventario ni exploración verificable. El gate es documental: no inicia el agente E2E.

## Trazabilidad operativa

La documentación de cada ticket debe incluir la salida o resumen sanitizado de `e2e:inventory`, el comando elegido y por qué no se creó una prueba duplicada. Si no existe cobertura, debe registrar el vacío y el nuevo escenario, sin afirmar una E2E viva hasta que se ejecute.

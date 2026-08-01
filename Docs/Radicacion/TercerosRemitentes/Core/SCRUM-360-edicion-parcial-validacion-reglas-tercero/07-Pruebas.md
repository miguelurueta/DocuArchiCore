# Pruebas

## Pruebas Focales Requeridas

- Editar solo correo permite persistir sin homonimia por nombre.
- Editar solo correo no bloquea por identificacion sin cambio.
- Payload completo con solo correo cambiado no evalua reglas de nombre/identificacion.
- Editar nombre empresarial equivalente retorna homonimia.
- Editar nombre con confirmacion valida persiste.
- Editar identificacion duplicada bloquea.
- Regla compuesta evalua si cambia un campo participante y usa valores efectivos.
- El registro actual se excluye como candidato.

## E2E Real Requerido

Ruta esperada:

`Tools/e2e-agent/`

Escenarios:

1. Crear o ubicar tercero descartable.
2. Editar solo correo.
3. Verificar exito sin `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
4. Editar nombre hacia variante homonima.
5. Verificar candidatos.
6. Confirmar con candidatos validos.
7. Limpiar datos.
8. Guardar evidencia JSON sanitizada.

## Evidencia De Esta Fase

Esta fase deja especificacion, documentacion tecnica y validacion focal del backend existente. La implementacion debe completar E2E real al tocar codigo de creacion/edicion de terceros o contrato API.

## Comandos Ejecutados

| Comando | Resultado |
|---|---|
| `openspec.cmd validate scrum-360-edicion-parcial-tercero --strict` | PASS |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\opsxj.ps1 docs-review Docs\Radicacion\TercerosRemitentes\Core\SCRUM-360-edicion-parcial-validacion-reglas-tercero` | PASS |
| `dotnet build DocuArchiCore.sln --no-restore -m:1 /nodeReuse:false -v:minimal` | PASS con advertencias existentes |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosDuplicidad" -v:minimal` | PASS: 69/69 |

## Resultado

OpenSpec y docs-review validan correctamente. Build completo y tests focales de terceros/duplicidad pasan. La cobertura E2E real queda como condicion de cierre para la implementacion funcional, porque este cambio documenta la regla esperada y no modifica todavia el flujo ejecutable de creacion/edicion.

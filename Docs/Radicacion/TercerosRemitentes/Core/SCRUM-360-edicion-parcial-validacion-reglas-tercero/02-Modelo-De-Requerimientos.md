# Modelo De Requerimientos

## Objetivo

Garantizar que la edicion de terceros/remitentes evalua duplicidad y homonimia solo cuando cambian campos participantes de cada regla, detectados por backend contra el registro actual en base de datos.

## Actores

- Usuario radicador que edita un tercero/remitente.
- Backend de radicacion.
- Motor de reglas de duplicidad/homonimia.
- Base de datos de terceros dinamicos.

## Precondiciones

- Existe un tercero/remitente persistido.
- Existen metadata de plantilla y reglas configurables.
- El usuario tiene permiso real para editar el tercero.

## Postcondiciones

- Si solo cambia un campo no participante, la edicion queda persistida sin falsos positivos de duplicidad/homonimia.
- Si cambia un campo participante, la regla correspondiente se evalua con valores efectivos completos.
- Si hay duplicidad fuerte, el registro no se modifica.
- Si hay homonimia revisable, el registro no se modifica hasta que exista confirmacion valida.

## Reglas De Negocio

- El backend es la fuente de verdad para detectar campos modificados.
- Un campo enviado en el payload no implica que haya cambiado.
- Una regla de duplicidad/homonimia se evalua en edicion solo si cambio al menos un campo participante.
- Las reglas compuestas usan valores efectivos: nuevos valores modificados mas valores actuales no modificados.
- El registro editado se excluye siempre como candidato.
- Homonimia solo exige confirmacion si una regla aplicable fue evaluada y encontro candidatos.

## Casos De Uso

| Caso | Resultado esperado |
|---|---|
| Editar solo correo sin reglas asociadas | Persiste sin homonimia ni duplicidad por campos no modificados |
| Editar nombre empresarial | Evalua homonimia |
| Editar identificacion | Evalua duplicidad fuerte |
| Enviar payload completo con solo correo cambiado | Solo correo cuenta como modificado |
| Cambiar un campo de regla compuesta | Evalua regla con valores efectivos completos |

## Flujo

1. Usuario envia edicion parcial o completa.
2. Backend resuelve metadata y permisos.
3. Backend carga registro actual.
4. Backend fusiona valores actuales y valores enviados.
5. Backend calcula campos realmente modificados.
6. Motor filtra reglas por interseccion con campos modificados.
7. Motor evalua reglas aplicables usando valores efectivos.
8. Backend persiste, bloquea o retorna homonimia segun resultado.

## Fuera De Alcance

- Cambiar reglas configuradas en SQL.
- Hacer que frontend calcule campos modificados.
- Redisenar el contrato de editar tercero.
- Implementar indice de homonimia; eso corresponde a otro cambio.

## Criterios De Aceptacion

- Cambiar solo correo no dispara `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
- Cambiar solo correo no bloquea por identificacion no modificada.
- Cambiar nombre si dispara homonimia cuando hay candidato equivalente.
- Cambiar identificacion si dispara duplicidad fuerte cuando corresponde.
- Payload completo mantiene compatibilidad.
- La decision no depende de marcadores enviados por frontend.

# Documento Tecnico Frontend

## Objetivo

Describir el impacto frontend de SCRUM-349 y dejar explicito que no se requiere cambio de contrato ni cambio visual para soportar campos obligatorios ocultos.

## Impacto

No se requiere cambio frontend para SCRUM-349. El contrato de creacion y actualizacion de terceros se mantiene estable.

El frontend puede seguir enviando:

- `idScript`
- `campos`

Y puede seguir consumiendo:

- `AppResponses<TerceroOperacionResponseDto>`
- `meta.Status`
- `meta.RequestId`
- `message`

## Regla Alineada Con Backend

El formulario ya recibe metadata de campos con visibilidad y obligatoriedad. Backend queda alineado con esa semantica:

- Si un campo no es visible, el usuario no esta obligado a diligenciarlo.
- Si un campo es visible y obligatorio, backend lo exige en crear y actualizar.

## Acople Esperado

El frontend no debe inventar valores para campos no visibles solo para superar validaciones. Si un campo no visible configurado como obligatorio no se envia, backend no debe bloquear la operacion.

## Sin Cambios En UI

No se agregan controles ni nombres legacy. Se mantienen fuera del alcance:

- `FindControl`
- `UpdatePanel`
- `Hidden`
- `DropDownList`
- `drowlist`
- WebForms
- ASMX

## Seguridad

- El frontend sigue enviando JWT como antes.
- La autorizacion real permanece en backend.
- No se deben guardar ni exponer tokens en logs de UI.
- No se deben inventar valores para campos ocultos.

## Tabla De Flujo

| Paso | Frontend | Backend | Resultado |
|---|---|---|---|
| 1 | Carga formulario por `idScript` | Retorna metadata | UI renderiza campos visibles |
| 2 | Usuario diligencia campos visibles | n/a | Campos ocultos no se muestran |
| 3 | Frontend envia `campos` | Valida obligatorios efectivos | Oculto obligatorio omitido no bloquea |
| 4 | Backend responde | Frontend procesa `AppResponses` | Exito o error funcional |

## Estados UI

- Cargando metadata.
- Formulario editable.
- Guardando.
- Guardado exitoso.
- Error funcional por campo visible obligatorio.
- Error tecnico controlado.

## Manejo De Errores

Los errores existentes se preservan para campos visibles obligatorios ausentes:

- `TERCEROS_CREAR_REQUIRED_FIELD`
- `TERCEROS_EDITAR_REQUIRED_FIELD`

Frontend debe seguir mostrando los mensajes funcionales desde `AppResponses`.

## Valores Que Frontend Debe Conservar

- `idScript`.
- `campos` con nombres canonicos de metadata.
- `Authorization: Bearer`.
- `requestId` recibido para soporte.
- `meta.Status` para decisiones de UI.

## Checklist

- No enviar campos ocultos con valores inventados.
- No cambiar payload de crear/actualizar.
- No depender de nombres legacy.
- Mostrar errores funcionales existentes.
- Mantener control de permisos desde JWT/backend.

# Prompts Enterprise Backend: Gestion Expediente

Ruta absoluta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\
```

## Decision Arquitectonica

Radicacion debe seleccionar o relacionar un expediente existente. Crear y editar expediente pertenecen al dominio Gestion Expediente y deben exponerse como capacidades reutilizables para cualquier modulo.

No desplegar el modulo completo de Gestion Expediente dentro de Radicacion. No crear un mini CRUD de expediente en Radicacion.

## Prompts Incluidos

1. `PROMPT-01-BE-SELECCION-CONSULTA-EXPEDIENTE.md`
2. `PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md`
3. `PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA.md`
4. `PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO.md`
5. `PROMPT-05-BE-INSTRUMENTOS-CALCULO-RETENCION.md`
6. `PROMPT-06-BE-INSTRUMENTOS-PRUEBAS-CONTRATO-SEGURIDAD.md`
7. `PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md`
8. `PROMPT-08-BE-CREAR-EXPEDIENTE.md`
9. `PROMPT-09-BE-EDITAR-EXPEDIENTE.md`
10. `PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS.md`
11. `PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md`
12. `PROMPT-13-BE-CORRECCION-INTEGRIDAD-EDICION-EXPEDIENTE.md`
13. `PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION.md`
14. `PROMPT-15-FE-CORRECCION-JERARQUIA-SELECCION-EXPEDIENTE.md`
15. `PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md`

## Orden De Implementacion

La secuencia se separa para individualizar pruebas y evitar PRs monoliticos:

- `PROMPT-02`: base de instrumentos, listado/detalle y policy de scope.
- `PROMPT-03`: series por instrumento/area.
- `PROMPT-04`: ciclos de archivo.
- `PROMPT-05`: calculo de retencion.
- `PROMPT-06`: pruebas transversales, contrato, seguridad y observabilidad.
- `PROMPT-07` en adelante: catalogos y CRUD de expediente consumen las capacidades anteriores.
- `PROMPT-11`: completa el listado dependiente de subseries y cierra las brechas del contrato frontend detectadas en creación y edición.
- `PROMPT-13`: cierra brechas residuales de integridad en edición.
- `PROMPT-14`: corrige defaults y dependencias backend encontradas en la exploración de creación.
- `PROMPT-15`: se ejecuta después de `PROMPT-14` y corrige la jerarquía de selección en frontend.
- `PROMPT-16`: agrega diagnóstico técnico sanitizado al POST de creación mediante metadata, conservando los campos existentes y verificando compatibilidad frontend.
- [PROMPT-17](PROMPT-17-BE-CORRECCION-LOOKUP-SUBSERIE-EXPEDIENTE.md): corrige el identificador SQL del lookup compartido de subserie en creación y edición, con validación contra esquema real y alcance separado de observabilidad.
- [PROMPT-18](PROMPT-18-FE-CORRECCION-CREACION-EDICION-NOMBRE-Y-CAMPOS.md): conserva el diagnóstico React de creación y edición, campos omitidos, nombre y etiqueta del selector; incluye dependencias backend, decisiones pendientes y matriz de pruebas.

## Convenciones Obligatorias

Usar nombres normalizados en API, DTO, services y repositories:

```text
IdExpediente
CodigoUnico
NombreExpediente
AliasExpediente
EstadoExpediente
IdInstrumento
NombreInstrumento
IdTipoInstrumento
TipoInstrumento
IdOrganigrama
IdArea
IdSerie
IdSubSerie
IdResponsable
IdUnidadConservacion
FechaExtremaInicial
FechaExtremaFinal
NumeroFolios
```

No exponer nombres legacy defectuosos en contratos publicos:

```text
ALEAS_EXPEDIENTE
IDENFICACION_RESPONSABLE_EXPEDIENTE
id_Expediente
```

Compatibilidad permitida: Radicacion puede seguir enviando `ExpedienteRelacionadoDto.Expediente` + `idExpediente` mientras se agrega mapper a contrato normalizado.

## Referencia Legacy Raiz Obligatoria

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

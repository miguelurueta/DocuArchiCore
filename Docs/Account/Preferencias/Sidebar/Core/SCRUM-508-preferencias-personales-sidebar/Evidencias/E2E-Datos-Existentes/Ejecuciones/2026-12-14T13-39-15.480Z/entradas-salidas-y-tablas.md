# SCRUM-508 — Entradas, salidas y tablas existentes

Resultado: **passed**. Pasos aprobados: 9/9. Intercambios HTTP: 21.

Inicio UTC: 2026-12-14T13:39:15.484Z. Fin UTC: 2026-12-14T13:39:24.473Z.

Tabla modificada: **docuarchi.ra_usuario_preferencia_sidebar**. Cuentas existentes: LUZ.AGUILERA (141), carolina.cruz (136).

Credenciales y JWT ocultos al capturar; correo y nombre completo del login ocultos al exportar. IDs, login, HTTP y filas de preferencias conservan los valores observados.

## Filas observadas por fase

| Fase | usuario_gestion_id | sidebar_color | sidebar_pattern | revision | updated_at (UTC) |
|---|---:|---|---|---:|---|
| before | — | Sin filas | — | — | — |
| despues-primer-put | 141 | violet | school | 1 | 2026-12-14T13:39:18 |
| despues-rechazo-400 | 141 | violet | school | 1 | 2026-12-14T13:39:18 |
| despues-actualizacion | 141 | lightBlue | geometry | 2 | 2026-12-14T13:39:19 |
| despues-conflicto-409 | 141 | lightBlue | geometry | 2 | 2026-12-14T13:39:19 |
| despues-concurrencia | 141 | sky | documents | 3 | 2026-12-14T13:39:20 |
| despues-put-segundo-usuario | 136 | white | nature | 1 | 2026-12-14T13:39:20 |
| despues-put-segundo-usuario | 141 | sky | documents | 3 | 2026-12-14T13:39:20 |
| despues-reinicio | 136 | white | nature | 1 | 2026-12-14T13:39:20 |
| despues-reinicio | 141 | sky | documents | 3 | 2026-12-14T13:39:20 |
| restauracion-141 | 136 | white | nature | 1 | 2026-12-14T13:39:20 |
| restauracion-141 | 141 | blue | none | 4 | 2026-12-14T13:39:23 |
| restauracion-136 | 136 | blue | none | 2 | 2026-12-14T13:39:23 |
| restauracion-136 | 141 | blue | none | 4 | 2026-12-14T13:39:23 |
| estado-final | 136 | blue | none | 2 | 2026-12-14T13:39:23 |
| estado-final | 141 | blue | none | 4 | 2026-12-14T13:39:23 |

## HTTP 1: POST /api/accout/ValidaUserAplicacion

### Entrada

```json
{
  "userId": null,
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 2,
    "IdModulo": 12,
    "User": "LUZ.AGUILERA",
    "Password": "[OCULTO]"
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:59:17.7538481Z",
      "usuario": {
        "usuarioId": 141,
        "IdUsuarioWorkflow": 137,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 27,
        "IdUsuarioDa": 4,
        "login": "LUZ.AGUILERA",
        "email": "[DATO PERSONAL OCULTO]",
        "nombre": "[DATO PERSONAL OCULTO]",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "WF",
        "fechaLimiteAcceso": null,
        "claims": [
          {
            "nombre": "perm",
            "valor": "gd.manager.produccion"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.generar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.anular"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.almacenar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.manager.configuracion"
          },
          {
            "nombre": "perm",
            "valor": "gd.manager.gestion"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar.registro"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.archivo.prestamo"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.asignar.uc"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.asignar.exp"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.seleccionar.clase"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.mensajeria.perfil"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.organica"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.estructura.archivo"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.tvd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.instrumento"
          },
          {
            "nombre": "perm",
            "valor": "gd.produccion.manager"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.fisica"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.expediente"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.unidad.conservacion"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.expediente"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "gd.masterinterno.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "gd.migra.consulta"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.migra.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.ejecuta.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.load.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.auto.vincula.doc.exp"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.update.tipologia"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.update.indice.batch"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "gd.cor.archiva.tramite"
          },
          {
            "nombre": "perm",
            "valor": "gcor.ctxhist.index.estado"
          },
          {
            "nombre": "perm",
            "valor": "gd.produccion.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.manual"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.automatico"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.datos.externos"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.apps"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.mensajeria"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.alertas"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ruta.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.anotaciones.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.pendiente.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.stamp.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "wf.codigo.default.ejecutar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.predeterminada"
          },
          {
            "nombre": "perm",
            "valor": "wf.sello.adjuntar"
          },
          {
            "nombre": "perm",
            "valor": "wf.usuario.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.recuperar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.unir"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.duplicar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.trd"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.area"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.usuario.interno"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.email"
          },
          {
            "nombre": "perm",
            "valor": "wf.lista.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.flujo.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.reversar"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.paginacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.copia.estructura.produccion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.relaciona.expediente"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.devolver"
          },
          {
            "nombre": "perm",
            "valor": "wf.gabinete.exportar"
          },
          {
            "nombre": "perm",
            "valor": "wf.gabinete.master.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.workflow.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.workflow.reasignar.sii"
          },
          {
            "nombre": "perm",
            "valor": "wf.doc.copia.expediente"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.batch.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.guardar"
          },
          {
            "nombre": "perm",
            "valor": "wf.reasign.user.gestionar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.asignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.master.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.registro.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.registro.flujo"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion.rue"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion.virtual"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.importador.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.flujo.crear"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.conectar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.conector.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagramador"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.crear"
          },
          {
            "nombre": "perm",
            "valor": "ra.destino.interno.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.generar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.respuesta"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.reportes"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.remision.interna"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.gestion.simple"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.historial"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.archivar"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.reversar"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.reversar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.archivar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicacion"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.nombre.tercero"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tipo.tramite.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.documento.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_AUDITORIA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_CONFIG"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_OPERAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_MENU_VER"
          },
          {
            "nombre": "perm",
            "valor": "ADM_OCR_ALMACENAMIENTO_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_ASIGNAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_AUDITORIA_CONSULTAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_CONSULTAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_CREAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_EDITAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_ESTADO"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_REVOCAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_USUARIO_ASIGNAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_USUARIO_REVOCAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_TERCEROS_HOMONIMIA_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_TERCEROS_HOMONIMIA_OPERAR"
          }
        ],
        "permisos": [
          "gd.manager.produccion",
          "gd.doc.generar",
          "gd.doc.anular",
          "gd.doc.eliminar",
          "gd.doc.almacenar",
          "gd.doc.radicar.enviar",
          "gd.manager.configuracion",
          "gd.manager.gestion",
          "gd.uc.registrar",
          "gd.uc.editar",
          "gd.uc.eliminar",
          "gd.uc.archivar",
          "gd.uc.trd.aplicar",
          "gd.uc.trasladar",
          "gd.exp.registrar",
          "gd.exp.editar",
          "gd.exp.eliminar",
          "gd.exp.archivar",
          "gd.exp.trd.aplicar",
          "gd.exp.trasladar",
          "gd.doc.registrar",
          "gd.doc.editar",
          "gd.doc.eliminar.registro",
          "gd.doc.archivar",
          "gd.doc.trd.aplicar",
          "gd.doc.trasladar",
          "gd.archivo.prestamo",
          "gd.doc.clasificar",
          "gd.doc.asignar.uc",
          "gd.doc.asignar.exp",
          "gd.doc.seleccionar.clase",
          "gd.uc.clasificar",
          "gd.exp.clasificar",
          "gd.mensajeria.perfil",
          "gd.admin.organica",
          "gd.admin.estructura.archivo",
          "gd.admin.trd",
          "gd.admin.tvd",
          "gd.admin.ccd",
          "gd.admin.instrumento",
          "gd.produccion.manager",
          "gd.gestion.fisica",
          "gd.gestion.expediente",
          "gd.gestion.unidad.conservacion",
          "gd.consulta.expediente",
          "gd.consulta.ccd",
          "gd.consulta.trd",
          "gd.firma.digital",
          "gd.masterinterno.radicar.enviar",
          "gd.visor.express",
          "gd.migra.consulta",
          "gd.mig.migra.formato",
          "gd.mig.ejecuta.formato",
          "gd.mig.load.formato",
          "gd.mig.version.reemplazar",
          "gd.mig.auto.vincula.doc.exp",
          "gd.mig.update.tipologia",
          "gd.mig.update.indice.batch",
          "gd.ver.version.restaurar",
          "gd.ver.version.eliminar",
          "gd.ver.version.reemplazar",
          "gd.cor.archiva.tramite",
          "gcor.ctxhist.index.estado",
          "gd.produccion.documentos.cambiar-tipologia",
          "wf.seleccion.manual",
          "wf.seleccion.automatico",
          "wf.imagen.actualizar",
          "wf.datos.externos",
          "wf.interactuar.apps",
          "wf.interactuar.mensajeria",
          "wf.interactuar.alertas",
          "wf.imagen.indice.editar",
          "wf.ruta.cambiar",
          "wf.anotaciones.interactuar",
          "wf.pendiente.interactuar",
          "wf.firma.agregar",
          "wf.stamp.agregar",
          "wf.imagen.adjuntar.usuario",
          "wf.imagen.imprimir",
          "wf.codigo.default.ejecutar",
          "wf.imagen.adjuntar.predeterminada",
          "wf.sello.adjuntar",
          "wf.usuario.cambiar",
          "wf.tarea.recuperar",
          "wf.tarea.unir",
          "wf.documento.duplicar",
          "wf.documento.agregar.libre",
          "wf.documento.agregar.trd",
          "wf.indice.editar",
          "wf.actividad.seleccionar.area",
          "wf.actividad.seleccionar.usuario",
          "wf.tarea.reasignar",
          "wf.respuesta.libre",
          "wf.compartir.usuario.interno",
          "wf.compartir.email",
          "wf.lista.pendiente.aprobacion",
          "wf.respuesta.tramite",
          "wf.respuesta.tramite.reasignar",
          "wf.flujo.cambiar",
          "wf.respuesta.reversar",
          "wf.util.paginacion",
          "wf.util.copia.estructura.produccion",
          "wf.util.relaciona.expediente",
          "wf.firma.digital",
          "wf.tarea.devolver",
          "wf.gabinete.exportar",
          "wf.gabinete.master.eliminar",
          "wf.tarea.workflow.reasignar",
          "wf.tarea.workflow.reasignar.sii",
          "wf.doc.copia.expediente",
          "wf.indice.batch.actualizar",
          "wf.visor.express",
          "wf.documento.guardar",
          "wf.reasign.user.gestionar",
          "wf.tarea.asignar",
          "wf.ver.version.restaurar",
          "wf.ver.version.eliminar",
          "wf.ver.version.reemplazar",
          "wf.ver.master.version.reemplazar",
          "wf.sii.tarea.registro.ruta",
          "wf.sii.tarea.registro.flujo",
          "wf.sii.tarea.gestion.rue",
          "wf.sii.tarea.gestion.virtual",
          "wf.sii.tarea.gestion",
          "wf.diagram.importador.ruta",
          "wf.diagram.flujo.crear",
          "wf.diagram.actividad.agregar",
          "wf.diagram.actividad.conectar",
          "wf.diagram.actividad.eliminar",
          "wf.diagram.conector.eliminar",
          "wf.diagramador",
          "ra.radicado.crear",
          "ra.destino.interno.adicionar",
          "ra.consultar",
          "ra.radicado.editar",
          "ra.radicado.eliminar",
          "ra.guia.generar",
          "ra.guia.imprimir",
          "ra.guia.eliminar",
          "ra.guia.editar",
          "ra.gestion.respuesta",
          "ra.gestion.correspondencia",
          "ra.gestion.reportes",
          "ra.correspondencia.remision.interna",
          "ra.correspondencia.gestion.simple",
          "ra.correspondencia.historial",
          "ra.correspondencia.archivar",
          "ra.correspondencia.reversar",
          "ra.correspondencia.reasignar",
          "ra.control.reversar",
          "ra.control.reasignar",
          "ra.control.correspondencia",
          "ra.control.archivar",
          "ra.interna.radicacion",
          "ra.interna.nombre.tercero",
          "ra.interna.tercero.adicionar",
          "ra.interna.tercero.editar",
          "ra.interna.tercero.eliminar",
          "ra.interna.radicado.editar",
          "ra.interna.tipo.tramite.editar",
          "ra.interna.documento.editar",
          "ra.interna.consultar",
          "ra.radicado.imprimir",
          "ra.documentos.cambiar-tipologia",
          "ADM_CTX_HIST_AUDITORIA",
          "ADM_CTX_HIST_CONFIG",
          "ADM_CTX_HIST_CONSULTA",
          "ADM_CTX_HIST_OPERAR",
          "ADM_MENU_VER",
          "ADM_OCR_ALMACENAMIENTO_CONSULTA",
          "ADM_RBAC_ASIGNAR",
          "ADM_RBAC_AUDITORIA_CONSULTAR",
          "ADM_RBAC_CONSULTAR",
          "ADM_RBAC_PERFIL_CREAR",
          "ADM_RBAC_PERFIL_EDITAR",
          "ADM_RBAC_PERFIL_ESTADO",
          "ADM_RBAC_REVOCAR",
          "ADM_RBAC_USUARIO_ASIGNAR",
          "ADM_RBAC_USUARIO_REVOCAR",
          "ADM_TERCEROS_HOMONIMIA_CONSULTA",
          "ADM_TERCEROS_HOMONIMIA_OPERAR"
        ]
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## HTTP 2: POST /api/accout/ValidaUserAplicacion

### Entrada

```json
{
  "userId": null,
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 2,
    "IdModulo": 12,
    "User": "carolina.cruz",
    "Password": "[OCULTO]"
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:59:18.0592592Z",
      "usuario": {
        "usuarioId": 136,
        "IdUsuarioWorkflow": 139,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 30,
        "IdUsuarioDa": 8,
        "login": "carolina.cruz",
        "email": "[DATO PERSONAL OCULTO]",
        "nombre": "[DATO PERSONAL OCULTO]",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "WF",
        "fechaLimiteAcceso": "2027-12-09T00:00:00",
        "claims": [
          {
            "nombre": "perm",
            "valor": "gd.manager.produccion"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.generar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.anular"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.organica"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.estructura.archivo"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.unidad.conservacion"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "gd.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.manual"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.automatico"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.datos.externos"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.apps"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.mensajeria"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.alertas"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ruta.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.anotaciones.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.pendiente.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.stamp.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "wf.codigo.default.ejecutar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.predeterminada"
          },
          {
            "nombre": "perm",
            "valor": "wf.sello.adjuntar"
          },
          {
            "nombre": "perm",
            "valor": "wf.usuario.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.unir"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.duplicar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.trd"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.area"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.usuario.interno"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.email"
          },
          {
            "nombre": "perm",
            "valor": "wf.estado.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.lista.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.flujo.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.reversar"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.paginacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.copia.estructura.produccion"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.devolver"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.batch.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.asignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.master.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.flujos.consultar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.importador.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.flujo.crear"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.conectar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.conector.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagramador"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.crear"
          },
          {
            "nombre": "perm",
            "valor": "ra.destino.interno.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.generar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.respuesta"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.reportes"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.historial"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicacion"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.consultar"
          }
        ],
        "permisos": [
          "gd.manager.produccion",
          "gd.doc.generar",
          "gd.doc.anular",
          "gd.doc.eliminar",
          "gd.doc.radicar.enviar",
          "gd.uc.registrar",
          "gd.uc.editar",
          "gd.uc.eliminar",
          "gd.uc.trd.aplicar",
          "gd.uc.trasladar",
          "gd.admin.organica",
          "gd.admin.estructura.archivo",
          "gd.admin.trd",
          "gd.admin.ccd",
          "gd.gestion.unidad.conservacion",
          "gd.consulta.ccd",
          "gd.consulta.trd",
          "gd.firma.digital",
          "gd.visor.express",
          "wf.seleccion.manual",
          "wf.seleccion.automatico",
          "wf.imagen.actualizar",
          "wf.datos.externos",
          "wf.interactuar.apps",
          "wf.interactuar.mensajeria",
          "wf.interactuar.alertas",
          "wf.imagen.indice.editar",
          "wf.ruta.cambiar",
          "wf.anotaciones.interactuar",
          "wf.pendiente.interactuar",
          "wf.firma.agregar",
          "wf.stamp.agregar",
          "wf.imagen.adjuntar.usuario",
          "wf.imagen.imprimir",
          "wf.codigo.default.ejecutar",
          "wf.imagen.adjuntar.predeterminada",
          "wf.sello.adjuntar",
          "wf.usuario.cambiar",
          "wf.tarea.unir",
          "wf.documento.duplicar",
          "wf.documento.agregar.libre",
          "wf.documento.agregar.trd",
          "wf.indice.editar",
          "wf.actividad.seleccionar.area",
          "wf.actividad.seleccionar.usuario",
          "wf.tarea.reasignar",
          "wf.respuesta.libre",
          "wf.compartir.usuario.interno",
          "wf.compartir.email",
          "wf.estado.pendiente.aprobacion",
          "wf.lista.pendiente.aprobacion",
          "wf.respuesta.tramite",
          "wf.respuesta.tramite.reasignar",
          "wf.flujo.cambiar",
          "wf.respuesta.reversar",
          "wf.util.paginacion",
          "wf.util.copia.estructura.produccion",
          "wf.tarea.devolver",
          "wf.indice.batch.actualizar",
          "wf.visor.express",
          "wf.tarea.asignar",
          "wf.ver.version.restaurar",
          "wf.ver.version.eliminar",
          "wf.ver.version.reemplazar",
          "wf.ver.master.version.reemplazar",
          "wf.tarea.flujos.consultar",
          "wf.documentos.cambiar-tipologia",
          "wf.diagram.importador.ruta",
          "wf.diagram.flujo.crear",
          "wf.diagram.actividad.agregar",
          "wf.diagram.actividad.conectar",
          "wf.diagram.actividad.eliminar",
          "wf.diagram.conector.eliminar",
          "wf.diagramador",
          "ra.radicado.crear",
          "ra.destino.interno.adicionar",
          "ra.consultar",
          "ra.radicado.editar",
          "ra.radicado.eliminar",
          "ra.guia.generar",
          "ra.guia.imprimir",
          "ra.guia.eliminar",
          "ra.guia.editar",
          "ra.gestion.respuesta",
          "ra.gestion.reportes",
          "ra.correspondencia.historial",
          "ra.control.correspondencia",
          "ra.interna.radicacion",
          "ra.interna.consultar"
        ]
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## HTTP 3: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6Q:00000002"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 0,
      "updatedAt": null
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6Q:00000002",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 4: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6P:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 0,
      "updatedAt": null
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6P:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 5: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "violet",
    "sidebarPattern": "school",
    "expectedRevision": 0
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6Q:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "violet",
      "sidebarPattern": "school",
      "revision": 1,
      "updatedAt": "2026-12-14T13:39:18Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6Q:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 6: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6P:00000004"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "violet",
      "sidebarPattern": "school",
      "revision": 1,
      "updatedAt": "2026-12-14T13:39:18Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6P:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 7: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "gray",
    "sidebarPattern": "none",
    "expectedRevision": 1,
    "usuarioId": 136
  }
}
```

### Salida observada

```json
{
  "status": 400,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6Q:00000004"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_INVALID",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPSUJ0NV6Q:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "request",
        "Operation": "ValidarSolicitud",
        "TechnicalDetail": "La solicitud de preferencias no es válida."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_INVALID",
        "Message": "La solicitud de preferencias no es válida.",
        "UserMessage": "La solicitud de preferencias no es válida.",
        "Field": null
      }
    ]
  }
}
```

## HTTP 8: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "lightBlue",
    "sidebarPattern": "geometry",
    "expectedRevision": 1
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6P:00000005"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "lightBlue",
      "sidebarPattern": "geometry",
      "revision": 2,
      "updatedAt": "2026-12-14T13:39:19Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6P:00000005",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 9: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "white",
    "sidebarPattern": "nature",
    "expectedRevision": 1
  }
}
```

### Salida observada

```json
{
  "status": 409,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6Q:00000005"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_CONFLICT",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPSUJ0NV6Q:00000005",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "transaction",
        "Operation": "GuardarPreferencia",
        "TechnicalDetail": "La preferencia cambió. Consulte su estado antes de guardar de nuevo."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_CONFLICT",
        "Message": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "UserMessage": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "Field": null
      }
    ]
  }
}
```

## HTTP 10: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "sky",
    "sidebarPattern": "documents",
    "expectedRevision": 2
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6P:00000006"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6P:00000006",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 11: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "gray",
    "sidebarPattern": "technology",
    "expectedRevision": 2
  }
}
```

### Salida observada

```json
{
  "status": 409,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6R:00000001"
  },
  "body": {
    "success": false,
    "message": "SIDEBAR_PREFERENCE_CONFLICT",
    "data": null,
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "rejected",
      "RequestId": "0HNQPSUJ0NV6R:00000001",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": {
        "Stage": "transaction",
        "Operation": "GuardarPreferencia",
        "TechnicalDetail": "La preferencia cambió. Consulte su estado antes de guardar de nuevo."
      }
    },
    "errors": [
      {
        "Type": "Business",
        "Code": "SIDEBAR_PREFERENCE_CONFLICT",
        "Message": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "UserMessage": "La preferencia cambió. Consulte su estado antes de guardar de nuevo.",
        "Field": null
      }
    ]
  }
}
```

## HTTP 12: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6Q:00000006"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 0,
      "updatedAt": null
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6Q:00000006",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 13: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "white",
    "sidebarPattern": "nature",
    "expectedRevision": 0
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUJ0NV6P:00000007"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "white",
      "sidebarPattern": "nature",
      "revision": 1,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUJ0NV6P:00000007",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 14: POST /api/accout/ValidaUserAplicacion

### Entrada

```json
{
  "userId": null,
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 2,
    "IdModulo": 12,
    "User": "LUZ.AGUILERA",
    "Password": "[OCULTO]"
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:59:22.4479726Z",
      "usuario": {
        "usuarioId": 141,
        "IdUsuarioWorkflow": 137,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 27,
        "IdUsuarioDa": 4,
        "login": "LUZ.AGUILERA",
        "email": "[DATO PERSONAL OCULTO]",
        "nombre": "[DATO PERSONAL OCULTO]",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "WF",
        "fechaLimiteAcceso": null,
        "claims": [
          {
            "nombre": "perm",
            "valor": "gd.manager.produccion"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.generar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.anular"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.almacenar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.manager.configuracion"
          },
          {
            "nombre": "perm",
            "valor": "gd.manager.gestion"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar.registro"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.archivar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.archivo.prestamo"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.asignar.uc"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.asignar.exp"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.seleccionar.clase"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.exp.clasificar"
          },
          {
            "nombre": "perm",
            "valor": "gd.mensajeria.perfil"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.organica"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.estructura.archivo"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.tvd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.instrumento"
          },
          {
            "nombre": "perm",
            "valor": "gd.produccion.manager"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.fisica"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.expediente"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.unidad.conservacion"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.expediente"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "gd.masterinterno.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "gd.migra.consulta"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.migra.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.ejecuta.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.load.formato"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.auto.vincula.doc.exp"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.update.tipologia"
          },
          {
            "nombre": "perm",
            "valor": "gd.mig.update.indice.batch"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "gd.cor.archiva.tramite"
          },
          {
            "nombre": "perm",
            "valor": "gcor.ctxhist.index.estado"
          },
          {
            "nombre": "perm",
            "valor": "gd.produccion.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.manual"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.automatico"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.datos.externos"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.apps"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.mensajeria"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.alertas"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ruta.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.anotaciones.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.pendiente.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.stamp.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "wf.codigo.default.ejecutar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.predeterminada"
          },
          {
            "nombre": "perm",
            "valor": "wf.sello.adjuntar"
          },
          {
            "nombre": "perm",
            "valor": "wf.usuario.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.recuperar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.unir"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.duplicar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.trd"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.area"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.usuario.interno"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.email"
          },
          {
            "nombre": "perm",
            "valor": "wf.lista.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.flujo.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.reversar"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.paginacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.copia.estructura.produccion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.relaciona.expediente"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.devolver"
          },
          {
            "nombre": "perm",
            "valor": "wf.gabinete.exportar"
          },
          {
            "nombre": "perm",
            "valor": "wf.gabinete.master.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.workflow.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.workflow.reasignar.sii"
          },
          {
            "nombre": "perm",
            "valor": "wf.doc.copia.expediente"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.batch.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.guardar"
          },
          {
            "nombre": "perm",
            "valor": "wf.reasign.user.gestionar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.asignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.master.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.registro.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.registro.flujo"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion.rue"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion.virtual"
          },
          {
            "nombre": "perm",
            "valor": "wf.sii.tarea.gestion"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.importador.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.flujo.crear"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.conectar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.conector.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagramador"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.crear"
          },
          {
            "nombre": "perm",
            "valor": "ra.destino.interno.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.generar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.respuesta"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.reportes"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.remision.interna"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.gestion.simple"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.historial"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.archivar"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.reversar"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.reversar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.archivar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicacion"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.nombre.tercero"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tercero.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.tipo.tramite.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.documento.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_AUDITORIA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_CONFIG"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_CTX_HIST_OPERAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_MENU_VER"
          },
          {
            "nombre": "perm",
            "valor": "ADM_OCR_ALMACENAMIENTO_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_ASIGNAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_AUDITORIA_CONSULTAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_CONSULTAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_CREAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_EDITAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_PERFIL_ESTADO"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_REVOCAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_USUARIO_ASIGNAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_RBAC_USUARIO_REVOCAR"
          },
          {
            "nombre": "perm",
            "valor": "ADM_TERCEROS_HOMONIMIA_CONSULTA"
          },
          {
            "nombre": "perm",
            "valor": "ADM_TERCEROS_HOMONIMIA_OPERAR"
          }
        ],
        "permisos": [
          "gd.manager.produccion",
          "gd.doc.generar",
          "gd.doc.anular",
          "gd.doc.eliminar",
          "gd.doc.almacenar",
          "gd.doc.radicar.enviar",
          "gd.manager.configuracion",
          "gd.manager.gestion",
          "gd.uc.registrar",
          "gd.uc.editar",
          "gd.uc.eliminar",
          "gd.uc.archivar",
          "gd.uc.trd.aplicar",
          "gd.uc.trasladar",
          "gd.exp.registrar",
          "gd.exp.editar",
          "gd.exp.eliminar",
          "gd.exp.archivar",
          "gd.exp.trd.aplicar",
          "gd.exp.trasladar",
          "gd.doc.registrar",
          "gd.doc.editar",
          "gd.doc.eliminar.registro",
          "gd.doc.archivar",
          "gd.doc.trd.aplicar",
          "gd.doc.trasladar",
          "gd.archivo.prestamo",
          "gd.doc.clasificar",
          "gd.doc.asignar.uc",
          "gd.doc.asignar.exp",
          "gd.doc.seleccionar.clase",
          "gd.uc.clasificar",
          "gd.exp.clasificar",
          "gd.mensajeria.perfil",
          "gd.admin.organica",
          "gd.admin.estructura.archivo",
          "gd.admin.trd",
          "gd.admin.tvd",
          "gd.admin.ccd",
          "gd.admin.instrumento",
          "gd.produccion.manager",
          "gd.gestion.fisica",
          "gd.gestion.expediente",
          "gd.gestion.unidad.conservacion",
          "gd.consulta.expediente",
          "gd.consulta.ccd",
          "gd.consulta.trd",
          "gd.firma.digital",
          "gd.masterinterno.radicar.enviar",
          "gd.visor.express",
          "gd.migra.consulta",
          "gd.mig.migra.formato",
          "gd.mig.ejecuta.formato",
          "gd.mig.load.formato",
          "gd.mig.version.reemplazar",
          "gd.mig.auto.vincula.doc.exp",
          "gd.mig.update.tipologia",
          "gd.mig.update.indice.batch",
          "gd.ver.version.restaurar",
          "gd.ver.version.eliminar",
          "gd.ver.version.reemplazar",
          "gd.cor.archiva.tramite",
          "gcor.ctxhist.index.estado",
          "gd.produccion.documentos.cambiar-tipologia",
          "wf.seleccion.manual",
          "wf.seleccion.automatico",
          "wf.imagen.actualizar",
          "wf.datos.externos",
          "wf.interactuar.apps",
          "wf.interactuar.mensajeria",
          "wf.interactuar.alertas",
          "wf.imagen.indice.editar",
          "wf.ruta.cambiar",
          "wf.anotaciones.interactuar",
          "wf.pendiente.interactuar",
          "wf.firma.agregar",
          "wf.stamp.agregar",
          "wf.imagen.adjuntar.usuario",
          "wf.imagen.imprimir",
          "wf.codigo.default.ejecutar",
          "wf.imagen.adjuntar.predeterminada",
          "wf.sello.adjuntar",
          "wf.usuario.cambiar",
          "wf.tarea.recuperar",
          "wf.tarea.unir",
          "wf.documento.duplicar",
          "wf.documento.agregar.libre",
          "wf.documento.agregar.trd",
          "wf.indice.editar",
          "wf.actividad.seleccionar.area",
          "wf.actividad.seleccionar.usuario",
          "wf.tarea.reasignar",
          "wf.respuesta.libre",
          "wf.compartir.usuario.interno",
          "wf.compartir.email",
          "wf.lista.pendiente.aprobacion",
          "wf.respuesta.tramite",
          "wf.respuesta.tramite.reasignar",
          "wf.flujo.cambiar",
          "wf.respuesta.reversar",
          "wf.util.paginacion",
          "wf.util.copia.estructura.produccion",
          "wf.util.relaciona.expediente",
          "wf.firma.digital",
          "wf.tarea.devolver",
          "wf.gabinete.exportar",
          "wf.gabinete.master.eliminar",
          "wf.tarea.workflow.reasignar",
          "wf.tarea.workflow.reasignar.sii",
          "wf.doc.copia.expediente",
          "wf.indice.batch.actualizar",
          "wf.visor.express",
          "wf.documento.guardar",
          "wf.reasign.user.gestionar",
          "wf.tarea.asignar",
          "wf.ver.version.restaurar",
          "wf.ver.version.eliminar",
          "wf.ver.version.reemplazar",
          "wf.ver.master.version.reemplazar",
          "wf.sii.tarea.registro.ruta",
          "wf.sii.tarea.registro.flujo",
          "wf.sii.tarea.gestion.rue",
          "wf.sii.tarea.gestion.virtual",
          "wf.sii.tarea.gestion",
          "wf.diagram.importador.ruta",
          "wf.diagram.flujo.crear",
          "wf.diagram.actividad.agregar",
          "wf.diagram.actividad.conectar",
          "wf.diagram.actividad.eliminar",
          "wf.diagram.conector.eliminar",
          "wf.diagramador",
          "ra.radicado.crear",
          "ra.destino.interno.adicionar",
          "ra.consultar",
          "ra.radicado.editar",
          "ra.radicado.eliminar",
          "ra.guia.generar",
          "ra.guia.imprimir",
          "ra.guia.eliminar",
          "ra.guia.editar",
          "ra.gestion.respuesta",
          "ra.gestion.correspondencia",
          "ra.gestion.reportes",
          "ra.correspondencia.remision.interna",
          "ra.correspondencia.gestion.simple",
          "ra.correspondencia.historial",
          "ra.correspondencia.archivar",
          "ra.correspondencia.reversar",
          "ra.correspondencia.reasignar",
          "ra.control.reversar",
          "ra.control.reasignar",
          "ra.control.correspondencia",
          "ra.control.archivar",
          "ra.interna.radicacion",
          "ra.interna.nombre.tercero",
          "ra.interna.tercero.adicionar",
          "ra.interna.tercero.editar",
          "ra.interna.tercero.eliminar",
          "ra.interna.radicado.editar",
          "ra.interna.tipo.tramite.editar",
          "ra.interna.documento.editar",
          "ra.interna.consultar",
          "ra.radicado.imprimir",
          "ra.documentos.cambiar-tipologia",
          "ADM_CTX_HIST_AUDITORIA",
          "ADM_CTX_HIST_CONFIG",
          "ADM_CTX_HIST_CONSULTA",
          "ADM_CTX_HIST_OPERAR",
          "ADM_MENU_VER",
          "ADM_OCR_ALMACENAMIENTO_CONSULTA",
          "ADM_RBAC_ASIGNAR",
          "ADM_RBAC_AUDITORIA_CONSULTAR",
          "ADM_RBAC_CONSULTAR",
          "ADM_RBAC_PERFIL_CREAR",
          "ADM_RBAC_PERFIL_EDITAR",
          "ADM_RBAC_PERFIL_ESTADO",
          "ADM_RBAC_REVOCAR",
          "ADM_RBAC_USUARIO_ASIGNAR",
          "ADM_RBAC_USUARIO_REVOCAR",
          "ADM_TERCEROS_HOMONIMIA_CONSULTA",
          "ADM_TERCEROS_HOMONIMIA_OPERAR"
        ]
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## HTTP 15: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IS:00000002"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IS:00000002",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 16: POST /api/accout/ValidaUserAplicacion

### Entrada

```json
{
  "userId": null,
  "method": "POST",
  "path": "/api/accout/ValidaUserAplicacion",
  "headers": {
    "Content-Type": "application/json"
  },
  "body": {
    "IdEmpresa": 2,
    "IdModulo": 12,
    "User": "carolina.cruz",
    "Password": "[OCULTO]"
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json; charset=utf-8",
    "cache-control": null,
    "x-request-id": null
  },
  "body": {
    "success": true,
    "message": "AUTH_SUCCESS",
    "data": {
      "token": "[OCULTO]",
      "expiracion": "2026-12-14T13:59:22.7589841Z",
      "usuario": {
        "usuarioId": 136,
        "IdUsuarioWorkflow": 139,
        "IdUsuarioWorkflowExt": 0,
        "IdUsuarioRadicador": 30,
        "IdUsuarioDa": 8,
        "login": "carolina.cruz",
        "email": "[DATO PERSONAL OCULTO]",
        "nombre": "[DATO PERSONAL OCULTO]",
        "activo": true,
        "defaulalias": null,
        "defaulaliaswf": "WF",
        "fechaLimiteAcceso": "2027-12-09T00:00:00",
        "claims": [
          {
            "nombre": "perm",
            "valor": "gd.manager.produccion"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.generar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.anular"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.doc.radicar.enviar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.registrar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.editar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trd.aplicar"
          },
          {
            "nombre": "perm",
            "valor": "gd.uc.trasladar"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.organica"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.estructura.archivo"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.admin.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.gestion.unidad.conservacion"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.ccd"
          },
          {
            "nombre": "perm",
            "valor": "gd.consulta.trd"
          },
          {
            "nombre": "perm",
            "valor": "gd.firma.digital"
          },
          {
            "nombre": "perm",
            "valor": "gd.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.manual"
          },
          {
            "nombre": "perm",
            "valor": "wf.seleccion.automatico"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.datos.externos"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.apps"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.mensajeria"
          },
          {
            "nombre": "perm",
            "valor": "wf.interactuar.alertas"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ruta.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.anotaciones.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.pendiente.interactuar"
          },
          {
            "nombre": "perm",
            "valor": "wf.firma.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.stamp.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "wf.codigo.default.ejecutar"
          },
          {
            "nombre": "perm",
            "valor": "wf.imagen.adjuntar.predeterminada"
          },
          {
            "nombre": "perm",
            "valor": "wf.sello.adjuntar"
          },
          {
            "nombre": "perm",
            "valor": "wf.usuario.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.unir"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.duplicar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.documento.agregar.trd"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.editar"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.area"
          },
          {
            "nombre": "perm",
            "valor": "wf.actividad.seleccionar.usuario"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.libre"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.usuario.interno"
          },
          {
            "nombre": "perm",
            "valor": "wf.compartir.email"
          },
          {
            "nombre": "perm",
            "valor": "wf.estado.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.lista.pendiente.aprobacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.tramite.reasignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.flujo.cambiar"
          },
          {
            "nombre": "perm",
            "valor": "wf.respuesta.reversar"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.paginacion"
          },
          {
            "nombre": "perm",
            "valor": "wf.util.copia.estructura.produccion"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.devolver"
          },
          {
            "nombre": "perm",
            "valor": "wf.indice.batch.actualizar"
          },
          {
            "nombre": "perm",
            "valor": "wf.visor.express"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.asignar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.restaurar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.ver.master.version.reemplazar"
          },
          {
            "nombre": "perm",
            "valor": "wf.tarea.flujos.consultar"
          },
          {
            "nombre": "perm",
            "valor": "wf.documentos.cambiar-tipologia"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.importador.ruta"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.flujo.crear"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.agregar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.conectar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.actividad.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagram.conector.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "wf.diagramador"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.crear"
          },
          {
            "nombre": "perm",
            "valor": "ra.destino.interno.adicionar"
          },
          {
            "nombre": "perm",
            "valor": "ra.consultar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.radicado.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.generar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.imprimir"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.eliminar"
          },
          {
            "nombre": "perm",
            "valor": "ra.guia.editar"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.respuesta"
          },
          {
            "nombre": "perm",
            "valor": "ra.gestion.reportes"
          },
          {
            "nombre": "perm",
            "valor": "ra.correspondencia.historial"
          },
          {
            "nombre": "perm",
            "valor": "ra.control.correspondencia"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.radicacion"
          },
          {
            "nombre": "perm",
            "valor": "ra.interna.consultar"
          }
        ],
        "permisos": [
          "gd.manager.produccion",
          "gd.doc.generar",
          "gd.doc.anular",
          "gd.doc.eliminar",
          "gd.doc.radicar.enviar",
          "gd.uc.registrar",
          "gd.uc.editar",
          "gd.uc.eliminar",
          "gd.uc.trd.aplicar",
          "gd.uc.trasladar",
          "gd.admin.organica",
          "gd.admin.estructura.archivo",
          "gd.admin.trd",
          "gd.admin.ccd",
          "gd.gestion.unidad.conservacion",
          "gd.consulta.ccd",
          "gd.consulta.trd",
          "gd.firma.digital",
          "gd.visor.express",
          "wf.seleccion.manual",
          "wf.seleccion.automatico",
          "wf.imagen.actualizar",
          "wf.datos.externos",
          "wf.interactuar.apps",
          "wf.interactuar.mensajeria",
          "wf.interactuar.alertas",
          "wf.imagen.indice.editar",
          "wf.ruta.cambiar",
          "wf.anotaciones.interactuar",
          "wf.pendiente.interactuar",
          "wf.firma.agregar",
          "wf.stamp.agregar",
          "wf.imagen.adjuntar.usuario",
          "wf.imagen.imprimir",
          "wf.codigo.default.ejecutar",
          "wf.imagen.adjuntar.predeterminada",
          "wf.sello.adjuntar",
          "wf.usuario.cambiar",
          "wf.tarea.unir",
          "wf.documento.duplicar",
          "wf.documento.agregar.libre",
          "wf.documento.agregar.trd",
          "wf.indice.editar",
          "wf.actividad.seleccionar.area",
          "wf.actividad.seleccionar.usuario",
          "wf.tarea.reasignar",
          "wf.respuesta.libre",
          "wf.compartir.usuario.interno",
          "wf.compartir.email",
          "wf.estado.pendiente.aprobacion",
          "wf.lista.pendiente.aprobacion",
          "wf.respuesta.tramite",
          "wf.respuesta.tramite.reasignar",
          "wf.flujo.cambiar",
          "wf.respuesta.reversar",
          "wf.util.paginacion",
          "wf.util.copia.estructura.produccion",
          "wf.tarea.devolver",
          "wf.indice.batch.actualizar",
          "wf.visor.express",
          "wf.tarea.asignar",
          "wf.ver.version.restaurar",
          "wf.ver.version.eliminar",
          "wf.ver.version.reemplazar",
          "wf.ver.master.version.reemplazar",
          "wf.tarea.flujos.consultar",
          "wf.documentos.cambiar-tipologia",
          "wf.diagram.importador.ruta",
          "wf.diagram.flujo.crear",
          "wf.diagram.actividad.agregar",
          "wf.diagram.actividad.conectar",
          "wf.diagram.actividad.eliminar",
          "wf.diagram.conector.eliminar",
          "wf.diagramador",
          "ra.radicado.crear",
          "ra.destino.interno.adicionar",
          "ra.consultar",
          "ra.radicado.editar",
          "ra.radicado.eliminar",
          "ra.guia.generar",
          "ra.guia.imprimir",
          "ra.guia.eliminar",
          "ra.guia.editar",
          "ra.gestion.respuesta",
          "ra.gestion.reportes",
          "ra.correspondencia.historial",
          "ra.control.correspondencia",
          "ra.interna.radicacion",
          "ra.interna.consultar"
        ]
      }
    },
    "meta": null,
    "errors": []
  }
}
```

## HTTP 17: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IS:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "white",
      "sidebarPattern": "nature",
      "revision": 1,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IS:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 18: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IT:00000003"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "sky",
      "sidebarPattern": "documents",
      "revision": 3,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IT:00000003",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 19: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 141,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "blue",
    "sidebarPattern": "none",
    "expectedRevision": 3
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IS:00000004"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 4,
      "updatedAt": "2026-12-14T13:39:23Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IS:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 20: GET /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "GET",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": null
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IT:00000004"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "white",
      "sidebarPattern": "nature",
      "revision": 1,
      "updatedAt": "2026-12-14T13:39:20Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IT:00000004",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## HTTP 21: PUT /api/account/me/preferencias/sidebar

### Entrada

```json
{
  "userId": 136,
  "method": "PUT",
  "path": "/api/account/me/preferencias/sidebar",
  "headers": {
    "Content-Type": "application/json",
    "Authorization": "[OCULTO]"
  },
  "body": {
    "sidebarColor": "blue",
    "sidebarPattern": "none",
    "expectedRevision": 1
  }
}
```

### Salida observada

```json
{
  "status": 200,
  "headers": {
    "content-type": "application/json",
    "cache-control": "no-store",
    "x-request-id": "0HNQPSUKE21IS:00000005"
  },
  "body": {
    "success": true,
    "message": "OK",
    "data": {
      "sidebarColor": "blue",
      "sidebarPattern": "none",
      "revision": 2,
      "updatedAt": "2026-12-14T13:39:23Z"
    },
    "meta": {
      "Total": 0,
      "Page": 0,
      "PageSize": 0,
      "Status": "success",
      "RequestId": "0HNQPSUKE21IS:00000005",
      "ResponseVersion": null,
      "RetryAfterMs": null,
      "Metadata": null
    },
    "errors": []
  }
}
```

## SQL: before

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:15.8815735Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [],
  "totalTableRows": 0,
  "status": "passed"
}

```

## SQL: despues-primer-put

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:18.595091Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "violet",
      "sidebar_pattern": "school",
      "revision": 1,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:18"
    }
  ],
  "totalTableRows": 1,
  "status": "passed"
}

```

## SQL: despues-rechazo-400

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:19.062642Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "violet",
      "sidebar_pattern": "school",
      "revision": 1,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:18"
    }
  ],
  "totalTableRows": 1,
  "status": "passed"
}

```

## SQL: despues-actualizacion

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:19.5276058Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "lightBlue",
      "sidebar_pattern": "geometry",
      "revision": 2,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:19"
    }
  ],
  "totalTableRows": 1,
  "status": "passed"
}

```

## SQL: despues-conflicto-409

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:19.9981506Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "lightBlue",
      "sidebar_pattern": "geometry",
      "revision": 2,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:19"
    }
  ],
  "totalTableRows": 1,
  "status": "passed"
}

```

## SQL: despues-concurrencia

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:20.4502007Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "sky",
      "sidebar_pattern": "documents",
      "revision": 3,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:20"
    }
  ],
  "totalTableRows": 1,
  "status": "passed"
}

```

## SQL: despues-put-segundo-usuario

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:20.8569103Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 136,
      "sidebar_color": "white",
      "sidebar_pattern": "nature",
      "revision": 1,
      "created_at": "2026-12-14T13:39:20",
      "updated_at": "2026-12-14T13:39:20"
    },
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "sky",
      "sidebar_pattern": "documents",
      "revision": 3,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:20"
    }
  ],
  "totalTableRows": 2,
  "status": "passed"
}

```

## SQL: despues-reinicio

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:23.0585882Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 136,
      "sidebar_color": "white",
      "sidebar_pattern": "nature",
      "revision": 1,
      "created_at": "2026-12-14T13:39:20",
      "updated_at": "2026-12-14T13:39:20"
    },
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "sky",
      "sidebar_pattern": "documents",
      "revision": 3,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:20"
    }
  ],
  "totalTableRows": 2,
  "status": "passed"
}

```

## SQL: restauracion-141

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:23.5265012Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 136,
      "sidebar_color": "white",
      "sidebar_pattern": "nature",
      "revision": 1,
      "created_at": "2026-12-14T13:39:20",
      "updated_at": "2026-12-14T13:39:20"
    },
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "blue",
      "sidebar_pattern": "none",
      "revision": 4,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:23"
    }
  ],
  "totalTableRows": 2,
  "status": "passed"
}

```

## SQL: restauracion-136

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:23.9112992Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 136,
      "sidebar_color": "blue",
      "sidebar_pattern": "none",
      "revision": 2,
      "created_at": "2026-12-14T13:39:20",
      "updated_at": "2026-12-14T13:39:23"
    },
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "blue",
      "sidebar_pattern": "none",
      "revision": 4,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:23"
    }
  ],
  "totalTableRows": 2,
  "status": "passed"
}

```

## SQL: estado-final

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:39:24.2878363Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [
    {
      "usuario_gestion_id": 136,
      "sidebar_color": "blue",
      "sidebar_pattern": "none",
      "revision": 2,
      "created_at": "2026-12-14T13:39:20",
      "updated_at": "2026-12-14T13:39:23"
    },
    {
      "usuario_gestion_id": 141,
      "sidebar_color": "blue",
      "sidebar_pattern": "none",
      "revision": 4,
      "created_at": "2026-12-14T13:39:18",
      "updated_at": "2026-12-14T13:39:23"
    }
  ],
  "totalTableRows": 2,
  "status": "passed"
}

```

## Restablecimiento y cierre

```json
{
  "restoration": [
    {
      "userId": 141,
      "status": "passed",
      "data": {
        "sidebarColor": "blue",
        "sidebarPattern": "none",
        "revision": 4,
        "updatedAt": "2026-12-14T13:39:23Z"
      },
      "originalRowExisted": false
    },
    {
      "userId": 136,
      "status": "passed",
      "data": {
        "sidebarColor": "blue",
        "sidebarPattern": "none",
        "revision": 2,
        "updatedAt": "2026-12-14T13:39:23Z"
      },
      "originalRowExisted": false
    }
  ],
  "ownedProcessStopped": true
}
```

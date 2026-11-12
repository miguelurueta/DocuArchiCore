# REAL-09 — Registro real y verificación de persistencia

**APROBADA.** Un único POST autenticado devolvió HTTP200 en415ms y creó el radicado **2600466700158**.

| Identidad | Valor |
|---|---|
| Documento | 1050 |
| Estado | 328, valor0 |
| Plantilla | 67 / RAD_GESTION |
| Trámite | 1 |
| Remitente externo | 7 |
| Destinatario interno | 141 |
| Radicador propietario | 27 |
| Tarea Workflow | 1140 |
| Ruta efectiva | 9 |

Marcador visible: `PRUEBA SCRUM-496 REAL-09 2026-11-12T15-54-56-623Z`. El registro queda conservado para REAL-10/REAL-11.

Se verificó exactamente un documento, estado, registro general, solicitud de respuesta y tarea nuevos. Los consecutivos globales pasaron157→158 una sola vez; los salientes436 y pendientes131 se mantuvieron iguales. Los registros previos se conservaron.

La identificación se obtuvo por la API real de asignación dinámica del script794 y se contrastó con el remitente existente, sin guardar su valor personal en la evidencia. Los campos dinámicos y nombres se compararon en memoria. La fecha26/11/2026 procede del calendario configurado; REAL-04.2 sobre festivos2026 continúa pendiente.

## Corrección de la interpretación del arnés

Se retira el supuesto dato faltante del ID136 y el fallo de remitente en REAL-09: la interpretación del arnés era incorrecta. RegistroPlantillaBuilder conserva desde antes de SCRUM-496 el mapeo físico histórico: Destinatario_Externo_id_Dest_Ext guarda destinatario interno; Remit_Dest_Interno_id_Remit_Dest_Int guarda remitente externo. El radicado anterior2600466700157 tiene remitente externo7 y destinatario interno136, ambos existentes, con identificación y nombre coherentes. No se repararon datos ni se cambió producción.

El primer reporte conserva53 comprobaciones correctas y una aserción inválida sobre el significado de las columnas. Se preservan el reporte y la fuente inicial con su SHA. La continuación, exclusivamente de lectura, aprobó40 comprobaciones del mapeo correcto, documento/solicitud/Workflow y consulta HTTP del activo. No se repitió el POST ni se consumió otro consecutivo.

## REAL-05 completada

La consulta autenticada devuelve TieneActivoEstado0:true, estado328/documento1050, tarea1140, ruta9, trámite1 y destino documental. Esto completa la rama positiva que no existía en la prueba anterior; la evidencia anterior sin activo se conserva.

- [POST inicial y persistencia](09-registro-entrante-2026-11-12T15-54-43-141Z.md).
- [Verificación de lectura aprobada](09-verificacion-registro-2026-11-12T16-00-24-393Z.md).
- [Detalle consolidado JSON](09-Resultado-Consolidado.json).

La corrección del arnés se conserva en `Tools/e2e-agent/src/scrum496RealRegistrarEntrante.cjs`; el journal impide otra alta automática. No hay SQL de escritura del arnés ni limpieza automática. No se certifica navegador, IIS ni carga de archivos.

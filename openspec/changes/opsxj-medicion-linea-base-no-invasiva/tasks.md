## 1. Prompt de observación

- [x] 1.1 [S] Crear guía de uso y alcance de captura. Área/archivos: `Docs/Architecture/Opsxj/Core/Exploracion/Medicion-Linea-Base-OPSXJ/README.md`. Origen: D-01, D-07, RQ-01, RQ-08. Verificación: distingue preparación documental de medición real y enlaza el cambio y la exploración.
- [x] 1.2 [M] Implementar prompt de captura pasiva por agente. Área/archivos: `Medicion-Linea-Base-OPSXJ/PROMPT-CAPTURA-LINEA-BASE-OPSXJ.md`. Origen: D-01, D-02, D-03, D-06, RQ-01, RQ-02, RQ-03, RQ-04, RQ-06, RQ-07. Verificación: contiene preflight, fuentes, presupuesto, conservación del comando, sanitización y tratamiento independiente del fallo de captura.

## 2. Contrato documental de evidencia

- [x] 2.1 [S] Definir plantilla de identidad y presupuesto de sesión. Área/archivos: `Medicion-Linea-Base-OPSXJ/session.template.json`. Origen: D-02, D-03, D-04, RQ-02, RQ-03, RQ-04, RQ-08. Verificación: JSON válido, marcado template, sin datos reales ni secretos.
- [x] 2.2 [S] Definir plantilla de evento atribuible. Área/archivos: `Medicion-Linea-Base-OPSXJ/event.template.json`. Origen: D-04, D-06, RQ-03, RQ-06, RQ-07. Verificación: separa identidad, fuente, resultado original y observación auxiliar.
- [x] 2.3 [S] Definir plantilla de resumen y métricas. Área/archivos: `Medicion-Linea-Base-OPSXJ/summary.template.json; METRICAS-Y-EVIDENCIA.md`. Origen: D-04, D-05, RQ-05, RQ-08. Verificación: desconocidos null, cobertura y procedencia explícitas, intervalos solapados no sumados y ahorro sin datos no calculado.

## 3. Integración y verificación

- [x] 3.1 [S] Crear checklist de integridad y límites de la medición. Área/archivos: `Medicion-Linea-Base-OPSXJ/CHECKLIST-CAPTURA.md`. Origen: D-01..D-07, RQ-01..RQ-08. Verificación: mapea los requisitos a controles verificables y declara pendiente el ensayo real.
- [x] 3.2 [S] Enlazar el prompt de línea base desde los índices existentes. Área/archivos: `Exploracion/README.md; Prompts-Estabilizacion-Publicacion-Git-Y-Cierre/README.md`. Origen: D-07, RQ-08. Verificación: enlaces locales resuelven y el paquete conserva la secuencia previa.
- [x] 3.3 [S] Validar estructura, alcance y conservación de archivos ajenos. Área/archivos: artefactos del change, paquete documental y `evidence/documentation-validation.json`. Origen: D-07, RQ-01, RQ-08. Verificación: OpenSpec estricto, JSON/enlaces/checklist coherentes, sin diff ejecutable; evidencia declara medición real no ejecutada.

## 1. Preparación y contrato

- [x] 1.1 Verificar el estado y las ramas de `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Repository` y `MiApp.Services`, preservando cambios locales no relacionados.
- [x] 1.2 Agregar pruebas de regresión que demuestren el fallo actual: ciclos con `idInstrumento = 0`, `idTipoInstrumento = 0` o `tipoInstrumento` vacío en `create-model` y `edit-model`.
- [x] 1.3 Fijar en pruebas la identidad contextual `(idInstrumento, idCiclo)` y el orden determinista por instrumento y ciclo.

## 2. Consulta y composición contextual

- [x] 2.1 Ajustar o reutilizar la consulta parametrizada de `MiApp.Repository` para obtener ciclos por `idTipoInstrumento`, tratando `estado_ciclo_archivo` como discriminador de tipo y no como booleano de actividad.
- [x] 2.2 Implementar en `MiApp.Services` un componente con interfaz que agrupe instrumentos visibles por tipo y consulte los ciclos una sola vez por cada tipo distinto.
- [x] 2.3 Mapear cada combinación válida instrumento-ciclo a `CicloArchivoDto` usando el instrumento como fuente de `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento` y la fila de ciclo como fuente de `idCiclo` y `nombreCiclo`.
- [x] 2.4 Rechazar de forma sanitizada fuentes con identificadores no positivos o nombres/tipos vacíos, sin devolver un HTTP 200 contractualmente inválido.
- [x] 2.5 Confirmar que no se requiere modificar `CicloArchivoDto`; si se modifica documentación o metadatos del DTO, conservar exactamente los nombres JSON existentes.

## 3. Integración con los modelos de expediente

- [x] 3.1 Reordenar `ExpedienteCreateModelService` para resolver primero instrumentos autorizados y después componer `ciclos` contextualizados.
- [x] 3.2 Integrar el mismo compositor en `ExpedienteEditModelService` y verificar la pareja persistida `(expediente.idInstrumento, expediente.idCiclo)`.
- [x] 3.3 Implementar el tratamiento funcional del instrumento persistido fuera de alcance, inactivo o incompatible sin ampliar permisos ni fabricar contexto.
- [x] 3.4 Registrar cualquier interfaz/implementación nueva mediante el mecanismo DI modular existente y verificar su lifetime.

## 4. Pruebas automáticas

- [x] 4.1 Cubrir unitariamente instrumentos TRD y TVD, varios instrumentos del mismo tipo, tipos sin ciclos, ausencia de instrumentos y fallos sanitizados.
- [x] 4.2 Agregar regresión explícita para `idCiclo = 4`, comprobando que no se sustituye por `idTipoInstrumento` y que todos los campos contextuales son positivos.
- [x] 4.3 Validar por contrato JSON ambos endpoints y asegurar que cada ciclo exitoso contiene los cinco campos válidos.
- [x] 4.4 Cubrir Repository con filtros parametrizados por tipo y comprobar que no queda un filtro fijo `estado_ciclo_archivo = 1` en el flujo agregado.
- [x] 4.5 Ejecutar las suites focales de expedientes e instrumentos y compilar conjuntamente los repositorios satélite afectados.
- [x] 4.6 Ejecutar integración MySQL/Testcontainers para TRD y TVD; si Docker no está disponible, registrar el skip explícito exigido por las reglas backend.

## 5. Documentación y validación final

- [x] 5.1 Corregir la documentación SCRUM-400 que actualmente declara válidos `0`, `0` y `""`, y documentar `(idInstrumento, idCiclo)` como clave contextual para frontend.
- [x] 5.2 Actualizar los contratos y flujos AS-BUILT de SCRUM-400/SCRUM-402 con las fuentes reales de cada campo y la regla legacy conservada.
- [x] 5.3 Ejecutar `openspec validate correccion-contexto-ciclos-expediente --strict` y resolver cualquier incumplimiento.
- [x] 5.4 Verificar respuestas reales o fixtures representativos de `create-model` y `edit-model`, confirmando ausencia total de identificadores cero en `ciclos`.

# Refinamiento SCRUM-505

Revisor: Codex. Alcance: acuerdos de esta sesión, prompt Jira incorporado en design.md, fuentes SCRUM-504 y maqueta React leída sin cambios.

Decisiones D-01..D-08 y requisitos RQ-01..RQ-13 cubren seis comandos, revisión opcional R02 y filtro exacto R06. Se corrigió la etiqueta R04 usada erróneamente para detalle; la ruta real continúa siendo /perfiles/{perfilCodigo} (R02). Se conserva R04 /perfiles/{perfilCodigo}/permisos.

Composición multi_repo_compatible_sequence con PR coordinador 807 verificado abierto. Cinco repos backend implementation_required, modelos/DTOs primero, persistencia, servicios, API y Core final. Core exige full_reconstruct; no confundir PR individual correcto con conjunto listo para despliegue.

Se conservaron 14 tareas completadas. Las tareas genéricas 4.1/4.4/4.5 se desglosaron por operación/capa; 4.2 se cubre en 4.13 y 4.3 se concreta en 4.34. Documentación por endpoint y tarea final de reconstrucción explícitas. Pendientes tras desglose: 67; el incremento responde a descomposición y no a nuevas APIs o ampliación de alcance.

Preparación en .tmp/scrum505-implementacion no acredita aplicación ni pruebas; fuentes originales verificadas intactas. SQL real: nueve capacidades ya verificadas; archivo configurado actualizado con respaldo. No ejecutar DML real nuevamente ni recrear el soporte de SCRUM-504.

Normas para cada repo hermano: AGENTS.md del coordinador y rutas Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08), resueltas desde D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore. Estructura, declaraciones y revisión textual no prueban runtime. La aceptación ERR/LEG/DOC y el build-manifest vendrán de las fuentes realmente aplicadas/probadas y sus commits vigentes.

## Decision de alcance vigente: conservar desactivacion

El usuario retiro expresamente la eliminacion fisica. Se conserva el alcance de seis comandos y dieciseis APIs implementadas, con desactivacion de perfiles y preservacion de relaciones/auditoria. La propuesta de borrado, sus diez tareas, la capacidad adicional y la migracion asociada quedan retiradas; no se aplicaron al backend ni a docuarchi. No modificar claves foraneas ni crear un registro historico adicional para esa propuesta.

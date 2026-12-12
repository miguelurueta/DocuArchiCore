# Integración frontend de R10/R11

SCRUM-506 agrega backend, no React ni menús. Antecedentes de consultas y perfiles en SCRUM-504/505 están enlazados en README.md. Una pantalla futura consume las consultas vigentes y estos dos POST; la ruta/menu de perfiles requiere su provisión e implementación propias.

Antes del comando obtener estado actual y mostrar intención, motivo e impacto; el backend vuelve a comprobar autoridad y estado. R10/R11 solo reciben motivo/estadoEsperado; no copiar HuellaImpactoEsperada de las APIs distintas de gestión de SCRUM-505. Generar un UUID D por intención y conservarlo para reintentar una respuesta perdida. Cambiar intención requiere otra key y revisión del estado.

200 no equivale siempre a cambio: revisar CambioAplicado y estados. 409 obliga a conciliar, sin reintento ciego ni inventar actor/alias. Mostrar UserMessage y requestId; diagnóstico técnico público ya es seguro y permanece disponible en Network. No prometer logs Console ni invalidación de JWT anteriores. Un nuevo login refleja permisos de sus vías vigentes, incluidas alternativas; no puede autenticarse por nombre de perfil.

El resultado público usa siete campos PascalCase dentro de data y envelope histórico. No recibe IDs de actor/base, SQL ni flags de privilegio. Ninguna prueba backend o diagrama acredita aceptación visual, navegación o funcionalidad de SCRUM-507.

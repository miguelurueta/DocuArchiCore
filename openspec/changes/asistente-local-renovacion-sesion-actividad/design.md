## Decisions

### D-01 Actividad acotada

Registrar pointerdown/keydown/input isTrusted solo en documento visible. Cada minuto comprobar si hubo actividad posterior a última renovación y en últimos cinco minutos. Renovar como máximo cada cinco minutos, con una petición en curso. Solo si sesionLista. No ampliar timeout servidor de 30 minutos, no renovar ventanas ocultas/inactivas ni crear sesiones anónimas.

### D-02 Contrato existente

Usar solicitar('/local/session',{reanudar:true}) con cookie/origen existentes. Token CSRF devuelto debe conservarse según contrato actual. Bootstrap no se reutiliza y no se reintenta una operación de negocio. Ante 401: marcar sesión no lista, limpiar CSRF en memoria, detener futuros intentos y explicar ejecutar iniciador; conservar campos. Otros fallos de red no se confunden con vencimiento; se mantiene control por servidor.

### D-03 Evidencia

Navegador/HttpListener reales sin DB; reloj JS adelantado solo en test para evitar esperar minutos. Visibilidad simulada en test para rama hidden; vencimiento mediante harness existente exclusivamente de prueba. Verificar intervalo, sesión estable, datos conservados, ausencia de tráfico o bootstrap automático tras 401. Regresión de diez casos de recarga. Documentación incremental manual JS y hashes; ERR/LEG C# no aplican porque no cambia contrato ni servidor.

# Riesgos y compatibilidad vigentes

1. La sobrecarga sin empresa existe como obsoleta y rechaza; los consumidores funcionales usan la firma con idEmpresa. Recompilar con los contratos coordinados.
2. La idempotencia persistida esta delimitada por empresa; claves antiguas sin ese prefijo requieren coordinacion de despliegue y no se reinterpretan silenciosamente.
3. Un fallo o cancelacion post-commit conserva los registros; la recuperacion de SCRUM-245 reintenta los elegibles. PUBLICADO y estados excluidos no se republican indiscriminadamente. No hay garantia exactly-once.
4. La transaccion exige MySQL, InnoDB y unicidad persistente. No se realizan DDL ni migraciones con este cierre.
5. EnablePartialSuccess no autoriza aceptar listas con direcciones invalidas. AddEmailDispatchEngine registra el servicio aunque el flag EnableDispatchService sea false; documentar esa composicion al configurar despliegues.
6. Azure requiere su adaptador habilitado y secretos de despliegue; MessageBus en memoria solo acredita transporte local. La cola efectiva es configurable.
7. No cambiar DefaultDbAlias con mensajes pendientes. API, consumidor y recuperacion comparten una base por instancia/cola.
8. Disponer los tres EN_COLA historicos antes de activar Workers. Este cierre no activa consumidores ni envia correo real. La segunda empresa HTTP sigue excluida por decision expresa del usuario; las pruebas unitarias de aislamiento siguen vigentes.
9. La evidencia real reutilizada valida recuperacion MySQL -> Azure con fixture desechable. No acredita muerte fisica de un proceso, envio ACS real ni un unico recorrido HTTP -> proveedor real. El control de primera publicacion despues del commit se prueba con dobles y la persistencia/transporte se verifican separadamente.

Los bloqueos historicos de EMAIL-05 y PRs remotos fueron superados con SCRUM-245. Los cortes anteriores se conservan en sus evidencias y en revision-dependencias.md; no representan el estado vigente.

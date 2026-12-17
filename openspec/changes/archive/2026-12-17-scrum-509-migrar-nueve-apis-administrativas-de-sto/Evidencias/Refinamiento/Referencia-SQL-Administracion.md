# Referencia SQL administrativa — SCRUM-509

Fuente revisada: D:\imagenesda\GestorDocumental\Programa gestion documental\Documentacion Casos de uso\gestor documental\base de datos\bsd-base-modulo-admon-2026-08-06\sql-administracion-organizado.

Revisión estática de archivos. No se ejecutaron sentencias SQL, no se consultó una base de datos y no se modificaron los originales externos.

## Resultado verificable

Se ejecutó el validador existente con --verificar-hashes --plan. Resultado: passed; 21 SQL, 307 sentencias, 8 tablas, 20 FK, 17 permisos, 2 perfiles, 7 menús y hashes verificados. El modo devuelto fue validacion_estatica_sin_base_de_datos. Salida, comando, fuentes y hashes en referencia-sql-administracion.json.

Los informes previos del directorio documentan pruebas MySQL 5.1.37 sobre entornos aislados. Son evidencia histórica de ese paquete, no pruebas ejecutadas de SCRUM-509 ni prueba de instalación en docuarchi.

## Separación de responsabilidades observada

| Carpeta | Responsabilidad | Aplicación al incremental |
|---|---|---|
| base/ | Tablas, FK, vista y fila técnica de serialización | Dependencia externa existente; no duplicar su instalación |
| menus/ | Catálogo de menú y vínculo de visibilidad | Sin modificaciones necesarias para autorizar las APIs |
| seguridad/ | Definiciones de permisos en adm_permiso | Archivo nuevo separado para las tres capacidades de procesamiento |
| perfiles/ | Definición/concesiones de perfiles | Solo concesiones explícitas a perfiles existentes acordados |
| operaciones-manuales/ | Membresía adm_usuario_perfil | Fuera del plan general; no asignar personas automáticamente |
| verificaciones/ | Consultas posteriores | Validar catálogo, relaciones y efectos observados |
| historico/ | Versiones previas no ejecutables | Conservar originales y hashes al integrar incrementales |

El archivo seguridad/001-capacidades-rbac.sql define nueve ADM_RBAC_* reservados. No se le agregan capacidades de procesamiento ni se amplían sus concesiones de bootstrap.

## Hallazgo determinante sobre OCR

menus/procesamiento-documental/001-ocr-almacenamiento.sql define ADM_OCR_ALMACENAMIENTO_CONSULTA con nombre «Ver menu OCR de almacenamiento», módulo PROCESAMIENTO_DOCUMENTAL y descripción de visibilidad que excluye expresamente sustituir la autorización de las APIs storage.

perfiles/administrador/005-permisos-ocr.sql concede ese permiso de menú a ADMINISTRADOR. Esto no concede ninguna de las tres capacidades nuevas ni autoriza a migrar automáticamente todos los miembros del perfil. Las concesiones funcionales se acuerdan por separado.

Los nuevos códigos de SCRUM-509 conservan prefijo ADM_PROCESAMIENTO_ALMACENAMIENTO_ y módulo PROCESAMIENTO_DOCUMENTAL. CONSULTAR, CONFIGURAR y OPERAR siguen independientes.

## Estructura física que debe contrastarse con el destino

- adm_permiso: id_permiso INT(10) UNSIGNED AUTO_INCREMENT; codigo VARCHAR(120) NOT NULL con UNIQUE ux_adm_permiso_codigo; nombre VARCHAR(160), descripcion VARCHAR(250) nullable, modulo VARCHAR(80), activo TINYINT(1), creado_en DATETIME y creado_por nullable; actualización opcional.
- adm_perfil: código VARCHAR(80) único y estado activo; no confundir nombre de perfil con capacidad.
- adm_perfil_permiso: PK (id_perfil,id_permiso), activo/asignado_en/asignado_por y FK a perfil, permiso y actor.
- adm_usuario_perfil: PK (id_Remit_Dest_Int,id_perfil), estado, asignación/revocación y motivo; no modificar desde el archivo de concesiones.
- adm_menu_permiso: relación menú/capacidad independiente; no usarla como autorización del servicio.
- Las tablas fuente usan InnoDB y DEFAULT CHARSET=latin1, con actores INT(10) UNSIGNED referidos a remit_dest_interno.id_Remit_Dest_Int. Verificar collations, tipos/FK, índices y estados reales mediante prevalidación/SHOW CREATE TABLE; la presencia de IF NOT EXISTS no acredita compatibilidad.

## Convenciones operativas adoptadas

1. Base esperada sin valor real predeterminado, actor NULL, fecha UTC y perfil/confirmación explícitos. Verificar actor activo y base exacta antes de escribir.
2. Detectar colisiones con comparaciones BINARY y metadatos/estados esperados. No reactivar ni sobrescribir filas incompatibles; insertar únicamente registros ausentes.
3. DML publicado con START TRANSACTION y COMMIT final. Ensayo independiente mediante copia ROLLBACK, identificada por hash; verificar aplicación COMMIT con otra conexión.
4. Conexión dedicada, sin trabajo pendiente ni escritores concurrentes para el instalador; detener al primer error y ejecutar ROLLBACK. No usar --force.
5. DDL y commits por archivo impiden prometer una transacción global. No aplicar el consolidado completo para añadir tres permisos.
6. Manifiesto/inventario propios con dependencias externas, orden, propiedad/tipo y SHA256. El validador completo exige definiciones base incluidas: validar el fragmento incremental con dependencias externas declaradas, sin copiar DDL o perfiles para ajustar conteos.
7. Asignación mediante APIs RBAC existentes cuando aplique; DML parametrizado es instalación/bootstrap y no acredita protocolo ni auditoría/idempotencia de esas APIs en E2E-A.
8. Actualizar el paquete externo o sus consolidados, si se solicita, como operación separada y revisable con preservación de fuentes/evidencia. Esta revisión solo cambia el plan del coordinador.

## Correspondencia de entregables

| Nombre inicial del prompt | Ubicación organizada bajo Sql/ |
|---|---|
| 00-preflight.sql | 00-prevalidacion.sql |
| 01-registrar-permisos.sql | seguridad/01-registrar-permisos.sql |
| 02-asignaciones-explicitas.sql | perfiles/02-asignaciones-explicitas.sql |
| 03-verificacion.sql | verificaciones/03-verificacion.sql |
| 04-rollback.md | rollback/04-rollback.md |

Añadir Sql/README.md, Sql/manifiesto.json y Sql/inventario.json (tarea 2.7). No cambia el contrato ni concede perfiles por defecto.

## Trazabilidad y límites

D-05 y RQ-08..RQ-11 incorporan esta referencia. Las tareas 1.3 y 2.1..2.7 conservan las verificaciones separadas de preflight, catálogo, concesiones, verificación, reversión y paquete.

Total tras el ajuste: 81 tareas, 2 de refinamiento y 79 pendientes. Los SQL aún no están implementados ni aplicados. No modificar los ocho objetos base, los diecisiete permisos existentes ni el permiso de menú por deducción de sus nombres.

-- SCRUM-508. Ejecutar primero en un entorno de fixtures autorizado.
-- Requiere remit_dest_interno InnoDB e id_Remit_Dest_Int INT UNSIGNED.
-- Sin IF NOT EXISTS: un esquema divergente debe inspeccionarse, no ocultarse.
CREATE TABLE ra_usuario_preferencia_sidebar (
    usuario_gestion_id INT UNSIGNED NOT NULL,
    sidebar_color VARCHAR(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    sidebar_pattern VARCHAR(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    revision INT NOT NULL,
    created_at DATETIME NOT NULL,
    updated_at DATETIME NOT NULL,
    PRIMARY KEY (usuario_gestion_id),
    CONSTRAINT fk_ra_usuario_preferencia_sidebar_usuario
        FOREIGN KEY (usuario_gestion_id)
        REFERENCES remit_dest_interno (id_Remit_Dest_Int)
        ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB;

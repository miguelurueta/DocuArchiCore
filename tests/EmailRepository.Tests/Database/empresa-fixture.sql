-- Only for an empty disposable test database. Not the production company schema.
CREATE TABLE empresa_gestion_documental (
    ID_EMPRESA INT UNSIGNED NOT NULL PRIMARY KEY
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
INSERT INTO empresa_gestion_documental (ID_EMPRESA) VALUES (2), (3);

-- =============================================================
-- 03_mysql_schema.sql
-- Base de datos: sisbecas_web (MySQL)
-- Usada por el portal PHP público (aspirantes)
-- =============================================================

CREATE DATABASE IF NOT EXISTS sisbecas_web
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE sisbecas_web;

-- Tabla tipos_beca (tabla "padre")
DROP TABLE IF EXISTS aspirantes;   -- se borra primero por la FK
DROP TABLE IF EXISTS tipos_beca;

CREATE TABLE tipos_beca (
    id_tipo        INT AUTO_INCREMENT PRIMARY KEY,
    nombre         VARCHAR(60)   NOT NULL UNIQUE,
    monto_mensual  DECIMAL(8,2)  NOT NULL,
    cupo_anual     INT           NOT NULL,
    activo         TINYINT(1)    NOT NULL DEFAULT 1
) ENGINE=InnoDB;

-- Tabla aspirantes (tabla "hija", con FK hacia tipos_beca)
CREATE TABLE aspirantes (
    id_aspirante        INT AUTO_INCREMENT PRIMARY KEY,
    dui                 VARCHAR(10)   NOT NULL UNIQUE,
    nombres             VARCHAR(60)   NOT NULL,
    apellidos           VARCHAR(60)   NOT NULL,
    fecha_nacimiento    DATE          NOT NULL,
    sexo                CHAR(1)       NOT NULL,
    telefono            VARCHAR(9)    NOT NULL,
    correo              VARCHAR(80)   NULL,
    institucion_estudio VARCHAR(100)  NOT NULL,
    promedio            DECIMAL(4,2)  NOT NULL,
    ingreso_familiar    DECIMAL(8,2)  NOT NULL,
    id_tipo             INT           NOT NULL,
    fecha_registro      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_sexo CHECK (sexo IN ('F','M')),
    CONSTRAINT chk_promedio CHECK (promedio BETWEEN 6.00 AND 10.00),
    CONSTRAINT chk_ingreso CHECK (ingreso_familiar >= 0),

    CONSTRAINT fk_aspirantes_tipos_beca
        FOREIGN KEY (id_tipo) REFERENCES tipos_beca(id_tipo)
) ENGINE=InnoDB;

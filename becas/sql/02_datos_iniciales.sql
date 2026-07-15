-- =============================================================
-- 04_mysql_seed.sql
-- Precarga los 4 tipos de beca del programa "Joven Lourdes"
-- =============================================================

USE sisbecas_web;

INSERT INTO tipos_beca (nombre, monto_mensual, cupo_anual, activo) VALUES
('Técnica',        50.00,  30, 1),
('Universitaria',  100.00, 20, 1),
('Complementaria', 30.00,  50, 1),
('Excelencia',     150.00, 10, 1);

-- Verificación rápida
SELECT * FROM tipos_beca;

<?php
/**
 * conexion.php
 *
 * Centraliza la conexión PDO a MySQL. Ningún otro archivo abre
 * su propia conexión: todos incluyen este archivo.
 *
 * IMPORTANTE: en un proyecto real, este archivo debería estar
 * FUERA del control de versiones (agregado a .gitignore) porque
 * contendría credenciales reales. Aquí se sube como plantilla
 * con valores de ejemplo para que el profesor pueda ejecutarlo.
 */

$host   = 'localhost';
$dbname = 'sisbecas_web';
$user   = 'root';       // reemplaza con tu usuario real de MySQL
$pass   = '';           // reemplaza con tu contraseña real de MySQL

try {
    $pdo = new PDO(
        "mysql:host=$host;dbname=$dbname;charset=utf8mb4",
        $user,
        $pass,
        [
            PDO::ATTR_ERRMODE            => PDO::ERRMODE_EXCEPTION,
            PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            PDO::ATTR_EMULATE_PREPARES   => false,
        ]
    );
} catch (PDOException $e) {
    // Nunca mostramos el error real de la BD al usuario final (sería un
    // riesgo de seguridad), solo lo registramos y damos un mensaje genérico.
    error_log('Error de conexión a MySQL: ' . $e->getMessage());
    die('No se pudo conectar a la base de datos. Intenta más tarde.');
}

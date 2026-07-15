<?php
/**
 * funciones.php
 *
 * Funciones de validación del lado del servidor. Se agrupan aquí
 * para que inscripcion.php quede más limpio y para poder reutilizarlas.
 * Recuerda: la validación del navegador (HTML5) es solo para dar
 * feedback rápido; la que realmente protege la base de datos es esta.
 */

function validarDui(string $dui): bool
{
    return (bool) preg_match('/^\d{8}-\d$/', $dui);
}

function validarTelefono(string $telefono): bool
{
    return (bool) preg_match('/^[67]\d{3}-\d{4}$/', $telefono);
}

function validarCorreo(string $correo): bool
{
    // El correo es opcional: si viene vacío, se considera válido.
    if ($correo === '') return true;
    return filter_var($correo, FILTER_VALIDATE_EMAIL) !== false;
}

function calcularEdad(string $fechaNacimiento): int
{
    $nacimiento = new DateTime($fechaNacimiento);
    $hoy = new DateTime('today');
    return $hoy->diff($nacimiento)->y;
}

function validarEdad(string $fechaNacimiento): bool
{
    $edad = calcularEdad($fechaNacimiento);
    return $edad >= 15 && $edad <= 30;
}

function validarPromedio($promedio): bool
{
    $valor = filter_var($promedio, FILTER_VALIDATE_FLOAT);
    return $valor !== false && $valor >= 6.00 && $valor <= 10.00;
}

function validarIngreso($ingreso): bool
{
    $valor = filter_var($ingreso, FILTER_VALIDATE_FLOAT);
    return $valor !== false && $valor >= 0 && $valor <= 9999.99;
}

/**
 * Valida todos los campos del formulario y devuelve un arreglo
 * de errores (vacío si todo está correcto).
 */
function validarFormulario(array $datos, PDO $pdo): array
{
    $errores = [];

    if (empty($datos['dui']) || !validarDui($datos['dui'])) {
        $errores['dui'] = 'El DUI debe tener el formato 00000000-0.';
    }

    if (empty($datos['nombres'])) {
        $errores['nombres'] = 'Los nombres son obligatorios.';
    }

    if (empty($datos['apellidos'])) {
        $errores['apellidos'] = 'Los apellidos son obligatorios.';
    }

    if (empty($datos['fecha_nacimiento']) || !validarEdad($datos['fecha_nacimiento'])) {
        $errores['fecha_nacimiento'] = 'La edad debe estar entre 15 y 30 años.';
    }

    if (empty($datos['sexo']) || !in_array($datos['sexo'], ['F', 'M'], true)) {
        $errores['sexo'] = 'Debes seleccionar el sexo.';
    }

    if (empty($datos['telefono']) || !validarTelefono($datos['telefono'])) {
        $errores['telefono'] = 'El teléfono debe iniciar con 6 o 7, formato 0000-0000.';
    }

    if (!validarCorreo($datos['correo'] ?? '')) {
        $errores['correo'] = 'El correo no tiene un formato válido.';
    }

    if (empty($datos['institucion_estudio']) || strlen($datos['institucion_estudio']) < 5) {
        $errores['institucion_estudio'] = 'La institución es obligatoria (mínimo 5 caracteres).';
    }

    if (empty($datos['promedio']) || !validarPromedio($datos['promedio'])) {
        $errores['promedio'] = 'El promedio debe estar entre 6.00 y 10.00.';
    }

    if (!isset($datos['ingreso_familiar']) || $datos['ingreso_familiar'] === '' || !validarIngreso($datos['ingreso_familiar'])) {
        $errores['ingreso_familiar'] = 'El ingreso familiar debe ser un número entre 0 y 9999.99.';
    }

    // Validar que el id_tipo exista realmente en la tabla tipos_beca (FK)
    if (empty($datos['id_tipo'])) {
        $errores['id_tipo'] = 'Debes seleccionar un tipo de beca.';
    } else {
        $stmt = $pdo->prepare('SELECT id_tipo FROM tipos_beca WHERE id_tipo = :id AND activo = 1');
        $stmt->execute([':id' => $datos['id_tipo']]);
        if ($stmt->fetch() === false) {
            $errores['id_tipo'] = 'El tipo de beca seleccionado no es válido.';
        }
    }

    return $errores;
}

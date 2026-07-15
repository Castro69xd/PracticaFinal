<?php
require 'conexion.php';
require 'funciones.php';

$errores = [];
// $datos guarda lo que el usuario escribió, para repintar el formulario si hay error
$datos = [
    'dui' => '', 'nombres' => '', 'apellidos' => '', 'fecha_nacimiento' => '',
    'sexo' => '', 'telefono' => '', 'correo' => '', 'institucion_estudio' => '',
    'promedio' => '', 'ingreso_familiar' => '', 'id_tipo' => '',
];

if ($_SERVER['REQUEST_METHOD'] === 'POST') {

    // Recogemos lo enviado (sin confiar en nada todavía)
    foreach ($datos as $campo => $valorPorDefecto) {
        $datos[$campo] = trim($_POST[$campo] ?? '');
    }

    $errores = validarFormulario($datos, $pdo);

    if (empty($errores)) {
        try {
            $sql = 'INSERT INTO aspirantes
                        (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono,
                         correo, institucion_estudio, promedio, ingreso_familiar, id_tipo, fecha_registro)
                    VALUES
                        (:dui, :nombres, :apellidos, :fecha_nacimiento, :sexo, :telefono,
                         :correo, :institucion_estudio, :promedio, :ingreso_familiar, :id_tipo, NOW())';

            $stmt = $pdo->prepare($sql);
            $stmt->execute([
                ':dui'                 => $datos['dui'],
                ':nombres'             => $datos['nombres'],
                ':apellidos'           => $datos['apellidos'],
                ':fecha_nacimiento'    => $datos['fecha_nacimiento'],
                ':sexo'                => $datos['sexo'],
                ':telefono'            => $datos['telefono'],
                ':correo'              => $datos['correo'] !== '' ? $datos['correo'] : null,
                ':institucion_estudio' => $datos['institucion_estudio'],
                ':promedio'            => $datos['promedio'],
                ':ingreso_familiar'    => $datos['ingreso_familiar'],
                ':id_tipo'             => $datos['id_tipo'],
            ]);

            $idGenerado = $pdo->lastInsertId();

            // Patrón Post-Redirect-Get: si el usuario recarga gracias.php,
            // NO se reenvía el POST y por lo tanto no se duplica el registro.
            header('Location: gracias.php?id=' . urlencode($idGenerado));
            exit;

        } catch (PDOException $e) {
            // Código 23000 = violación de constraint (aquí, el UNIQUE de dui)
            if ($e->getCode() === '23000') {
                $errores['dui'] = 'Ya existe una inscripción con ese DUI.';
            } else {
                error_log('Error al insertar aspirante: ' . $e->getMessage());
                $errores['general'] = 'Ocurrió un error al guardar tu inscripción. Intenta de nuevo.';
            }
        }
    }
}

// Cargar los tipos de beca activos para el <select> (tanto en GET como
// para repintar el formulario después de un POST con errores)
$tiposBeca = $pdo->query('SELECT id_tipo, nombre, monto_mensual FROM tipos_beca WHERE activo = 1 ORDER BY nombre')
                  ->fetchAll();

function old(array $datos, string $campo): string
{
    return htmlspecialchars($datos[$campo] ?? '', ENT_QUOTES, 'UTF-8');
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Beca Joven Lourdes 2026 · Inscripción</title>
<link rel="stylesheet" href="assets/style.css">
</head>
<body>

<div class="contenedor">
  <div class="tarjeta">
    <div class="encabezado">
      <h1>Beca Joven Lourdes 2026</h1>
      <p>Completa tus datos para inscribirte. Todos los campos marcados con * son obligatorios.</p>
    </div>

    <form class="cuerpo" method="POST" action="inscripcion.php" novalidate>

      <?php if (!empty($errores['general'])): ?>
        <div class="alerta"><?= htmlspecialchars($errores['general']) ?></div>
      <?php elseif (!empty($errores)): ?>
        <div class="alerta">Revisa los campos marcados en rojo.</div>
      <?php endif; ?>

      <div class="seccion-titulo">Datos personales</div>

      <div class="fila">
        <label>DUI *</label>
        <input type="text" name="dui" maxlength="10" pattern="\d{8}-\d"
               placeholder="00000000-0" value="<?= old($datos, 'dui') ?>" required
               title="Formato: 00000000-0">
        <div class="pista">Formato: 00000000-0</div>
        <?php if (!empty($errores['dui'])): ?><div class="error"><?= htmlspecialchars($errores['dui']) ?></div><?php endif; ?>
      </div>

      <div class="fila fila-2">
        <div>
          <label>Nombres *</label>
          <input type="text" name="nombres" maxlength="60" required
                 value="<?= old($datos, 'nombres') ?>">
          <?php if (!empty($errores['nombres'])): ?><div class="error"><?= htmlspecialchars($errores['nombres']) ?></div><?php endif; ?>
        </div>
        <div>
          <label>Apellidos *</label>
          <input type="text" name="apellidos" maxlength="60" required
                 value="<?= old($datos, 'apellidos') ?>">
          <?php if (!empty($errores['apellidos'])): ?><div class="error"><?= htmlspecialchars($errores['apellidos']) ?></div><?php endif; ?>
        </div>
      </div>

      <div class="fila fila-2">
        <div>
          <label>Fecha de nacimiento *</label>
          <input type="date" name="fecha_nacimiento" required
                 value="<?= old($datos, 'fecha_nacimiento') ?>">
          <?php if (!empty($errores['fecha_nacimiento'])): ?><div class="error"><?= htmlspecialchars($errores['fecha_nacimiento']) ?></div><?php endif; ?>
        </div>
        <div>
          <label>Sexo *</label>
          <div class="grupo-radio">
            <label><input type="radio" name="sexo" value="F" <?= $datos['sexo'] === 'F' ? 'checked' : '' ?> required> Femenino</label>
            <label><input type="radio" name="sexo" value="M" <?= $datos['sexo'] === 'M' ? 'checked' : '' ?>> Masculino</label>
          </div>
          <?php if (!empty($errores['sexo'])): ?><div class="error"><?= htmlspecialchars($errores['sexo']) ?></div><?php endif; ?>
        </div>
      </div>

      <div class="divisor"></div>
      <div class="seccion-titulo">Contacto</div>

      <div class="fila fila-2">
        <div>
          <label>Teléfono *</label>
          <input type="tel" name="telefono" pattern="[67]\d{3}-\d{4}" placeholder="7234-5678" required
                 value="<?= old($datos, 'telefono') ?>" title="Debe iniciar con 6 o 7, formato 0000-0000">
          <?php if (!empty($errores['telefono'])): ?><div class="error"><?= htmlspecialchars($errores['telefono']) ?></div><?php endif; ?>
        </div>
        <div>
          <label>Correo electrónico</label>
          <input type="email" name="correo" placeholder="aspirante@correo.com"
                 value="<?= old($datos, 'correo') ?>">
          <?php if (!empty($errores['correo'])): ?><div class="error"><?= htmlspecialchars($errores['correo']) ?></div><?php endif; ?>
        </div>
      </div>

      <div class="divisor"></div>
      <div class="seccion-titulo">Datos académicos y económicos</div>

      <div class="fila">
        <label>Institución donde estudias *</label>
        <input type="text" name="institucion_estudio" maxlength="100" required
               value="<?= old($datos, 'institucion_estudio') ?>">
        <?php if (!empty($errores['institucion_estudio'])): ?><div class="error"><?= htmlspecialchars($errores['institucion_estudio']) ?></div><?php endif; ?>
      </div>

      <div class="fila fila-3">
        <div>
          <label>Promedio *</label>
          <input type="number" step="0.01" min="6" max="10" name="promedio" required
                 value="<?= old($datos, 'promedio') ?>">
          <div class="pista">6.00 — 10.00</div>
          <?php if (!empty($errores['promedio'])): ?><div class="error"><?= htmlspecialchars($errores['promedio']) ?></div><?php endif; ?>
        </div>
        <div>
          <label>Ingreso familiar *</label>
          <input type="number" step="0.01" min="0" max="9999.99" name="ingreso_familiar" required
                 value="<?= old($datos, 'ingreso_familiar') ?>">
          <div class="pista">USD mensuales</div>
          <?php if (!empty($errores['ingreso_familiar'])): ?><div class="error"><?= htmlspecialchars($errores['ingreso_familiar']) ?></div><?php endif; ?>
        </div>
        <div>
          <label>Tipo de beca *</label>
          <select name="id_tipo" required>
            <option value="">-- Selecciona --</option>
            <?php foreach ($tiposBeca as $tipo): ?>
              <option value="<?= (int) $tipo['id_tipo'] ?>"
                <?= (string) $datos['id_tipo'] === (string) $tipo['id_tipo'] ? 'selected' : '' ?>>
                <?= htmlspecialchars($tipo['nombre']) ?> — $<?= number_format((float) $tipo['monto_mensual'], 2) ?>/mes
              </option>
            <?php endforeach; ?>
          </select>
          <?php if (!empty($errores['id_tipo'])): ?><div class="error"><?= htmlspecialchars($errores['id_tipo']) ?></div><?php endif; ?>
        </div>
      </div>

      <div class="fila-botones">
        <button type="reset" class="boton">Limpiar</button>
        <button type="submit" class="boton primario">⚡ Enviar inscripción</button>
      </div>

    </form>
  </div>
</div>

</body>
</html>

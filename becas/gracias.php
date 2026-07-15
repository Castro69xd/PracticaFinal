<?php
require 'conexion.php';

$id = filter_input(INPUT_GET, 'id', FILTER_VALIDATE_INT);

$aspirante = null;
if ($id) {
    $stmt = $pdo->prepare('SELECT nombres, apellidos, dui FROM aspirantes WHERE id_aspirante = :id');
    $stmt->execute([':id' => $id]);
    $aspirante = $stmt->fetch();
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Inscripción recibida · Beca Joven Lourdes</title>
<link rel="stylesheet" href="assets/style.css">
</head>
<body>

<div class="contenedor">
  <div class="tarjeta tarjeta-gracias">
    <?php if ($aspirante): ?>
      <h1>¡Inscripción recibida!</h1>
      <p>
        Gracias, <strong><?= htmlspecialchars($aspirante['nombres']) ?> <?= htmlspecialchars($aspirante['apellidos']) ?></strong>.
        Tu inscripción quedó registrada con el número:
      </p>
      <div class="id-destacado">#<?= (int) $id ?></div>
      <p>Guarda este número; te lo pedirán si necesitas dar seguimiento a tu solicitud en la Unidad de Juventud de la alcaldía.</p>
    <?php else: ?>
      <h1>No encontramos esa inscripción</h1>
      <p>El enlace no es válido o el registro no existe. Si crees que es un error, vuelve a inscribirte.</p>
    <?php endif; ?>

    <a class="boton primario" href="inscripcion.php">Volver al formulario</a>
  </div>
</div>

</body>
</html>

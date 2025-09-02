<?php
include 'conexion.php';
$sql = "SELECT productos.id, productos.nombre, productos.descripcion, productos.precio, productos.stock, categorias.nombre AS categoria
        FROM productos
        LEFT JOIN categorias ON productos.categoria_id = categorias.id";
$result = $conn->query($sql);
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <title>Tienda de Celulares y Accesorios</title>
    <style>
        body { font-family: Arial, sans-serif; background: #f4f4f4; margin: 0; }
        header { background: #007bff; color: #fff; padding: 16px 0; text-align: center; }
        nav { background: #eee; padding: 10px 0; text-align: center; }
        nav a { margin: 0 15px; color: #007bff; text-decoration: none; font-weight: bold; }
        h1 { margin-top: 30px; }
        table { margin: 30px auto; border-collapse: collapse; width: 80%; background: #fff; }
        th, td { border: 1px solid #ccc; padding: 8px; text-align: center; }
        th { background: #eee; }
        .container { max-width: 1000px; margin: auto; }
    </style>
</head>
<body>
    <header>
        <h2>Tienda de Celulares y Accesorios</h2>
    </header>
    <nav>
        <a href="index.php">Inicio</a>
        <a href="#">Productos</a>
        <a href="#">Categorías</a>
        <a href="#">Clientes</a>
        <a href="#">Ventas</a>
    </nav>
    <div class="container">
        <h1>Listado de Productos</h1>
        <table>
            <tr>
                <th>ID</th>
                <th>Producto</th>
                <th>Descripción</th>
                <th>Precio</th>
                <th>Stock</th>
                <th>Categoría</th>
            </tr>
            <?php if ($result->num_rows > 0): ?>
                <?php while($row = $result->fetch_assoc()): ?>
                <tr>
                    <td><?= $row['id'] ?></td>
                    <td><?= htmlspecialchars($row['nombre']) ?></td>
                    <td><?= htmlspecialchars($row['descripcion']) ?></td>
                    <td>$<?= number_format($row['precio'], 2) ?></td>
                    <td><?= $row['stock'] ?></td>
                    <td><?= htmlspecialchars($row['categoria']) ?></td>
                </tr>
                <?php endwhile; ?>
            <?php else: ?>
                <tr>
                    <td colspan="6">No hay productos registrados.</td>
                </tr>
            <?php endif; ?>
        </table>
    </div>
</body>
</html>

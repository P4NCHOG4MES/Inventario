# Inventario

API web básica desarrollada en **C# (.NET)** para la administración y control de inventario de productos.

## Estructura del proyecto

```text
Inventario/
├── Inventario.slnx
└── Inventario/
    ├── Program.cs                        # Configuración de servicios y pipeline HTTP
    ├── Modelo/producto.cs                # Entidad de producto
    ├── Controllers/producto_controler.cs # Controlador de operaciones CRUD
    └── Inventario.http                   # Pruebas rápidas de endpoints

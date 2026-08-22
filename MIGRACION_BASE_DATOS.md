# 🗄️ Migración a base de datos real (SQL Server LocalDB + Entity Framework 6)

Este proyecto ya tiene preparado en el código todo lo necesario para usar una
base de datos real en vez de listas en memoria: el `DbContext`
(`Models/IndukitchenContext.cs`), los controladores actualizados, y la cadena
de conexión en `Web.config`.

Faltan **4 pasos** que solo se pueden hacer desde Visual Studio (generan
archivos que dependen de tu instalación). Se hacen en la **Consola del
Administrador de paquetes** (Package Manager Console):

`Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes`

Ejecuta los siguientes comandos **en este orden exacto**, uno por uno,
esperando a que cada uno termine antes de seguir con el siguiente.

## 1. Instalar Entity Framework

```powershell
Install-Package EntityFramework -Version 6.4.4
```

Esto descarga el paquete y configura automáticamente las secciones
`<configSections>` y `<entityFramework>` en `Web.config` (no las agregues tú
a mano, NuGet ya lo hace).

## 2. Habilitar migraciones

```powershell
Enable-Migrations
```

Esto crea una carpeta `Migrations/` con un archivo `Configuration.cs`.

## 3. Configurar los datos iniciales (seed)

Abre `Migrations/Configuration.cs` y reemplaza el método `Seed` (está vacío
por defecto) por este código. También agrega `using induwbd.Models;` al
inicio del archivo, junto a los demás `using`.

```csharp
using induwbd.Models;
// ...otros usings que ya están...

protected override void Seed(induwbd.Models.IndukitchenContext context)
{
    if (!context.Roles.Any())
    {
        context.Roles.AddOrUpdate(r => r.RoleId,
            new Role { RoleId = 1, Nombre = "Cliente" },
            new Role { RoleId = 2, Nombre = "Admin" },
            new Role { RoleId = 3, Nombre = "SoporteTecnico" }
        );
        context.SaveChanges();
    }

    if (!context.Usuarios.Any())
    {
        context.Usuarios.AddOrUpdate(u => u.Email,
            new Usuario { Email = "admin@example.com", Password = "admin123", RoleId = 2 },
            new Usuario { Email = "soporte@example.com", Password = "soporte123", RoleId = 3 }
        );
        context.SaveChanges();
    }

    if (!context.Productos.Any())
    {
        context.Productos.AddOrUpdate(p => p.Nombre,
            new Producto { Nombre = "Horno Industrial", Descripcion = "Horno de alta capacidad", Precio = 1200.00m, Stock = 10 },
            new Producto { Nombre = "Licuadora Profesional", Descripcion = "Licuadora de alta potencia", Precio = 300.00m, Stock = 15 },
            new Producto { Nombre = "Cuchillo Chef", Descripcion = "Cuchillo de acero inoxidable", Precio = 50.00m, Stock = 50 },
            new Producto { Nombre = "Batidora", Descripcion = "Batidora de alta velocidad", Precio = 200.00m, Stock = 20 },
            new Producto { Nombre = "Sartén Anti-adherente", Descripcion = "Sartén de 30cm", Precio = 80.00m, Stock = 30 },
            new Producto { Nombre = "Freidora", Descripcion = "Freidora doble capacidad", Precio = 500.00m, Stock = 8 },
            new Producto { Nombre = "Refrigerador Industrial", Descripcion = "Refrigerador de gran capacidad", Precio = 1500.00m, Stock = 5 },
            new Producto { Nombre = "Lavavajillas", Descripcion = "Lavavajillas de alta eficiencia", Precio = 700.00m, Stock = 12 },
            new Producto { Nombre = "Procesador de Alimentos", Descripcion = "Procesador multifuncional", Precio = 250.00m, Stock = 25 },
            new Producto { Nombre = "Microondas Industrial", Descripcion = "Microondas de alta potencia", Precio = 400.00m, Stock = 10 }
        );
        context.SaveChanges();
    }
}
```

> Esto recrea los mismos datos de ejemplo que ya tenías (usuarios admin/soporte
> y los 10 productos del catálogo), pero ahora quedan guardados en la base de
> datos real en vez de reiniciarse cada vez que se recicla la aplicación.

## 4. Generar y aplicar la migración

```powershell
Add-Migration InitialCreate
Update-Database
```

`Add-Migration` genera el código que crea las tablas; `Update-Database` lo
ejecuta contra LocalDB (crea el archivo `Indukitchen.mdf` dentro de
`App_Data/` automáticamente) y ejecuta el `Seed` del paso 3.

## 5. Activar la actualización automática al iniciar

Abre `Global.asax.cs` y descomenta las líneas que están marcadas con
`// --- Base de datos (Entity Framework) ---` dentro de `Application_Start`.
Esto hace que, si en el futuro agregas una nueva migración, la base de datos
se actualice sola la próxima vez que ejecutes el proyecto.

## 6. Ejecutar

Presiona `F5`. La primera vez tardará un par de segundos más de lo normal
mientras crea la base de datos. Ya no verás los productos "reiniciarse" al
recargar Visual Studio — ahora quedan guardados de verdad.

---

### Ver los datos directamente (opcional)

`Ver → Explorador de objetos SQL Server` → expande
`(localdb)\MSSQLLocalDB` → `Bases de datos` → tu base `Indukitchen` →
`Tablas`. Ahí puedes ver y editar las filas a mano si quieres.

### Si algo sale mal

- Si `Update-Database` da error de que la base ya existe con otro esquema,
  borra el archivo `App_Data\Indukitchen.mdf` (y su `.ldf` si aparece) y
  vuelve a correr `Update-Database`.
- Si cambias un modelo (agregas una propiedad, etc.) más adelante, corre
  `Add-Migration NombreDelCambio` y luego `Update-Database` de nuevo — no
  hace falta repetir `Enable-Migrations`.

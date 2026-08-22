namespace induwbd.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using induwbd.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<induwbd.Models.IndukitchenContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(induwbd.Models.IndukitchenContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.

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
    }
}

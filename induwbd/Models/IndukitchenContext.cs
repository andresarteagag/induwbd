using System.Data.Entity;

namespace induwbd.Models
{
    /// <summary>
    /// Contexto de Entity Framework para la base de datos de INDUKITCHEN.
    /// Se conecta usando la cadena "IndukitchenContext" definida en Web.config.
    /// Requiere el paquete NuGet "EntityFramework" (ver MIGRACION_BASE_DATOS.md).
    /// </summary>
    public class IndukitchenContext : DbContext
    {
        public IndukitchenContext() : base("name=IndukitchenContext")
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoDetalle> PedidoDetalles { get; set; }
        public DbSet<SoporteTecnico> SoporteTecnicos { get; set; }
        public DbSet<Mensaje> Mensajes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Precisión del precio (evita advertencias de truncamiento de EF).
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            // Relaciones cuyo nombre de FK no coincide con la convención
            // automática de Entity Framework ("<Entidad>Id"), así que se
            // configuran explícitamente para evitar columnas duplicadas.
            modelBuilder.Entity<Pedido>()
                .HasRequired(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<SoporteTecnico>()
                .HasRequired(s => s.Usuario)
                .WithMany(u => u.SoporteTecnicoTickets)
                .HasForeignKey(s => s.UserId);

            modelBuilder.Entity<SoporteTecnico>()
                .HasOptional(s => s.Pedido)
                .WithMany()
                .HasForeignKey(s => s.PedidoId);

            modelBuilder.Entity<Mensaje>()
                .HasRequired(m => m.SoporteTecnico)
                .WithMany()
                .HasForeignKey(m => m.TicketId);

            base.OnModelCreating(modelBuilder);
        }
    }
}

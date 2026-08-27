namespace induwbd.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Mensajes",
                c => new
                    {
                        MensajeId = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        FromUserId = c.Int(nullable: false),
                        ToUserId = c.Int(nullable: false),
                        Content = c.String(),
                        SentAt = c.DateTime(nullable: false),
                        Usuario_UserId = c.Int(),
                        FromUser_UserId = c.Int(),
                        ToUser_UserId = c.Int(),
                    })
                .PrimaryKey(t => t.MensajeId)
                .ForeignKey("dbo.Usuarios", t => t.Usuario_UserId)
                .ForeignKey("dbo.Usuarios", t => t.FromUser_UserId)
                .ForeignKey("dbo.SoporteTecnicoes", t => t.TicketId, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.ToUser_UserId)
                .Index(t => t.TicketId)
                .Index(t => t.Usuario_UserId)
                .Index(t => t.FromUser_UserId)
                .Index(t => t.ToUser_UserId);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Email = c.String(),
                        Password = c.String(),
                        RoleId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.UserId)
                .ForeignKey("dbo.Roles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.Pedidoes",
                c => new
                    {
                        PedidoId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        FechaPedido = c.DateTime(nullable: false),
                        Estado = c.String(),
                    })
                .PrimaryKey(t => t.PedidoId)
                .ForeignKey("dbo.Usuarios", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.PedidoDetalles",
                c => new
                    {
                        PedidoDetalleId = c.Int(nullable: false, identity: true),
                        PedidoId = c.Int(nullable: false),
                        ProductoId = c.Int(nullable: false),
                        Cantidad = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.PedidoDetalleId)
                .ForeignKey("dbo.Pedidoes", t => t.PedidoId, cascadeDelete: true)
                .ForeignKey("dbo.Productoes", t => t.ProductoId, cascadeDelete: true)
                .Index(t => t.PedidoId)
                .Index(t => t.ProductoId);
            
            CreateTable(
                "dbo.Productoes",
                c => new
                    {
                        ProductoId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Descripcion = c.String(),
                        Precio = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Stock = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ProductoId);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        RoleId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                    })
                .PrimaryKey(t => t.RoleId);
            
            CreateTable(
                "dbo.SoporteTecnicoes",
                c => new
                    {
                        TicketId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        PedidoId = c.Int(),
                        IssueDescription = c.String(),
                        Status = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        ResolvedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.TicketId)
                .ForeignKey("dbo.Pedidoes", t => t.PedidoId)
                .ForeignKey("dbo.Usuarios", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.PedidoId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Mensajes", "ToUser_UserId", "dbo.Usuarios");
            DropForeignKey("dbo.Mensajes", "TicketId", "dbo.SoporteTecnicoes");
            DropForeignKey("dbo.Mensajes", "FromUser_UserId", "dbo.Usuarios");
            DropForeignKey("dbo.SoporteTecnicoes", "UserId", "dbo.Usuarios");
            DropForeignKey("dbo.SoporteTecnicoes", "PedidoId", "dbo.Pedidoes");
            DropForeignKey("dbo.Usuarios", "RoleId", "dbo.Roles");
            DropForeignKey("dbo.Pedidoes", "UserId", "dbo.Usuarios");
            DropForeignKey("dbo.PedidoDetalles", "ProductoId", "dbo.Productoes");
            DropForeignKey("dbo.PedidoDetalles", "PedidoId", "dbo.Pedidoes");
            DropForeignKey("dbo.Mensajes", "Usuario_UserId", "dbo.Usuarios");
            DropIndex("dbo.SoporteTecnicoes", new[] { "PedidoId" });
            DropIndex("dbo.SoporteTecnicoes", new[] { "UserId" });
            DropIndex("dbo.PedidoDetalles", new[] { "ProductoId" });
            DropIndex("dbo.PedidoDetalles", new[] { "PedidoId" });
            DropIndex("dbo.Pedidoes", new[] { "UserId" });
            DropIndex("dbo.Usuarios", new[] { "RoleId" });
            DropIndex("dbo.Mensajes", new[] { "ToUser_UserId" });
            DropIndex("dbo.Mensajes", new[] { "FromUser_UserId" });
            DropIndex("dbo.Mensajes", new[] { "Usuario_UserId" });
            DropIndex("dbo.Mensajes", new[] { "TicketId" });
            DropTable("dbo.SoporteTecnicoes");
            DropTable("dbo.Roles");
            DropTable("dbo.Productoes");
            DropTable("dbo.PedidoDetalles");
            DropTable("dbo.Pedidoes");
            DropTable("dbo.Usuarios");
            DropTable("dbo.Mensajes");
        }
    }
}

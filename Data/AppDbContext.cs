using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Models.Sucursales;
using CazuelaChapina.Api.Models.Productos;
using CazuelaChapina.Api.Models.Ventas;
using CazuelaChapina.Api.Models.Inventarios;

namespace CazuelaChapina.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ================== DbSets ==================
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Sucursal> Sucursales { get; set; }

        public DbSet<Tamal> Tamales { get; set; }
        public DbSet<Bebida> Bebidas { get; set; }
        public DbSet<Combo> Combos { get; set; }

        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaTamal> VentaTamales { get; set; }
        public DbSet<VentaBebida> VentaBebidas { get; set; }
        public DbSet<VentaCombo> VentaCombos { get; set; }

        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<InventarioMovimiento> InventarioMovimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureEnums(modelBuilder);
            ConfigureRelations(modelBuilder);
            ConfigurePrecision(modelBuilder);
            ConfigureIndices(modelBuilder);
            ConfigureSeedData(modelBuilder);
        }

        // ================== ENUMS ==================
        private void ConfigureEnums(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tamal>().Property(t => t.Masa).HasConversion<string>();
            modelBuilder.Entity<Tamal>().Property(t => t.Relleno).HasConversion<string>();
            modelBuilder.Entity<Tamal>().Property(t => t.Envoltura).HasConversion<string>();
            modelBuilder.Entity<Tamal>().Property(t => t.Picante).HasConversion<string>();

            modelBuilder.Entity<Bebida>().Property(b => b.Tipo).HasConversion<string>();
            modelBuilder.Entity<Bebida>().Property(b => b.Endulzante).HasConversion<string>();

            modelBuilder.Entity<ComboTamal>().Property(ct => ct.Presentacion).HasConversion<string>();
            modelBuilder.Entity<ComboBebida>().Property(cb => cb.Presentacion).HasConversion<string>();

            modelBuilder.Entity<Venta>().Property(v => v.Tipo).HasConversion<string>();
            modelBuilder.Entity<Venta>().Property(v => v.Pago).HasConversion<string>();

            modelBuilder.Entity<VentaTamal>().Property(vt => vt.Presentacion).HasConversion<string>();
            modelBuilder.Entity<VentaBebida>().Property(vb => vb.Presentacion).HasConversion<string>();

            modelBuilder.Entity<Inventario>().Property(i => i.Categoria).HasConversion<string>();
            modelBuilder.Entity<Inventario>().Property(i => i.Unidad).HasConversion<string>();
            modelBuilder.Entity<InventarioMovimiento>().Property(im => im.Tipo).HasConversion<string>();
        }

        // ================== RELACIONES ==================
        private void ConfigureRelations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Sucursal)
                .WithMany(s => s.Usuarios)
                .HasForeignKey(u => u.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Usuario)
                .WithMany(u => u.Ventas)
                .HasForeignKey(v => v.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.UsuarioModificacion)
                .WithMany()
                .HasForeignKey(v => v.UsuarioModificacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Sucursal)
                .WithMany(s => s.Ventas)
                .HasForeignKey(v => v.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VentaTamal>()
                .HasKey(vt => new { vt.VentaId, vt.TamalId, vt.Presentacion });
            modelBuilder.Entity<VentaTamal>()
                .HasOne(vt => vt.Venta)
                .WithMany(v => v.VentaTamales)
                .HasForeignKey(vt => vt.VentaId);
            modelBuilder.Entity<VentaTamal>()
                .HasOne(vt => vt.Tamal)
                .WithMany()
                .HasForeignKey(vt => vt.TamalId);

            modelBuilder.Entity<VentaBebida>()
                .HasKey(vb => new { vb.VentaId, vb.BebidaId, vb.Presentacion });
            modelBuilder.Entity<VentaBebida>()
                .HasOne(vb => vb.Venta)
                .WithMany(v => v.VentaBebidas)
                .HasForeignKey(vb => vb.VentaId);
            modelBuilder.Entity<VentaBebida>()
                .HasOne(vb => vb.Bebida)
                .WithMany()
                .HasForeignKey(vb => vb.BebidaId);

            modelBuilder.Entity<VentaCombo>()
                .HasKey(vc => new { vc.VentaId, vc.ComboId });
            modelBuilder.Entity<VentaCombo>()
                .HasOne(vc => vc.Venta)
                .WithMany(v => v.VentaCombos)
                .HasForeignKey(vc => vc.VentaId);
            modelBuilder.Entity<VentaCombo>()
                .HasOne(vc => vc.Combo)
                .WithMany()
                .HasForeignKey(vc => vc.ComboId);

            modelBuilder.Entity<ComboTamal>()
                .HasKey(ct => new { ct.ComboId, ct.TamalId, ct.Presentacion });

            modelBuilder.Entity<ComboTamal>()
                .HasOne(ct => ct.Combo)
                .WithMany(c => c.ComboTamales)
                .HasForeignKey(ct => ct.ComboId);

            modelBuilder.Entity<ComboTamal>()
                .HasOne(ct => ct.Tamal)
                .WithMany()
                .HasForeignKey(ct => ct.TamalId);

            modelBuilder.Entity<ComboBebida>()
                .HasKey(cb => new { cb.ComboId, cb.BebidaId, cb.Presentacion });

            modelBuilder.Entity<ComboBebida>()
                .HasOne(cb => cb.Combo)
                .WithMany(c => c.ComboBebidas)
                .HasForeignKey(cb => cb.ComboId);

            modelBuilder.Entity<ComboBebida>()
                .HasOne(cb => cb.Bebida)
                .WithMany()
                .HasForeignKey(cb => cb.BebidaId);

            modelBuilder.Entity<Inventario>()
                .HasOne(i => i.Sucursal)
                .WithMany(s => s.Inventarios)
                .HasForeignKey(i => i.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventarioMovimiento>()
                .HasOne(im => im.Inventario)
                .WithMany(i => i.Movimientos)
                .HasForeignKey(im => im.InventarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventarioMovimiento>()
                .HasOne(im => im.Usuario)
                .WithMany(u => u.Movimientos)
                .HasForeignKey(im => im.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        // ================== DECIMALES ==================
        private void ConfigurePrecision(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tamal>().Property(t => t.PrecioUnidad).HasPrecision(10, 2);
            modelBuilder.Entity<Tamal>().Property(t => t.PrecioMediaDocena).HasPrecision(10, 2);
            modelBuilder.Entity<Tamal>().Property(t => t.PrecioDocena).HasPrecision(10, 2);

            modelBuilder.Entity<Bebida>().Property(b => b.PrecioVaso).HasPrecision(10, 2);
            modelBuilder.Entity<Bebida>().Property(b => b.PrecioJarro).HasPrecision(10, 2);

            modelBuilder.Entity<Combo>().Property(c => c.Precio).HasPrecision(10, 2);

            modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(10, 2);
            modelBuilder.Entity<VentaTamal>().Property(vt => vt.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<VentaBebida>().Property(vb => vb.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<VentaCombo>().Property(vc => vc.Precio).HasPrecision(10, 2);

            modelBuilder.Entity<Inventario>().Property(i => i.StockActual).HasPrecision(10,2);
            modelBuilder.Entity<Inventario>().Property(i => i.CostoPromedio).HasPrecision(10,2);
            modelBuilder.Entity<InventarioMovimiento>().Property(im => im.Cantidad).HasPrecision(10,2);
        }

        // ================== ÍNDICES ==================
        private void ConfigureIndices(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Venta>().HasIndex(v => v.Fecha);
            modelBuilder.Entity<Venta>().HasIndex(v => v.SucursalId);
            modelBuilder.Entity<Venta>().HasIndex(v => v.UsuarioId);
            modelBuilder.Entity<Tamal>().HasIndex(t => t.Nombre);
            modelBuilder.Entity<Bebida>().HasIndex(b => b.Nombre);
            modelBuilder.Entity<Combo>().HasIndex(c => c.Nombre);
        }

        // ================== SEMILLA ==================
        private void ConfigureSeedData(ModelBuilder modelBuilder)
        {
            // Roles
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Vendedor" },
                new Rol { Id = 3, Nombre = "Supervisor" }
            );

            //Usuarios
            modelBuilder.Entity<Sucursal>().HasData(
                new Sucursal { 
                    Id = 1, 
                    Nombre = "Principal", 
                    Direccion = "Retalhuleu", 
                    Telefono = "41424344",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 12, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 12, 0, 0, 0) 
                }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { 
                    Id = 1, 
                    Nombre = "John Doe", 
                    Email = "usuario@email.com",
                    PasswordHash = "$2a$12$2iSdlFOnEvFyYJq9y.mXiOL5u7rUCdzodnlZPzWjgassHb8bnlHE2",
                    // Email = "user@example.com",
                    // PasswordHash = "$2a$11$T/OgOWHz23uUO2BgA7fsZODJTsRimxUP2nZOlrdaVJhGs/AtOOmZ2",
                    Activo = true,
                    RolId = 1,
                    SucursalId = 1,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { 
                    Id = 2, 
                    Nombre = "Jane Doe", 
                    Email = "usuariodos@email.com",
                    PasswordHash = "$2a$12$2iSdlFOnEvFyYJq9y.mXiOL5u7rUCdzodnlZPzWjgassHb8bnlHE2",
                    Activo = true,
                    RolId = 2,
                    SucursalId = 1,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            // Tamales
            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 1, 
                    Masa = TipoMasa.MaizAmarillo,
                    Relleno = TipoRelleno.RecadoRojoCerdo,
                    Envoltura = TipoEnvoltura.HojaPlatano,
                    Picante = NivelPicante.SinChile,
                    PrecioUnidad = 8.00m,
                    PrecioMediaDocena = 45.00m,
                    PrecioDocena = 90.00m,
                    Nombre = "Tamal de cerdo maiz",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 2, 
                    Masa = TipoMasa.MaizBlanco,
                    Relleno = TipoRelleno.RecadoRojoCerdo,
                    Envoltura = TipoEnvoltura.TusaMaiz,
                    Picante = NivelPicante.Suave,
                    PrecioUnidad = 7.00m,
                    PrecioMediaDocena = 38.00m,
                    PrecioDocena = 79.00m,
                    Nombre = "Tamal de cerdo maiz amarillo",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 3, 
                    Masa = TipoMasa.Arroz,
                    Relleno = TipoRelleno.RecadoRojoCerdo,
                    Envoltura = TipoEnvoltura.TusaMaiz,
                    Picante = NivelPicante.Chapin,
                    PrecioUnidad = 6.00m,
                    PrecioMediaDocena = 30.00m,
                    PrecioDocena = 65.00m,
                    Nombre = "Tamal de cerdo arroz",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 4, 
                    Masa = TipoMasa.MaizAmarillo,
                    Relleno = TipoRelleno.NegroPollo,
                    Envoltura = TipoEnvoltura.HojaPlatano,
                    Picante = NivelPicante.SinChile,
                    PrecioUnidad = 6.50m,
                    PrecioMediaDocena = 35.00m,
                    PrecioDocena = 74.50m,
                    Nombre = "Tamal de pollo maiz",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 5, 
                    Masa = TipoMasa.MaizBlanco,
                    Relleno = TipoRelleno.NegroPollo,
                    Envoltura = TipoEnvoltura.TusaMaiz,
                    Picante = NivelPicante.Suave,
                    PrecioUnidad = 5.50m,
                    PrecioMediaDocena = 30.00m,
                    PrecioDocena = 62.00m,
                    Nombre = "Tamal de pollo maiz amarillo",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Tamal>().HasData(
                new Tamal { 
                    Id = 6, 
                    Masa = TipoMasa.Arroz,
                    Relleno = TipoRelleno.NegroPollo,
                    Envoltura = TipoEnvoltura.TusaMaiz,
                    Picante = NivelPicante.Chapin,
                    PrecioUnidad = 4.50m,
                    PrecioMediaDocena = 25.00m,
                    PrecioDocena = 50.00m,
                    Nombre = "Tamal de pollo arroz",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            // Bebidas
            modelBuilder.Entity<Bebida>().HasData(
                new Bebida { 
                    Id = 1, 
                    Tipo = TipoBebida.AtoleElote,
                    Endulzante = Endulzante.Panela,
                    ToppingsJson = "[]",
                    PrecioVaso = 12.00m,
                    PrecioJarro = 20.00m,
                    Nombre = "Atol de elote",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<Bebida>().HasData(
                new Bebida { 
                    Id = 2, 
                    Tipo = TipoBebida.AtoleShuco,
                    Endulzante = Endulzante.Miel,
                    ToppingsJson = "[]",
                    PrecioVaso = 15.00m,
                    PrecioJarro = 40.00m,
                    Nombre = "Atol shuco",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            // Combos
            modelBuilder.Entity<Combo>().HasData(
                new Combo { 
                    Id = 1, 
                    EsEstacional = false,
                    DescripcionEstacional = "",
                    ExtrasJson = null,
                    Precio = 350.00m,
                    Nombre = "Combo familiar",
                    Descripcion = "Fiesta Patronal",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<ComboBebida>().HasData(
                new ComboBebida { 
                    ComboId = 1, 
                    BebidaId = 1,
                    Presentacion = PresentacionBebida.Jarro1L,
                    Cantidad = 2
                }
            );

            modelBuilder.Entity<ComboTamal>().HasData(
                new ComboTamal { 
                    ComboId = 1, 
                    TamalId = 1,
                    Presentacion = PresentacionTamal.Docena,
                    Cantidad = 1
                }
            );

            modelBuilder.Entity<Combo>().HasData(
                new Combo { 
                    Id = 2, 
                    EsEstacional = false,
                    DescripcionEstacional = "",
                    ExtrasJson = @"[{""Nombre"":""Termo de barro conmemorativo"",""Cantidad"":1}]",
                    Precio = 150.00m,
                    Nombre = "Combo eventos",
                    Descripcion = "Madrugada del 24",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );

            modelBuilder.Entity<ComboBebida>().HasData(
                new ComboBebida { 
                    ComboId = 2, 
                    BebidaId = 2,
                    Presentacion = PresentacionBebida.Jarro1L,
                    Cantidad = 4
                }
            );

            modelBuilder.Entity<ComboTamal>().HasData(
                new ComboTamal { 
                    ComboId = 2, 
                    TamalId = 2,
                    Presentacion = PresentacionTamal.Docena,
                    Cantidad = 3
                }
            );

            modelBuilder.Entity<Combo>().HasData(
                new Combo { 
                    Id = 3, 
                    EsEstacional = true,
                    DescripcionEstacional = "",
                    ExtrasJson = null,
                    Precio = 150.00m,
                    Nombre = "Combo Estacional",
                    Descripcion = "",
                    Activo = true,
                    FechaCreacion = new DateTime(2025, 10, 13, 0, 0, 0),
                    FechaActualizacion = new DateTime(2025, 10, 13, 0, 0, 0)
                }
            );
        }
    }
}

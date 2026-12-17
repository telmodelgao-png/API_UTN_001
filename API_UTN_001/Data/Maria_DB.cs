using Microsoft.EntityFrameworkCore;

public class Maria_DB : DbContext
{
    public Maria_DB(DbContextOptions<Maria_DB> options) : base(options)
    {
    }
    public DbSet<AppUtn.Entidades.Cliente> Cliente { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Factura> Factura { get; set; } = default!;
    public DbSet<AppUtn.Entidades.FacturaDetalle> FacturaDetalle { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Producto> Producto { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Proveedor> Proveedor { get; set; } = default!;
}
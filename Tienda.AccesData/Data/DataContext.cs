using Microsoft.EntityFrameworkCore;
using Tienda.Shared.Entities;

namespace Tienda.AccesData.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Esta línea no se puede borrar, es la que hace que se pueda crear la base de datos
        base.OnModelCreating(modelBuilder);

        //Validación de los campos de la base de datos
        modelBuilder.Entity<Country>().HasIndex(x=>x.Name).IsUnique();

        //Evita el borrado en casacada de la BD
        DisableCascadingDelete(modelBuilder);
    }

    private void DisableCascadingDelete(ModelBuilder modelBuilder)
    {
        var relationShips = modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys());
        foreach (var item in relationShips)
        {
           item.DeleteBehavior = DeleteBehavior.Restrict;
        }   
    }
}

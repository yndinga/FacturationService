using Microsoft.EntityFrameworkCore;

namespace FacturationService.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // TODO: Ajouter les DbSet<Facture>, DbSet<LigneFacture>, etc. quand le modèle sera défini
}




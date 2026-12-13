using Microsoft.EntityFrameworkCore;

namespace ShokuPlan.Web.Data;

// The app's gateway to Postgres. Options (provider + connection string) come from Program.cs.
// No tables yet: DbSet<T> properties get added here as features need them.
public class ShokuPlanDbContext(DbContextOptions<ShokuPlanDbContext> options) : DbContext(options)
{
}

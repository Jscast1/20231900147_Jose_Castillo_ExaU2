using Microsoft.EntityFrameworkCore;
using _20231900147_Jose_Castillo_ExaU2.Models;

namespace _20231900147_Jose_Castillo_ExaU2.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Paciente> Pacientes { get; set; }
	}
}
using Microsoft.EntityFrameworkCore;
using Clinica_j_k_n.Models;

namespace Clinica_j_k_n.Data
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; } = null!;
    }
}
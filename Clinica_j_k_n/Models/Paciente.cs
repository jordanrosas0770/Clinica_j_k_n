using System.ComponentModel.DataAnnotations;

namespace Clinica_j_k_n.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        public string? NombreCompleto { get; set; }

        public string? Identificacion { get; set; }

        public int Edad { get; set; }

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }

        public string? CorreoElectronico { get; set; }

        public string? Diagnostico { get; set; }
    }
}
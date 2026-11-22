using System.ComponentModel.DataAnnotations;

namespace SuperMarket.Models
{
    public class Usuarios
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string NombreUsuario { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        [MaxLength(20)]
        public string Rol { get; set; } = "";

    }
}

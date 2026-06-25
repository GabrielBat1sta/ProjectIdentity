using Microsoft.AspNetCore.Identity;

namespace ProjetoIdentity.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
        public DateTime? UltimoAcesso { get; set; }

    }
}

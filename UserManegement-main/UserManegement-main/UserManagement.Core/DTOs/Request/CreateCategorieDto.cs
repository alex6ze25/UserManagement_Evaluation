using System.ComponentModel.DataAnnotations;

namespace UserManagement.Core.DTOs.Request
{
    public class CreateCategorieDto
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(255, ErrorMessage = "Le nom ne peut pas dépasser 255 caractères")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        public string? Description { get; set; }

        [StringLength(100, ErrorMessage = "L'icône ne peut pas dépasser 100 caractères")]
        public string? Icone { get; set; } 
    }
}

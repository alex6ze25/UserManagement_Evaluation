using System;

namespace UserManagement.Core.DTOs.Response
{
    public class CategorieDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icone { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; }
    }
}

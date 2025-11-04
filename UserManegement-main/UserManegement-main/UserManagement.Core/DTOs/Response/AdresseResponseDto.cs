namespace UserManagement.Core.DTOs.Response
{
    public class AdresseResponseDto
    {
        public int IdAdresse { get; set; }
        public string Rue { get; set; }
        public string Ville { get; set; }
        public string CodePostal { get; set; }
        public string Pays { get; set; }
    }
}

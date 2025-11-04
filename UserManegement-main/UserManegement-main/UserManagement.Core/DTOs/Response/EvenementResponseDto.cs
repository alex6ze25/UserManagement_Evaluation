using System;

namespace UserManagement.Core.DTOs.Response
{
    public class EvenementResponseDto
    {
        public int IdEvenement { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public int? CapaciteMax { get; set; }
        public string Statut { get; set; }
        public decimal? Prix { get; set; }
        public string Organisateur { get; set; }
        public string EmailContact { get; set; }
        public string Telephone { get; set; }
        public string SiteWeb { get; set; }
        public string ImageUrl { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime DateModification { get; set; }

        // Pour renvoyer les infos de l'adresse
        public AdresseResponseDto Adresse { get; set; }
    }
}

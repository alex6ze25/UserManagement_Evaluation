using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Evenements")]
    public class Evenement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Titre { get; set; } = string.Empty;

        [StringLength(100)]
        [Column(TypeName = "nvarchar(100)")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? DateFin { get; set; }

        public int? CapaciteMax { get; set; }
        public float? Prix { get; set; }

        [MaxLength(20)]
        public string Statut { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public bool Visible { get; set; }

        // Relation avec Adresse
        [Required]
        public int? AdresseId { get; set; }

        [ForeignKey(nameof(AdresseId))]
        public virtual Adresse? Adresse { get; set; }

        // Relation avec Categorie
        [Required]
        public int? CategorieId { get; set; }

        [ForeignKey(nameof(CategorieId))]
        public virtual Categorie? Categorie { get; set; }

        // Relation avec User (Organisateur)
        [Required]
        public int? OrganisateurId { get; set; }

        [ForeignKey(nameof(OrganisateurId))]
        public virtual User? Organisateur { get; set; }

        // Collections
       // public virtual ICollection<Image> Images { get; set; } = new List<Image>();
      //  public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
        public virtual ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
       // public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}

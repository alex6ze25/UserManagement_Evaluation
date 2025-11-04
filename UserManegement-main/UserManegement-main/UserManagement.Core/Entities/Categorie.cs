using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Categorie")]
    public class Categorie
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nom")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty; 

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty; 

        [Column("icone")]
        [StringLength(100)]
        public string Icone { get; set; } = string.Empty; 

        [Column("dateCreation")]
        public DateTime DateCreation { get; set; }

        [Column("actif")]
        public bool Actif { get; set; }

        public virtual ICollection<Evenement> Evenements { get; set; }

        public Categorie()
        {
            Evenements = new HashSet<Evenement>();
            DateCreation = DateTime.Now;
            Actif = true;
        }
    }
}

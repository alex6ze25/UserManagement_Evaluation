using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    /// <summary>
    /// Entité représentant un commentaire dans le système
    /// </summary>
    [Table("Comments")]
    public class Commentaire
    {
        /// <summary>
        /// Identifiant unique du commentaire
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Contenue d'un commentaire
        /// </summary>
        [StringLength(256)]
        public string? CommentSpace { get; set; } = string.Empty;

        /// <summary>
        /// Option de noter
        /// </summary>        
        public int Note { get; set; }

        /// <summary>
        /// Date de commentaire
        /// </summary>
        public DateTime CommentDate { get; set; }

        /// <summary>
        /// Identité de l'utilisateur
        /// </summary>
        public int? UserId { get; set; }
        [ForeignKey("UserId")]

        /// <summary>
        /// Identité de l'évenement
        /// </summary>
        public int EventId { get; set; }
        [ForeignKey("EventId")]

        /// <summary>
        /// Indique si le commentaire est approuve
        /// </summary>
        public bool Approve { get; set; }

    }
}
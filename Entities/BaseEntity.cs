using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetraLibre.Entities
{
    public class BaseEntity
    {
        //* Clase base que heredan todas las entidades del proyecto.
        //* Aquí esta el Id y los campos de auditoría, para no repetirlos en cada tabla.

        [Key]
        [Column("id")]
        public string Id { get; set; }

        // Campos de auditoria
        [Column("created_by_id")]
        public string CreatedById { get; set; }

        [Column("created_date")]
        public DateTime CreatedDate { get; set; }

        [Column("updated_by_id")]
        public string UpdatedById { get; set; }

        [Column("updated_date")]
        public DateTime UpdatedDate { get; set; }
    }
}
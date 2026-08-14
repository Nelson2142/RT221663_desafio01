using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Entities
{
    public class Categoria
    {
        [Key]
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        // Relación 1-N: una categoría puede contener varios libros
        public ICollection<Libro>? Libros { get; set; }
    }
}

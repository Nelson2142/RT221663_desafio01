using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Entities
{
    public class Libro
    {
        [Key]
        public int LibroID { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de publicación es obligatoria")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de Publicación")]
        public DateTime FechaPublicacion { get; set; }

        // Un libro pertenece a un autor.
        // Se usa [Range] y no solo [Required]: como AutorID es un int no anulable,
        // su valor por defecto es 0 y [Required] lo daría por válido.
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un autor")]
        [Display(Name = "Autor")]
        public int AutorID { get; set; }
        public Autor? Autor { get; set; }

        // Un libro pertenece a una categoría
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría")]
        [Display(Name = "Categoría")]
        public int CategoriaID { get; set; }
        public Categoria? Categoria { get; set; }
    }
}

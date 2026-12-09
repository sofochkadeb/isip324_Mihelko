using System.ComponentModel.DataAnnotations.Schema;

namespace PR10
{
    [Table("MovieGenres")]
    public partial class MovieGenres
    {
        public int MovieId { get; set; }
        public int GenreId { get; set; }

        // Навигационные свойства (связи с другими таблицами)
        public virtual Movies Movies { get; set; }
        public virtual Genres Genres { get; set; }
    }
}

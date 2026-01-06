using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs
{
    public class AuthorCreateDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
    }
}
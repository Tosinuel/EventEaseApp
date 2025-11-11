using System.ComponentModel.DataAnnotations;

namespace EventEase.Data.Models
{
    /// <summary>
    /// Model used for registering to an event.
    /// </summary>
    public class RegisterModel
    {
        [Required]
        public Guid EventId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "You must accept terms")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept terms")]
        [Display(Name = "Accept terms")]
        public bool AcceptTerms { get; set; }
    }
}

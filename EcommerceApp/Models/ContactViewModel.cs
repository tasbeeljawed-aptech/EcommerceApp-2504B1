using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Models
{
    public class ContactViewModel
    {
        //Data Annotation: property -> validation
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must 2-100")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = " Please Enter a Valid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message Must be at least 10 characters.")]
        public string Message { get; set; }

    }
}

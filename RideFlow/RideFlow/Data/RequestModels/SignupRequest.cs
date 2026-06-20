using System.ComponentModel.DataAnnotations;

namespace RideFlow.Data.RequestModels
{
    public class SignupRequest
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
        [Required]
        public string Phone {  get; set; }
        [Required]
        public int? RoleId { get; set; }

    }
}

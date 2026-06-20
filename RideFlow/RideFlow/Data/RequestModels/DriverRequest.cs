using System.ComponentModel.DataAnnotations;

namespace RideFlow.Data.RequestModels
{
    public class DriverRequest : SignupRequest
    {
        [Required]
        public string DrivingLicence { get; set; }
        [Required]
        public string VehicleNumber { get; set; }
        [Required]
        public string ModelNumber { get; set; }
        [Required]
        public string Color { get; set; }
        [Required]
        public string Brand { get; set; }
    }
}

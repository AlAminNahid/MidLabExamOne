using System.ComponentModel.DataAnnotations;

namespace LabExam.Models;

public class RegistrationModel
{
    [Required(ErrorMessage ="Name is required")]
    [StringLength(60, ErrorMessage ="Name can't be more then 60 characters")]
    public string guestName {get; set;}

    [Required(ErrorMessage = "Email can't be empty")]
    [EmailAddress(ErrorMessage ="Email has to be valid email")]
    public string emailAddress {get; set;}

    [Required(ErrorMessage = "Room type is required")]
    [StringLength(20, ErrorMessage ="Room type can't be more then 20 characters")]
    public string roomType {get; set;}

    [Required(ErrorMessage ="Number of night is required")]
    [Range(1, 30, ErrorMessage = "Number of nights should be between 1 to 30")]
    public int numberNights { get; set; }

    [Required(ErrorMessage = "Check-In Date is required")]
    public string checkinDate {get; set;}
}
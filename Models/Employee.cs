using System.ComponentModel.DataAnnotations;

namespace mypro.Models;

public class Employee
{
    [Display(Name = "Employee ID")]
    public int EmployeeId { get; set; }

    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Hire Date")]
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.Today;

    [Display(Name = "Job ID")]
    public string JobId { get; set; } = string.Empty;

    [Display(Name = "Salary")]
    public decimal? Salary { get; set; }

    [Display(Name = "Commission Pct")]
    public decimal? CommissionPct { get; set; }

    [Display(Name = "Manager ID")]
    public int? ManagerId { get; set; }

    [Display(Name = "Department ID")]
    public int? DepartmentId { get; set; }
}
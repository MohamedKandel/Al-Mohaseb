using System;

namespace Al_Mohaseb_API.Models;

public class CustomerView
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int RoleID { get; set; }
    public bool IsActive { get; set; }
    public bool IsSpam { get; set; }
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
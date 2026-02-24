using System;

namespace Domain.Entities;

public class Students
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime BirthDate { get; set; }
}

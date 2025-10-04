using System;
using System.Collections.Generic;

namespace HangFireService.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int Salary { get; set; }
}

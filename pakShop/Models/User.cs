using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace pakShop.Models;

public partial class User
{
    public int UId { get; set; }

    [DisplayName("Name")]
    public string UName { get; set; } = null!;

    [DisplayName("Email")]
    public string UEmail { get; set; } = null!;

    [DisplayName("Age")]
    public int UAge { get; set; }

    [DisplayName("Password")]
    public string UPassword { get; set; } = null!;
}

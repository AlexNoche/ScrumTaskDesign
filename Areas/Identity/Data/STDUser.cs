using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using STD.Areas.Identity.Enum;

namespace STD.Areas.Identity.Data;

// Add profile data for application users by adding properties to the STDUser class
public class STDUser : IdentityUser
{
    public string FirstName { get; set; }

    public string LastName { get; set; }
}


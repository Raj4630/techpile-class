using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ajax19.Models
{
    public class RegisterModel
    {
        
          
            public string name { get; set; }
            public string gender { get; set; }
            public DateTime dob { get; set; }
            public string dob1 { get; set; }
            public string email { get; set; }
            public int password { get; set; }
       
            public string college { get; set; }
            public string course { get; set; }
            public int? year { get; set; }
            public string address { get; set; }
        
    }
}
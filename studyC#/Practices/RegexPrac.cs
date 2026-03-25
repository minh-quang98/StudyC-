using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace studyC_.Practices
{
    public class RegexPrac
    {
        public string Email;
        string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public string PhoneNo;
        string PhoneNoPattern = "^\\+?[1-9][0-9]{7,14}$";
        bool IsEmailValid;
        public RegexPrac(string email, string phoneNo) {
            Email = email;
            PhoneNo = phoneNo;
            IsEmailValid  = Regex.IsMatch(Email, EmailPattern);

        }
    }
}

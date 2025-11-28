using System.Collections.Generic;
using System.Drawing;

namespace SalaryHw
{
    public static class UsersData
    {
        public static List<(string Username, string Password, decimal BaseSalary, Image UserImage)> Users =
            new List<(string Username, string Password, decimal BaseSalary, Image UserImage)>()
            {
                ("Admin", "1234", 500000, null)
            };

    }
}

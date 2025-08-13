using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace InvestmentApp.Core.Application.Helpers
{
    public static class PasswordEncryptation
    {
        public static string ComputeSha256Hash(string passord)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passord));

                StringBuilder sb = new StringBuilder();

                foreach (var item in bytes)
                {
                    sb.Append(item.ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}

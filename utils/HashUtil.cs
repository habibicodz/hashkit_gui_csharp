using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HashKit.utils
{
    internal class HashUtil
    {
        public static string CalculateCRC32 (string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);
            return "";
        }

        public static string CalculateMD5 (string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            byte[] hashData = MD5.HashData(fileStream);
            return Convert.ToHexString(hashData).ToLower();
        }

        public static string CalculateSHA1(string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            byte[] hashData = SHA1.HashData(fileStream);
            return Convert.ToHexString(hashData).ToLower();
        }

        public static string CalculateSHA256 (string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            byte[] hashData = SHA256.HashData(fileStream);
            return Convert.ToHexString(hashData).ToLower();
        }

        public static string CalculateSHA512 (string filePath)
        {
            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            byte[] hashData = SHA512.HashData(fileStream);
            return Convert.ToHexString(hashData).ToLower();
        }
    }
}

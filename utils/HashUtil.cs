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
        public static async Task<string> CalculateMD5 (string filePath)
        {
            var tcs = new TaskCompletionSource<string>();
            new Thread(() =>
            {
                FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                byte[] hashData = MD5.HashData(fileStream);
                var result =  Convert.ToHexString(hashData).ToLower();

                tcs.SetResult(result);
            }).Start();

            return await tcs.Task;
        }

        public static async Task<string> CalculateSHA1(string filePath)
        {
            var tcs = new TaskCompletionSource<string>();
            new Thread(() =>
            {
                FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                byte[] hashData = SHA1.HashData(fileStream);
                var result = Convert.ToHexString(hashData).ToLower();
                tcs.SetResult(result);
            }).Start();

            return await tcs.Task;
        }

        public static async Task<string> CalculateSHA256(string filePath)
        {
            var tcs = new TaskCompletionSource<string>();
            new Thread(() =>
            {
                FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                byte[] hashData = SHA256.HashData(fileStream);
                var result = Convert.ToHexString(hashData).ToLower();

                tcs.SetResult(result);
            }).Start();

            return await tcs.Task;
        }

        public static async Task<string> CalculateSHA512(string filePath)
        {
            var tcs = new TaskCompletionSource<string>();
            new Thread(() =>
            {
                FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                byte[] hashData = SHA512.HashData(fileStream);
                var result = Convert.ToHexString(hashData).ToLower();

                tcs.SetResult(result);
            }).Start();

            return await tcs.Task;
        }
    }
}

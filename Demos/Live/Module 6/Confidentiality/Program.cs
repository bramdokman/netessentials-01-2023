using System.Security.Cryptography;
using System.Text;

namespace Confidentiality
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Asymmetrisch();
            Symmetrisch();
        }

        private static void Symmetrisch()
        {
            string msg = "Hello World";
            Aes alg = Aes.Create();
            byte[] key = alg.Key;
            byte[] iv = alg.IV;

            byte[] cipher;
            using (MemoryStream str = new MemoryStream())
            {
                using CryptoStream cr = new CryptoStream(str, alg.CreateEncryptor(), CryptoStreamMode.Write);
                {
                    using (StreamWriter writer = new StreamWriter(cr))
                    {
                        writer.WriteLine(msg);
                    }
                }    
                cipher = str.ToArray();  
            }


            // Ontvanger
            Aes alg2 = Aes.Create();
            alg2.Key = key;
            alg2.IV = iv;
            using(MemoryStream str = new MemoryStream(cipher))
            {
                using (CryptoStream cr = new CryptoStream(str, alg2.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    using (StreamReader rdr = new StreamReader(cr))
                    {
                        Console.WriteLine(rdr.ReadToEnd());
                    }
                }
            }

        }

        private static void Asymmetrisch()
        {
            string msg = "Hello World";
            // Security: Use RSA.Create() instead of deprecated RSACryptoServiceProvider
            // This ensures using the latest and most secure RSA implementation
            RSA ontvanger = RSA.Create(2048); // Use at least 2048-bit key size
            var pub = ontvanger.ToXmlString(false);

            // Sender
            RSA sender = RSA.Create();
            sender.FromXmlString(pub);
            // Security: Use OAEP padding instead of PKCS1 to prevent padding oracle attacks
            // OAEP (Optimal Asymmetric Encryption Padding) is more secure than PKCS1
            byte[] cipher = sender.Encrypt(Encoding.UTF8.GetBytes(msg), RSAEncryptionPadding.OaepSHA256);

            // Ontvanger
            // Security: Use matching OAEP padding for decryption
            byte[] data = ontvanger.Decrypt(cipher, RSAEncryptionPadding.OaepSHA256);
            Console.WriteLine(Encoding.UTF8.GetString(data));

        }
    }
}
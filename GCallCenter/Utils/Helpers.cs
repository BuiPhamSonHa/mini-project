using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Windows.Security.Cryptography.Certificates;

namespace GCallCenter.Utils
{
    public static class Helpers
    {
        private const int KeySize = 256; // AES-256
        private const int BlockSize = 128; // AES Block Size
        private const int DerivationIterations = 1000;
        private static readonly string Password = "ghtk@2025@nothingcanholdmeback"; // Mật khẩu cho AES-256

        // Mã hóa chuỗi bằng AES-256
        public static string Encrypt(string plainText)
        {
            var saltBytes = GenerateRandomBytes(32); // Salt 32 byte
            var ivBytes = GenerateRandomBytes(16);  // IV 16 byte

            using (var keyDerivation = new Rfc2898DeriveBytes(Password, saltBytes, DerivationIterations))
            {
                var keyBytes = keyDerivation.GetBytes(KeySize / 8); // AES-256 sử dụng 32 byte cho key

                using (var aes = Aes.Create())
                {
                    aes.KeySize = KeySize;
                    aes.BlockSize = BlockSize;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var encryptor = aes.CreateEncryptor(keyBytes, ivBytes))
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                            {
                                var plainTextBytes = Encoding.UTF8.GetBytes(plainText);

                                // Viết vào CryptoStream từng phần của dữ liệu
                                cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                cryptoStream.FlushFinalBlock();

                                // Kết hợp Salt, IV và dữ liệu mã hóa thành một chuỗi Base64
                                var cipherTextBytes = new byte[saltBytes.Length + ivBytes.Length + memoryStream.Length];
                                Buffer.BlockCopy(saltBytes, 0, cipherTextBytes, 0, saltBytes.Length);
                                Buffer.BlockCopy(ivBytes, 0, cipherTextBytes, saltBytes.Length, ivBytes.Length);
                                memoryStream.ToArray().CopyTo(cipherTextBytes, saltBytes.Length + ivBytes.Length);

                                return Convert.ToBase64String(cipherTextBytes);
                            }
                        }
                    }
                }
            }
        }

        // Giải mã chuỗi Base64 bằng AES-256
        public static string Decrypt(string cipherText)
        {
            var cipherTextBytesWithSaltAndIv = Convert.FromBase64String(cipherText);

            // Lấy Salt và IV từ dữ liệu mã hóa
            var saltBytes = new byte[32];
            var ivBytes = new byte[16];
            Buffer.BlockCopy(cipherTextBytesWithSaltAndIv, 0, saltBytes, 0, saltBytes.Length);
            Buffer.BlockCopy(cipherTextBytesWithSaltAndIv, saltBytes.Length, ivBytes, 0, ivBytes.Length);

            // Dữ liệu mã hóa
            var cipherTextBytes = new byte[cipherTextBytesWithSaltAndIv.Length - saltBytes.Length - ivBytes.Length];
            Buffer.BlockCopy(cipherTextBytesWithSaltAndIv, saltBytes.Length + ivBytes.Length, cipherTextBytes, 0, cipherTextBytes.Length);

            using (var keyDerivation = new Rfc2898DeriveBytes(Password, saltBytes, DerivationIterations))
            {
                var keyBytes = keyDerivation.GetBytes(KeySize / 8); // AES-256 sử dụng 32 byte cho key

                using (var aes = Aes.Create())
                {
                    aes.KeySize = KeySize;
                    aes.BlockSize = BlockSize;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var decryptor = aes.CreateDecryptor(keyBytes, ivBytes))
                    {
                        using (var memoryStream = new MemoryStream(cipherTextBytes))
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                            {
                                using (var resultStream = new MemoryStream())
                                {
                                    byte[] buffer = new byte[4096]; // Buffer lớn để đọc dữ liệu từng phần
                                    int bytesRead;
                                    while ((bytesRead = cryptoStream.Read(buffer, 0, buffer.Length)) > 0)
                                    {
                                        resultStream.Write(buffer, 0, bytesRead); // Viết dữ liệu đã giải mã vào resultStream
                                    }

                                    return Encoding.UTF8.GetString(resultStream.ToArray());
                                }
                            }
                        }
                    }
                }
            }
        }

        // Hàm tạo dữ liệu ngẫu nhiên (Salt và IV)
        private static byte[] GenerateRandomBytes(int length)
        {
            var randomBytes = new byte[length];
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                rngCsp.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        public static void CopyFilesRecursively(string sourcePath, string targetPath)
        {

            //Now Create all of the directories
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }

            //Copy all the files & Replaces any files with the same name
            foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
            }
        }

        /// <summary>
        /// Xóa tất cả file và folder trong folder path
        /// </summary>
        /// <param name="path"></param>
        public static void DeleteInFolder(string path)
        {
            var di = new DirectoryInfo(path);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                if (dir.Name == "videos" || dir.Name == "image" || dir.Name == "data" || dir.Name == "logs")
                    continue;
                dir.Delete(true);
            }
        }

        public static string DecryptRsa(string text)
        {
            if (File.Exists("Resources/private.pem") == false)
                return string.Empty;
            // 1. Đọc nội dung file PEM (Private Key)
            string privateKeyPem = File.ReadAllText("Resources/private.pem");

            // 2. Tạo đối tượng RSA và import Private Key từ PEM
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(privateKeyPem);

            // 3. Đọc dữ liệu mã hoá (đã được encrypt)
            byte[] encryptedData = Convert.FromBase64String(text);

            // 4. Giải mã dữ liệu với Private Key
            //    Thường dùng OAEP với SHA256, hoặc PKCS#1
            //    Tuỳ theo cách dữ liệu được mã hoá mà ta chọn padding phù hợp.
            byte[] decryptedData = rsa.Decrypt(encryptedData, RSAEncryptionPadding.Pkcs1);

            // 5. Chuyển mảng byte đã giải mã sang chuỗi (nếu dữ liệu gốc là text)
            string decryptedString = Encoding.UTF8.GetString(decryptedData);

            return decryptedString;
        }

        /// <summary>
        /// Decrypts a Base64-encoded ciphertext using AES-128-CBC.
        /// </summary>
        /// <param name="base64Ciphertext">The Base64-encoded ciphertext.</param>
        /// <param name="key">A 16-byte key (AES-128 requires 128 bits = 16 bytes).</param>
        /// <param name="iv">A 16-byte initialization vector (IV).</param>
        /// <returns>The decrypted plaintext string.</returns>
        public static string DecryptAes128Cbc(string base64Ciphertext, byte[] key, byte[] iv)
        {
            // Convert the Base64 encoded ciphertext to a byte array.
            byte[] cipherBytes = Convert.FromBase64String(base64Ciphertext);

            using (Aes aes = Aes.Create())
            {
                // Set the key and IV for AES-128-CBC.
                aes.KeySize = 128;       // 128 bits
                aes.BlockSize = 128;     // 128 bits
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                // Create a decryptor from the AES instance.
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                // Use a memory stream and crypto stream to perform decryption.
                using (MemoryStream ms = new MemoryStream(cipherBytes))
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs, Encoding.UTF8))
                {
                    // Read the decrypted bytes and return as a string.
                    return sr.ReadToEnd();
                }
            }
        }
    }
}

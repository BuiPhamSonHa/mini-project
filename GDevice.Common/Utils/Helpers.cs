using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GDevice.Common.Utils
{
    public static class Helpers
    {
        public static string Decrypt(string cipherData, string keyString = "4z6C9EbGeKgNjRnTqVtYv2y5A7CaFcNf", string ivString = "bH1SiWTMuELhuGaq")
        {
            byte[] key = Encoding.UTF8.GetBytes(keyString);
            byte[] iv = Encoding.UTF8.GetBytes(ivString);

            try
            {
                using (var rijndaelManaged =
                       new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                using (var memoryStream =
                       new MemoryStream(Convert.FromBase64String(cipherData)))
                using (var cryptoStream =
                       new CryptoStream(memoryStream,
                           rijndaelManaged.CreateDecryptor(key, iv),
                           CryptoStreamMode.Read))
                {
                    return new StreamReader(cryptoStream).ReadToEnd();
                }
            }
            catch (CryptographicException e)
            {
                Console.WriteLine("A Cryptographic error occurred: {0}", e.Message);
                return null;
            }
            // You may want to catch more exceptions here...
        }
        public static void SetTimeOut(Delegate handler, int delay)
        {
            Task.Delay(delay).ContinueWith((Task task) => {
                handler.DynamicInvoke();
            });
        }
        public static T DeepClone<T>(this T obj)
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                ms.Position = 0;

                return (T)formatter.Deserialize(ms);
            }
        }
        public static string SecondToTimeEx(long second, string format = @"mm\:ss")
        {
            TimeSpan time = TimeSpan.FromSeconds(second);
            string str = time.ToString(format);
            return str;
        }
        public static string SecondToTime(double second)
        {
            TimeSpan time = TimeSpan.FromSeconds(second);
            string str = time.ToString(@"hh\:mm\:ss");
            return str;
        }
        public static Brush HexToSolidColor(string colorInHex)
        {
            return (Brush)new BrushConverter().ConvertFrom(colorInHex);
        }
        public static async Task SetInterval(Action action, TimeSpan timeout)
        {
            await Task.Delay(timeout).ConfigureAwait(false);
            action();
            await SetInterval(action, timeout);
        }

        public static string ConvertToUnSign(string s)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = s.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }

        public static string GetDvrStatus(int statusId)
        {
            var status = "";
            switch (statusId)
            {
                case 1:
                    status = "Online";
                    break;
                case 0:
                    status = "Init";
                    break;
                case -1:
                    status = "Invalid user/pass";
                    break;
                case -2:
                    status = "Username not found";
                    break;
                case -3:
                    status = "Timeout";
                    break;
                case -4:
                    status = "Repeat login";
                    break;
                case -5:
                    status = "Account is locked";
                    break;
                case -6:
                    status = "Account is blacklisted";
                    break;
                case -7:
                    status = "Insufficient resources";
                    break;
                case -8:
                    status = "Child connection failed";
                    break;
                case -9:
                    status = "Main connection failed";
                    break;
                case -10:
                    status = "Max connections exceeded";
                    break;
                case -11:
                    status = "Only support 3rd protocol";
                    break;
                case -12:
                    status = "Invalid USB shield";
                    break;
                case -13:
                    status = "No permission IPa";
                    break;
                case -18:
                    status = "Account not initialized";
                    break;
                case -100:
                    status = "Other error";
                    break;
                case -101:
                    status = "Exception login SDK";
                    break;
                case -102:
                    status = "Login http failed";
                    break;
                case -103:
                    status = "Inactive";
                    break;
                default:
                    break;
            }
            return status;
        }

        public static string GetTruckCameraStatus(int statusId)
        {
            var status = "";
            switch (statusId)
            {
                case 1:
                    status = "Tạm thời offline";
                    break;
                case 2:
                    status = "Không hoạt động";
                    break;
                case 4:
                    status = "Online";
                    break;
                default:
                    break;
            }
            return status;
        }

        public static string GetLastOnlineStr(DateTime dateTime)
        {
            var offset = DateTime.Now - dateTime;
            var totalSeconds = offset.TotalSeconds;
            var totalMinutes = offset.TotalMinutes;
            var totalHours = offset.TotalHours;
            var totalDays = offset.TotalDays;
            if (totalDays >= 1)
            {
                return $" ({Math.Round(totalDays, 0)} ngày trước)";
            }
            if (totalHours >= 1)
            {
                return $" ({Math.Round(totalHours, 0)} giờ trước)";
            }
            if (totalMinutes >= 1)
            {
                return $" ({Math.Round(totalMinutes, 0)} phút trước)";
            }

            return $" ({Math.Round(totalSeconds, 0)} giây trước)";
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static DateTime GetLastDayOfMonth(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
        }

        private const int Keysize = 256;

        // This constant determines the number of iterations for the password bytes generation function.
        private const int DerivationIterations = 1000;
        private const string passPhrase = "ghtk@iot";

        public static string EncryptEx(string plainText)
        {
            // Salt and IV is randomly generated each time, but is preprended to encrypted cipher text
            // so that the same Salt and IV values can be used when decrypting.  
            var saltStringBytes = Generate256BitsOfRandomEntropy();
            var ivStringBytes = Generate256BitsOfRandomEntropy();
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            using (var password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
            {
                var keyBytes = password.GetBytes(Keysize / 8);
                using (var symmetricKey = new RijndaelManaged())
                {
                    symmetricKey.BlockSize = 256;
                    symmetricKey.Mode = CipherMode.CBC;
                    symmetricKey.Padding = PaddingMode.PKCS7;
                    using (var encryptor = symmetricKey.CreateEncryptor(keyBytes, ivStringBytes))
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                            {
                                cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                cryptoStream.FlushFinalBlock();
                                // Create the final bytes as a concatenation of the random salt bytes, the random iv bytes and the cipher bytes.
                                var cipherTextBytes = saltStringBytes;
                                cipherTextBytes = cipherTextBytes.Concat(ivStringBytes).ToArray();
                                cipherTextBytes = cipherTextBytes.Concat(memoryStream.ToArray()).ToArray();
                                memoryStream.Close();
                                cryptoStream.Close();
                                return Convert.ToBase64String(cipherTextBytes);
                            }
                        }
                    }
                }
            }
        }

        public static string DecryptEx(string cipherText)
        {
            // Get the complete stream of bytes that represent:
            // [32 bytes of Salt] + [32 bytes of IV] + [n bytes of CipherText]
            var cipherTextBytesWithSaltAndIv = Convert.FromBase64String(cipherText);
            // Get the saltbytes by extracting the first 32 bytes from the supplied cipherText bytes.
            var saltStringBytes = cipherTextBytesWithSaltAndIv.Take(Keysize / 8).ToArray();
            // Get the IV bytes by extracting the next 32 bytes from the supplied cipherText bytes.
            var ivStringBytes = cipherTextBytesWithSaltAndIv.Skip(Keysize / 8).Take(Keysize / 8).ToArray();
            // Get the actual cipher text bytes by removing the first 64 bytes from the cipherText string.
            var cipherTextBytes = cipherTextBytesWithSaltAndIv.Skip((Keysize / 8) * 2).Take(cipherTextBytesWithSaltAndIv.Length - ((Keysize / 8) * 2)).ToArray();

            using (var password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
            {
                var keyBytes = password.GetBytes(Keysize / 8);
                using (var symmetricKey = new RijndaelManaged())
                {
                    symmetricKey.BlockSize = 256;
                    symmetricKey.Mode = CipherMode.CBC;
                    symmetricKey.Padding = PaddingMode.PKCS7;
                    using (var decryptor = symmetricKey.CreateDecryptor(keyBytes, ivStringBytes))
                    {
                        using (var memoryStream = new MemoryStream(cipherTextBytes))
                        {
                            using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                            {
                                var plainTextBytes = new byte[cipherTextBytes.Length];
                                var decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                memoryStream.Close();
                                cryptoStream.Close();
                                return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                            }
                        }
                    }
                }
            }
        }

        private static byte[] Generate256BitsOfRandomEntropy()
        {
            var randomBytes = new byte[32]; // 32 Bytes will give us 256 bits.
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                // Fill the array with cryptographically secure random bytes.
                rngCsp.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        public static DateTime StartOfDay(DateTime source)
        {
            return new DateTime(source.Year, source.Month, source.Day, 0, 0, 0, 0);
        }
        public static DateTime EndOfDay(DateTime source)
        {
            return new DateTime(source.Year, source.Month, source.Day, 23, 59, 59, 999);
        }

        public static int GetSpeedIndex(float speed)
        {
            switch (speed)
            {
                case 1:
                    return 3;
                case 2:
                    return 2;
                case 4:
                    return 1;
                case 8:
                    return 0;
                //case 16:
                //    return 0;
                case 0.5F:
                    return 4;
                case 0.25F:
                    return 5;
                case 0.125F:
                    return 6;
                //case 0.0625F:
                //    return 8;
                default:
                    return 3;
            }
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
                if(dir.Name == "videos" || dir.Name == "image" || dir.Name == "data" || dir.Name == "logs")
                    continue;
                dir.Delete(true);
            }
        }

    }
}

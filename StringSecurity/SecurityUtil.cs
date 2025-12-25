using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StringSecurity
{
    public static class SecurityUtil
    {
        private static byte[] _salt = Encoding.ASCII.GetBytes("ThisIsMySaltPhrase12");
        private static string _sharedSecret = "theQuickBrownFoxJumpedOvertheLazydogsBack1234567890123456789";
        /// <summary>
        /// Encrypt the given string using AES.  The string can be decrypted using 
        /// DecryptStringAES().  The sharedSecret parameters must match.
        /// </summary>
        /// <param name="plainText">The text to encrypt.</param>
        /// <exception cref="ArgumentNullException"></exception>
        private const string SECURITY_KEY = "encryptionkey1";


        /// <summary>
        /// Decrypts a string, given the encryption key.
        /// </summary>
        /// <param name="encryptedItem">An encrypted string.</param>
        /// <param name="encryptionKey">A key to use for decryption.</param>
        /// <returns>The resulting decrypted string.</returns>
        public static string Decrypt(string encryptedItem, string encryptionKey)
        {
            if (string.IsNullOrWhiteSpace(encryptedItem))
            {
                return null;
            }
            byte[] desInitVector = { 10, 20, 30, 40, 50, 60, 70, 80 };
            return Decrypt2(encryptedItem, encryptionKey, desInitVector);
        }

        public static string Decrypt(string encryptedItem)
        {
            if (string.IsNullOrWhiteSpace(encryptedItem))
            {
                return null;
            }
            return Decrypt(encryptedItem, SECURITY_KEY);
        }

        /// <summary>
        /// Encrypts a string, given the encryption key.
        /// </summary>
        /// <param name="stringToEncrypt">A string to encrypt.</param>
        /// <param name="encryptionKey">A key used for encryption</param>
        /// <returns>The resulting encrypted string.</returns>
        public static string Encrypt(string stringToEncrypt, string encryptionKey)
        {
            if (string.IsNullOrWhiteSpace(stringToEncrypt))
            {
                return null;
            }
            byte[] desInitVector = { 10, 20, 30, 40, 50, 60, 70, 80 };
            return Encrypt2(stringToEncrypt, encryptionKey, desInitVector);
        }

        public static string Encrypt(string stringToEncrypt)
        {
            if (string.IsNullOrWhiteSpace(stringToEncrypt))
            {
                return null;
            }
            return Encrypt(stringToEncrypt, SECURITY_KEY);
        }





        /// <summary>
        /// Generates a random string of a specified length.
        /// </summary>
        /// <param name="passwordLength">The length required for a randomly generated string.</param>
        /// <returns>A randomly generated string.</returns>
        public static string GenerateRandomString(int passwordLength)
        {
            const string ALLOWED_CHARS = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789!@$?";
            var chars = new char[passwordLength];

            var randomObj = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                int ranNumber = randomObj.Next(ALLOWED_CHARS.Length - 1);
                chars[i] = ALLOWED_CHARS[ranNumber];
            }

            var retVal = new string(chars);
            return retVal;
        }


        private static string Encrypt2(string stringToEncrypt, string encryptionKey, byte[] desInitVector)
        {
            try
            {
                byte[] desKey = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 8));
                var des = new DESCryptoServiceProvider();
                byte[] desItem = Encoding.UTF8.GetBytes(stringToEncrypt);
                using (var ms = new MemoryStream())
                {
                    var cs = new CryptoStream(ms, des.CreateEncryptor(desKey, desInitVector), CryptoStreamMode.Write);
                    cs.Write(desItem, 0, desItem.Length);
                    cs.FlushFinalBlock();
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
            catch (Exception ex)
            {
                Console.Write("Exception: " + ex.Message);
                return (string.Empty);
            }
        }


        private static string Decrypt2(string encryptedItem, string encryptionKey, byte[] desInitVector)
        {
            try
            {
                byte[] desKey = Encoding.UTF8.GetBytes(encryptionKey.Substring(0, 8));
                var des = new DESCryptoServiceProvider();
                byte[] desItem = Convert.FromBase64String(encryptedItem);
                var ms = new MemoryStream();
                var cs = new CryptoStream(ms, des.CreateDecryptor(desKey, desInitVector), CryptoStreamMode.Write);
                cs.Write(desItem, 0, desItem.Length);
                cs.FlushFinalBlock();
                Encoding encoding = Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception ex)
            {
                Console.Write("Exception: " + ex.Message);
                return (string.Empty);
            }
        }

        public static string EncryptStringAes(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException("plainText");


            string outStr;                       // Encrypted string to return
            RijndaelManaged aesAlg = null;              // RijndaelManaged object used to encrypt the data.

            try
            {
                // generate the key from the shared secret and the salt
                Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(_sharedSecret, _salt);

                // Create a RijndaelManaged object
                aesAlg = new RijndaelManaged();
                aesAlg.Key = key.GetBytes(aesAlg.KeySize / 8);

                // Create a decryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    // prepend the IV
                    msEncrypt.Write(BitConverter.GetBytes(aesAlg.IV.Length), 0, sizeof(int));
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length);
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                    }
                    outStr = Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            finally
            {
                // Clear the RijndaelManaged object.                
                if (aesAlg != null) aesAlg.Clear();
            }

            // Return the encrypted bytes from the memory stream.
            return outStr;
        }

        /// <summary>
        /// Decrypt the given string.  Assumes the string was encrypted using 
        /// EncryptStringAES(), using an identical sharedSecret.
        /// </summary>
        /// <param name="cipherText">The text to decrypt.</param>
        /// <exception cref="ArgumentNullException"></exception>        
        public static string DecryptStringAes(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentNullException("cipherText");


            // Declare the RijndaelManaged object
            // used to decrypt the data.
            RijndaelManaged aesAlg = null;

            // Declare the string used to hold
            // the decrypted text.
            string plaintext;

            try
            {
                // generate the key from the shared secret and the salt
                Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(_sharedSecret, _salt);

                // Create the streams used for decryption.                
                byte[] bytes = Convert.FromBase64String(cipherText);
                using (MemoryStream msDecrypt = new MemoryStream(bytes))
                {
                    // Create a RijndaelManaged object
                    // with the specified key and IV.
                    aesAlg = new RijndaelManaged();
                    aesAlg.Key = key.GetBytes(aesAlg.KeySize / 8);
                    // Get the initialization vector from the encrypted stream
                    aesAlg.IV = ReadByteArray(msDecrypt);
                    // Create a decrytor to perform the stream transform.
                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                    }
                }
            }
            finally
            {
                // Clear the RijndaelManaged object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            return plaintext;
        }

        private static byte[] ReadByteArray(Stream s)
        {
            byte[] rawLength = new byte[sizeof(int)];
            if (s.Read(rawLength, 0, rawLength.Length) != rawLength.Length)
            {
                throw new SystemException("Stream did not contain properly formatted byte array");
            }

            byte[] buffer = new byte[BitConverter.ToInt32(rawLength, 0)];
            if (s.Read(buffer, 0, buffer.Length) != buffer.Length)
            {
                throw new SystemException("Did not read byte array properly");
            }

            return buffer;
        }

    }
}

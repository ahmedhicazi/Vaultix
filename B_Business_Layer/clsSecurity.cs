using Konscious.Security.Cryptography;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
namespace B_Business_Layer
{
    public class clsSecurity
    {

        public static string ComputeSHA256(string plainText)
        {
            byte[] textBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] hashedTextBytes;

            using (SHA256 sha = SHA256.Create())
            {
                hashedTextBytes = sha.ComputeHash(textBytes);
            }

            return BitConverter.ToString(hashedTextBytes).Replace("-", "");
        }

        public static byte[] ComputeArgon2id(string password, byte[] salt)
        {
            using (Argon2id argon2 = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                argon2.Salt = salt;
                argon2.DegreeOfParallelism = 1;
                argon2.Iterations = 2;
                argon2.MemorySize = 19456;
                return argon2.GetBytes(32);
            }
        }

        public static byte[] Encrypt_AES_GCM_256(byte[] plainText, byte[] key, byte[] nonce, byte[] tag)
        {
            GcmBlockCipher cipher = new GcmBlockCipher(new AesEngine());

            AeadParameters parameters = new AeadParameters(
                new KeyParameter(key),
                128,
                nonce
            );

            cipher.Init(true, parameters);

            byte[] output = new byte[cipher.GetOutputSize(plainText.Length)];

            int length = cipher.ProcessBytes(plainText, 0, plainText.Length, output, 0);

            length += cipher.DoFinal(output, length);

            int cipherTextLength = length - 16;

            byte[] cipherText = new byte[cipherTextLength];

            Buffer.BlockCopy(output, 0, cipherText, 0, cipherTextLength);

            Buffer.BlockCopy(output, cipherTextLength, tag, 0, 16);

            return cipherText;
        }

        public static byte[] Decrypt_AES_GCM_256(
            byte[] cipherText,
            byte[] key,
            byte[] nonce,
            byte[] tag)
        {
            GcmBlockCipher cipher = new GcmBlockCipher(new AesEngine());

            AeadParameters parameters = new AeadParameters(
                new KeyParameter(key),
                128,
                nonce
            );

            cipher.Init(false, parameters);

            byte[] input = new byte[cipherText.Length + tag.Length];

            Buffer.BlockCopy(cipherText, 0, input, 0, cipherText.Length);
            Buffer.BlockCopy(tag, 0, input, cipherText.Length, tag.Length);

            byte[] output = new byte[cipher.GetOutputSize(input.Length)];

            int length = cipher.ProcessBytes(
                input, 0, input.Length, output, 0);

            length += cipher.DoFinal(output, length);

            byte[] plainText = new byte[length];

            Buffer.BlockCopy(output, 0, plainText, 0, length);

            return plainText;
        }
        public static byte[] Encrypt_AES_CBC_256(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                aes.Key = key;
                aes.IV = iv;

                byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);

                    return cipherBytes;
                }
            }

        }

        public static byte[] Decrypt_AES_CBC_256(byte[] cipherBytes, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                aes.Key = key;
                aes.IV = iv;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    return decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                }
            }
        }

        public static byte[] GenerateKey(int SizeInBytes)
        {
            byte[] salt = new byte[SizeInBytes];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }


        /// <summary>
        /// Computes the SHA256 hash of the input string and returns it as a hexadecimal string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string ComputeHash256(string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);
            string result = string.Empty;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hasedData = sha.ComputeHash(data);
                result = BitConverter.ToString(hasedData).Replace("-", "");
            }
            return result;
        }

        /// <summary>
        /// Computes the SHA512 hash of the input string and returns it as a hexadecimal string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete("This not Completed yet", true)]
        public static string ComputeHash512(string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);
            string result = string.Empty;
            using (SHA512 sha = SHA512.Create())
            {
                byte[] hashedData = sha.ComputeHash(data);
                result = BitConverter.ToString(data);
            }
            return result;
        }

        /// <summary>
        /// This Function For Encrypt data by RSA Algorithm
        /// This Use Asymmetric Concept to Encrypt Data
        /// </summary>
        /// <param name="plainText">Your Data you want to Encrypt</param>
        /// <param name="publicKey">Your Public Key to Encrypt Data</param>
        /// <returns>string of Encrypted Data if your public key is invalid it throw exception</returns>
        public static string EncryptRSA(string plainText, string publicKey)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(publicKey);
                    byte[] encryptedData = rsa.Encrypt(Encoding.UTF8.GetBytes(plainText), false);
                    return Convert.ToBase64String(encryptedData);
                }
            }
            catch (CryptographicException ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// This Function For Decrypt data by RSA Algorithm
        /// This Use Asymmetric Concept to Decrypt Data
        /// </summary>
        /// <param name="cipherText">Your Encrypted Data</param>
        /// <param name="privateKey">Your Private Key to Decrypt Data</param>
        /// <returns>string Of Your Original Data if your private key is invalid it throw exception</returns>
        public static string DecryptRSA(string cipherText, string privateKey)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(privateKey);
                    byte[] encryptedData = Convert.FromBase64String(cipherText);
                    byte[] decryptedData = rsa.Decrypt(encryptedData, false);
                    return Encoding.UTF8.GetString(decryptedData);
                }
            }
            catch (CryptographicException ex)
            {
                throw ex;
            }
        }

        public static byte[] EncryptImageByAES_256Bit_Key(byte[] imageBytes, byte[] key)
        {
            if (key.Length != 32)
                throw new ArgumentException("Key must be 32 Characters!");

            try
            {
                using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
                {
                    aes.Key = key;

                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    {
                        return encryptor.TransformFinalBlock(imageBytes, 0, imageBytes.Length);
                    }
                }
            }
            catch (CryptographicException ex)
            {
                throw ex;
            }
        }

        //TODO:This method not complete yet!
        public static byte[] DecryptImageByAES_256Bit_Key()
        {
            return null;
        }

        public static byte[] Generate_256Bit_Key()
        {
            try
            {
                using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
                {
                    return aes.Key;
                }
            }
            catch (CryptographicException ex)
            {
                throw ex;
            }
        }

        public static string Generate_256Bit_KeyToString()
        {
            byte[] generatedKey = Generate_256Bit_Key();
            return BitConverter.ToString(generatedKey).Replace("-", "");
        }
    }

}

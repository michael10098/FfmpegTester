using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace QVDatabase
{
    public class Cryptography
    {
        /// <summary>
        /// Takes a password and encrypts it into a hashPassword.
        /// </summary>
        /// <param name="password">The password to encrypt.</param>
        /// <returns>The encrypted hashPassword.</returns>
        static public string HashEncrypt(string password, byte[] p, byte[] s)
        {
            // see if the password is not empty
            if (password != "")
            {
                // create a hash and return it
                UnicodeEncoding uEncode = new UnicodeEncoding();
                byte[] bytPlainText = uEncode.GetBytes(password);
                string hashPassword = "";
                TripleDESCryptoServiceProvider crp = GetCRP(p, s);
                using (MemoryStream stmCipherText = new MemoryStream())
                using (ICryptoTransform decryptor = crp.CreateEncryptor())
                using (CryptoStream csEncrypted = new CryptoStream(stmCipherText, decryptor, CryptoStreamMode.Write))
                {
                    csEncrypted.Write(bytPlainText, 0, bytPlainText.Length);
                    csEncrypted.FlushFinalBlock();
                    hashPassword = Convert.ToBase64String(stmCipherText.ToArray());
                }
                return hashPassword;
            }
            else
                return "";
        }

        /// <summary>
        /// Takes a hashPassword and decrypts it into a password.
        /// </summary>
        /// <param name="hashPassword">The hashPassword to decrypt.</param>
        /// <returns>The decrypted password.</returns>
        static public string HashDecrypt(string hashPassword, byte[] p, byte[] s)
        {
            string password = "";

            // see if the password hash is not empty
            if (hashPassword != "")
            {
                // decode the hash and return the actual password
                UnicodeEncoding uEncode = new UnicodeEncoding();
                byte[] bytCipherText = Convert.FromBase64String(hashPassword);
                TripleDESCryptoServiceProvider crp = GetCRP(p, s);
                using (MemoryStream stmPlainText = new MemoryStream())
                using (MemoryStream stmCipherText = new MemoryStream(bytCipherText))
                using (ICryptoTransform decryptor = crp.CreateDecryptor())
                using (CryptoStream csDecrypted = new CryptoStream(stmCipherText, decryptor, CryptoStreamMode.Read))
                using (StreamWriter sw = new StreamWriter(stmPlainText))
                using (StreamReader sr = new StreamReader(csDecrypted))
                {
                    sw.Write(sr.ReadToEnd());
                    sw.Flush();
                    csDecrypted.Clear();
                    password = uEncode.GetString(stmPlainText.ToArray());
                }
            }
            return password;
        }

        /// <summary>
        /// Creates a TripleDESCryptoServiceProvider and saves it for later use.
        /// If the CRP is already created then just return the already computed CRP.
        /// </summary>
        /// <returns></returns>
        static private TripleDESCryptoServiceProvider GetCRP(byte[] p, byte[] s)
        {
            // check to see if we need to compute the CRP.
            if (_crp == null)
            {
                // Create a crb using a hidden key and initialization vector bytes.
                // This is a hard coded key and really shouldn't be in the code.  However, there are no other places to store this 
                // code and the hope is that someone reverse engineering the code will not see these values.
                _crp = new TripleDESCryptoServiceProvider();
                using (Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(p, s, 1000))
                {
                    byte[] bytDerivedKey = pdb.GetBytes(24);
                    _crp.Key = bytDerivedKey;
                    _crp.IV = pdb.GetBytes(8);
                }
            }
            return _crp;
        }

        /// <summary>
        /// This is used for cryptography so that the password can be hashed.
        /// It is a static variable because once it is computed, it stays the same and
        /// does not need to be computed again.
        /// </summary>
        static private TripleDESCryptoServiceProvider _crp = null;
    }
}

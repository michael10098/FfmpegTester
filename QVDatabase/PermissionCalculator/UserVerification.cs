using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace QVDatabase.PermissionCalculator
{
    /// <summary>
    /// The is the function that gets a hash to validate a password.
    /// </summary>
    public class UserVerification
    {
        static public byte[] GetHash(string username, string password)
        {
            IntPtr phProv;
            IntPtr phHash;
            Int32 ret;
            UInt32 length;
            byte[] hashDataLength;
            byte[] hashData;

            ret = CryptAcquireContext(
                out phProv,
                null,
                null,
                PROV_DSS,
                CRYPT_VERIFYCONTEXT);

            ret = CryptCreateHash(
                phProv,
                CALG_MD5,
                IntPtr.Zero,
                0,
                out phHash);

            ret = CryptHashData(
                phHash,
                Encoding.UTF8.GetBytes(username),
                (uint)username.Length,
                0);

            ret = CryptHashData(
                phHash,
                Encoding.UTF8.GetBytes(password),
                (uint)password.Length,
                0);

            hashDataLength = new byte[4];
            length = 4;
            ret = CryptGetHashParam(
                phHash,
                HP_HASHSIZE,
                hashDataLength,
                ref length,
                0);

            length = BitConverter.ToUInt32(hashDataLength, 0);
            hashData = new byte[length];
            ret = CryptGetHashParam(
                phHash,
                HP_HASHVAL,
                hashData,
                ref length,
                0);

            ret = CryptDestroyHash(
                phHash);

            ret = CryptReleaseContext(
                phProv,
                0);

            return hashData;
        }

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern Int32
        CryptAcquireContext(
            out IntPtr hProv,
            String pszContainer,
            String pszProvider,
            UInt32 dwProvType,
            UInt32 dwFlags);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern Int32
        CryptReleaseContext(
            IntPtr hProv,
            UInt32 dwFlags);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern Int32
        CryptCreateHash(
            IntPtr hProv,
            UInt32 Algid,
            IntPtr hKey,
            UInt32 dwFlags,
            out IntPtr phHash);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern Int32
        CryptHashData(
            IntPtr hHash,
            Byte[] pbData,
            UInt32 dwDataLen,
            UInt32 dwFlags);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern Int32
        CryptGetHashParam(
            IntPtr hHash,
            UInt32 dwParam,
            byte[] pbData,
            ref UInt32 pdwDataLen,
            UInt32 dwFlags);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern Int32
        CryptDestroyHash(
            IntPtr hHash);

        const uint PROV_DSS = 0x00000003;
        const uint CRYPT_VERIFYCONTEXT = 0xF0000000; //no private key access required
        const uint CALG_MD5 = 0x00008003;
        const uint HP_HASHSIZE = 0x00000004;
        const uint HP_HASHVAL = 0x00000002;
    }
}

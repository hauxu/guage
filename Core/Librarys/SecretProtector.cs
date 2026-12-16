using System;
using System.Security.Cryptography;
using System.Text;

namespace Core.Librarys
{
    /// <summary>
    /// 敏感配置字段（随机解锁密码、浏览器扩展令牌）的 DPAPI 加解密封装。
    /// 落盘字符串格式：前缀 "dpapi:" + Base64(DPAPI(UTF8 明文))。
    /// 运行时内存中始终持有明文；读取到无前缀的旧值按旧明文原样使用，下次保存自动迁移为密文。
    /// 解密失败（换用户 / 换机器 / 配置被复制到别的机器）时安全降级为空，不抛异常、不回写明文。
    /// </summary>
    public static class SecretProtector
    {
        private const string Prefix = "dpapi:";

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("guage:secret:v1");

        /// <summary>
        /// 判断落盘值是否已是 DPAPI 密文。
        /// </summary>
        public static bool IsProtected(string value)
        {
            return !string.IsNullOrEmpty(value) && value.StartsWith(Prefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// 加密明文。空值原样返回空，不产生前缀密文。
        /// </summary>
        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return string.Empty;
            }

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
            return Prefix + Convert.ToBase64String(encryptedBytes);
        }

        /// <summary>
        /// 解密落盘值。非密文（旧明文）原样返回；密文解密失败返回空字符串。
        /// </summary>
        public static string Unprotect(string protectedValue)
        {
            if (string.IsNullOrEmpty(protectedValue))
            {
                return string.Empty;
            }

            if (!IsProtected(protectedValue))
            {
                return protectedValue;
            }

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(protectedValue.Substring(Prefix.Length));
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex) when (ex is CryptographicException || ex is FormatException)
            {
                return string.Empty;
            }
        }
    }
}

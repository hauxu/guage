using System;
using System.IO;

namespace Guage.Tests
{
    /// <summary>
    /// 生产公钥回归（复审 GG-01）。
    ///
    /// v1.0.0 发布包的 .sha256 与 .sha256.sig 是真实产物，用 PublicKeyV1 必须验得过。
    /// 之前仓库里的 tools\keys\guage-release.pub 与内置公钥并不一致，谁才是信任根说不清；
    /// 这里把真实签名做成夹具：换公钥就要同步换夹具，改不动就会被测试拦下。
    /// </summary>
    public static class ReleaseKeyFixtureTests
    {
        //  82 字节，含末尾换行，按原样保存避免行尾差异导致验签失败
        private const string Sha256FileBase64 =
            "NGNkZmQ5YjhlMjg3MDFhNDVhOTFlZTEzYWVlNDVlNTgyZDMzNDY3NmY5MDY1MTlmMjM3YTU4MTRmOWMzMTg0MiAgZ3VhZ2UtMS4wLjAuemlwCg==";

        private const string SignatureBase64 =
            "yKbsYXmjLF0odL+wl5HSv8Ehe4SokphJr/hUO0vuNCcSpdbgy7S+SpUKRWkORW1PKPhoq4Q/lZTYhLRF1vDxAQ==";

        public static void RunAll()
        {
            Run("公钥-v1.0.0 真实签名用 PublicKeyV1 通过", TestRealReleaseSignature);
            Run("公钥-改一字节后拒绝", TestTamperedReleaseSignature);
            Run("公钥-仓库 .pub 与内置公钥一致", TestPubFileMatchesConstant);
        }

        private static string WriteTemp(string name, byte[] content)
        {
            string path = Path.Combine(Path.GetTempPath(), "guage_rel_" + Guid.NewGuid().ToString("N") + "_" + name);
            File.WriteAllBytes(path, content);
            return path;
        }

        private static void TestRealReleaseSignature()
        {
            string shaFile = WriteTemp("sha256", Convert.FromBase64String(Sha256FileBase64));
            string sigFile = WriteTemp("sig", System.Text.Encoding.ASCII.GetBytes(SignatureBase64));
            try
            {
                Assert.IsTrue(
                    Updater.UpdateSignatureVerifier.VerifyWithKeys(shaFile, sigFile, Updater.UpdateSignatureVerifier.PublicKeyV1),
                    "真实发布签名应通过内置公钥");
                Assert.IsTrue(
                    Updater.UpdateSignatureVerifier.VerifySha256File(shaFile, sigFile),
                    "默认入口也应通过");
            }
            finally
            {
                File.Delete(shaFile);
                File.Delete(sigFile);
            }
        }

        private static void TestTamperedReleaseSignature()
        {
            string shaFile = WriteTemp("sha256", Convert.FromBase64String(Sha256FileBase64));
            string sigFile = WriteTemp("sig", System.Text.Encoding.ASCII.GetBytes(SignatureBase64));
            try
            {
                byte[] bytes = File.ReadAllBytes(shaFile);
                bytes[0] = (byte)(bytes[0] == (byte)'0' ? (byte)'1' : (byte)'0');
                File.WriteAllBytes(shaFile, bytes);
                Assert.IsFalse(
                    Updater.UpdateSignatureVerifier.VerifyWithKeys(shaFile, sigFile, Updater.UpdateSignatureVerifier.PublicKeyV1),
                    "校验和文件被改过应拒绝");
            }
            finally
            {
                File.Delete(shaFile);
                File.Delete(sigFile);
            }
        }

        /// <summary>
        /// 仓库里的 tools/keys/guage-release.pub 只是留档，必须和内置公钥一致，
        /// 否则又会出现「两个公钥谁算数」的困惑。
        /// </summary>
        private static void TestPubFileMatchesConstant()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string pubPath = null;
            while (!string.IsNullOrEmpty(dir))
            {
                string candidate = Path.Combine(dir, "tools", "keys", "guage-release.pub");
                if (File.Exists(candidate))
                {
                    pubPath = candidate;
                    break;
                }

                DirectoryInfo parent = Directory.GetParent(dir);
                if (parent == null)
                {
                    break;
                }

                dir = parent.FullName;
            }

            if (pubPath == null)
            {
                //  发布目录里没有仓库结构时跳过，不作为失败
                return;
            }

            string pub = File.ReadAllText(pubPath).Trim();
            Assert.AreEqual(Updater.UpdateSignatureVerifier.PublicKeyV1, pub, "留档公钥应与内置公钥一致");
        }

        private static void Run(string name, Action test) => Program.Run(name, test);
    }
}
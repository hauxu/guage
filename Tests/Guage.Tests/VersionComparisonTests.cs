using Updater;
using System;

namespace Guage.Tests
{
    /// <summary>
    /// 版本比较（复审 GG-02）：远端 tag 带 v、本地是四段程序集版本，
    /// 必须按数字段比较，且远端更低时不能提示更新。
    /// </summary>
    public static class VersionComparisonTests
    {
        public static void RunAll()
        {
            Run("版本-v 前缀与四段版本视为相等", TestTagEqualsAssemblyVersion);
            Run("版本-远端更高才可更新", TestRemoteHigher);
            Run("版本-远端更低不降级", TestRemoteLowerBlocked);
            Run("版本-段数不同按位比较", TestDifferentSegmentCount);
            Run("版本-预发布后缀不参与比较", TestPrereleaseSuffix);
            Run("版本-无法解析时退化为字符串比较", TestUnparseableFallback);
            Run("版本-空值不报错", TestNullSafe);
        }

        private static void TestTagEqualsAssemblyVersion()
        {
            Assert.IsFalse(VersionComparison.IsRemoteNewer("v1.0.0", "1.0.0.0"), "v1.0.0 与 1.0.0.0 是同一个版本");
            Assert.AreEqual(0, VersionComparison.Compare("v1.0.0", "1.0.0.0"));
        }

        private static void TestRemoteHigher()
        {
            Assert.IsTrue(VersionComparison.IsRemoteNewer("v1.0.1", "1.0.0.0"));
            Assert.IsTrue(VersionComparison.IsRemoteNewer("v1.1.0", "1.0.9.9"));
            Assert.IsTrue(VersionComparison.IsRemoteNewer("v2.0.0", "1.99.99.99"));
        }

        private static void TestRemoteLowerBlocked()
        {
            Assert.IsFalse(VersionComparison.IsRemoteNewer("v0.9.9", "1.0.0.0"), "远端更低不应提示更新");
            Assert.AreEqual(-1, VersionComparison.Compare("v0.9.9", "1.0.0.0"));
        }

        private static void TestDifferentSegmentCount()
        {
            Assert.AreEqual(0, VersionComparison.Compare("1.2", "1.2.0.0"));
            Assert.IsTrue(VersionComparison.IsRemoteNewer("1.2.1", "1.2"));
        }

        private static void TestPrereleaseSuffix()
        {
            Assert.AreEqual(0, VersionComparison.Compare("v1.0.0-beta.1", "1.0.0.0"));
            Assert.IsTrue(VersionComparison.IsRemoteNewer("v1.0.1-rc.1", "1.0.0.0"));
        }

        private static void TestUnparseableFallback()
        {
            Assert.AreEqual(1, VersionComparison.Compare("nightly", "1.0.0.0"));
            Assert.AreEqual(0, VersionComparison.Compare("nightly", "NIGHTLY"));
        }

        private static void TestNullSafe()
        {
            Assert.IsFalse(VersionComparison.IsRemoteNewer(null, "1.0.0.0"));
            Assert.IsFalse(VersionComparison.IsRemoteNewer(string.Empty, "1.0.0.0"));
            int[] parts;
            Assert.IsFalse(VersionComparison.TryParse("1.2.3.4.5", out parts));
            Assert.IsFalse(VersionComparison.TryParse("v", out parts));
        }

        private static void Run(string name, Action test) => Program.Run(name, test);
    }
}
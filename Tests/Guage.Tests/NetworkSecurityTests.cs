using Core.Librarys.Security;
using System;
using System.Net;

namespace Guage.Tests
{
    public static class NetworkSecurityTests
    {
        public static void RunAll()
        {
            Run("IP-回环与私网全拒", TestPrivateRejected);
            Run("IP-公网放行", TestPublicAccepted);
            Run("IP-IPv6 特殊段拒绝", TestIpv6Rejected);
            Run("IP-IPv4-mapped 私网拒绝", TestMappedRejected);
            Run("扩展-Origin 格式校验", TestExtensionOriginFormat);
            Run("扩展-固定 ID 后只认该 ID", TestPinnedExtensionOrigin);
        }

        private static void TestPrivateRejected()
        {
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("127.0.0.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("10.0.0.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("192.168.1.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("172.16.0.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("172.31.255.255")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("169.254.1.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("0.0.0.0")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("100.64.0.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("198.18.0.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("192.0.2.1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("198.51.100.7")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("203.0.113.9")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("224.0.0.1")), "组播拒绝");
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("255.255.255.255")));
        }

        private static void TestPublicAccepted()
        {
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("8.8.8.8")));
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("1.1.1.1")));
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("223.255.255.254")));
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("172.32.0.1")), "172.32/16 是公网段");
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("2606:4700:4700::1111")));
        }

        private static void TestIpv6Rejected()
        {
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("::1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("::")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("fe80::1")));
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("fc00::1")), "ULA 拒绝");
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("fd00::1")), "ULA 拒绝");
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("ff02::1")), "组播拒绝");
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("fec0::1")), "站点本地拒绝");
        }

        private static void TestMappedRejected()
        {
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("::ffff:192.168.1.1")), "IPv4-mapped 私网拒绝");
            Assert.IsFalse(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("::ffff:127.0.0.1")));
            Assert.IsTrue(NetworkSecurity.IsPublicIpAddress(IPAddress.Parse("::ffff:8.8.8.8")), "IPv4-mapped 公网放行");
        }

        private static void TestExtensionOriginFormat()
        {
            Assert.IsTrue(WebSocketSecurity.IsExtensionOrigin(
                "chrome-extension://abcdefghijklmnopabcdefghijklmnop"));
            Assert.IsTrue(WebSocketSecurity.IsExtensionOrigin(
                "moz-extension://123e4567-e89b-12d3-a456-426614174000/"));
            Assert.IsFalse(WebSocketSecurity.IsExtensionOrigin("chrome-extension://abc"), "长度不对应拒绝");
            Assert.IsFalse(WebSocketSecurity.IsExtensionOrigin("https://evil.example"), "网页 Origin 拒绝");
            Assert.IsFalse(WebSocketSecurity.IsExtensionOrigin(""), "空值拒绝");
        }

        private static void TestPinnedExtensionOrigin()
        {
            string original = WebSocketSecurity.PinnedExtensionId;
            try
            {
                WebSocketSecurity.PinnedExtensionId = string.Empty;
                Assert.IsTrue(
                    WebSocketSecurity.IsAllowedExtensionOrigin("chrome-extension://abcdefghijklmnopabcdefghijklmnop"),
                    "未固定时保持原有宽松行为");

                WebSocketSecurity.PinnedExtensionId = "abcdefghijklmnopabcdefghijklmnop";
                Assert.IsTrue(
                    WebSocketSecurity.IsAllowedExtensionOrigin("chrome-extension://abcdefghijklmnopabcdefghijklmnop"),
                    "固定 ID 本身应通过");
                Assert.IsTrue(
                    WebSocketSecurity.IsAllowedExtensionOrigin("chrome-extension://abcdefghijklmnopabcdefghijklmnop/"),
                    "带尾斜杠也应通过");
                Assert.IsFalse(
                    WebSocketSecurity.IsAllowedExtensionOrigin("chrome-extension://ponmlkjihgfedcbaponmlkjihgfedcba"),
                    "其他扩展 ID 应拒绝");
                Assert.IsFalse(
                    WebSocketSecurity.IsAllowedExtensionOrigin("https://evil.example"),
                    "非扩展 Origin 仍拒绝");
            }
            finally
            {
                WebSocketSecurity.PinnedExtensionId = original;
            }
        }

        private static void Run(string name, Action test) => Program.Run(name, test);
    }
}

using System;

namespace Updater
{
    /// <summary>
    /// 版本号比较（复审 GG-02）。
    ///
    /// 远端 tag 形如 v1.0.0，本地取的是程序集版本 1.0.0.0，字符串全等永远不成立，
    /// 结果就是"任何时候都提示可更新"，而且远端版本比本地低时也会照装不误。
    /// 这里按数字段比较，并明确拦掉降级。
    /// </summary>
    public static class VersionComparison
    {
        /// <summary>
        /// 远端是否比本地新。相等或更低都返回 false，避免降级安装。
        /// </summary>
        public static bool IsRemoteNewer(string remote, string local)
        {
            return Compare(remote, local) > 0;
        }

        /// <summary>
        /// 远端大于本地返回 1，相等返回 0，小于返回 -1。
        /// 任一侧解析不了时退化为去空白、忽略大小写的字符串比较（不等即视为更新）。
        /// </summary>
        public static int Compare(string remote, string local)
        {
            // 远端拿不到版本号时不提示更新，避免空值被当成"有新版本"。
            if (string.IsNullOrWhiteSpace(remote))
            {
                return -1;
            }

            int[] remoteParts;
            int[] localParts;
            if (TryParse(remote, out remoteParts) && TryParse(local, out localParts))
            {
                for (int i = 0; i < 4; i++)
                {
                    if (remoteParts[i] != localParts[i])
                    {
                        return remoteParts[i] > localParts[i] ? 1 : -1;
                    }
                }

                return 0;
            }

            string r = (remote ?? string.Empty).Trim();
            string l = (local ?? string.Empty).Trim();
            return string.Equals(r, l, StringComparison.OrdinalIgnoreCase) ? 0 : 1;
        }

        /// <summary>
        /// 解析 v1.2.3 / 1.2.3.4 / 1.2.3-beta.1 这类写法，统一成四段数字。
        /// </summary>
        public static bool TryParse(string text, out int[] parts)
        {
            parts = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string s = text.Trim();
            if (s.Length > 1 && (s[0] == 'v' || s[0] == 'V'))
            {
                s = s.Substring(1);
            }

            // 预发布与构建元数据后缀不参与比较：1.2.3-beta.1 => 1.2.3
            int cut = s.IndexOfAny(new[] { '-', '+', ' ' });
            if (cut >= 0)
            {
                s = s.Substring(0, cut);
            }

            string[] segments = s.Split('.');
            if (segments.Length == 0 || segments.Length > 4)
            {
                return false;
            }

            int[] result = new int[4];
            for (int i = 0; i < segments.Length; i++)
            {
                string seg = segments[i];
                if (seg.Length == 0)
                {
                    return false;
                }

                int value;
                if (!int.TryParse(seg, out value) || value < 0)
                {
                    return false;
                }

                result[i] = value;
            }

            parts = result;
            return true;
        }
    }
}
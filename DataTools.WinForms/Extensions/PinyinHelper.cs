using System;
using System.Text;

namespace DataTools.WinForms.Extensions
{
    /// <summary>
    /// 汉字拼音处理工具
    /// </summary>
    public static class PinyinHelper
    {
        /// <summary>
        /// 获取汉字串的简拼 (首字母)
        /// 范例：北京市 -> bjs
        /// </summary>
        public static string GetSimpleSpelling(string chineseText)
        {
            if (string.IsNullOrEmpty(chineseText)) return string.Empty;

            StringBuilder sb = new StringBuilder();
            foreach (char c in chineseText)
            {
                sb.Append(GetFirstPinyin(c));
            }
            return sb.ToString().ToLower();
        }

        /// <summary>
        /// 获取单个汉字的首字母
        /// </summary>
        private static string GetFirstPinyin(char chineseChar)
        {
            byte[] arr = Encoding.GetEncoding("GB2312").GetBytes(chineseChar.ToString());
            if (arr.Length < 2) return chineseChar.ToString();

            int i = (short)(arr[0] << 8 | arr[1]);

            if (i < 0xB0A1) return chineseChar.ToString();
            if (i < 0xB0C5) return "a";
            if (i < 0xB2C1) return "b";
            if (i < 0xB4EE) return "c";
            if (i < 0xB6EA) return "d";
            if (i < 0xB7A2) return "e";
            if (i < 0xB8C1) return "f";
            if (i < 0xB9FE) return "g";
            if (i < 0xBBF7) return "h";
            if (i < 0xBFA6) return "j";
            if (i < 0xC0AC) return "k";
            if (i < 0xC2E8) return "l";
            if (i < 0xC4C3) return "m";
            if (i < 0xC5B6) return "n";
            if (i < 0xC5BE) return "o";
            if (i < 0xC6DA) return "p";
            if (i < 0xC8BB) return "q";
            if (i < 0xC8F6) return "r";
            if (i < 0xCBFA) return "s";
            if (i < 0xCDDA) return "t";
            if (i < 0xCEF4) return "w";
            if (i < 0xD1B9) return "x";
            if (i < 0xD4D1) return "y";
            if (i < 0xD7FA) return "z";

            return chineseChar.ToString();
        }
    }
}

using System.Drawing;

namespace DataTools.WinForms.Style
{
    /// <summary>
    /// 全局字体配置
    /// </summary>
    public static class AppFonts
    {
        // 默认字体家族
        private const string PrimaryFontFamily = "Microsoft YaHei UI";

        // 大标题：14号，加粗
        public static readonly Font Header1 = new Font(PrimaryFontFamily, 14F, FontStyle.Bold);

        // 小标题/子标题：11号，加粗
        public static readonly Font Header2 = new Font(PrimaryFontFamily, 11F, FontStyle.Bold);

        // 正文/普通文本：9号
        public static readonly Font Body = new Font(PrimaryFontFamily, 9F, FontStyle.Regular);

        // 按钮文本：9号，加粗
        public static readonly Font ButtonText = new Font(PrimaryFontFamily, 9F, FontStyle.Bold);

        // 辅助/说明文本：8.5号
        public static readonly Font Caption = new Font(PrimaryFontFamily, 8.5F, FontStyle.Regular);

        // 代码/等宽文本（适用于数据展示）
        public static readonly Font Monospace = new Font("Consolas", 9F, FontStyle.Regular);
    }
}

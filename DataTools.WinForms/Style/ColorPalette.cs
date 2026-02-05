using System.Drawing;

namespace DataTools.WinForms.Style
{
    /// <summary>
    /// 全局配色方案 (深色模式 - 仿 Win11 Dark Mode)
    /// </summary>
    public static class ColorPalette
    {
        // 窗体背景 (深灰，接近 #202020)
        public static readonly Color Background = Color.FromArgb(32, 32, 32);

        // 内容区域背景色
        public static readonly Color ContentBackground = Color.FromArgb(32, 32, 32);

        // 侧边栏/标题栏背景 (稍浅的深灰，用于区分层次)
        public static readonly Color Surface = Color.FromArgb(45, 45, 45);

        // 主色调 (Win11 蓝)
        public static readonly Color Primary = Color.FromArgb(96, 205, 255);

        // 次要色 (稍淡的蓝色，用于悬停等)
        public static readonly Color Secondary = Color.FromArgb(120, 215, 255);

        // 文本主色 (纯白)
        public static readonly Color TextPrimary = Color.FromArgb(255, 255, 255);

        // 文本次要色 (浅灰)
        public static readonly Color TextSecondary = Color.FromArgb(200, 200, 200);

        // 边框/分割线 (深灰)
        public static readonly Color Border = Color.FromArgb(60, 60, 60);

        // 控件背景 (输入框等)
        public static readonly Color ControlBackground = Color.FromArgb(50, 50, 50);

        // 警告/错误色
        public static readonly Color Danger = Color.FromArgb(232, 17, 35);
    }
}
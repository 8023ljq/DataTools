using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTools.WinForms.Style
{
    public class NavigationButton : FlatButton
    {
        public NavigationButton()
        {
            // 导航按钮通常较宽，高度适中
            this.Size = new Size(200, 40);
            
            // 左对齐文本
            this.TextAlign = ContentAlignment.MiddleLeft;
            // 文本左侧留出图标空间 (假设图标宽24px + 间距)
            this.Padding = new Padding(12, 0, 0, 0); 
            
            // 默认背景透明
            this.BackColor = Color.Transparent;
            this.ForeColor = ColorPalette.TextPrimary;

            // 悬停和点击样式
            this.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 0, 0, 0); // 淡淡的黑色遮罩
            this.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 0, 0, 0);
            
            // 去除边框
            this.FlatAppearance.BorderSize = 0;
            
            // 字体稍大
            this.Font = AppFonts.Header2; // 使用 11号 加粗字体
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTools.WinForms.Style
{
    public class FlatButton : Button
    {
        public FlatButton()
        {
            // 设置扁平样式
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            
            // 应用全局配色
            this.BackColor = ColorPalette.Primary;
            this.ForeColor = Color.White; // 在深色背景上使用白色文字
            
            // 设置交互颜色 (悬停时变浅，按下时变深或保持原色)
            this.FlatAppearance.MouseOverBackColor = ColorPalette.Secondary;
            this.FlatAppearance.MouseDownBackColor = ColorPalette.Primary;

            // 应用全局字体
            this.Font = AppFonts.ButtonText;
            
            // 设置鼠标样式为手型
            this.Cursor = Cursors.Hand;

            // 默认大小调整
            this.Size = new Size(100, 35);
        }

        // 可以在此重写 OnPaint 以实现更复杂的绘制逻辑，例如圆角
        // 目前保持基础矩形以确保性能
    }
}

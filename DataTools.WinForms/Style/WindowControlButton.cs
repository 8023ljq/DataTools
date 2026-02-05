using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTools.WinForms.Style
{
    public class WindowControlButton : Button
    {
        public enum ButtonType { Minimize, Maximize, Close }

        public ButtonType Type { get; private set; }
        private Color _hoverColor;
        private Color _normalBackColor = Color.Transparent;

        public WindowControlButton(ButtonType type)
        {
            Type = type;
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(46, 32); // 标准 Windows 标题栏按钮大小
            this.BackColor = _normalBackColor;
            this.ForeColor = ColorPalette.TextPrimary;
            this.Font = new Font("Segoe MDL2 Assets", 10F); // 使用系统图标字体
            this.TabStop = false; // 标题栏按钮通常不参与 Tab 键循环

            switch (type)
            {
                case ButtonType.Minimize:
                    this.Text = "\uE921"; // 
                    _hoverColor = Color.FromArgb(25, 0, 0, 0); // 浅灰悬停
                    break;
                case ButtonType.Maximize:
                    this.Text = "\uE922"; // 
                    _hoverColor = Color.FromArgb(25, 0, 0, 0);
                    break;
                case ButtonType.Close:
                    this.Text = "\uE8BB"; // 
                    _hoverColor = ColorPalette.Danger; // 红色悬停
                    break;
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = _hoverColor;
            if (Type == ButtonType.Close) this.ForeColor = Color.White;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = _normalBackColor;
            this.ForeColor = ColorPalette.TextPrimary;
        }

        // 用于切换最大化/还原图标
        public void SetMaximizeState(bool isMaximized)
        {
            if (Type == ButtonType.Maximize)
            {
                this.Text = isMaximized ? "\uE923" : "\uE922"; //  : 
            }
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTools.WinForms.Style
{
    /// <summary>
    /// 扁平化容器，用于布局和背景装饰
    /// </summary>
    public class FlatPanel : Panel
    {
        public FlatPanel()
        {
            // 默认无边框
            this.BorderStyle = BorderStyle.None;
            // 默认背景透明（由父容器决定）
            this.BackColor = Color.Transparent;
        }

        // 后续可在此扩展边框绘制或圆角逻辑
    }
}

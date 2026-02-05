using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTools.WinForms.Style
{
    public static class StyleHelper
    {
        /// <summary>
        /// 应用现代化的 DataGridView 样式
        /// </summary>
        public static void ApplyGridStyle(DataGridView grid)
        {
            // 基础设置
            grid.BackgroundColor = ColorPalette.ContentBackground; // 背景纯白
            grid.BorderStyle = BorderStyle.None; // 去除外边框
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; // 仅显示横向分割线
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None; // 表头无边框
            
            // 行为设置
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 整行选中
            grid.MultiSelect = false; // 单选
            grid.ReadOnly = true; // 只读
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false; // 隐藏最左侧的行头
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // 列宽自适应

            // 表头样式
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorPalette.Background; // 表头背景淡灰
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorPalette.TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = AppFonts.Header2; // 表头字体加粗
            grid.ColumnHeadersHeight = 45; // 表头稍高
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // 文字左间距

            // 单元格样式
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = ColorPalette.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 242, 250); // 选中时淡蓝背景
            grid.DefaultCellStyle.SelectionForeColor = ColorPalette.Primary; // 选中时文字变深蓝
            grid.DefaultCellStyle.Font = AppFonts.Body;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // 文字左间距
            grid.RowTemplate.Height = 40; // 行高舒适
            
            // 网格线颜色：非常淡的灰色
            grid.GridColor = Color.FromArgb(230, 230, 230);
        }
    }
}

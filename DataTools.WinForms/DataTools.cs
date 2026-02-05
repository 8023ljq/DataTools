using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataTools.WinForms.Context;
using DataTools.WinForms.DBEntity;
using DataTools.WinForms.Extensions;
using DataTools.WinForms.Models;
using DataTools.WinForms.Style;
using Microsoft.EntityFrameworkCore;
using Net8Webapi.NuGet.BaseUtility;

namespace DataTools.WinForms
{
    public partial class DataTools : Form
    {
        public DataTools()
        {
            // 注册编码提供程序以支持 GB2312 (用于拼音生成)
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            InitializeComponent();
            InitializeEvents();
            
            // 窗体加载和调整大小时，应用布局逻辑
            this.Load += (s, e) => ApplyLayout();
            this.Resize += (s, e) => ApplyLayout();
            
            // 右侧上方区域大小改变时，重新居中内容
            rightContainer.Panel1.SizeChanged += (s, e) => CenterContent();
        }

        private void ApplyLayout()
        {
            if (this.WindowState == FormWindowState.Minimized || this.Width < 100 || this.Height < 100) return;

            try
            {
                this.SuspendLayout();

                int leftWidth = (int)(this.Width * 0.2);
                int minSize = bodyContainer.Panel1MinSize + bodyContainer.SplitterWidth;
                int maxSize = this.Width - bodyContainer.Panel2MinSize;
                
                if (leftWidth >= minSize && leftWidth <= maxSize)
                {
                    bodyContainer.SplitterDistance = leftWidth;
                }

                if (bodyContainer.Panel2.Height > 0)
                {
                    int topHeight = (int)(bodyContainer.Panel2.Height * 0.25);
                    int minTop = rightContainer.Panel1MinSize + rightContainer.SplitterWidth;
                    int maxTop = bodyContainer.Panel2.Height - rightContainer.Panel2MinSize;

                    if (topHeight >= minTop && topHeight <= maxTop)
                    {
                        rightContainer.SplitterDistance = topHeight;
                    }
                }
            }
            catch { }
            finally
            {
                this.ResumeLayout();
            }
        }

        private void CenterContent()
        {
            if (rightContainer.Panel1.Width > centerPanel.Width)
            {
                int x = (rightContainer.Panel1.Width - centerPanel.Width) / 2;
                int y = (rightContainer.Panel1.Height - centerPanel.Height) / 2;
                centerPanel.Location = new Point(x, y);
            }
        }

        private void InitializeEvents()
        {
            btnClose.Click += (s, e) => this.Close();
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMax.Click += (s, e) => {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    btnMax.SetMaximizeState(false);
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    btnMax.SetMaximizeState(true);
                }
            };

            titleBar.MouseDown += TitleBar_MouseDown;
            lblTitle.MouseDown += TitleBar_MouseDown;

            // 绑定同步按钮事件
            btnSync.Click += async (s, e) => await SyncAddressDataAsync();
        }

        private async Task SyncAddressDataAsync()
        {
            string input = txtJsonAddr.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("请输入 JSON 地址或文件路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSync.Enabled = false;
            btnSync.Text = "同步中...";
            progressBar.Visible = true;

            try
            {
                string jsonContent = string.Empty;

                // 1. 获取 JSON 内容
                if (input.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    jsonContent = await HttpClientExtensions.GetStringAsync(input);
                }
                else
                {
                    if (File.Exists(input))
                    {
                        jsonContent = await File.ReadAllTextAsync(input);
                    }
                    else
                    {
                        throw new FileNotFoundException("未找到指定的本地文件", input);
                    }
                }

                // 2. 反序列化
                var dtos = JsonSerializer.Deserialize<List<PcasDto>>(jsonContent);
                if (dtos == null || dtos.Count == 0)
                {
                    throw new Exception("JSON 数据为空或格式不正确");
                }

                // 3. 数据处理与入库
                await ProcessAndSaveDataAsync(dtos);

                MessageBox.Show("省市区数据同步成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"同步失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSync.Enabled = true;
                btnSync.Text = "确认同步";
                progressBar.Visible = false;
            }
        }

        private async Task ProcessAndSaveDataAsync(List<PcasDto> dtos)
        {
            // 在后台线程处理数据，避免卡顿
            await Task.Run(async () =>
            {
                var entities = new List<SystemAddress>();
                
                // 递归解析
                foreach (var dto in dtos)
                {
                    ParseNode(dto, null, 1, entities);
                }

                using (var db = new CoreBasicDBContext())
                {
                    // 可选：先清空旧数据
                    // await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE SystemAddress");

                    // 批量插入 (如果数据量很大，建议分批 Insert，这里假设数据量在万级以内一次性提交)
                    await db.SystemAddresses.AddRangeAsync(entities);
                    await db.SaveChangesAsync();
                }
            });
        }

        private void ParseNode(PcasDto dto, SystemAddress? parent, int level, List<SystemAddress> resultList)
        {
            var entity = new SystemAddress
            {
                Id = GuidGeneratorUtility.CreateSequentialGuid(),
                Code = dto.Code,
                Name = dto.Name,
                ShortName = dto.Name, // 默认与 Name 相同
                Level = level,
                Sort = resultList.Count + 1, // 简单排序
                ParentCode = parent == null ? string.Empty : parent.Code, // 顶层 ParentCode 为空字符串
                MergerName = parent == null ? dto.Name : $"{parent.MergerName},{dto.Name}",
                SimpleSpelling = PinyinHelper.GetSimpleSpelling(dto.Name),
                ZipCode = null, // JSON 无此数据
                Lng = null,
                Lat = null,
            };

            resultList.Add(entity);

            if (dto.Children != null && dto.Children.Count > 0)
            {
                foreach (var child in dto.Children)
                {
                    ParseNode(child, entity, level + 1, resultList);
                }
            }
        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MOVE = 0xF010;
        private const int HTCAPTION = 0x0002;

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTION, 0);
            }
        }
    }
}

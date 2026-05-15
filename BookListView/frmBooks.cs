using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BookListView
{
    public partial class frmBooks : Form
    {
        // ── 書籍資料 ──────────────────────────────────────────────
        string[] b_name = { "三國演義", "西遊記", "唐詩三百首", "楚辭", "西廂記", "水滸傳", "紅樓夢", "牡丹亭" };
        string[] author = { "羅貫中", "吳承恩", "孫洙", "劉向", "王實甫", "施耐庵", "曹雪芹", "湯顯祖" };
        string[] kind = { "章回小說", "章回小說", "詩選", "詩歌", "戲曲", "章回小說", "章回小說", "戲曲" };
        string[] dynasty = { "元末明初", "明", "唐", "漢", "元", "元末明初", "清", "明" };
        string[] desc = {
            "以蜀漢為正統，描述三國鼎立的歷史故事。",
            "敘述唐僧師徒四人西天取經的奇幻歷程。",
            "收錄唐代三百首經典詩歌，為重要詩選集。",
            "先秦楚國屈原等人所作的浪漫詩歌總集。",
            "描述張生與崔鶯鶯的愛情故事，膾炙人口。",
            "描繪梁山好漢替天行道的英雄傳奇故事。",
            "以賈家興衰為主線，刻畫封建社會百態。",
            "描寫杜麗娘與柳夢梅跨越生死的愛情故事。"
        };

        // ── 狀態追蹤 ──────────────────────────────────────────────
        private string currentSearch = "";

        public frmBooks()
        {
            InitializeComponent();
            ApplyModernTheme();
        }

        // ═══════════════════════════════════════════════════════════
        //  現代化主題套用
        // ═══════════════════════════════════════════════════════════
        private void ApplyModernTheme()
        {
            // 表單本身
            this.BackColor = Color.FromArgb(245, 240, 230);
            this.ForeColor = Color.FromArgb(60, 40, 20);
            this.Text = "📚 古典圖書管理系統";
            this.MinimumSize = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("微軟正黑體", 10f);
        }

        // ═══════════════════════════════════════════════════════════
        //  Form Load
        // ═══════════════════════════════════════════════════════════
        private void frmBooks_Load(object sender, EventArgs e)
        {
            // ── 檢視方式 ComboBox ──
            cmbView.Items.AddRange(new object[]{
                "🖼  大圖示", "📋  詳細資料", "🔲  小圖示", "📑  清單", "🪟  並排顯示"
            });
            cmbView.SelectedIndex = 0;

            // ── ListView 欄位 ──
            lvwBooks.Columns.Add("書名", 120);
            lvwBooks.Columns.Add("作者", 70);
            lvwBooks.Columns.Add("類別", 80);
            lvwBooks.Columns.Add("朝代", 80);

            // ── 填充資料 ──
            RefreshListView("");

            // ── 搜尋框提示文字 ──
            SetPlaceholder(txtSearch, "🔍  輸入書名或作者搜尋…");

            // ── 狀態列 ──
            UpdateStatus();

            // ── 快捷鍵提示 ──
            toolTip1.SetToolTip(btnReturn, "還書 (Delete)");
            toolTip1.SetToolTip(btnClear, "清空清單 (Ctrl+D)");
            toolTip1.SetToolTip(txtSearch, "搜尋書名或作者 (Ctrl+F)");
            toolTip1.SetToolTip(btnBorrow, "借閱選取的書 (Enter)");
        }

        // ═══════════════════════════════════════════════════════════
        //  填充 ListView（支援過濾）
        // ═══════════════════════════════════════════════════════════
        private void RefreshListView(string keyword)
        {
            lvwBooks.BeginUpdate();
            lvwBooks.Items.Clear();
            keyword = keyword.Trim().ToLower();

            for (int i = 0; i < b_name.Length; i++)
            {
                bool match = string.IsNullOrEmpty(keyword)
                    || b_name[i].Contains(keyword)
                    || author[i].Contains(keyword)
                    || kind[i].Contains(keyword)
                    || dynasty[i].Contains(keyword);

                if (!match) continue;

                ListViewItem lvi = new ListViewItem(b_name[i]);
                lvi.SubItems.Add(author[i]);
                lvi.SubItems.Add(kind[i]);
                lvi.SubItems.Add(dynasty[i]);
                lvi.ImageIndex = i;
                lvi.Tag = i; // 保存原始索引

                // 已借閱的書以不同顏色標示
                if (lstBorrow.Items.Contains(b_name[i]))
                {
                    lvi.ForeColor = Color.FromArgb(180, 120, 60);
                    lvi.Font = new Font(lvwBooks.Font, FontStyle.Italic);
                }

                lvwBooks.Items.Add(lvi);
            }
            lvwBooks.EndUpdate();
        }

        // ═══════════════════════════════════════════════════════════
        //  檢視方式切換
        // ═══════════════════════════════════════════════════════════
        private void cmbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbView.SelectedIndex)
            {
                case 0: lvwBooks.View = View.LargeIcon; break;
                case 1: lvwBooks.View = View.Details; break;
                case 2: lvwBooks.View = View.SmallIcon; break;
                case 3: lvwBooks.View = View.List; break;
                case 4: lvwBooks.View = View.Tile; break;
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  雙擊 / ItemActivate → 借書（不彈視窗，直接加清單）
        // ═══════════════════════════════════════════════════════════
        private void lvwBooks_ItemActivate(object sender, EventArgs e)
        {
            BorrowSelectedBook();
        }

        // ═══════════════════════════════════════════════════════════
        //  借書按鈕
        // ═══════════════════════════════════════════════════════════
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            BorrowSelectedBook();
        }

        private void BorrowSelectedBook()
        {
            if (lvwBooks.SelectedItems.Count == 0)
            {
                ShowStatus("⚠  請先在左側點選一本書。", Color.FromArgb(180, 80, 30));
                return;
            }

            string name = lvwBooks.SelectedItems[0].Text;

            if (lstBorrow.Items.Contains(name))
            {
                ShowStatus($"📖  《{name}》已在借書清單中。", Color.FromArgb(130, 100, 50));
                return;
            }

            lstBorrow.Items.Add(name);
            ShowStatus($"✅  《{name}》借閱成功！", Color.FromArgb(40, 120, 60));
            RefreshListView(currentSearch); // 更新顏色標記
            UpdateStatus();
        }

        // ═══════════════════════════════════════════════════════════
        //  還書按鈕（Delete）
        // ═══════════════════════════════════════════════════════════
        private void btnReturn_Click(object sender, EventArgs e)
        {
            ReturnSelectedBook();
        }

        private void ReturnSelectedBook()
        {
            if (lstBorrow.SelectedIndex < 0)
            {
                ShowStatus("⚠  請先在右側點選要歸還的書。", Color.FromArgb(180, 80, 30));
                return;
            }
            string name = lstBorrow.SelectedItem.ToString();
            lstBorrow.Items.Remove(name);
            ShowStatus($"↩  《{name}》已歸還。", Color.FromArgb(50, 80, 160));
            RefreshListView(currentSearch);
            UpdateStatus();
        }

        // ═══════════════════════════════════════════════════════════
        //  清空借書清單（Ctrl+D）
        // ═══════════════════════════════════════════════════════════
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (lstBorrow.Items.Count == 0)
            {
                ShowStatus("借書清單已是空的。", Color.FromArgb(130, 100, 50));
                return;
            }
            lstBorrow.Items.Clear();
            ShowStatus("🗑  已清空借書清單。", Color.FromArgb(50, 80, 160));
            RefreshListView(currentSearch);
            UpdateStatus();
        }

        // ═══════════════════════════════════════════════════════════
        //  即時搜尋
        // ═══════════════════════════════════════════════════════════
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string kw = (txtSearch.ForeColor == Color.Gray) ? "" : txtSearch.Text;
            currentSearch = kw;
            RefreshListView(kw);
            int cnt = lvwBooks.Items.Count;
            ShowStatus(string.IsNullOrWhiteSpace(kw)
                ? $"共 {b_name.Length} 本藏書。"
                : $"🔍  找到 {cnt} 筆結果。",
                Color.FromArgb(60, 40, 20));
        }

        // ═══════════════════════════════════════════════════════════
        //  選取 ListView 項目時，顯示書籍簡介
        // ═══════════════════════════════════════════════════════════
        private void lvwBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwBooks.SelectedItems.Count == 0) { lblDesc.Text = ""; return; }
            int idx = (int)lvwBooks.SelectedItems[0].Tag;
            lblDesc.Text =
                $"【{b_name[idx]}】{dynasty[idx]}・{author[idx]}\n" +
                $"類別：{kind[idx]}\n\n{desc[idx]}";
        }

        // ═══════════════════════════════════════════════════════════
        //  鍵盤快捷鍵（全域）
        // ═══════════════════════════════════════════════════════════
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.F:
                    txtSearch.Focus();
                    txtSearch.SelectAll();
                    return true;

                case Keys.Control | Keys.D:
                    btnClear_Click(null, null);
                    return true;

                case Keys.Delete:
                    if (lstBorrow.Focused || lstBorrow.SelectedIndex >= 0)
                        ReturnSelectedBook();
                    return true;

                case Keys.Enter:
                    if (lvwBooks.Focused && lvwBooks.SelectedItems.Count > 0)
                    {
                        BorrowSelectedBook();
                        return true;
                    }
                    break;

                case Keys.Escape:
                    if (!string.IsNullOrWhiteSpace(txtSearch.Text) && txtSearch.ForeColor != Color.Gray)
                    {
                        SetPlaceholder(txtSearch, "🔍  輸入書名或作者搜尋…");
                        currentSearch = "";
                        RefreshListView("");
                        UpdateStatus();
                        return true;
                    }
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ═══════════════════════════════════════════════════════════
        //  搜尋框 Placeholder 模擬
        // ═══════════════════════════════════════════════════════════
        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.ForeColor == Color.Gray)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.FromArgb(60, 40, 20);
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                SetPlaceholder(txtSearch, "🔍  輸入書名或作者搜尋…");
        }

        // ═══════════════════════════════════════════════════════════
        //  輔助：狀態列
        // ═══════════════════════════════════════════════════════════
        private void UpdateStatus()
        {
            int total = b_name.Length;
            int borrowed = lstBorrow.Items.Count;
            lblStatus.Text = $"藏書：{total} 本　｜　已借：{borrowed} 本　｜　可借：{total - borrowed} 本";
        }

        private void ShowStatus(string msg, Color color)
        {
            lblMsg.Text = msg;
            lblMsg.ForeColor = color;
        }
    }
}
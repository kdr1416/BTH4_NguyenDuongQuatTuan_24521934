namespace Bai04
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ToolScriptMenuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolScriptMenuDinhDang = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolScriptMenuFont = new System.Windows.Forms.ToolStripMenuItem();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.imgNew = new System.Windows.Forms.ToolStripButton();
            this.imgSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripComboBoxFont = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripComboBoxSize = new System.Windows.Forms.ToolStripComboBox();
            this.imgBold = new System.Windows.Forms.ToolStripButton();
            this.imgItalics = new System.Windows.Forms.ToolStripButton();
            this.imgUnderlined = new System.Windows.Forms.ToolStripButton();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolScriptMenuHeThong,
            this.ToolScriptMenuDinhDang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ToolScriptMenuHeThong
            // 
            this.ToolScriptMenuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNew,
            this.mnuOpen,
            this.mnuSave,
            this.mnuExit});
            this.ToolScriptMenuHeThong.Name = "ToolScriptMenuHeThong";
            this.ToolScriptMenuHeThong.Size = new System.Drawing.Size(88, 24);
            this.ToolScriptMenuHeThong.Text = "Hệ Thống";
            // 
            // mnuNew
            // 
            this.mnuNew.Name = "mnuNew";
            this.mnuNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuNew.Size = new System.Drawing.Size(175, 26);
            this.mnuNew.Text = "New";
            this.mnuNew.Click += new System.EventHandler(this.mnuNew_Click);
            // 
            // mnuOpen
            // 
            this.mnuOpen.Name = "mnuOpen";
            this.mnuOpen.Size = new System.Drawing.Size(175, 26);
            this.mnuOpen.Text = "Open";
            this.mnuOpen.Click += new System.EventHandler(this.mnuOpen_Click);
            // 
            // mnuSave
            // 
            this.mnuSave.Name = "mnuSave";
            this.mnuSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuSave.Size = new System.Drawing.Size(175, 26);
            this.mnuSave.Text = "Save";
            this.mnuSave.Click += new System.EventHandler(this.mnuSave_Click);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(175, 26);
            this.mnuExit.Text = "Exit";
            // 
            // ToolScriptMenuDinhDang
            // 
            this.ToolScriptMenuDinhDang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolScriptMenuFont});
            this.ToolScriptMenuDinhDang.Name = "ToolScriptMenuDinhDang";
            this.ToolScriptMenuDinhDang.Size = new System.Drawing.Size(92, 24);
            this.ToolScriptMenuDinhDang.Text = "Định dạng";
            // 
            // ToolScriptMenuFont
            // 
            this.ToolScriptMenuFont.Name = "ToolScriptMenuFont";
            this.ToolScriptMenuFont.Size = new System.Drawing.Size(121, 26);
            this.ToolScriptMenuFont.Text = "Font";
            this.ToolScriptMenuFont.Click += new System.EventHandler(this.ToolScriptMenuFont_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox1.Location = new System.Drawing.Point(12, 56);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(776, 394);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.imgNew,
            this.imgSave,
            this.toolStripComboBoxFont,
            this.toolStripComboBoxSize,
            this.imgBold,
            this.imgItalics,
            this.imgUnderlined});
            this.toolStrip1.Location = new System.Drawing.Point(0, 30);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 31);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // imgNew
            // 
            this.imgNew.AccessibleDescription = "";
            this.imgNew.AccessibleName = "";
            this.imgNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imgNew.Image = global::Bai04.Properties.Resources.Newfile_page_document_empty_6315;
            this.imgNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.imgNew.Name = "imgNew";
            this.imgNew.Size = new System.Drawing.Size(29, 28);
            this.imgNew.Tag = "";
            this.imgNew.Text = "New";
            this.imgNew.Click += new System.EventHandler(this.imgNew_Click);
            // 
            // imgSave
            // 
            this.imgSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imgSave.Image = global::Bai04.Properties.Resources.savetheapplication_guardar_2958;
            this.imgSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.imgSave.Name = "imgSave";
            this.imgSave.Size = new System.Drawing.Size(29, 25);
            this.imgSave.Text = "toolStripButton2";
            this.imgSave.Click += new System.EventHandler(this.imgSave_Click);
            // 
            // toolStripComboBoxFont
            // 
            this.toolStripComboBoxFont.Name = "toolStripComboBoxFont";
            this.toolStripComboBoxFont.Size = new System.Drawing.Size(200, 28);
            this.toolStripComboBoxFont.SelectedIndexChanged += new System.EventHandler(this.toolStripComboBoxFont_SelectedIndexChanged);
            // 
            // toolStripComboBoxSize
            // 
            this.toolStripComboBoxSize.Name = "toolStripComboBoxSize";
            this.toolStripComboBoxSize.Size = new System.Drawing.Size(80, 28);
            this.toolStripComboBoxSize.SelectedIndexChanged += new System.EventHandler(this.toolStripComboBoxSize_SelectedIndexChanged);
            // 
            // imgBold
            // 
            this.imgBold.BackColor = System.Drawing.SystemColors.Control;
            this.imgBold.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imgBold.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.imgBold.Image = global::Bai04.Properties.Resources.bold_text_option_icon_icons_com_73656;
            this.imgBold.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.imgBold.Name = "imgBold";
            this.imgBold.Size = new System.Drawing.Size(29, 25);
            this.imgBold.Text = "toolStripButton1";
            this.imgBold.Click += new System.EventHandler(this.imgBold_Click);
            // 
            // imgItalics
            // 
            this.imgItalics.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imgItalics.Image = global::Bai04.Properties.Resources.italic_icon_icons_com_70938;
            this.imgItalics.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.imgItalics.Name = "imgItalics";
            this.imgItalics.Size = new System.Drawing.Size(29, 25);
            this.imgItalics.Text = "toolStripButton2";
            this.imgItalics.Click += new System.EventHandler(this.imgItalics_Click);
            // 
            // imgUnderlined
            // 
            this.imgUnderlined.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imgUnderlined.Image = global::Bai04.Properties.Resources.underlined_button_icon_icons_com_53850;
            this.imgUnderlined.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.imgUnderlined.Name = "imgUnderlined";
            this.imgUnderlined.Size = new System.Drawing.Size(29, 25);
            this.imgUnderlined.Text = "toolStripButton3";
            this.imgUnderlined.Click += new System.EventHandler(this.imgUnderlined_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Soạn Thảo Văn Bản";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolScriptMenuHeThong;
        private System.Windows.Forms.ToolStripMenuItem ToolScriptMenuDinhDang;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuNew;
        private System.Windows.Forms.ToolStripMenuItem mnuOpen;
        private System.Windows.Forms.ToolStripMenuItem mnuSave;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem ToolScriptMenuFont;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ToolStripButton imgNew;
        private System.Windows.Forms.ToolStripButton imgSave;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBoxFont;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBoxSize;
        private System.Windows.Forms.ToolStripButton imgBold;
        private System.Windows.Forms.ToolStripButton imgItalics;
        private System.Windows.Forms.ToolStripButton imgUnderlined;
    }
}


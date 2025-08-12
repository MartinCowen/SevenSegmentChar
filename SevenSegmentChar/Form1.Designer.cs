namespace SevenSegmentChar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cmbList = new ComboBox();
            btnSet = new Button();
            btnAdd = new Button();
            btnRemove = new Button();
            txtAdd = new TextBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            exportToolStripMenuItem = new ToolStripMenuItem();
            chkExportSegGMSB = new CheckBox();
            display = new _7segment();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbList
            // 
            cmbList.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbList.FormattingEnabled = true;
            cmbList.Location = new Point(224, 75);
            cmbList.Name = "cmbList";
            cmbList.Size = new Size(106, 23);
            cmbList.TabIndex = 1;
            cmbList.SelectedIndexChanged += cmbList_SelectedIndexChanged;
            // 
            // btnSet
            // 
            btnSet.Location = new Point(348, 75);
            btnSet.Name = "btnSet";
            btnSet.Size = new Size(154, 23);
            btnSet.TabIndex = 2;
            btnSet.Text = "Set";
            btnSet.UseVisualStyleBackColor = true;
            btnSet.Click += btnSet_Click;
            // 
            // btnAdd
            // 
            btnAdd.Enabled = false;
            btnAdd.Location = new Point(348, 167);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(154, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add To List";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(348, 133);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(154, 23);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove From List";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // txtAdd
            // 
            txtAdd.Location = new Point(224, 167);
            txtAdd.Name = "txtAdd";
            txtAdd.Size = new Size(106, 23);
            txtAdd.TabIndex = 5;
            txtAdd.TextChanged += txtAdd_TextChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(547, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, openToolStripMenuItem, exportToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(120, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(120, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // exportToolStripMenuItem
            // 
            exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            exportToolStripMenuItem.Size = new Size(120, 22);
            exportToolStripMenuItem.Text = "Export .h";
            exportToolStripMenuItem.Click += exportToolStripMenuItem_Click;
            // 
            // chkExportSegGMSB
            // 
            chkExportSegGMSB.AutoSize = true;
            chkExportSegGMSB.Checked = true;
            chkExportSegGMSB.CheckState = CheckState.Checked;
            chkExportSegGMSB.Location = new Point(224, 315);
            chkExportSegGMSB.Name = "chkExportSegGMSB";
            chkExportSegGMSB.Size = new Size(161, 19);
            chkExportSegGMSB.TabIndex = 7;
            chkExportSegGMSB.Text = "Export Segment G as MSB";
            chkExportSegGMSB.UseVisualStyleBackColor = true;
            // 
            // _7segment1
            // 
            display.BackColor = Color.Transparent;
            display.Location = new Point(27, 47);
            display.Name = "_7segment1";
            display.Size = new Size(160, 290);
            display.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 347);
            Controls.Add(display);
            Controls.Add(chkExportSegGMSB);
            Controls.Add(txtAdd);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(btnSet);
            Controls.Add(cmbList);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Seven Segment Character Designer";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbList;
        private Button btnSet;
        private Button btnAdd;
        private Button btnRemove;
        private TextBox txtAdd;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem exportToolStripMenuItem;
        private CheckBox chkExportSegGMSB;
        private _7segment display;
    }
}

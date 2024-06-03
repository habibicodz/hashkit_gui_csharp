namespace HashKit
{
    partial class HashKitForm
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
            ChooseFilesButton = new Button();
            CalculateHashButton = new Button();
            AlgoComboBox = new ComboBox();
            ClearButton = new Button();
            FilesListView = new ListView();
            FileNamesColumn = new ColumnHeader();
            FileSizeColumn = new ColumnHeader();
            HashColumn = new ColumnHeader();
            HashAlgorithm = new ColumnHeader();
            TimeElapsed = new ColumnHeader();
            progressBar1 = new ProgressBar();
            menuStrip1 = new MenuStrip();
            fToolStripMenuItem = new ToolStripMenuItem();
            startANewWindowToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // ChooseFilesButton
            // 
            ChooseFilesButton.Location = new Point(12, 27);
            ChooseFilesButton.Name = "ChooseFilesButton";
            ChooseFilesButton.Size = new Size(128, 27);
            ChooseFilesButton.TabIndex = 0;
            ChooseFilesButton.Text = "Choose Files";
            ChooseFilesButton.UseVisualStyleBackColor = true;
            ChooseFilesButton.Click += ChooseFilesButton_Click;
            // 
            // CalculateHashButton
            // 
            CalculateHashButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CalculateHashButton.Location = new Point(559, 27);
            CalculateHashButton.Name = "CalculateHashButton";
            CalculateHashButton.Size = new Size(107, 27);
            CalculateHashButton.TabIndex = 2;
            CalculateHashButton.Text = "Calculate Hash";
            CalculateHashButton.UseVisualStyleBackColor = true;
            CalculateHashButton.Click += CalculateHashButton_Click;
            // 
            // AlgoComboBox
            // 
            AlgoComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AlgoComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AlgoComboBox.FlatStyle = FlatStyle.System;
            AlgoComboBox.FormattingEnabled = true;
            AlgoComboBox.Items.AddRange(new object[] { "CRC32", "MD5", "SHA1", "SHA256" });
            AlgoComboBox.Location = new Point(672, 27);
            AlgoComboBox.Name = "AlgoComboBox";
            AlgoComboBox.Size = new Size(142, 23);
            AlgoComboBox.Sorted = true;
            AlgoComboBox.TabIndex = 3;
            AlgoComboBox.SelectedIndexChanged += AlgoComboBox_SelectedIndexChanged;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ClearButton.Location = new Point(12, 352);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(92, 31);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // FilesListView
            // 
            FilesListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FilesListView.Columns.AddRange(new ColumnHeader[] { FileNamesColumn, FileSizeColumn, HashColumn, HashAlgorithm, TimeElapsed });
            FilesListView.Location = new Point(12, 60);
            FilesListView.Name = "FilesListView";
            FilesListView.Size = new Size(802, 257);
            FilesListView.TabIndex = 5;
            FilesListView.UseCompatibleStateImageBehavior = false;
            FilesListView.View = View.Details;
            FilesListView.SelectedIndexChanged += FilesListView_SelectedIndexChanged;
            // 
            // FileNamesColumn
            // 
            FileNamesColumn.Text = "File Name";
            FileNamesColumn.Width = 200;
            // 
            // FileSizeColumn
            // 
            FileSizeColumn.Text = "File Size";
            FileSizeColumn.Width = 100;
            // 
            // HashColumn
            // 
            HashColumn.Text = "Hash";
            HashColumn.Width = 200;
            // 
            // HashAlgorithm
            // 
            HashAlgorithm.Text = "Algorithm";
            HashAlgorithm.Width = 100;
            // 
            // TimeElapsed
            // 
            TimeElapsed.Text = "Time Elapsed (ms)";
            TimeElapsed.Width = 120;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(12, 323);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(802, 23);
            progressBar1.TabIndex = 7;
            progressBar1.Click += progressBar1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Window;
            menuStrip1.GripStyle = ToolStripGripStyle.Visible;
            menuStrip1.Items.AddRange(new ToolStripItem[] { fToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(826, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "Menu";
            // 
            // fToolStripMenuItem
            // 
            fToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { startANewWindowToolStripMenuItem, aboutToolStripMenuItem });
            fToolStripMenuItem.Name = "fToolStripMenuItem";
            fToolStripMenuItem.Size = new Size(37, 20);
            fToolStripMenuItem.Text = "File";
            // 
            // startANewWindowToolStripMenuItem
            // 
            startANewWindowToolStripMenuItem.Name = "startANewWindowToolStripMenuItem";
            startANewWindowToolStripMenuItem.Size = new Size(177, 22);
            startANewWindowToolStripMenuItem.Text = "Start a new window";
            startANewWindowToolStripMenuItem.Click += startANewWindowToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(177, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // HashKitForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 395);
            Controls.Add(menuStrip1);
            Controls.Add(progressBar1);
            Controls.Add(FilesListView);
            Controls.Add(ClearButton);
            Controls.Add(AlgoComboBox);
            Controls.Add(CalculateHashButton);
            Controls.Add(ChooseFilesButton);
            MainMenuStrip = menuStrip1;
            Name = "HashKitForm";
            Text = "HashKit";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ChooseFilesButton;
        private Button CalculateHashButton;
        private ComboBox AlgoComboBox;
        private Button ClearButton;
        private ListView FilesListView;
        private ColumnHeader HashColumn;
        private ColumnHeader FileNamesColumn;
        private ColumnHeader FileSizeColumn;
        private ColumnHeader HashAlgorithm;
        private ColumnHeader TimeElapsed;
        private ProgressBar progressBar1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fToolStripMenuItem;
        private ToolStripMenuItem startANewWindowToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
    }
}

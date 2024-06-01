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
            AoutButton = new Button();
            SuspendLayout();
            // 
            // ChooseFilesButton
            // 
            ChooseFilesButton.Location = new Point(12, 12);
            ChooseFilesButton.Name = "ChooseFilesButton";
            ChooseFilesButton.Size = new Size(97, 27);
            ChooseFilesButton.TabIndex = 0;
            ChooseFilesButton.Text = "Choose Files";
            ChooseFilesButton.UseVisualStyleBackColor = true;
            ChooseFilesButton.Click += ChooseFilesButton_Click;
            // 
            // CalculateHashButton
            // 
            CalculateHashButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CalculateHashButton.Location = new Point(484, 12);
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
            AlgoComboBox.Location = new Point(597, 12);
            AlgoComboBox.Name = "AlgoComboBox";
            AlgoComboBox.Size = new Size(142, 23);
            AlgoComboBox.Sorted = true;
            AlgoComboBox.TabIndex = 3;
            AlgoComboBox.SelectedIndexChanged += AlgoComboBox_SelectedIndexChanged;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ClearButton.Location = new Point(12, 440);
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
            FilesListView.Location = new Point(12, 45);
            FilesListView.Name = "FilesListView";
            FilesListView.Size = new Size(727, 389);
            FilesListView.TabIndex = 5;
            FilesListView.UseCompatibleStateImageBehavior = false;
            FilesListView.View = View.Details;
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
            // AoutButton
            // 
            AoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AoutButton.Location = new Point(647, 440);
            AoutButton.Name = "AoutButton";
            AoutButton.Size = new Size(92, 31);
            AoutButton.TabIndex = 6;
            AoutButton.Text = "About";
            AoutButton.UseVisualStyleBackColor = true;
            AoutButton.Click += AoutButton_Click;
            // 
            // HashKitForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 483);
            Controls.Add(AoutButton);
            Controls.Add(FilesListView);
            Controls.Add(ClearButton);
            Controls.Add(AlgoComboBox);
            Controls.Add(CalculateHashButton);
            Controls.Add(ChooseFilesButton);
            Name = "HashKitForm";
            Text = "HashKit";
            ResumeLayout(false);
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
        private Button AoutButton;
        private ColumnHeader HashAlgorithm;
        private ColumnHeader TimeElapsed;
    }
}

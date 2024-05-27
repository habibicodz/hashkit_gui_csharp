namespace HashKit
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
            ChooseFilesButton = new Button();
            CalculateHashButton = new Button();
            AlgoComoBox = new ComboBox();
            ClearButton = new Button();
            FileListView = new ListView();
            FileNamesColumn = new ColumnHeader();
            FileSizeColumn = new ColumnHeader();
            HashColumn = new ColumnHeader();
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
            CalculateHashButton.Location = new Point(115, 12);
            CalculateHashButton.Name = "CalculateHashButton";
            CalculateHashButton.Size = new Size(107, 27);
            CalculateHashButton.TabIndex = 2;
            CalculateHashButton.Text = "Calculate Hash";
            CalculateHashButton.UseVisualStyleBackColor = true;
            // 
            // AlgoComoBox
            // 
            AlgoComoBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AlgoComoBox.FlatStyle = FlatStyle.System;
            AlgoComoBox.FormattingEnabled = true;
            AlgoComoBox.Items.AddRange(new object[] { "CRC32", "MD5", "SHA1", "SHA256" });
            AlgoComoBox.Location = new Point(560, 12);
            AlgoComoBox.Name = "AlgoComoBox";
            AlgoComoBox.Size = new Size(142, 23);
            AlgoComoBox.Sorted = true;
            AlgoComoBox.TabIndex = 3;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(610, 311);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(92, 31);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // FileListView
            // 
            FileListView.Columns.AddRange(new ColumnHeader[] { FileNamesColumn, FileSizeColumn, HashColumn });
            FileListView.Location = new Point(12, 45);
            FileListView.Name = "FileListView";
            FileListView.Size = new Size(690, 260);
            FileListView.TabIndex = 5;
            FileListView.UseCompatibleStateImageBehavior = false;
            FileListView.View = View.Details;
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 354);
            Controls.Add(FileListView);
            Controls.Add(ClearButton);
            Controls.Add(AlgoComoBox);
            Controls.Add(CalculateHashButton);
            Controls.Add(ChooseFilesButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button ChooseFilesButton;
        private Button CalculateHashButton;
        private ComboBox AlgoComoBox;
        private Button ClearButton;
        private ListView FileListView;
        private ColumnHeader HashColumn;
        private ColumnHeader FileNamesColumn;
        private ColumnHeader FileSizeColumn;
    }
}

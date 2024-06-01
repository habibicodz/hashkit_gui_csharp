using HashKit.utils;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Xml.Linq;

namespace HashKit
{
    public partial class HashKitForm : Form
    {
        public HashKitForm()
        {
            InitializeComponent();
            FilesListView.View = View.Details;
        }

        private void ChooseFilesButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = true
            };
            openFileDialog.ShowDialog();
            foreach (var filePath in openFileDialog.FileNames)
            {
                if (FilesListView.Items.ContainsKey(filePath))
                {
                    return;
                }

                //FileInfo
                FileInfo fileInfo = new(filePath);

                //FileSize in bytes
                long fileLength = fileInfo.Length;

                ListViewItem listViewItem = new(filePath)
                {
                    Name = filePath
                };
                listViewItem.SubItems.Add(fileLength.ToString());
                FilesListView.Items.Add(listViewItem);
            }
        }

        private void FilesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            //Clear current items
            FilesListView.Items.Clear();
        }

        private void CalculateHashButton_Click(object sender, EventArgs e)
        {
            if (FilesListView.Items.Count == 0)
            {
                MessageBox.Show("Please select some files by Cliking (Choose Files) on Top-Left corner");
                return;
            }

            if (AlgoComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please Select a hashing algorithm from drop down list on  Top-Right corner", "No Algo selected", MessageBoxButtons.OK);
                return;
            }

            //Start calculating Hash
            foreach (ListViewItem item in FilesListView.Items)
            {
                if (item.SubItems.ContainsKey("hash_item"))
                {
                    continue;
                }

                long start = DateTime.Now.Microsecond;
                string hash;
                switch (AlgoComboBox.SelectedItem?.ToString()?.ToLower())
                {
                    case "md5":
                        hash = HashUtil.CalculateMD5(item.Name);
                        break;
                    case "sha1":
                        hash = HashUtil.CalculateSHA1(item.Name);
                        break;
                    case "sha256":
                        hash = HashUtil.CalculateSHA256(item.Name);
                        break;
                    case "sha512":
                        hash = HashUtil.CalculateSHA512(item.Name);
                        break;

                    default:
                        MessageBox.Show("Algorithm not supported", "Warning", MessageBoxButtons.OK);
                        return;
                }

                long timeTaken = DateTime.Now.Microsecond - start;

                ListViewItem.ListViewSubItem hashItem = new(item, hash)
                {
                    Name = "hash_item"
                };
                item.SubItems.Add(hashItem);
                item.SubItems.Add(AlgoComboBox.SelectedItem as String);
                item.SubItems.Add($"{timeTaken} ms");
            }
        }

        private void AlgoComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void AoutButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This software is created by habibicodz", "About", MessageBoxButtons.OK);
        }
    }
}

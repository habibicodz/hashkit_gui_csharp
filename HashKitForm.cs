using HashKit.utils;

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

            LinkedList<Thread> tasks = new();

            //Start calculating Hash
            foreach (ListViewItem item in FilesListView.Items)
            {
                if (item.SubItems.ContainsKey("hash_item"))
                {
                    continue;
                }

                Thread thread = new Thread(() =>
                {
                    long start = DateTime.Now.Microsecond;
                    string? algorithm = AlgoComboBox.SelectedItem?.ToString()?.ToLower();
                    string hash;
                    switch (algorithm)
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
                    item.SubItems.Add(algorithm!);
                    item.SubItems.Add($"{timeTaken} ms");
                });

                thread.Start();
            }
        }

        private void AlgoComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void AoutButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This software is created by habibicodz", "About", MessageBoxButtons.OK);
        }

        private void FilesListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void aoutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This software is created by habibicodz", "About", MessageBoxButtons.OK);
        }

        private void startANewWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new HashKitForm().Show();
        }
    }
}

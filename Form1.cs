using System.Xml.Linq;

namespace HashKit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FileListView.View = View.Details;
        }

        private void ChooseFilesButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = true
            };
            openFileDialog.ShowDialog();
            foreach (var file in openFileDialog.FileNames)
            {
                FileListView.Items.Add(new ListViewItem(file));
            }
        }

        private void FilesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            FileListView.Items.Clear();
        }
    }
}

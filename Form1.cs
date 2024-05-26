using System.Xml.Linq;

namespace HashKit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ChooseFilesButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.ShowDialog();
        }

        private void FilesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

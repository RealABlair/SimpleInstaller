using System;
using System.Linq;
using System.Text;
using ABSoftware.UI;
using System.Windows.Forms;
using System.IO;
using ABSoftware;

namespace SimpleInstaller
{
    public partial class MainForm : DraggableForm
    {
        public const string SETUP_RAW = "setup_raw.exe";

        public MainForm()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void GenerateInstaller(byte[] data, string[] files)
        {
            installerBuilder.Clear();
            installerBuilder.Append(data);
            installerBuilder.Append(new byte[] { 0x00, 0x00, 0x44, 0x41, 0x54, 0x41, 0x00, 0x00 });
            installerBuilder.Append(BitConverter.GetBytes(files.Length));

            for (int i = 0; i < files.Length; i++)
            {
                byte[] fileName = Encoding.UTF8.GetBytes(folders[i] + Path.GetFileName(files[i]));
                byte[] fileData = File.ReadAllBytes(files[i]);
                installerBuilder.Append(BitConverter.GetBytes(fileName.Length));
                installerBuilder.Append(fileName);
                installerBuilder.Append(BitConverter.GetBytes(fileData.Length));
                installerBuilder.Append(fileData);
            }

            File.WriteAllBytes(SetupName.Text, installerBuilder.ToArray());
            MessageBox.Show("Setup file has been created!", "Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        ByteBuilder installerBuilder = new ByteBuilder();
        string[] paths = new string[0];
        string[] folders = new string[0];

        private void BrowseButton_Click(object sender, EventArgs e)
        {
            FilePaths.Items.Clear();
            paths = new string[0];
            folders = new string[0];
            CurrentPathFolder.Text = "";

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.CurrentDirectory;
            ofd.Multiselect = true;
            ofd.Title = "Select files to compile";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                paths = ofd.FileNames;
                folders = new string[paths.Length];
                for (int i = 0; i < paths.Length; i++)
                    FilePaths.Items.Add(paths[i]);
            }
        }

        private void CompileButton_Click(object sender, EventArgs e)
        {
            if (!File.Exists(SETUP_RAW))
            {
                MessageBox.Show("Raw setup file doesn't exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            for (int i = 0; i < folders.Length; i++)
            {
                if (folders[i] == null)
                    folders[i] = "";
                if (folders[i].Length > 0 && !folders[i].Contains(@"\"))
                    folders[i] += '\\';
            }

            GenerateInstaller(File.ReadAllBytes(SETUP_RAW), paths);
        }

        private void FilePaths_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FilePaths.SelectedIndex >= 0)
                CurrentPathFolder.Text = folders[FilePaths.SelectedIndex];
            else
                CurrentPathFolder.Text = "";
        }

        private void CurrentPathFolder_TextChanged(object sender, EventArgs e)
        {
            if (FilePaths.SelectedIndex >= 0)
                folders[FilePaths.SelectedIndex] = CurrentPathFolder.Text;
            else
                CurrentPathFolder.Text = "";

            if (FilePaths.SelectedIndices.Count > 1)
            {
                for (int i = 0; i < FilePaths.SelectedIndices.Count; i++)
                {
                    folders[FilePaths.SelectedIndices[i]] = CurrentPathFolder.Text;
                }
            }
        }
    }
}

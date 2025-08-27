using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Path = System.IO.Path;

namespace UpdateAuto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var client = new WebClient();
            try
            {
                //Delete all file and subfolder in current folder
                System.IO.DirectoryInfo di = new DirectoryInfo(@".\");

                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dirCur in di.GetDirectories())
                {
                    dirCur.Delete(true);

                }
                //Get download link
                string download_link = Environment.GetCommandLineArgs()[1];

                //Dowload file
                client.DownloadFile(download_link, @"GDevice.zip");

                //Extract file zip
                string zipPath = @".\GDevice.zip";
                string extractPath = @".\";
                ZipFile.ExtractToDirectory(zipPath, extractPath);

                //Delete Project.zip
                File.Delete(@".\GDevice.zip");

                //Get file name affter extract
                string filename = "";
                foreach (DirectoryInfo dirCur in di.GetDirectories())
                {
                    filename = dirCur.Name;

                }

                //Move all file to current folder
                string sourceDir = filename;
                string targetDir = @".\";
                foreach (var file in Directory.GetFiles(sourceDir))
                    File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)));

                foreach (var directory in Directory.GetDirectories(sourceDir))
                    Copy(directory, Path.Combine(targetDir, Path.GetFileName(directory)));

                //Delete folder was extracted already
                var dir = new DirectoryInfo(filename);
                dir.Attributes = dir.Attributes & ~FileAttributes.ReadOnly;
                dir.Delete(true);

                //Kill current proces
                MessageBox.Show("Cập nhật thành công !!!");
                Process.Start(@".\GDevice.exe");
                foreach (var processcurent in Process.GetProcessesByName("UpdateAuto"))
                {
                    processcurent.Kill();
                }
                this.Close();
            }
            catch (IOException ioe)
            {
                MessageBox.Show(ioe.Message);
                this.Close();
            }
        }
        void Copy(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            foreach (var file in Directory.GetFiles(sourceDir))
                File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)));

            foreach (var directory in Directory.GetDirectories(sourceDir))
                Copy(directory, Path.Combine(targetDir, Path.GetFileName(directory)));
        }
    }
}

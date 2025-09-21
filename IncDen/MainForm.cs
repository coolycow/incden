using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using System.Runtime.InteropServices;

namespace IncDen
{
    public partial class MainForm : Form
    {

        TerraScan terraScan = new TerraScan();

        [DllImport("kernel32.dll",
                    EntryPoint = "GetStdHandle",
                    SetLastError = true,
                    CharSet = CharSet.Auto,
                    CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr GetStdHandle(int nStdHandle);
        [DllImport("kernel32.dll",
            EntryPoint = "AllocConsole",
            SetLastError = true,
            CharSet = CharSet.Auto,
            CallingConvention = CallingConvention.StdCall)]
        private static extern int AllocConsole();
        private const int STD_OUTPUT_HANDLE = -11;
        private const int MY_CODE_PAGE = 437;

        public MainForm()
        {
            InitializeComponent();

            AllocConsole();
            Console.WriteLine("WELCOME TO INCDEN");

            openFileDialog1.Multiselect = true;
            openFileDialog1.RestoreDirectory = true;
            openFileDialog1.Filter = "TerraScan 16 (*.bin) | *.bin";
            openFileDialog1.RestoreDirectory = false;
        }

        private void addFilesButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in openFileDialog1.FileNames)
                {
                    filesListBox.Items.Add(file);
                    Console.WriteLine(DateTime.Now + " Add file to list: " + file);
                }
            }

            progressBar1.Value = 0;
            progressBar1.Maximum = filesListBox.Items.Count;
            ProgressLabel.Text = "0 / " + filesListBox.Items.Count.ToString();
        }

        // При выделении файла в списке считываем его Header и показываем в selectedScanHdr
        private void filesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (filesListBox.SelectedIndex < 0) return;
            
            string file_name = filesListBox.SelectedItem.ToString();

            terraScan = new TerraScan();

            if ( terraScan.readScanHdr(file_name) > 0 ) {
                selectedScanHdr.Items.Clear();

                selectedScanHdr.Items.Add("HdrSize:" + terraScan.scanHdr.HdrSize.ToString());
                selectedScanHdr.Items.Add("HdrVersion:" + terraScan.scanHdr.HdrVersion.ToString());
                selectedScanHdr.Items.Add("RecogVal:" + terraScan.scanHdr.RecogVal.ToString());
                selectedScanHdr.Items.Add("RecogStr:" + new string(terraScan.scanHdr.RecogStr));
                selectedScanHdr.Items.Add("PntCnt:" + terraScan.scanHdr.PntCnt.ToString());
                selectedScanHdr.Items.Add("Units:" + terraScan.scanHdr.Units.ToString());
                selectedScanHdr.Items.Add("OrgX:" + terraScan.scanHdr.OrgX.ToString());
                selectedScanHdr.Items.Add("OrgY:" + terraScan.scanHdr.OrgY.ToString());
                selectedScanHdr.Items.Add("OrgZ:" + terraScan.scanHdr.OrgZ.ToString());
                selectedScanHdr.Items.Add("Time:" + terraScan.scanHdr.Time.ToString());
                selectedScanHdr.Items.Add("Color:" + terraScan.scanHdr.Color.ToString());
            }
            else
            {
                selectedScanHdr.Items.Clear();
                selectedScanHdr.Items.Add("ERROR");
            }

            terraScan.Clear();
            terraScan = new TerraScan();
        }

        private void clearTerraScan()
        {
            terraScan.Clear();
            selectedScanHdr.Items.Clear();
        }

        private void increaseButton_Click(object sender, EventArgs e)
        {
            clearTerraScan();
            
            double maxDistance = Convert.ToDouble(maxDistanceUpDown.Value);
            double maxAngle = Convert.ToDouble(maxAngleUpDown.Value);
            double distanceAngle = Convert.ToDouble(distanceAngleUpDown.Value);
            byte pCount = Convert.ToByte(pCountUpDown.Value);
            ushort pCls = Convert.ToUInt16(pClsUpDown.Value);
            bool testMode = TestModeBox.Checked;
            string ignoreClasses = IgnoreClassesBox.Text;
            double timeDifference = Convert.ToDouble(timeDifferenceUpDown.Value);

            string saveTo = saveToBox.Text;

            // Проверка заполнения папки для сохранения
            if (saveTo == "")
            {
                Console.WriteLine(DateTime.Now + " Increase density: saveTo ERROR");
                MessageBox.Show("Не указана папка для сохранения результатов уплотнения");
                return;
            }

            // Проверка существования папки для сохранения
            if (Directory.Exists(saveTo) == false)
            {
                Console.WriteLine(DateTime.Now + " Increase density: saveTo ERROR");
                MessageBox.Show("Укажите корректую папку для сохранения результатов уплотнения");
                return;
            }

            // Проверка на указания входных файлов
            if (filesListBox.Items.Count == 0)
            {
                Console.WriteLine(DateTime.Now + " Increase density: files ERROR");
                MessageBox.Show("Добавьте BIN-файлы");
                return;
            }

            progressBar1.Step = 1;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = filesListBox.Items.Count;
            ProgressLabel.Text = "0 / " + filesListBox.Items.Count.ToString();

            // В цикле по файлам проводим обработку
            for (Int32 i = 0; i < filesListBox.Items.Count; i++)
            {
                Console.WriteLine("");

                TerraScan bin_file = new TerraScan();

                string read_file_name = filesListBox.Items[i].ToString();

                Int32 readCallback = bin_file.readScanPnt(read_file_name);

                if (readCallback > 0)
                {
                    Console.WriteLine(DateTime.Now + " Increase density: read file " + read_file_name + " Points: " + bin_file.getPointsCount().ToString());

                    Int32 increaseCallback = bin_file.increaseDensity(maxDistance, maxAngle, distanceAngle, timeDifference, pCount, pCls, testMode, ignoreClasses);

                    if (increaseCallback >= 0)
                    {
                        Console.WriteLine(DateTime.Now + " Increase density: add points " + increaseCallback.ToString());
                        
                        string save_file_name = saveTo + "//" + Path.GetFileName(read_file_name);

                        Int32 saveCallback = bin_file.saveScanPnt(save_file_name);

                        if (saveCallback > 0)
                        {
                            Console.WriteLine(DateTime.Now + " Increase density: write file " + save_file_name + " Points: " + bin_file.getPointsCount().ToString());
                        }
                        else
                        {
                            Console.WriteLine(DateTime.Now + " Increase density: read file " + save_file_name + " - ERROR" + saveCallback.ToString());
                        }
                    }
                    else
                    {
                        Console.WriteLine(DateTime.Now + " Increase density: increase error " + increaseCallback.ToString());
                    }
                }
                else
                {
                    Console.WriteLine(DateTime.Now + " Increase density: read file " + read_file_name + " - ERROR " + readCallback.ToString());
                }


                progressBar1.Value = i + 1;
                ProgressLabel.Text = progressBar1.Value.ToString() + " / " + filesListBox.Items.Count.ToString();
            }

            MessageBox.Show("Уплотнение ТЛС проведено");
        }

        private void SaveToButton_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.SelectedPath = System.IO.Path.GetDirectoryName(Application.ExecutablePath);

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                saveToBox.Text = folderBrowserDialog1.SelectedPath;
                Console.WriteLine(DateTime.Now + " Set saveToBox " + folderBrowserDialog1.SelectedPath);
            }
        }

        private void removeFilesButton_Click(object sender, EventArgs e)
        {
            if (filesListBox.Items.Count == 0) return;

            if (filesListBox.SelectedIndex < 0) return;

            string removeFile = filesListBox.Items[filesListBox.SelectedIndex].ToString();

            filesListBox.Items.Remove(filesListBox.Items[filesListBox.SelectedIndex]);

            Console.WriteLine(DateTime.Now + " Remove file: " + removeFile);
        }
    }
}

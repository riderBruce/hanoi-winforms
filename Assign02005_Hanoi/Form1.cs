using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assign02005_Hanoi
{
    public partial class Form1 : Form
    {
        StringBuilder sb = new StringBuilder();

        int diskCount = 0;
        List<int> rodA = new List<int>();
        List<int> rodB = new List<int>();
        List<int> rodC = new List<int>();

        List<Button> buttons = new List<Button>();

        int width;
        int rodAWidth;
        int rodBWidth;
        int rodCWidth;

        int height;
        int level0;
        int eachLevel;

        public Form1()
        {
            InitializeComponent();
        }
        private void ClearButtons()
        {
            buttons.ForEach(b => b.Visible = false);
            buttons.Clear();
        }
        private void GenerateButtons(List<int> rod, int rodWidth)
        {
            // get Idea from button practice
            for (int i = 0; i < rod.Count; i++)
            {
                int disk = rod[i];
                var btn = new Button();
                btn.Location = new Point(rodWidth-5*disk, level0 - eachLevel * i);
                btn.Size = new Size(30 + (10 * disk), 23);
                btn.Text = disk.ToString();
                btn.Visible = true;

                this.Controls.Add(btn);
                buttons.Add(btn);
            }
        }

        private void DisplayDisks()
        {
            width = this.Width;
            rodAWidth = width / 20 * 2;
            rodBWidth = width / 20 * 6;
            rodCWidth = width / 20 * 10;

            height = this.Height;
            level0 = height / 20 * 18;
            eachLevel = height / 20;

            ClearButtons();

            GenerateButtons(rodA, rodAWidth);
            GenerateButtons(rodB, rodBWidth);
            GenerateButtons(rodC, rodCWidth);
        }
        private List<int> MatchList(string rod)
        {
            switch (rod)
            {
                case "A": return rodA;
                case "B": return rodB;
                case "C": return rodC;
                default:
                    MessageBox.Show("Unexpected Error"); 
                    return null;
            }
        }
        private async Task MoveDisk(int number, string start, string destination)
        {
            string result = $"Disk {number} move from {start} to {destination}";

            List<int> source = MatchList(start);
            int diskNumber = source[source.Count - 1];
            source.RemoveAt(source.Count - 1);

            List<int> dest = MatchList(destination);
            dest.Add(diskNumber);

            sb.AppendLine(result);

            // animation effect
            await Task.Delay(500);
            DisplayDisks();
        }

        // Hanoi Argorithm
        private async Task Hanoi(int number, string start, string destination, string via)
        {
            if (number == 1)
            {
                await MoveDisk(1, start, destination);
            }
            else
            {
                await Hanoi(number - 1, start, via, destination);
                await MoveDisk(number, start, destination);
                await Hanoi(number - 1, via, destination, start);
            }
        }
        private void InitializeStart()
        {

            rodA.Clear();
            rodB.Clear();
            rodC.Clear();
            sb.Clear();
            ClearButtons();

            for (int i = diskCount; i > 0; i--)
            {
                rodA.Add(i);
            }
        }
        private async void btnRun_Click(object sender, EventArgs e)
        {
            diskCount = int.TryParse(txtAmount.Text.Trim(), out int value)
                ? value
                : 0;
            if (diskCount <= 0) { return; }

            // intialize
            InitializeStart();
            DisplayDisks();

            // run
            await Hanoi(diskCount, "A", "C", "B");

            // finish
            txtAmount.Text = "";
            MessageBox.Show(sb.ToString());
        }
    }
}

using Banker.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using System.Runtime.InteropServices;

namespace Banker
{
    struct process
    {
        public int id;
        public List<int> Max;            // 2D array Max[i,1] = k, means pi need max k instances of resource 1
        public List<int> Allocation; // 2D array Allocation[i,1] = k, means pi has k instances of resource 1
        public List<int> Need;           // 2D array Need[i,1] = k, means pi need k instances of resource 1 to start exec
    };
    public partial class Form1 : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,     // x-coordinate of upper-left corner
            int nTopRect,      // y-coordinate of upper-left corner
            int nRightRect,    // x-coordinate of lower-right corner
            int nBottomRect,   // y-coordinate of lower-right corner
            int nWidthEllipse, // height of ellipse
            int nHeightEllipse // width of ellipse
        );
        static int nprocesses, nresources;
        int count_alloc = 0, count_max = 0;
        List<int> seq = new List<int>();
        int[] available;              // num of instances for each resource
        List<process> processes = new List<process>();
        List<int> req = new List<int>();
        int choice = 1;
        int[][] Allocation;
        int[][] Max;
        public bool[] state;
        public Form1()
        {
            InitializeComponent();
            this.CenterToScreen();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            foreach (Control control in Controls)
            {
                if (control is Label label)
                {
                    label.BackColor = Color.Transparent;
                }
            }
            SetRadioButtonsTransparentBackground(Controls);
            label12.Hide();
            label13.Hide();

            button_check.Enabled = false;
        }
        private void SetRadioButtonsTransparentBackground(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.BackColor = Color.Transparent;
                    radioButton.ForeColor = Color.White;

                }

                if (control.HasChildren)
                {
                    SetRadioButtonsTransparentBackground(control.Controls);
                }
            }
        }

        private void text_nresource_TextChanged(object sender, EventArgs e)
        {
            if(int.TryParse(text_nprocess.Text, out nprocesses) && int.TryParse(text_nresource.Text, out nresources))
            {
                button_check.Enabled = true;
            }
            else
            {
                button_check.Enabled = false;
            }
        }
        private void radioButton_safe_CheckedChanged(object sender, EventArgs e)
        {
            choice = 1;
            label8.Visible = false;
            label9.Visible = false;
            text_Prequest.Visible = false;
            text_Rrequest.Visible = false;

        }

        private void radioButton_request_CheckedChanged(object sender, EventArgs e)
        {
            choice = 2;
            label8.Visible = true;
            label9.Visible = true;
            text_Prequest.Visible = true;
            text_Rrequest.Visible = true;
        }

        private void button_max_Click(object sender, EventArgs e)
        {
            label13.Text = "";
            string s = text_max.Text;

            int[] tempa;
            bool flag = true;
            if (s != "")
            {
                try
                {
                    tempa = Array.ConvertAll(s.Split(' '), int.Parse);
                    //int x = 10 / 0; // this will throw a DivideByZeroException
                }
                catch (FormatException)
                {
                    if (s[s.Length - 1] == ' ')
                    {
                        label13.Text += "You can't leave the last cell with a space." + Environment.NewLine;
                        flag = false;
                    }
                    else
                    {
                        label13.Text += "Values cannot be characters." + Environment.NewLine;
                        flag = false;
                    }

                    label13.Show();
                    return;
                }
                if (tempa.Length == nresources)
                {
                    for (int j = 0; j < tempa.Length; j++)
                    {
                        if (tempa[j] < 0)
                        {
                            label13.Text += "The values can't be negative " + Environment.NewLine;
                            flag = false;
                            break;
                        }
                        if (tempa[j] < Allocation[count_max][j])
                        {
                            label13.Text += "Max can't be less than allocation " + Environment.NewLine;
                            flag = false;
                            label13.Show();
                            break;
                        }
                    }
                }
                else
                {
                    flag = false;
                    label13.Text += "Enter a valid number of resources" + Environment.NewLine;
                    label13.Show();
                }




                if (flag)
                {
                    Max[count_max] = Array.ConvertAll(s.Split(' '), int.Parse);
                    rich_max.AppendText("P" + count_max + " -> " + s + "\n");
                    text_max.Clear();
                    count_max++;
                    label13.Hide();
                    label5.Text = "Max matrix (" + (nprocesses - count_max) + ")";
                    if (count_max == nprocesses)
                    {
                        text_max.Enabled = false;
                        button_max.Enabled = false;
                    }
                }
                else
                {
                    label13.Show();
                }
            }
            else
            {
                label13.Text = "Max is needed";
                label13.Show();
            }
            
        }
        private void button_safe_Click(object sender, EventArgs e)
        {
            state = new bool[nprocesses];
            for (int i = 0; i < nprocesses; i++)
            {
                process p = new process();

                p.id = i;
                p.Allocation = Allocation[i].ToList<int>();
                p.Max = Max[i].ToList<int>();
                p.Need = new List<int>();
                for (int j = 0; j < nresources; j++)
                {
                    p.Need.Add(p.Max[j] - p.Allocation[j]);
                }
                processes.Add(p);
                state[i] = false;
            }

            available = Array.ConvertAll(text_available.Text.Split(' '), int.Parse);
            if (available.Length == nresources)
            {
                // print Need matrix
                rich_need.Clear();
                string n = "";
                for (int j = -1; j < nprocesses; j++)
                {
                    n = "";
                    if (j == -1)
                    {
                        n += "  \t";
                        for (int i = 0; i < nprocesses; i++)
                        {
                            n += "R" + i + "\t";
                        }
                        rich_need.AppendText(n + "\n");
                        continue;
                    }
                    n += "P" + j + "\t";
                    for (int i = 0; i < nresources; i++)
                        n += processes[j].Need[i] + "\t";
                    rich_need.AppendText(n + "\n");

                }
                string s = "";
                if (choice == 1)
                {
                    if (IsSafe(processes, available))
                    {
                        s = "Yes , Safe state <";
                        for (int i = 0; i < nprocesses; i++)
                        {

                            s = s + "P" + seq[i];
                            if (i != nprocesses - 1) s += ",";
                            else s += ">";
                        }
                        rich_output.AppendText(s + "\n");
                    }
                    else rich_output.AppendText("Rejected! DeadLock\n");
                }
                else
                {
                    int pp = 0;
                    s = "";
                    pp = int.Parse(text_Prequest.Text);
                    req = Array.ConvertAll(text_Rrequest.Text.Split(' '), int.Parse).ToList<int>();

                    if (Requset(processes, available, pp, req))
                    {
                        s += "Yes , Safe state <";
                        s += "P" + pp + "req,";
                        for (int i = 0; i < nprocesses; i++)
                        {
                            s += "P" + seq[i];
                            /*
                            if(seq[i]==p) cout<<"P"<<seq[i]<<"req";
                            else  cout<<"P"<<seq[i];
                            */
                            if (i != nprocesses - 1) s += ",";
                            else s += ">";
                        }
                    }
                    else
                    {
                        s += "Rejected";
                    }
                    rich_output.AppendText(s + "\n");
                }
            }
            else
            {
                MessageBox.Show("invalid number of available resources");
            }

        }

        private void button_allocation_Click(object sender, EventArgs e)
        {
            label12.Text = "";
            string s = text_allocation.Text;

            int[] tempa;
            bool flag = true;
            if (s != "")
            {
                try
                {
                    tempa = Array.ConvertAll(s.Split(' '), int.Parse);
                    //int x = 10 / 0; // this will throw a DivideByZeroException
                }
                catch (FormatException)
                {
                    if (s[s.Length - 1] == ' ')
                    {
                        label12.Text += "You can't leave the last cell with a space." + Environment.NewLine;
                        flag = false;
                    }
                    else
                    {
                        label12.Text += "Values cannot be characters." + Environment.NewLine;
                        flag = false;
                    }
                    label12.Show();
                    return;
                }

                for (int j = 0; j < tempa.Length; j++)
                {
                    if (tempa[j] < 0)
                    {
                        label12.Text += "The values can't be negative " + Environment.NewLine;
                        flag = false;
                        label12.Show();

                    }
                }

                if (tempa.Length != nresources)
                {
                    flag = false;
                    label12.Text += "Enter a valid number of resources" + Environment.NewLine;
                    label12.Show();

                }

                if (flag)
                {
                    Allocation[count_alloc] = Array.ConvertAll(s.Split(' '), int.Parse);
                    rich_allocation.AppendText("P" + count_alloc + " -> " + s + "\n");
                    text_allocation.Clear();
                    count_alloc++;
                    label4.Text = "Allocation matrix (" + (nprocesses - count_alloc) + ")";
                    label12.Hide();
                    if (count_alloc == nprocesses)
                    {
                        text_available.Enabled = true;
                        radioButton_request.Enabled = true;
                        radioButton_safe.Enabled = true;
                        text_max.Enabled = true;
                        button_max.Enabled = true;
                        text_allocation.Enabled = false;
                        button_allocation.Enabled = false;
                    }
                }
                else
                {
                    label12.Show();
                }
            }
            else
            {
                label12.Text = "Allocation is required";
                label12.Show();
            }

        }
        private void button_check_Click(object sender, EventArgs e)
        {
            nprocesses = int.Parse(text_nprocess.Text);
            nresources = int.Parse(text_nresource.Text);
            count_alloc = 0;
            count_max = 0;
            label4.Text = "Allocation matrix (" + (nprocesses - count_max) + ")";
            label5.Text = "Max matrix (" + (nprocesses - count_alloc) + ")";
            text_allocation.Enabled = true;
            button_allocation.Enabled = true;
            //text_available.Enabled = true;
            //radioButton_request.Enabled = true;
            //radioButton_safe.Enabled = true;
            //text_max.Enabled = true;
            //button_max.Enabled = true;

            text_nprocess.Enabled = false;
            text_nresource.Enabled = false;
            button_check.Enabled = false;


            Allocation = new int[nprocesses][];
            Max = new int[nprocesses][];
            button_safe.Enabled = true;
            /*
            for (int i = 0; i < nprocesses; i++)
            {
                Allocation[i] = new int[nresources];
            }
            */
        }

        private void text_nprocess_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(text_nprocess.Text, out nprocesses) && int.TryParse(text_nresource.Text, out nresources))
            {
                button_check.Enabled = true;
            }
            else
            {
                button_check.Enabled = false;
            }

        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            text_allocation.Text = "";
            text_available.Text = "";
            text_max.Text = "";
            text_nprocess.Text = "";
            text_nresource.Text = "";
            text_Prequest.Text = "";
            text_Rrequest.Text = "";
            rich_allocation.Text = "";
            rich_max.Text = "";
            rich_need.Text = "";
            rich_output.Text = "";

            label5.Text = "Max matrix";
            label4.Text = "Allocation matrix";
            text_allocation.Enabled = false;
            button_allocation.Enabled = false;
            text_max.Enabled = false;
            button_max.Enabled = false;
            text_available.Enabled = false;

            text_nprocess.Enabled = true;
            text_nresource.Enabled = true;
            button_check.Enabled = true;

            radioButton_safe.Checked = true;
            radioButton_request.Checked = false;
            radioButton_request.Enabled = false;
            radioButton_safe.Enabled = false;

            // clear the data 
            processes.Clear();
            seq.Clear();
            req.Clear();
            this.Controls.Clear();
            this.InitializeComponent();
            button_safe.Enabled = false;
            button_check.Enabled = false;
            foreach (Control control in Controls)
            {
                if (control is Label label)
                {
                    label.BackColor = Color.Transparent;
                }
            }
            //SetRadioButtonsTransparentBackground(Controls);
            //this.CenterToScreen();
            label12.Hide();
            label13.Hide();
        }

        private void radioButton_safe_CheckedChanged_1(object sender, EventArgs e)
        {
            choice = 1;
            label8.Visible = false;
            label9.Visible = false;
            text_Prequest.Visible = false;
            text_Rrequest.Visible = false;
            text_Prequest.Visible = false;
        }

        private void radioButton_request_CheckedChanged_1(object sender, EventArgs e)
        {
            choice = 2;
            label8.Visible = true;
            label9.Visible = true;
            text_Prequest.Visible = true;
            text_Rrequest.Visible = true;
            text_Prequest.Visible = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //this.Size = new Size(50 , 200);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private bool Requset(List<process> processes, int[] available, int p, List<int> req)
        {
            int j;
            for (j = 0; j < nresources; j++)
                if (req[j] > available[j] || req[j] > processes[p].Need[j]) break;
            if (j != nresources) return false;
            for (int i = 0; i < nprocesses; i++)
            {
                process pp = processes[0];
                processes.RemoveAt(0);
                if (pp.id == p)
                {
                    for (j = 0; j < nresources; j++)
                    {
                        pp.Allocation[j] += req[j];
                        pp.Need[j] -= req[j];
                        available[j] -= req[j];
                    }
                }
                processes.Add(pp);
            }

            /*
            int finished = nprocesses;
            while (finished != 0)
            {
                int counter = finished;
                foreach (var i in processes)
                {
                    if (state[i.id] == false)
                    {
                        for (j = 0; j < nresources; j++)
                            if (i.Need[j] > available[j]) break;
                        if (j == nresources)
                        {
                            finished--;
                            //processes[i.id].status = true;
                            state[i.id] = true;

                            for (int k = 0; k < nresources; k++)
                                available[k] += i.Allocation[k];
                            seq.Add(i.id);

                        }
                    }
                }
                if (counter == finished)
                {
                    return false;
                }

            }
            return true;
            */
            return IsSafe(processes, available);

        }
        private bool IsSafe(List<process> processes, int[] available)
        {

            int finished = nprocesses; //3
            int j = 0;
            while (finished != 0)
            {
                int counter = finished; //3
                foreach (var i in processes)
                {
                    if (state[i.id] == false)
                    {
                        for (j = 0; j < nresources; j++)
                            if (i.Need[j] > available[j]) break;
                        if (j == nresources)
                        {
                            finished--;
                            //processes[i.id].status = true;
                            state[i.id] = true;

                            for (int k = 0; k < nresources; k++)
                                available[k] += i.Allocation[k];
                            seq.Add(i.id);  

                        }
                    }
                }
                if (counter == finished)
                {
                    return false;
                }

            }
            return true;

        }
    }
}

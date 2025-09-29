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
using Threads.Class;

namespace Threads
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                lblStatus.Text = "-Before starting thread-";
                Thread ThreadA = new Thread(new ThreadStart(NyThreads.Thread1));
                Thread ThreadB = new Thread(new ThreadStart(NyThreads.Thread1));
                Thread ThreadC = new Thread(new ThreadStart(NyThreads.Thread2));
                Thread ThreadD = new Thread(new ThreadStart(NyThreads.Thread2));

                ThreadA.Name = "Thread A";
                ThreadB.Name = "Thread B";
                ThreadC.Name = "Thread C";
                ThreadD.Name = "Thread D";
                ThreadA.Priority = ThreadPriority.Highest;
                ThreadB.Priority = ThreadPriority.Normal;
                ThreadC.Priority = ThreadPriority.AboveNormal;
                ThreadD.Priority = ThreadPriority.BelowNormal;



                ThreadA.Start();
                ThreadB.Start();
                ThreadC.Start();
                ThreadD.Start();

                ThreadA.Join();
                ThreadB.Join();
                ThreadC.Join();
                ThreadD.Join();
                lblStatus.Text = "-End of Thread-";

            }
        }
    }
}

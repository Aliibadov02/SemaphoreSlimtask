using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace SemaphoreWinApp
{
    public partial class Form1 : Form
    {
        int threadId = 1;
        SemaphoreSlim sem;
        List<ThreadItem> allThreads = new List<ThreadItem>();

        public Form1()
        {
            InitializeComponent();

            sem = new SemaphoreSlim(1);

            txtCount.TextChanged += (s, e) =>
            {
                if (int.TryParse(txtCount.Text, out int n) && n > 0)
                    sem = new SemaphoreSlim(n);
            };

            listCreated.DoubleClick += (s, e) => StartWaiting();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            var t = new ThreadItem { Id = threadId++ };
            allThreads.Add(t);
            listCreated.Items.Add("Thread " + t.Id);
        }

        private async void StartWaiting()
        {
            if (listCreated.SelectedIndex == -1) return;

            int index = listCreated.SelectedIndex;
            var t = allThreads[index];

            listCreated.Items.RemoveAt(index);
            listWaiting.Items.Add("Thread " + t.Id);

            await sem.WaitAsync();

            listWaiting.Items.Remove("Thread " + t.Id);
            listWorking.Items.Add("Thread " + t.Id);

            await System.Threading.Tasks.Task.Delay(3000);

            listWorking.Items.Remove("Thread " + t.Id);
            listFinished.Items.Add("Thread " + t.Id);

            sem.Release();
        }
    }

    public class ThreadItem
    {
        public int Id { get; set; }
    }
}

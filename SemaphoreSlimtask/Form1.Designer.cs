namespace SemaphoreWinApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCount = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.listCreated = new System.Windows.Forms.ListBox();
            this.listWaiting = new System.Windows.Forms.ListBox();
            this.listWorking = new System.Windows.Forms.ListBox();
            this.listFinished = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtCount
            // 
            this.txtCount.Location = new System.Drawing.Point(32, 226);
            this.txtCount.Name = "txtCount";
            this.txtCount.Size = new System.Drawing.Size(238, 22);
            this.txtCount.TabIndex = 0;
            this.txtCount.Text = "2";
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(430, 226);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(120, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "Create new";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // listCreated
            // 
            this.listCreated.FormattingEnabled = true;
            this.listCreated.ItemHeight = 16;
            this.listCreated.Location = new System.Drawing.Point(12, 50);
            this.listCreated.Name = "listCreated";
            this.listCreated.Size = new System.Drawing.Size(120, 164);
            this.listCreated.TabIndex = 2;
            // 
            // listWaiting
            // 
            this.listWaiting.FormattingEnabled = true;
            this.listWaiting.ItemHeight = 16;
            this.listWaiting.Location = new System.Drawing.Point(150, 50);
            this.listWaiting.Name = "listWaiting";
            this.listWaiting.Size = new System.Drawing.Size(120, 164);
            this.listWaiting.TabIndex = 3;
            // 
            // listWorking
            // 
            this.listWorking.FormattingEnabled = true;
            this.listWorking.ItemHeight = 16;
            this.listWorking.Location = new System.Drawing.Point(290, 50);
            this.listWorking.Name = "listWorking";
            this.listWorking.Size = new System.Drawing.Size(120, 164);
            this.listWorking.TabIndex = 4;
            // 
            // listFinished
            // 
            this.listFinished.FormattingEnabled = true;
            this.listFinished.ItemHeight = 16;
            this.listFinished.Location = new System.Drawing.Point(430, 50);
            this.listFinished.Name = "listFinished";
            this.listFinished.Size = new System.Drawing.Size(120, 164);
            this.listFinished.TabIndex = 5;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(584, 261);
            this.Controls.Add(this.listFinished);
            this.Controls.Add(this.listWorking);
            this.Controls.Add(this.listWaiting);
            this.Controls.Add(this.listCreated);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtCount);
            this.Name = "Form1";
            this.Text = "Semaphore Example (.NET 4.8)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox txtCount;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.ListBox listCreated;
        private System.Windows.Forms.ListBox listWaiting;
        private System.Windows.Forms.ListBox listWorking;
        private System.Windows.Forms.ListBox listFinished;
    }
}

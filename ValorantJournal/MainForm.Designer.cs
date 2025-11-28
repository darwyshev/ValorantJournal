
namespace ValorantJournal
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvStats = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            dtDate = new DateTimePicker();
            numKills = new NumericUpDown();
            numScore = new NumericUpDown();
            txtAgent = new TextBox();
            lblAgent = new Label();
            lblScore = new Label();
            lblKills = new Label();
            lblDate = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKills).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numScore).BeginInit();
            SuspendLayout();
            // 
            // dgvStats
            // 
            dgvStats.BackgroundColor = Color.White;
            dgvStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStats.Location = new Point(73, 58);
            dgvStats.Name = "dgvStats";
            dgvStats.Size = new Size(530, 300);
            dgvStats.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(73, 471);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(154, 471);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(235, 471);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnRefresh_Click;
            // 
            // dtDate
            // 
            dtDate.Location = new Point(301, 418);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(200, 23);
            dtDate.TabIndex = 9;
            // 
            // numKills
            // 
            numKills.Location = new Point(250, 418);
            numKills.Name = "numKills";
            numKills.Size = new Size(45, 23);
            numKills.TabIndex = 8;
            // 
            // numScore
            // 
            numScore.Location = new Point(199, 418);
            numScore.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numScore.Name = "numScore";
            numScore.Size = new Size(45, 23);
            numScore.TabIndex = 7;
            // 
            // txtAgent
            // 
            txtAgent.Location = new Point(73, 417);
            txtAgent.Name = "txtAgent";
            txtAgent.Size = new Size(120, 23);
            txtAgent.TabIndex = 10;
            // 
            // lblAgent
            // 
            lblAgent.AutoSize = true;
            lblAgent.BackColor = Color.Black;
            lblAgent.ForeColor = Color.Transparent;
            lblAgent.Location = new Point(73, 399);
            lblAgent.Name = "lblAgent";
            lblAgent.Size = new Size(39, 15);
            lblAgent.TabIndex = 11;
            lblAgent.Text = "Agent";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Black;
            lblScore.ForeColor = Color.Transparent;
            lblScore.Location = new Point(199, 399);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(30, 15);
            lblScore.TabIndex = 12;
            lblScore.Text = "ADR";
            // 
            // lblKills
            // 
            lblKills.AutoSize = true;
            lblKills.BackColor = Color.Black;
            lblKills.ForeColor = Color.Transparent;
            lblKills.Location = new Point(250, 399);
            lblKills.Name = "lblKills";
            lblKills.Size = new Size(28, 15);
            lblKills.TabIndex = 13;
            lblKills.Text = "Kills";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Black;
            lblDate.ForeColor = Color.Transparent;
            lblDate.Location = new Point(301, 399);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(56, 15);
            lblDate.TabIndex = 14;
            lblDate.Text = "Play Date";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.omen;
            ClientSize = new Size(961, 560);
            Controls.Add(lblDate);
            Controls.Add(lblKills);
            Controls.Add(lblScore);
            Controls.Add(lblAgent);
            Controls.Add(txtAgent);
            Controls.Add(dtDate);
            Controls.Add(numKills);
            Controls.Add(numScore);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvStats);
            Name = "MainForm";
            Text = "ValorantJournal";
            ((System.ComponentModel.ISupportInitialize)dgvStats).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKills).EndInit();
            ((System.ComponentModel.ISupportInitialize)numScore).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void dgvStats_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dgvStats;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private DateTimePicker dtDate;
        private NumericUpDown numKills;
        private NumericUpDown numScore;
        private TextBox txtAgent;
        private Label lblAgent;
        private Label lblScore;
        private Label lblKills;
        private Label lblDate;
    }
}

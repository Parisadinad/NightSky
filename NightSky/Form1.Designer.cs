namespace NightSky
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
            JbJTitle = new Label();
            lblSubtitle = new Label();
            dtpDate = new DateTimePicker();
            btnShowSky = new Button();
            lblMoon = new Label();
            lblConstellation = new Label();
            lblFact = new Label();
            btnFact = new Button();
            picMoon = new PictureBox();
            picConstellation = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picMoon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picConstellation).BeginInit();
            SuspendLayout();
            // 
            // JbJTitle
            // 
            JbJTitle.AutoSize = true;
            JbJTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            JbJTitle.ForeColor = Color.SlateBlue;
            JbJTitle.Location = new Point(12, 13);
            JbJTitle.Name = "JbJTitle";
            JbJTitle.Size = new Size(167, 46);
            JbJTitle.TabIndex = 0;
            JbJTitle.Text = "NightSky";
            JbJTitle.Click += label1_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = SystemColors.GradientInactiveCaption;
            lblSubtitle.Location = new Point(12, 59);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(229, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "your little window to the universe";
            lblSubtitle.Click += label1_Click_1;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(12, 100);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 2;
            // 
            // btnShowSky
            // 
            btnShowSky.BackColor = Color.Indigo;
            btnShowSky.ForeColor = SystemColors.Control;
            btnShowSky.Location = new Point(12, 145);
            btnShowSky.Name = "btnShowSky";
            btnShowSky.Size = new Size(210, 36);
            btnShowSky.TabIndex = 3;
            btnShowSky.Text = "Display sky information";
            btnShowSky.UseVisualStyleBackColor = false;
            btnShowSky.Click += btnShowSky_Click;
            // 
            // lblMoon
            // 
            lblMoon.AutoSize = true;
            lblMoon.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMoon.ForeColor = Color.Violet;
            lblMoon.Location = new Point(12, 193);
            lblMoon.Name = "lblMoon";
            lblMoon.Size = new Size(316, 28);
            lblMoon.TabIndex = 4;
            lblMoon.Text = "Moon information will appear here";
            // 
            // lblConstellation
            // 
            lblConstellation.AutoSize = true;
            lblConstellation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConstellation.ForeColor = SystemColors.Control;
            lblConstellation.Location = new Point(12, 233);
            lblConstellation.Name = "lblConstellation";
            lblConstellation.Size = new Size(367, 28);
            lblConstellation.TabIndex = 5;
            lblConstellation.Text = "contellation information will appear here";
            // 
            // lblFact
            // 
            lblFact.AutoSize = true;
            lblFact.ForeColor = Color.Aquamarine;
            lblFact.Location = new Point(12, 272);
            lblFact.Name = "lblFact";
            lblFact.Size = new Size(249, 20);
            lblFact.TabIndex = 6;
            lblFact.Text = "Click below to discover a space fact!";
            lblFact.Click += lblFact_Click;
            // 
            // btnFact
            // 
            btnFact.BackColor = Color.DarkSlateBlue;
            btnFact.ForeColor = SystemColors.Control;
            btnFact.Location = new Point(12, 306);
            btnFact.Name = "btnFact";
            btnFact.Size = new Size(229, 29);
            btnFact.TabIndex = 7;
            btnFact.Text = "show a space fact";
            btnFact.UseVisualStyleBackColor = false;
            btnFact.Click += btnFact_Click;
            // 
            // picMoon
            // 
            picMoon.Location = new Point(321, 66);
            picMoon.Name = "picMoon";
            picMoon.Size = new Size(406, 124);
            picMoon.SizeMode = PictureBoxSizeMode.Zoom;
            picMoon.TabIndex = 8;
            picMoon.TabStop = false;
            // 
            // picConstellation
            // 
            picConstellation.Location = new Point(371, 264);
            picConstellation.Name = "picConstellation";
            picConstellation.Size = new Size(325, 143);
            picConstellation.SizeMode = PictureBoxSizeMode.Zoom;
            picConstellation.TabIndex = 9;
            picConstellation.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(768, 652);
            Controls.Add(picConstellation);
            Controls.Add(picMoon);
            Controls.Add(btnFact);
            Controls.Add(lblFact);
            Controls.Add(lblConstellation);
            Controls.Add(lblMoon);
            Controls.Add(btnShowSky);
            Controls.Add(dtpDate);
            Controls.Add(lblSubtitle);
            Controls.Add(JbJTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NightSky";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picMoon).EndInit();
            ((System.ComponentModel.ISupportInitialize)picConstellation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label JbJTitle;
        private Label lblSubtitle;
        private DateTimePicker dtpDate;
        private Button btnShowSky;
        private Label lblMoon;
        private Label lblConstellation;
        private Label lblFact;
        private Button btnFact;
        private PictureBox picMoon;
        private PictureBox picConstellation;
    }
}

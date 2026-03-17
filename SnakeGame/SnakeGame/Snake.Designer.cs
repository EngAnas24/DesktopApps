namespace SnakeGame
{
    partial class Snake
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pSnake = new System.Windows.Forms.Panel();
            this.pTop = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblPlayAgain = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.lblPoints = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblExit = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.pSnake);
            this.panel1.Controls.Add(this.pTop);
            this.panel1.Location = new System.Drawing.Point(12, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(600, 430);
            this.panel1.TabIndex = 0;
            // 
            // pSnake
            // 
            this.pSnake.BackColor = System.Drawing.Color.Blue;
            this.pSnake.Location = new System.Drawing.Point(396, 113);
            this.pSnake.Name = "pSnake";
            this.pSnake.Size = new System.Drawing.Size(10, 10);
            this.pSnake.TabIndex = 1;
            // 
            // pTop
            // 
            this.pTop.BackColor = System.Drawing.Color.Red;
            this.pTop.ForeColor = System.Drawing.SystemColors.Control;
            this.pTop.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.pTop.Location = new System.Drawing.Point(305, 106);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(11, 10);
            this.pTop.TabIndex = 0;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblPlayAgain
            // 
            this.lblPlayAgain.AutoSize = true;
            this.lblPlayAgain.Font = new System.Drawing.Font("Showcard Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayAgain.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPlayAgain.Location = new System.Drawing.Point(618, 31);
            this.lblPlayAgain.Name = "lblPlayAgain";
            this.lblPlayAgain.Size = new System.Drawing.Size(62, 23);
            this.lblPlayAgain.TabIndex = 1;
            this.lblPlayAgain.Text = "Play";
            this.lblPlayAgain.Click += new System.EventHandler(this.lblPlayAgain_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(8, 4);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(85, 24);
            this.label.TabIndex = 2;
            this.label.Text = "Points : ";
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPoints.Location = new System.Drawing.Point(115, 4);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(0, 24);
            this.lblPoints.TabIndex = 3;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.Location = new System.Drawing.Point(211, 6);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(66, 22);
            this.Label2.TabIndex = 4;
            this.Label2.Text = "Time :";
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.Red;
            this.lblTimer.Location = new System.Drawing.Point(321, 5);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(0, 24);
            this.lblTimer.TabIndex = 5;
            // 
            // lblExit
            // 
            this.lblExit.AutoSize = true;
            this.lblExit.Font = new System.Drawing.Font("Showcard Gothic", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblExit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblExit.Location = new System.Drawing.Point(618, 68);
            this.lblExit.Name = "lblExit";
            this.lblExit.Size = new System.Drawing.Size(59, 23);
            this.lblExit.TabIndex = 6;
            this.lblExit.Text = "Exit";
            this.lblExit.Click += new System.EventHandler(this.lblExit_Click);
            // 
            // Snake
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 473);
            this.Controls.Add(this.lblExit);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.label);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.lblPlayAgain);
            this.Controls.Add(this.panel1);
            this.Name = "Snake";
            this.Text = "Snake Game";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pSnake;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblPlayAgain;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblExit;
    }
}


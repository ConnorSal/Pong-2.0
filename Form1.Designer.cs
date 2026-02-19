namespace Pong2
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            txtscore = new Label();
            player = new PictureBox();
            ball = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox12 = new PictureBox();
            pictureBox13 = new PictureBox();
            pictureBox16 = new PictureBox();
            pictureBox17 = new PictureBox();
            pictureBox18 = new PictureBox();
            pictureBox19 = new PictureBox();
            pictureBox20 = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ball).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox18).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox19).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox20).BeginInit();
            SuspendLayout();
            // 
            // txtscore
            // 
            txtscore.AutoSize = true;
            txtscore.Font = new Font("Pivot Classic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtscore.ForeColor = Color.DeepPink;
            txtscore.Location = new Point(12, 9);
            txtscore.Name = "txtscore";
            txtscore.Size = new Size(153, 37);
            txtscore.TabIndex = 0;
            txtscore.Text = "Score: 0";
            // 
            // player
            // 
            player.BackColor = Color.White;
            player.Image = Properties.Resources.playervert;
            player.Location = new Point(349, 415);
            player.Name = "player";
            player.Size = new Size(100, 23);
            player.SizeMode = PictureBoxSizeMode.StretchImage;
            player.TabIndex = 1;
            player.TabStop = false;
            // 
            // ball
            // 
            ball.BackColor = Color.FromArgb(0, 0, 64);
            ball.Location = new Point(388, 211);
            ball.Name = "ball";
            ball.Size = new Size(20, 20);
            ball.TabIndex = 1;
            ball.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.White;
            pictureBox2.Location = new Point(28, 46);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(146, 32);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "blocks";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.White;
            pictureBox3.Location = new Point(180, 46);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(146, 32);
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "blocks";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.White;
            pictureBox4.Location = new Point(332, 46);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(146, 32);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "blocks";
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.White;
            pictureBox5.Location = new Point(484, 46);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(146, 32);
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            pictureBox5.Tag = "blocks";
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.White;
            pictureBox6.Location = new Point(633, 46);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(146, 32);
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            pictureBox6.Tag = "blocks";
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.White;
            pictureBox9.Location = new Point(28, 84);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(146, 32);
            pictureBox9.TabIndex = 1;
            pictureBox9.TabStop = false;
            pictureBox9.Tag = "blocks";
            // 
            // pictureBox10
            // 
            pictureBox10.BackColor = Color.White;
            pictureBox10.Location = new Point(180, 84);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(146, 32);
            pictureBox10.TabIndex = 1;
            pictureBox10.TabStop = false;
            pictureBox10.Tag = "blocks";
            // 
            // pictureBox11
            // 
            pictureBox11.BackColor = Color.White;
            pictureBox11.Location = new Point(332, 84);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(146, 32);
            pictureBox11.TabIndex = 1;
            pictureBox11.TabStop = false;
            pictureBox11.Tag = "blocks";
            // 
            // pictureBox12
            // 
            pictureBox12.BackColor = Color.White;
            pictureBox12.Location = new Point(484, 84);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(146, 32);
            pictureBox12.TabIndex = 1;
            pictureBox12.TabStop = false;
            pictureBox12.Tag = "blocks";
            // 
            // pictureBox13
            // 
            pictureBox13.BackColor = Color.White;
            pictureBox13.Location = new Point(633, 84);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(146, 32);
            pictureBox13.TabIndex = 1;
            pictureBox13.TabStop = false;
            pictureBox13.Tag = "blocks";
            // 
            // pictureBox16
            // 
            pictureBox16.BackColor = Color.White;
            pictureBox16.Location = new Point(28, 122);
            pictureBox16.Name = "pictureBox16";
            pictureBox16.Size = new Size(146, 32);
            pictureBox16.TabIndex = 1;
            pictureBox16.TabStop = false;
            pictureBox16.Tag = "blocks";
            // 
            // pictureBox17
            // 
            pictureBox17.BackColor = Color.White;
            pictureBox17.Location = new Point(180, 122);
            pictureBox17.Name = "pictureBox17";
            pictureBox17.Size = new Size(146, 32);
            pictureBox17.TabIndex = 1;
            pictureBox17.TabStop = false;
            pictureBox17.Tag = "blocks";
            // 
            // pictureBox18
            // 
            pictureBox18.BackColor = Color.White;
            pictureBox18.Location = new Point(332, 122);
            pictureBox18.Name = "pictureBox18";
            pictureBox18.Size = new Size(146, 32);
            pictureBox18.TabIndex = 1;
            pictureBox18.TabStop = false;
            pictureBox18.Tag = "blocks";
            // 
            // pictureBox19
            // 
            pictureBox19.BackColor = Color.White;
            pictureBox19.Location = new Point(484, 122);
            pictureBox19.Name = "pictureBox19";
            pictureBox19.Size = new Size(146, 32);
            pictureBox19.TabIndex = 1;
            pictureBox19.TabStop = false;
            pictureBox19.Tag = "blocks";
            // 
            // pictureBox20
            // 
            pictureBox20.BackColor = Color.White;
            pictureBox20.Location = new Point(633, 122);
            pictureBox20.Name = "pictureBox20";
            pictureBox20.Size = new Size(146, 32);
            pictureBox20.TabIndex = 1;
            pictureBox20.TabStop = false;
            pictureBox20.Tag = "blocks";
            // 
            // gameTimer
            // 
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimerEvent;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox20);
            Controls.Add(pictureBox13);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox19);
            Controls.Add(pictureBox12);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox18);
            Controls.Add(pictureBox11);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox17);
            Controls.Add(pictureBox10);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox16);
            Controls.Add(pictureBox9);
            Controls.Add(pictureBox2);
            Controls.Add(ball);
            Controls.Add(player);
            Controls.Add(txtscore);
            ForeColor = Color.White;
            Name = "Form1";
            Text = "Pong2";
            KeyDown += KeyIsDown;
            KeyUp += KeyIsUp;
            ((System.ComponentModel.ISupportInitialize)player).EndInit();
            ((System.ComponentModel.ISupportInitialize)ball).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox18).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox19).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox20).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtscore;
        private PictureBox player;
        private PictureBox ball;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;
        private PictureBox pictureBox13;
        private PictureBox pictureBox16;
        private PictureBox pictureBox17;
        private PictureBox pictureBox18;
        private PictureBox pictureBox19;
        private PictureBox pictureBox20;
        private System.Windows.Forms.Timer gameTimer;
    }
}

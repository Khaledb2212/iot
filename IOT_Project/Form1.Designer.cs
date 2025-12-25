namespace IOT_Project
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
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            input_txt = new TextBox();
            OutPut_txt = new TextBox();
            sendbtn = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(296, 51);
            label1.Name = "label1";
            label1.Size = new Size(190, 38);
            label1.TabIndex = 0;
            label1.Text = "Chess Project";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(113, 206);
            label2.Name = "label2";
            label2.Size = new Size(112, 25);
            label2.TabIndex = 1;
            label2.Text = "Best Move: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(113, 147);
            label4.Name = "label4";
            label4.Size = new Size(123, 25);
            label4.TabIndex = 3;
            label4.Text = "Move Made: ";
            // 
            // input_txt
            // 
            input_txt.Location = new Point(276, 145);
            input_txt.Name = "input_txt";
            input_txt.Size = new Size(188, 27);
            input_txt.TabIndex = 4;
            // 
            // OutPut_txt
            // 
            OutPut_txt.Location = new Point(276, 207);
            OutPut_txt.Name = "OutPut_txt";
            OutPut_txt.ReadOnly = true;
            OutPut_txt.Size = new Size(188, 27);
            OutPut_txt.TabIndex = 5;
            // 
            // sendbtn
            // 
            sendbtn.Location = new Point(276, 286);
            sendbtn.Name = "sendbtn";
            sendbtn.Size = new Size(188, 46);
            sendbtn.TabIndex = 6;
            sendbtn.Text = "Get Next Move";
            sendbtn.UseVisualStyleBackColor = true;
            sendbtn.Click += sendbtn_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 363);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(752, 27);
            textBox1.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(sendbtn);
            Controls.Add(OutPut_txt);
            Controls.Add(input_txt);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private TextBox input_txt;
        private TextBox OutPut_txt;
        private Button sendbtn;
        private TextBox textBox1;
    }
}

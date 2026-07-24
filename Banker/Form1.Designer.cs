namespace Banker
{
    partial class Form1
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
            this.rich_need = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.radioButton_request = new System.Windows.Forms.RadioButton();
            this.radioButton_safe = new System.Windows.Forms.RadioButton();
            this.text_Rrequest = new System.Windows.Forms.TextBox();
            this.text_Prequest = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button_clear = new System.Windows.Forms.Button();
            this.button_safe = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.rich_output = new System.Windows.Forms.RichTextBox();
            this.text_available = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button_max = new System.Windows.Forms.Button();
            this.rich_max = new System.Windows.Forms.RichTextBox();
            this.text_max = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button_allocation = new System.Windows.Forms.Button();
            this.rich_allocation = new System.Windows.Forms.RichTextBox();
            this.text_allocation = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button_check = new System.Windows.Forms.Button();
            this.text_nresource = new System.Windows.Forms.TextBox();
            this.text_nprocess = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rich_need
            // 
            this.rich_need.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rich_need.Cursor = System.Windows.Forms.Cursors.No;
            this.rich_need.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rich_need.Location = new System.Drawing.Point(38, 565);
            this.rich_need.Name = "rich_need";
            this.rich_need.ReadOnly = true;
            this.rich_need.Size = new System.Drawing.Size(215, 203);
            this.rich_need.TabIndex = 56;
            this.rich_need.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FloralWhite;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(401, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 41);
            this.label1.TabIndex = 29;
            this.label1.Text = "Banker\'s Algorithm\r\n";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(76, 528);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(154, 29);
            this.label10.TabIndex = 55;
            this.label10.Text = "Need Matrix";
            // 
            // radioButton_request
            // 
            this.radioButton_request.AutoSize = true;
            this.radioButton_request.BackColor = System.Drawing.Color.FloralWhite;
            this.radioButton_request.Enabled = false;
            this.radioButton_request.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_request.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.radioButton_request.Location = new System.Drawing.Point(493, 464);
            this.radioButton_request.Name = "radioButton_request";
            this.radioButton_request.Size = new System.Drawing.Size(116, 34);
            this.radioButton_request.TabIndex = 54;
            this.radioButton_request.Text = "Request";
            this.radioButton_request.UseVisualStyleBackColor = false;
            this.radioButton_request.CheckedChanged += new System.EventHandler(this.radioButton_request_CheckedChanged_1);
            // 
            // radioButton_safe
            // 
            this.radioButton_safe.AutoSize = true;
            this.radioButton_safe.BackColor = System.Drawing.Color.FloralWhite;
            this.radioButton_safe.Checked = true;
            this.radioButton_safe.Enabled = false;
            this.radioButton_safe.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton_safe.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.radioButton_safe.Location = new System.Drawing.Point(234, 464);
            this.radioButton_safe.Name = "radioButton_safe";
            this.radioButton_safe.Size = new System.Drawing.Size(174, 34);
            this.radioButton_safe.TabIndex = 53;
            this.radioButton_safe.TabStop = true;
            this.radioButton_safe.Text = "safe sequence";
            this.radioButton_safe.UseVisualStyleBackColor = false;
            this.radioButton_safe.CheckedChanged += new System.EventHandler(this.radioButton_safe_CheckedChanged_1);
            // 
            // text_Rrequest
            // 
            this.text_Rrequest.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_Rrequest.Location = new System.Drawing.Point(925, 593);
            this.text_Rrequest.Name = "text_Rrequest";
            this.text_Rrequest.Size = new System.Drawing.Size(155, 33);
            this.text_Rrequest.TabIndex = 52;
            this.text_Rrequest.Visible = false;
            // 
            // text_Prequest
            // 
            this.text_Prequest.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_Prequest.Location = new System.Drawing.Point(925, 528);
            this.text_Prequest.Name = "text_Prequest";
            this.text_Prequest.Size = new System.Drawing.Size(155, 33);
            this.text_Prequest.TabIndex = 51;
            this.text_Prequest.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(699, 597);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(233, 29);
            this.label9.TabIndex = 50;
            this.label9.Text = "Request resources";
            this.label9.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(699, 538);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(210, 29);
            this.label8.TabIndex = 49;
            this.label8.Text = "Request process";
            this.label8.Visible = false;
            // 
            // button_clear
            // 
            this.button_clear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_clear.ForeColor = System.Drawing.Color.DarkRed;
            this.button_clear.Location = new System.Drawing.Point(925, 664);
            this.button_clear.Name = "button_clear";
            this.button_clear.Size = new System.Drawing.Size(94, 47);
            this.button_clear.TabIndex = 48;
            this.button_clear.Text = "Clear";
            this.button_clear.UseVisualStyleBackColor = true;
            this.button_clear.Click += new System.EventHandler(this.button_clear_Click);
            // 
            // button_safe
            // 
            this.button_safe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_safe.ForeColor = System.Drawing.Color.DarkRed;
            this.button_safe.Location = new System.Drawing.Point(692, 664);
            this.button_safe.Name = "button_safe";
            this.button_safe.Size = new System.Drawing.Size(86, 46);
            this.button_safe.TabIndex = 47;
            this.button_safe.Text = "Check ";
            this.button_safe.UseVisualStyleBackColor = true;
            this.button_safe.Click += new System.EventHandler(this.button_safe_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(450, 528);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 29);
            this.label7.TabIndex = 46;
            this.label7.Text = "Output";
            // 
            // rich_output
            // 
            this.rich_output.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rich_output.Cursor = System.Windows.Forms.Cursors.No;
            this.rich_output.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rich_output.Location = new System.Drawing.Point(371, 566);
            this.rich_output.Name = "rich_output";
            this.rich_output.ReadOnly = true;
            this.rich_output.Size = new System.Drawing.Size(217, 202);
            this.rich_output.TabIndex = 45;
            this.rich_output.Text = "";
            // 
            // text_available
            // 
            this.text_available.Enabled = false;
            this.text_available.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_available.Location = new System.Drawing.Point(920, 275);
            this.text_available.Name = "text_available";
            this.text_available.Size = new System.Drawing.Size(155, 33);
            this.text_available.TabIndex = 44;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(915, 214);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 29);
            this.label6.TabIndex = 43;
            this.label6.Text = "Available matrix";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // button_max
            // 
            this.button_max.Enabled = false;
            this.button_max.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_max.ForeColor = System.Drawing.Color.DarkRed;
            this.button_max.Location = new System.Drawing.Point(582, 308);
            this.button_max.Name = "button_max";
            this.button_max.Size = new System.Drawing.Size(87, 40);
            this.button_max.TabIndex = 42;
            this.button_max.Text = "Add row";
            this.button_max.UseVisualStyleBackColor = true;
            this.button_max.Click += new System.EventHandler(this.button_max_Click);
            // 
            // rich_max
            // 
            this.rich_max.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rich_max.Cursor = System.Windows.Forms.Cursors.No;
            this.rich_max.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rich_max.Location = new System.Drawing.Point(704, 211);
            this.rich_max.Name = "rich_max";
            this.rich_max.ReadOnly = true;
            this.rich_max.Size = new System.Drawing.Size(184, 188);
            this.rich_max.TabIndex = 41;
            this.rich_max.Text = "";
            // 
            // text_max
            // 
            this.text_max.Enabled = false;
            this.text_max.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_max.Location = new System.Drawing.Point(577, 255);
            this.text_max.Name = "text_max";
            this.text_max.Size = new System.Drawing.Size(108, 33);
            this.text_max.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(572, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 29);
            this.label5.TabIndex = 39;
            this.label5.Text = "Max matrix";
            // 
            // button_allocation
            // 
            this.button_allocation.Enabled = false;
            this.button_allocation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_allocation.ForeColor = System.Drawing.Color.DarkRed;
            this.button_allocation.Location = new System.Drawing.Point(78, 308);
            this.button_allocation.Name = "button_allocation";
            this.button_allocation.Size = new System.Drawing.Size(84, 41);
            this.button_allocation.TabIndex = 38;
            this.button_allocation.Text = "Add row";
            this.button_allocation.UseVisualStyleBackColor = true;
            this.button_allocation.Click += new System.EventHandler(this.button_allocation_Click);
            // 
            // rich_allocation
            // 
            this.rich_allocation.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rich_allocation.Cursor = System.Windows.Forms.Cursors.No;
            this.rich_allocation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rich_allocation.Location = new System.Drawing.Point(220, 211);
            this.rich_allocation.Name = "rich_allocation";
            this.rich_allocation.ReadOnly = true;
            this.rich_allocation.Size = new System.Drawing.Size(176, 188);
            this.rich_allocation.TabIndex = 37;
            this.rich_allocation.Text = "";
            // 
            // text_allocation
            // 
            this.text_allocation.Enabled = false;
            this.text_allocation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_allocation.Location = new System.Drawing.Point(66, 255);
            this.text_allocation.Name = "text_allocation";
            this.text_allocation.Size = new System.Drawing.Size(112, 33);
            this.text_allocation.TabIndex = 36;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(33, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(205, 29);
            this.label4.TabIndex = 35;
            this.label4.Text = "Allocation matrix";
            // 
            // button_check
            // 
            this.button_check.BackColor = System.Drawing.Color.Gainsboro;
            this.button_check.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_check.ForeColor = System.Drawing.Color.DarkRed;
            this.button_check.Location = new System.Drawing.Point(422, 91);
            this.button_check.Name = "button_check";
            this.button_check.Size = new System.Drawing.Size(105, 49);
            this.button_check.TabIndex = 34;
            this.button_check.Text = "Continue";
            this.button_check.UseVisualStyleBackColor = false;
            this.button_check.Click += new System.EventHandler(this.button_check_Click);
            // 
            // text_nresource
            // 
            this.text_nresource.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_nresource.Location = new System.Drawing.Point(280, 111);
            this.text_nresource.Name = "text_nresource";
            this.text_nresource.Size = new System.Drawing.Size(76, 33);
            this.text_nresource.TabIndex = 33;
            this.text_nresource.TextChanged += new System.EventHandler(this.text_nresource_TextChanged);
            // 
            // text_nprocess
            // 
            this.text_nprocess.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_nprocess.Location = new System.Drawing.Point(280, 68);
            this.text_nprocess.Name = "text_nprocess";
            this.text_nprocess.Size = new System.Drawing.Size(76, 33);
            this.text_nprocess.TabIndex = 32;
            this.text_nprocess.TextChanged += new System.EventHandler(this.text_nprocess_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(12, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(252, 29);
            this.label3.TabIndex = 31;
            this.label3.Text = "Total resource types";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(12, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(201, 29);
            this.label2.TabIndex = 30;
            this.label2.Text = "Total processes";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Red;
            this.label12.Location = new System.Drawing.Point(61, 423);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 29);
            this.label12.TabIndex = 58;
            this.label12.Text = "label12";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.Red;
            this.label13.Location = new System.Drawing.Point(781, 423);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(99, 29);
            this.label13.TabIndex = 59;
            this.label13.Text = "label13";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1106, 804);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.rich_need);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.radioButton_request);
            this.Controls.Add(this.radioButton_safe);
            this.Controls.Add(this.text_Rrequest);
            this.Controls.Add(this.text_Prequest);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button_clear);
            this.Controls.Add(this.button_safe);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.rich_output);
            this.Controls.Add(this.text_available);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button_max);
            this.Controls.Add(this.rich_max);
            this.Controls.Add(this.text_max);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_allocation);
            this.Controls.Add(this.rich_allocation);
            this.Controls.Add(this.text_allocation);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_check);
            this.Controls.Add(this.text_nresource);
            this.Controls.Add(this.text_nprocess);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rich_need;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RadioButton radioButton_request;
        private System.Windows.Forms.RadioButton radioButton_safe;
        private System.Windows.Forms.TextBox text_Rrequest;
        private System.Windows.Forms.TextBox text_Prequest;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button_clear;
        private System.Windows.Forms.Button button_safe;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox rich_output;
        private System.Windows.Forms.TextBox text_available;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_max;
        private System.Windows.Forms.RichTextBox rich_max;
        private System.Windows.Forms.TextBox text_max;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_allocation;
        private System.Windows.Forms.RichTextBox rich_allocation;
        private System.Windows.Forms.TextBox text_allocation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button_check;
        private System.Windows.Forms.TextBox text_nresource;
        private System.Windows.Forms.TextBox text_nprocess;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
    }
}


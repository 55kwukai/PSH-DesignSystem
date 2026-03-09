
namespace XzPsh
{
    partial class ConnectMode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConnectMode));
            this.bt1 = new System.Windows.Forms.Button();
            this.rb1 = new System.Windows.Forms.RadioButton();
            this.rb2 = new System.Windows.Forms.RadioButton();
            this.rb3 = new System.Windows.Forms.RadioButton();
            this.rb4 = new System.Windows.Forms.RadioButton();
            this.cb1 = new System.Windows.Forms.CheckBox();
            this.groupB1 = new System.Windows.Forms.GroupBox();
            this.rb5 = new System.Windows.Forms.RadioButton();
            this.groupB2 = new System.Windows.Forms.GroupBox();
            this.cb2 = new System.Windows.Forms.CheckBox();
            this.groupB1.SuspendLayout();
            this.groupB2.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt1
            // 
            this.bt1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt1.Location = new System.Drawing.Point(573, 509);
            this.bt1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bt1.Name = "bt1";
            this.bt1.Size = new System.Drawing.Size(143, 66);
            this.bt1.TabIndex = 0;
            this.bt1.Text = "确认";
            this.bt1.UseVisualStyleBackColor = true;
            this.bt1.Click += new System.EventHandler(this.bt1_Click);
            // 
            // rb1
            // 
            this.rb1.AutoSize = true;
            this.rb1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rb1.Location = new System.Drawing.Point(36, 96);
            this.rb1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rb1.Name = "rb1";
            this.rb1.Size = new System.Drawing.Size(107, 28);
            this.rb1.TabIndex = 3;
            this.rb1.TabStop = true;
            this.rb1.Text = "不串联";
            this.rb1.UseVisualStyleBackColor = true;
            // 
            // rb2
            // 
            this.rb2.AutoSize = true;
            this.rb2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rb2.Location = new System.Drawing.Point(36, 204);
            this.rb2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rb2.Name = "rb2";
            this.rb2.Size = new System.Drawing.Size(119, 28);
            this.rb2.TabIndex = 4;
            this.rb2.TabStop = true;
            this.rb2.Text = "2组串联";
            this.rb2.UseVisualStyleBackColor = true;
            // 
            // rb3
            // 
            this.rb3.AutoSize = true;
            this.rb3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rb3.Location = new System.Drawing.Point(42, 96);
            this.rb3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rb3.Name = "rb3";
            this.rb3.Size = new System.Drawing.Size(155, 28);
            this.rb3.TabIndex = 5;
            this.rb3.TabStop = true;
            this.rb3.Text = "重列不串联";
            this.rb3.UseVisualStyleBackColor = true;
            // 
            // rb4
            // 
            this.rb4.AutoSize = true;
            this.rb4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rb4.Location = new System.Drawing.Point(42, 204);
            this.rb4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rb4.Name = "rb4";
            this.rb4.Size = new System.Drawing.Size(167, 28);
            this.rb4.TabIndex = 6;
            this.rb4.TabStop = true;
            this.rb4.Text = "重列2组串联";
            this.rb4.UseVisualStyleBackColor = true;
            // 
            // cb1
            // 
            this.cb1.AutoSize = true;
            this.cb1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb1.Location = new System.Drawing.Point(151, 458);
            this.cb1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cb1.Name = "cb1";
            this.cb1.Size = new System.Drawing.Size(108, 28);
            this.cb1.TabIndex = 7;
            this.cb1.Text = "默认值";
            this.cb1.UseVisualStyleBackColor = true;
            this.cb1.CheckedChanged += new System.EventHandler(this.cb1_CheckedChanged);
            // 
            // groupB1
            // 
            this.groupB1.Controls.Add(this.rb5);
            this.groupB1.Controls.Add(this.rb1);
            this.groupB1.Controls.Add(this.rb2);
            this.groupB1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupB1.Location = new System.Drawing.Point(537, 62);
            this.groupB1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupB1.Name = "groupB1";
            this.groupB1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupB1.Size = new System.Drawing.Size(225, 390);
            this.groupB1.TabIndex = 8;
            this.groupB1.TabStop = false;
            this.groupB1.Text = "串联方式选择";
            // 
            // rb5
            // 
            this.rb5.AutoSize = true;
            this.rb5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rb5.Location = new System.Drawing.Point(36, 315);
            this.rb5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rb5.Name = "rb5";
            this.rb5.Size = new System.Drawing.Size(119, 28);
            this.rb5.TabIndex = 5;
            this.rb5.TabStop = true;
            this.rb5.Text = "3组串联";
            this.rb5.UseVisualStyleBackColor = true;
            // 
            // groupB2
            // 
            this.groupB2.Controls.Add(this.rb3);
            this.groupB2.Controls.Add(this.rb4);
            this.groupB2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupB2.Location = new System.Drawing.Point(109, 62);
            this.groupB2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupB2.Name = "groupB2";
            this.groupB2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupB2.Size = new System.Drawing.Size(242, 314);
            this.groupB2.TabIndex = 9;
            this.groupB2.TabStop = false;
            this.groupB2.Text = "重列串联方式选择";
            // 
            // cb2
            // 
            this.cb2.AutoSize = true;
            this.cb2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb2.Location = new System.Drawing.Point(151, 547);
            this.cb2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cb2.Name = "cb2";
            this.cb2.Size = new System.Drawing.Size(228, 28);
            this.cb2.TabIndex = 10;
            this.cb2.Text = "将此选择设为默认";
            this.cb2.UseVisualStyleBackColor = true;
            this.cb2.CheckedChanged += new System.EventHandler(this.cb2_CheckedChanged);
            // 
            // ConnectMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(876, 655);
            this.Controls.Add(this.cb2);
            this.Controls.Add(this.groupB2);
            this.Controls.Add(this.groupB1);
            this.Controls.Add(this.cb1);
            this.Controls.Add(this.bt1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ConnectMode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "串联方式";
            this.groupB1.ResumeLayout(false);
            this.groupB1.PerformLayout();
            this.groupB2.ResumeLayout(false);
            this.groupB2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt1;
        private System.Windows.Forms.RadioButton rb1;
        private System.Windows.Forms.RadioButton rb2;
        private System.Windows.Forms.RadioButton rb3;
        private System.Windows.Forms.RadioButton rb4;
        private System.Windows.Forms.CheckBox cb1;
        private System.Windows.Forms.GroupBox groupB1;
        private System.Windows.Forms.GroupBox groupB2;
        private System.Windows.Forms.RadioButton rb5;
        private System.Windows.Forms.CheckBox cb2;
    }
}
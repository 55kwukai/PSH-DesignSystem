
namespace XzPsh
{
    partial class ModelSelection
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModelSelection));
            this.text = new System.Windows.Forms.Label();
            this.A2 = new System.Windows.Forms.CheckBox();
            this.A3 = new System.Windows.Forms.CheckBox();
            this.AA = new System.Windows.Forms.CheckBox();
            this.AB = new System.Windows.Forms.CheckBox();
            this.H2 = new System.Windows.Forms.CheckBox();
            this.AC = new System.Windows.Forms.CheckBox();
            this.AE = new System.Windows.Forms.CheckBox();
            this.bt1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // text
            // 
            this.text.AutoSize = true;
            this.text.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.text.Location = new System.Drawing.Point(218, 48);
            this.text.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.text.Name = "text";
            this.text.Size = new System.Drawing.Size(326, 31);
            this.text.TabIndex = 1;
            this.text.Text = "请选择一种机型添加到图纸中";
            // 
            // A2
            // 
            this.A2.AutoSize = true;
            this.A2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.A2.Location = new System.Drawing.Point(148, 160);
            this.A2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.A2.Name = "A2";
            this.A2.Size = new System.Drawing.Size(125, 31);
            this.A2.TabIndex = 2;
            this.A2.Text = "PSH2链条";
            this.A2.UseVisualStyleBackColor = true;
            this.A2.CheckedChanged += new System.EventHandler(this.A2_CheckedChanged);
            // 
            // A3
            // 
            this.A3.AutoSize = true;
            this.A3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.A3.Location = new System.Drawing.Point(148, 256);
            this.A3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.A3.Name = "A3";
            this.A3.Size = new System.Drawing.Size(125, 31);
            this.A3.TabIndex = 3;
            this.A3.Text = "PSH3链条";
            this.A3.UseVisualStyleBackColor = true;
            this.A3.CheckedChanged += new System.EventHandler(this.A3_CheckedChanged);
            // 
            // AA
            // 
            this.AA.AutoSize = true;
            this.AA.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AA.Location = new System.Drawing.Point(476, 160);
            this.AA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AA.Name = "AA";
            this.AA.Size = new System.Drawing.Size(161, 31);
            this.AA.TabIndex = 8;
            this.AA.Text = "PSH2-D1链条";
            this.AA.UseVisualStyleBackColor = true;
            this.AA.CheckedChanged += new System.EventHandler(this.AA_CheckedChanged);
            // 
            // AB
            // 
            this.AB.AutoSize = true;
            this.AB.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AB.Location = new System.Drawing.Point(476, 256);
            this.AB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AB.Name = "AB";
            this.AB.Size = new System.Drawing.Size(161, 31);
            this.AB.TabIndex = 9;
            this.AB.Text = "PSH3-D1链条";
            this.AB.UseVisualStyleBackColor = true;
            this.AB.CheckedChanged += new System.EventHandler(this.AB_CheckedChanged);
            // 
            // H2
            // 
            this.H2.AutoSize = true;
            this.H2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.H2.Location = new System.Drawing.Point(148, 445);
            this.H2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.H2.Name = "H2";
            this.H2.Size = new System.Drawing.Size(118, 31);
            this.H2.TabIndex = 10;
            this.H2.Text = "PJS2链条";
            this.H2.UseVisualStyleBackColor = true;
            this.H2.CheckedChanged += new System.EventHandler(this.H2_CheckedChanged);
            // 
            // AC
            // 
            this.AC.AutoSize = true;
            this.AC.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AC.Location = new System.Drawing.Point(148, 349);
            this.AC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AC.Name = "AC";
            this.AC.Size = new System.Drawing.Size(161, 31);
            this.AC.TabIndex = 11;
            this.AC.Text = "PSH4-D2链条";
            this.AC.UseVisualStyleBackColor = true;
            this.AC.CheckedChanged += new System.EventHandler(this.AC_CheckedChanged);
            // 
            // AE
            // 
            this.AE.AutoSize = true;
            this.AE.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AE.Location = new System.Drawing.Point(476, 349);
            this.AE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AE.Name = "AE";
            this.AE.Size = new System.Drawing.Size(161, 31);
            this.AE.TabIndex = 13;
            this.AE.Text = "PSH6-D2链条";
            this.AE.UseVisualStyleBackColor = true;
            this.AE.CheckedChanged += new System.EventHandler(this.AE_CheckedChanged);
            // 
            // bt1
            // 
            this.bt1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt1.Location = new System.Drawing.Point(473, 431);
            this.bt1.Name = "bt1";
            this.bt1.Size = new System.Drawing.Size(164, 57);
            this.bt1.TabIndex = 15;
            this.bt1.Text = "确认";
            this.bt1.UseVisualStyleBackColor = true;
            this.bt1.Click += new System.EventHandler(this.bt1_Click);
            // 
            // ModelSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 551);
            this.Controls.Add(this.bt1);
            this.Controls.Add(this.AE);
            this.Controls.Add(this.AC);
            this.Controls.Add(this.H2);
            this.Controls.Add(this.AB);
            this.Controls.Add(this.AA);
            this.Controls.Add(this.A3);
            this.Controls.Add(this.A2);
            this.Controls.Add(this.text);
            this.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ModelSelection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "室内机型添加";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label text;
        private System.Windows.Forms.CheckBox A2;
        private System.Windows.Forms.CheckBox A3;
        private System.Windows.Forms.CheckBox AA;
        private System.Windows.Forms.CheckBox AB;
        private System.Windows.Forms.CheckBox H2;
        private System.Windows.Forms.CheckBox AC;
        private System.Windows.Forms.CheckBox AE;
        private System.Windows.Forms.Button bt1;
    }
}

namespace XzPsh
{
    partial class ChoseForm2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChoseForm2));
            this.btnAffirm = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.radioBtn02 = new System.Windows.Forms.RadioButton();
            this.radioBtn03 = new System.Windows.Forms.RadioButton();
            this.textTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAffirm
            // 
            this.btnAffirm.Location = new System.Drawing.Point(230, 268);
            this.btnAffirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnAffirm.Name = "btnAffirm";
            this.btnAffirm.Size = new System.Drawing.Size(123, 51);
            this.btnAffirm.TabIndex = 0;
            this.btnAffirm.Text = "确认";
            this.btnAffirm.UseVisualStyleBackColor = true;
            this.btnAffirm.Click += new System.EventHandler(this.btnAffirm_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(221, 204);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(132, 28);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.Text = "设为默认";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // radioBtn02
            // 
            this.radioBtn02.AutoSize = true;
            this.radioBtn02.Location = new System.Drawing.Point(91, 130);
            this.radioBtn02.Margin = new System.Windows.Forms.Padding(4);
            this.radioBtn02.Name = "radioBtn02";
            this.radioBtn02.Size = new System.Drawing.Size(203, 28);
            this.radioBtn02.TabIndex = 2;
            this.radioBtn02.TabStop = true;
            this.radioBtn02.Text = "不共柱机型(02)";
            this.radioBtn02.UseVisualStyleBackColor = true;
            // 
            // radioBtn03
            // 
            this.radioBtn03.AutoSize = true;
            this.radioBtn03.Location = new System.Drawing.Point(322, 130);
            this.radioBtn03.Margin = new System.Windows.Forms.Padding(4);
            this.radioBtn03.Name = "radioBtn03";
            this.radioBtn03.Size = new System.Drawing.Size(179, 28);
            this.radioBtn03.TabIndex = 3;
            this.radioBtn03.TabStop = true;
            this.radioBtn03.Text = "共柱机型(03)";
            this.radioBtn03.UseVisualStyleBackColor = true;
            // 
            // textTitle
            // 
            this.textTitle.AutoSize = true;
            this.textTitle.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textTitle.Location = new System.Drawing.Point(87, 50);
            this.textTitle.Name = "textTitle";
            this.textTitle.Size = new System.Drawing.Size(447, 28);
            this.textTitle.TabIndex = 4;
            this.textTitle.Text = "请选择该区域摆放的重列车型为：";
            // 
            // ChoseForm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 343);
            this.Controls.Add(this.textTitle);
            this.Controls.Add(this.radioBtn03);
            this.Controls.Add(this.radioBtn02);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.btnAffirm);
            this.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ChoseForm2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "机型选择";
            this.Load += new System.EventHandler(this.ChoseForm1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAffirm;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.RadioButton radioBtn02;
        private System.Windows.Forms.RadioButton radioBtn03;
        private System.Windows.Forms.Label textTitle;
    }
}
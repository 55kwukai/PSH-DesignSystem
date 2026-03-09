
namespace XzPsh
{
    partial class ChoseForm1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChoseForm1));
            this.btnAffirm = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.radioBtn01 = new System.Windows.Forms.RadioButton();
            this.radioBtn04 = new System.Windows.Forms.RadioButton();
            this.textTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAffirm
            // 
            this.btnAffirm.Location = new System.Drawing.Point(207, 365);
            this.btnAffirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnAffirm.Name = "btnAffirm";
            this.btnAffirm.Size = new System.Drawing.Size(116, 49);
            this.btnAffirm.TabIndex = 0;
            this.btnAffirm.Text = "确认";
            this.btnAffirm.UseVisualStyleBackColor = true;
            this.btnAffirm.Click += new System.EventHandler(this.btnAffirm_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(207, 293);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(132, 28);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.Text = "设为默认";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // radioBtn01
            // 
            this.radioBtn01.AutoSize = true;
            this.radioBtn01.Location = new System.Drawing.Point(187, 128);
            this.radioBtn01.Margin = new System.Windows.Forms.Padding(4);
            this.radioBtn01.Name = "radioBtn01";
            this.radioBtn01.Size = new System.Drawing.Size(179, 28);
            this.radioBtn01.TabIndex = 2;
            this.radioBtn01.TabStop = true;
            this.radioBtn01.Text = "单列机型(01)";
            this.radioBtn01.UseVisualStyleBackColor = true;
            // 
            // radioBtn04
            // 
            this.radioBtn04.AutoSize = true;
            this.radioBtn04.Location = new System.Drawing.Point(187, 207);
            this.radioBtn04.Margin = new System.Windows.Forms.Padding(4);
            this.radioBtn04.Name = "radioBtn04";
            this.radioBtn04.Size = new System.Drawing.Size(203, 28);
            this.radioBtn04.TabIndex = 3;
            this.radioBtn04.TabStop = true;
            this.radioBtn04.Text = "背靠背机型(04)";
            this.radioBtn04.UseVisualStyleBackColor = true;
            // 
            // textTitle
            // 
            this.textTitle.AutoSize = true;
            this.textTitle.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textTitle.Location = new System.Drawing.Point(117, 55);
            this.textTitle.Name = "textTitle";
            this.textTitle.Size = new System.Drawing.Size(360, 28);
            this.textTitle.TabIndex = 4;
            this.textTitle.Text = "请选择该区域摆放机型为：";
            // 
            // ChoseForm1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(574, 453);
            this.Controls.Add(this.textTitle);
            this.Controls.Add(this.radioBtn04);
            this.Controls.Add(this.radioBtn01);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.btnAffirm);
            this.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ChoseForm1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "机型选择";
            this.Load += new System.EventHandler(this.ChoseForm1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAffirm;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.RadioButton radioBtn01;
        private System.Windows.Forms.RadioButton radioBtn04;
        private System.Windows.Forms.Label textTitle;
    }
}
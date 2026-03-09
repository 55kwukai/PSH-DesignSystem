
namespace XzPsh
{
    partial class ChoseForm3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChoseForm3));
            this.textTitle = new System.Windows.Forms.Label();
            this.rB1 = new System.Windows.Forms.RadioButton();
            this.rB2 = new System.Windows.Forms.RadioButton();
            this.cB1 = new System.Windows.Forms.CheckBox();
            this.btnAffirm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textTitle
            // 
            this.textTitle.AutoSize = true;
            this.textTitle.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textTitle.Location = new System.Drawing.Point(89, 78);
            this.textTitle.Name = "textTitle";
            this.textTitle.Size = new System.Drawing.Size(510, 24);
            this.textTitle.TabIndex = 5;
            this.textTitle.Text = "当前区域车位长度过长，是否摆放重列车型？";
            // 
            // rB1
            // 
            this.rB1.AutoSize = true;
            this.rB1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rB1.Location = new System.Drawing.Point(285, 157);
            this.rB1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rB1.Name = "rB1";
            this.rB1.Size = new System.Drawing.Size(50, 24);
            this.rB1.TabIndex = 6;
            this.rB1.TabStop = true;
            this.rB1.Text = "是";
            this.rB1.UseVisualStyleBackColor = true;
            // 
            // rB2
            // 
            this.rB2.AutoSize = true;
            this.rB2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rB2.Location = new System.Drawing.Point(285, 226);
            this.rB2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rB2.Name = "rB2";
            this.rB2.Size = new System.Drawing.Size(50, 24);
            this.rB2.TabIndex = 7;
            this.rB2.TabStop = true;
            this.rB2.Text = "否";
            this.rB2.UseVisualStyleBackColor = true;
            // 
            // cB1
            // 
            this.cB1.AutoSize = true;
            this.cB1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cB1.Location = new System.Drawing.Point(285, 306);
            this.cB1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cB1.Name = "cB1";
            this.cB1.Size = new System.Drawing.Size(111, 24);
            this.cB1.TabIndex = 8;
            this.cB1.Text = "设为默认";
            this.cB1.UseVisualStyleBackColor = true;
            // 
            // btnAffirm
            // 
            this.btnAffirm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAffirm.Location = new System.Drawing.Point(285, 382);
            this.btnAffirm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAffirm.Name = "btnAffirm";
            this.btnAffirm.Size = new System.Drawing.Size(115, 44);
            this.btnAffirm.TabIndex = 9;
            this.btnAffirm.Text = "确认";
            this.btnAffirm.UseVisualStyleBackColor = true;
            this.btnAffirm.Click += new System.EventHandler(this.btnAffirm_Click);
            // 
            // ChoseForm3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(701, 475);
            this.Controls.Add(this.btnAffirm);
            this.Controls.Add(this.cB1);
            this.Controls.Add(this.rB2);
            this.Controls.Add(this.rB1);
            this.Controls.Add(this.textTitle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ChoseForm3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "重列摆放";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label textTitle;
        private System.Windows.Forms.RadioButton rB1;
        private System.Windows.Forms.RadioButton rB2;
        private System.Windows.Forms.CheckBox cB1;
        private System.Windows.Forms.Button btnAffirm;
    }
}
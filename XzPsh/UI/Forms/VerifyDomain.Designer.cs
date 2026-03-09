
namespace XzPsh
{
    partial class VerifyDomain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VerifyDomain));
            this.lbl_id = new System.Windows.Forms.Label();
            this.lbl_pwd = new System.Windows.Forms.Label();
            this.btn_log = new System.Windows.Forms.Button();
            this.lbl_title = new System.Windows.Forms.Label();
            this.tb2 = new System.Windows.Forms.TextBox();
            this.tb3 = new System.Windows.Forms.TextBox();
            this.btn2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_id
            // 
            this.lbl_id.AutoSize = true;
            this.lbl_id.Location = new System.Drawing.Point(144, 182);
            this.lbl_id.Name = "lbl_id";
            this.lbl_id.Size = new System.Drawing.Size(92, 27);
            this.lbl_id.TabIndex = 1;
            this.lbl_id.Text = "用户名：";
            // 
            // lbl_pwd
            // 
            this.lbl_pwd.AutoSize = true;
            this.lbl_pwd.Location = new System.Drawing.Point(144, 281);
            this.lbl_pwd.Name = "lbl_pwd";
            this.lbl_pwd.Size = new System.Drawing.Size(72, 27);
            this.lbl_pwd.TabIndex = 2;
            this.lbl_pwd.Text = "密码：";
            // 
            // btn_log
            // 
            this.btn_log.Location = new System.Drawing.Point(437, 409);
            this.btn_log.Name = "btn_log";
            this.btn_log.Size = new System.Drawing.Size(132, 55);
            this.btn_log.TabIndex = 3;
            this.btn_log.Text = "登录";
            this.btn_log.UseVisualStyleBackColor = true;
            this.btn_log.Click += new System.EventHandler(this.btn_log_Click);
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_title.Location = new System.Drawing.Point(143, 59);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(472, 31);
            this.lbl_title.TabIndex = 4;
            this.lbl_title.Text = "西子智能—方案自动生成软件使用权限验证";
            // 
            // tb2
            // 
            this.tb2.Location = new System.Drawing.Point(298, 179);
            this.tb2.Name = "tb2";
            this.tb2.Size = new System.Drawing.Size(246, 34);
            this.tb2.TabIndex = 6;
            // 
            // tb3
            // 
            this.tb3.Location = new System.Drawing.Point(298, 278);
            this.tb3.Name = "tb3";
            this.tb3.PasswordChar = '*';
            this.tb3.Size = new System.Drawing.Size(246, 34);
            this.tb3.TabIndex = 7;
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(125, 409);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(132, 55);
            this.btn2.TabIndex = 8;
            this.btn2.Text = "退出";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // VerifyDomain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(707, 526);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.tb3);
            this.Controls.Add(this.tb2);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.btn_log);
            this.Controls.Add(this.lbl_pwd);
            this.Controls.Add(this.lbl_id);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "VerifyDomain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "使用权限验证";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_id;
        private System.Windows.Forms.Label lbl_pwd;
        private System.Windows.Forms.Button btn_log;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.TextBox tb2;
        private System.Windows.Forms.TextBox tb3;
        private System.Windows.Forms.Button btn2;
    }
}
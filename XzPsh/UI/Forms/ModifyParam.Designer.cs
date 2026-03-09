
namespace XzPsh
{
    partial class ModifyParam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModifyParam));
            this.lb_title = new System.Windows.Forms.Label();
            this.bt1 = new System.Windows.Forms.Button();
            this.bt2 = new System.Windows.Forms.Button();
            this.lb1 = new System.Windows.Forms.Label();
            this.lb_width = new System.Windows.Forms.Label();
            this.lb_weight = new System.Windows.Forms.Label();
            this.lb_height = new System.Windows.Forms.Label();
            this.lb_number = new System.Windows.Forms.Label();
            this.lb_radius = new System.Windows.Forms.Label();
            this.tb_area1 = new System.Windows.Forms.TextBox();
            this.tb_area2 = new System.Windows.Forms.TextBox();
            this.lb_qu = new System.Windows.Forms.Label();
            this.tb_height = new System.Windows.Forms.TextBox();
            this.tb_weight = new System.Windows.Forms.TextBox();
            this.lb_mm1 = new System.Windows.Forms.Label();
            this.lb_t = new System.Windows.Forms.Label();
            this.tb_width = new System.Windows.Forms.TextBox();
            this.tb_radius = new System.Windows.Forms.TextBox();
            this.lb_mm2 = new System.Windows.Forms.Label();
            this.lb_mm3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lb_title
            // 
            this.lb_title.AutoSize = true;
            this.lb_title.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_title.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lb_title.Location = new System.Drawing.Point(183, 49);
            this.lb_title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_title.Name = "lb_title";
            this.lb_title.Size = new System.Drawing.Size(225, 37);
            this.lb_title.TabIndex = 0;
            this.lb_title.Text = "统 计 参 数 修 改";
            // 
            // bt1
            // 
            this.bt1.Location = new System.Drawing.Point(56, 449);
            this.bt1.Name = "bt1";
            this.bt1.Size = new System.Drawing.Size(98, 46);
            this.bt1.TabIndex = 4;
            this.bt1.Text = "上一页";
            this.bt1.UseVisualStyleBackColor = true;
            this.bt1.Visible = false;
            this.bt1.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt2
            // 
            this.bt2.Location = new System.Drawing.Point(353, 449);
            this.bt2.Name = "bt2";
            this.bt2.Size = new System.Drawing.Size(98, 46);
            this.bt2.TabIndex = 5;
            this.bt2.Text = "下一页";
            this.bt2.UseVisualStyleBackColor = true;
            this.bt2.Click += new System.EventHandler(this.bt2_Click);
            // 
            // lb1
            // 
            this.lb1.AutoSize = true;
            this.lb1.Location = new System.Drawing.Point(253, 126);
            this.lb1.Margin = new System.Windows.Forms.Padding(55, 15, 3, 0);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(64, 31);
            this.lb1.TabIndex = 6;
            this.lb1.Text = "区—";
            // 
            // lb_width
            // 
            this.lb_width.AutoSize = true;
            this.lb_width.Location = new System.Drawing.Point(83, 319);
            this.lb_width.Margin = new System.Windows.Forms.Padding(20, 15, 3, 0);
            this.lb_width.Name = "lb_width";
            this.lb_width.Size = new System.Drawing.Size(134, 31);
            this.lb_width.TabIndex = 5;
            this.lb_width.Text = "边梁宽度：";
            // 
            // lb_weight
            // 
            this.lb_weight.AutoSize = true;
            this.lb_weight.Location = new System.Drawing.Point(96, 256);
            this.lb_weight.Margin = new System.Windows.Forms.Padding(37, 15, 3, 0);
            this.lb_weight.Name = "lb_weight";
            this.lb_weight.Size = new System.Drawing.Size(86, 31);
            this.lb_weight.TabIndex = 4;
            this.lb_weight.Text = "载重：";
            // 
            // lb_height
            // 
            this.lb_height.AutoSize = true;
            this.lb_height.Location = new System.Drawing.Point(96, 193);
            this.lb_height.Margin = new System.Windows.Forms.Padding(37, 15, 3, 0);
            this.lb_height.Name = "lb_height";
            this.lb_height.Size = new System.Drawing.Size(86, 31);
            this.lb_height.TabIndex = 2;
            this.lb_height.Text = "车高：";
            this.lb_height.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_number
            // 
            this.lb_number.AutoSize = true;
            this.lb_number.Location = new System.Drawing.Point(96, 126);
            this.lb_number.Margin = new System.Windows.Forms.Padding(37, 15, 3, 0);
            this.lb_number.Name = "lb_number";
            this.lb_number.Size = new System.Drawing.Size(86, 31);
            this.lb_number.TabIndex = 1;
            this.lb_number.Text = "区号：";
            this.lb_number.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_radius
            // 
            this.lb_radius.AutoSize = true;
            this.lb_radius.Location = new System.Drawing.Point(83, 383);
            this.lb_radius.Margin = new System.Windows.Forms.Padding(20, 15, 3, 0);
            this.lb_radius.Name = "lb_radius";
            this.lb_radius.Size = new System.Drawing.Size(134, 31);
            this.lb_radius.TabIndex = 3;
            this.lb_radius.Text = "车板内径：";
            this.lb_radius.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tb_area1
            // 
            this.tb_area1.Location = new System.Drawing.Point(188, 123);
            this.tb_area1.Name = "tb_area1";
            this.tb_area1.Size = new System.Drawing.Size(48, 39);
            this.tb_area1.TabIndex = 7;
            this.tb_area1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_area1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_area1_KeyPress);
            // 
            // tb_area2
            // 
            this.tb_area2.Location = new System.Drawing.Point(322, 123);
            this.tb_area2.Name = "tb_area2";
            this.tb_area2.Size = new System.Drawing.Size(48, 39);
            this.tb_area2.TabIndex = 8;
            this.tb_area2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_area2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_area2_KeyPress);
            // 
            // lb_qu
            // 
            this.lb_qu.AutoSize = true;
            this.lb_qu.Location = new System.Drawing.Point(392, 126);
            this.lb_qu.Name = "lb_qu";
            this.lb_qu.Size = new System.Drawing.Size(38, 31);
            this.lb_qu.TabIndex = 9;
            this.lb_qu.Text = "区";
            // 
            // tb_height
            // 
            this.tb_height.Location = new System.Drawing.Point(219, 190);
            this.tb_height.Name = "tb_height";
            this.tb_height.Size = new System.Drawing.Size(129, 39);
            this.tb_height.TabIndex = 10;
            this.tb_height.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_height.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_height_KeyPress);
            this.tb_height.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tb_height_MouseDown);
            // 
            // tb_weight
            // 
            this.tb_weight.Location = new System.Drawing.Point(219, 253);
            this.tb_weight.Name = "tb_weight";
            this.tb_weight.Size = new System.Drawing.Size(129, 39);
            this.tb_weight.TabIndex = 11;
            this.tb_weight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_weight.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_weight_KeyPress);
            this.tb_weight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tb_weight_MouseDown);
            // 
            // lb_mm1
            // 
            this.lb_mm1.AutoSize = true;
            this.lb_mm1.Location = new System.Drawing.Point(364, 193);
            this.lb_mm1.Name = "lb_mm1";
            this.lb_mm1.Size = new System.Drawing.Size(58, 31);
            this.lb_mm1.TabIndex = 12;
            this.lb_mm1.Text = "mm";
            // 
            // lb_t
            // 
            this.lb_t.AutoSize = true;
            this.lb_t.Location = new System.Drawing.Point(380, 256);
            this.lb_t.Name = "lb_t";
            this.lb_t.Size = new System.Drawing.Size(23, 31);
            this.lb_t.TabIndex = 13;
            this.lb_t.Text = "t";
            // 
            // tb_width
            // 
            this.tb_width.Location = new System.Drawing.Point(219, 319);
            this.tb_width.Name = "tb_width";
            this.tb_width.Size = new System.Drawing.Size(129, 39);
            this.tb_width.TabIndex = 14;
            this.tb_width.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_width.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_width_KeyPress);
            this.tb_width.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tb_width_MouseDown);
            // 
            // tb_radius
            // 
            this.tb_radius.Location = new System.Drawing.Point(219, 376);
            this.tb_radius.Name = "tb_radius";
            this.tb_radius.Size = new System.Drawing.Size(129, 39);
            this.tb_radius.TabIndex = 15;
            this.tb_radius.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_radius.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_radius_KeyPress);
            this.tb_radius.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tb_radius_MouseDown);
            // 
            // lb_mm2
            // 
            this.lb_mm2.AutoSize = true;
            this.lb_mm2.Location = new System.Drawing.Point(364, 319);
            this.lb_mm2.Name = "lb_mm2";
            this.lb_mm2.Size = new System.Drawing.Size(58, 31);
            this.lb_mm2.TabIndex = 16;
            this.lb_mm2.Text = "mm";
            // 
            // lb_mm3
            // 
            this.lb_mm3.AutoSize = true;
            this.lb_mm3.Location = new System.Drawing.Point(364, 379);
            this.lb_mm3.Name = "lb_mm3";
            this.lb_mm3.Size = new System.Drawing.Size(58, 31);
            this.lb_mm3.TabIndex = 17;
            this.lb_mm3.Text = "mm";
            // 
            // ModifyParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(527, 532);
            this.Controls.Add(this.lb_mm3);
            this.Controls.Add(this.lb_mm2);
            this.Controls.Add(this.tb_radius);
            this.Controls.Add(this.tb_width);
            this.Controls.Add(this.lb_t);
            this.Controls.Add(this.lb_mm1);
            this.Controls.Add(this.tb_weight);
            this.Controls.Add(this.tb_height);
            this.Controls.Add(this.lb_qu);
            this.Controls.Add(this.tb_area2);
            this.Controls.Add(this.tb_area1);
            this.Controls.Add(this.lb1);
            this.Controls.Add(this.lb_radius);
            this.Controls.Add(this.bt2);
            this.Controls.Add(this.lb_width);
            this.Controls.Add(this.lb_weight);
            this.Controls.Add(this.lb_height);
            this.Controls.Add(this.lb_number);
            this.Controls.Add(this.bt1);
            this.Controls.Add(this.lb_title);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "ModifyParam";
            this.Text = "统计参数修改";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_title;
        private System.Windows.Forms.Button bt1;
        private System.Windows.Forms.Button bt2;
        private System.Windows.Forms.Label lb1;
        private System.Windows.Forms.Label lb_width;
        private System.Windows.Forms.Label lb_weight;
        private System.Windows.Forms.Label lb_height;
        private System.Windows.Forms.Label lb_number;
        private System.Windows.Forms.Label lb_radius;
        private System.Windows.Forms.TextBox tb_area1;
        private System.Windows.Forms.TextBox tb_area2;
        private System.Windows.Forms.Label lb_qu;
        private System.Windows.Forms.TextBox tb_height;
        private System.Windows.Forms.TextBox tb_weight;
        private System.Windows.Forms.Label lb_mm1;
        private System.Windows.Forms.Label lb_t;
        private System.Windows.Forms.TextBox tb_width;
        private System.Windows.Forms.TextBox tb_radius;
        private System.Windows.Forms.Label lb_mm2;
        private System.Windows.Forms.Label lb_mm3;
    }
}
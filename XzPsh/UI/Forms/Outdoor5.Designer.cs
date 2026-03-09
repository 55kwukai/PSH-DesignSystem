
namespace XzPsh
{
    partial class Outdoor5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Outdoor5));
            this.bt = new System.Windows.Forms.Button();
            this.lbox = new System.Windows.Forms.ListBox();
            this.lb1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // bt
            // 
            this.bt.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.bt.Location = new System.Drawing.Point(165, 348);
            this.bt.Name = "bt";
            this.bt.Size = new System.Drawing.Size(139, 50);
            this.bt.TabIndex = 0;
            this.bt.Text = "确认";
            this.bt.UseVisualStyleBackColor = true;
            this.bt.Click += new System.EventHandler(this.bt_Click);
            // 
            // lbox
            // 
            this.lbox.FormattingEnabled = true;
            this.lbox.ItemHeight = 20;
            this.lbox.Location = new System.Drawing.Point(108, 97);
            this.lbox.Name = "lbox";
            this.lbox.Size = new System.Drawing.Size(266, 204);
            this.lbox.TabIndex = 1;
            // 
            // lb1
            // 
            this.lb1.AutoSize = true;
            this.lb1.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb1.Location = new System.Drawing.Point(104, 37);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(298, 24);
            this.lb1.TabIndex = 2;
            this.lb1.Text = "请选择一个室外默认车型：";
            // 
            // Outdoor5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 429);
            this.Controls.Add(this.lb1);
            this.Controls.Add(this.lbox);
            this.Controls.Add(this.bt);
            this.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Outdoor5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "默认车型选择";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Outdoor5_FormClosing);
            this.Load += new System.EventHandler(this.Outdoor5_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt;
        private System.Windows.Forms.ListBox lbox;
        private System.Windows.Forms.Label lb1;
    }
}
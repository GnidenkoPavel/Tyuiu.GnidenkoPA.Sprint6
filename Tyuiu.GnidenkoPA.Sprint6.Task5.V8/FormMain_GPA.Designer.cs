namespace Tyuiu.GnidenkoPA.Sprint6.Task5.V8
{
    partial class FormMain_GPA
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_GPA));
            this.menuStrip_GPA = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem_GPA = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem_GPA = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem_GPA = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem_GPA = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip_GPA = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonLoad_GPA = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonNegative_GPA = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonChart_GPA = new System.Windows.Forms.ToolStripButton();
            this.splitContainer_GPA = new System.Windows.Forms.SplitContainer();
            this.dataGridViewAll_GPA = new System.Windows.Forms.DataGridView();
            this.dataGridViewNegative_GPA = new System.Windows.Forms.DataGridView();
            this.chart_GPA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.statusStrip_GPA = new System.Windows.Forms.StatusStrip();
            this.statusLabel_GPA = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.menuStrip_GPA.SuspendLayout();
            this.toolStrip_GPA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_GPA)).BeginInit();
            this.splitContainer_GPA.Panel1.SuspendLayout();
            this.splitContainer_GPA.Panel2.SuspendLayout();
            this.splitContainer_GPA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAll_GPA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNegative_GPA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_GPA)).BeginInit();
            this.statusStrip_GPA.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip_GPA
            // 
            this.menuStrip_GPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem_GPA,
            this.helpToolStripMenuItem_GPA});
            this.menuStrip_GPA.Location = new System.Drawing.Point(0, 0);
            this.menuStrip_GPA.Name = "menuStrip_GPA";
            this.menuStrip_GPA.Size = new System.Drawing.Size(984, 24);
            this.menuStrip_GPA.TabIndex = 0;
            // 
            // fileToolStripMenuItem_GPA
            // 
            this.fileToolStripMenuItem_GPA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem_GPA});
            this.fileToolStripMenuItem_GPA.Name = "fileToolStripMenuItem_GPA";
            this.fileToolStripMenuItem_GPA.Size = new System.Drawing.Size(48, 20);
            this.fileToolStripMenuItem_GPA.Text = "Файл";
            // 
            // exitToolStripMenuItem_GPA
            // 
            this.exitToolStripMenuItem_GPA.Name = "exitToolStripMenuItem_GPA";
            this.exitToolStripMenuItem_GPA.Size = new System.Drawing.Size(109, 22);
            this.exitToolStripMenuItem_GPA.Text = "Выход";
            this.exitToolStripMenuItem_GPA.Click += new System.EventHandler(this.exitToolStripMenuItem_GPA_Click);
            // 
            // helpToolStripMenuItem_GPA
            // 
            this.helpToolStripMenuItem_GPA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem_GPA});
            this.helpToolStripMenuItem_GPA.Name = "helpToolStripMenuItem_GPA";
            this.helpToolStripMenuItem_GPA.Size = new System.Drawing.Size(65, 20);
            this.helpToolStripMenuItem_GPA.Text = "Справка";
            // 
            // aboutToolStripMenuItem_GPA
            // 
            this.aboutToolStripMenuItem_GPA.Name = "aboutToolStripMenuItem_GPA";
            this.aboutToolStripMenuItem_GPA.Size = new System.Drawing.Size(149, 22);
            this.aboutToolStripMenuItem_GPA.Text = "О программе";
            this.aboutToolStripMenuItem_GPA.Click += new System.EventHandler(this.aboutToolStripMenuItem_GPA_Click);
            // 
            // toolStrip_GPA
            // 
            this.toolStrip_GPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonLoad_GPA,
            this.toolStripButtonNegative_GPA,
            this.toolStripButtonChart_GPA,
            this.toolStripButton1});
            this.toolStrip_GPA.Location = new System.Drawing.Point(0, 24);
            this.toolStrip_GPA.Name = "toolStrip_GPA";
            this.toolStrip_GPA.Size = new System.Drawing.Size(984, 25);
            this.toolStrip_GPA.TabIndex = 1;
            // 
            // toolStripButtonLoad_GPA
            // 
            this.toolStripButtonLoad_GPA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonLoad_GPA.Name = "toolStripButtonLoad_GPA";
            this.toolStripButtonLoad_GPA.Size = new System.Drawing.Size(65, 22);
            this.toolStripButtonLoad_GPA.Text = "Загрузить";
            this.toolStripButtonLoad_GPA.ToolTipText = "Загрузить данные из файла";
            this.toolStripButtonLoad_GPA.Click += new System.EventHandler(this.toolStripButtonLoad_GPA_Click);
            // 
            // toolStripButtonNegative_GPA
            // 
            this.toolStripButtonNegative_GPA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonNegative_GPA.Name = "toolStripButtonNegative_GPA";
            this.toolStripButtonNegative_GPA.Size = new System.Drawing.Size(98, 22);
            this.toolStripButtonNegative_GPA.Text = "Отрицательные";
            this.toolStripButtonNegative_GPA.ToolTipText = "Показать только отрицательные числа";
            this.toolStripButtonNegative_GPA.Click += new System.EventHandler(this.toolStripButtonNegative_GPA_Click);
            // 
            // toolStripButtonChart_GPA
            // 
            this.toolStripButtonChart_GPA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonChart_GPA.Name = "toolStripButtonChart_GPA";
            this.toolStripButtonChart_GPA.Size = new System.Drawing.Size(74, 22);
            this.toolStripButtonChart_GPA.Text = "Диаграмма";
            this.toolStripButtonChart_GPA.ToolTipText = "Построить диаграмму по отрицательным числам";
            this.toolStripButtonChart_GPA.Click += new System.EventHandler(this.toolStripButtonChart_GPA_Click);
            // 
            // splitContainer_GPA
            // 
            this.splitContainer_GPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer_GPA.Location = new System.Drawing.Point(0, 49);
            this.splitContainer_GPA.Name = "splitContainer_GPA";
            // 
            // splitContainer_GPA.Panel1
            // 
            this.splitContainer_GPA.Panel1.Controls.Add(this.dataGridViewAll_GPA);
            // 
            // splitContainer_GPA.Panel2
            // 
            this.splitContainer_GPA.Panel2.Controls.Add(this.dataGridViewNegative_GPA);
            this.splitContainer_GPA.Panel2.Controls.Add(this.chart_GPA);
            this.splitContainer_GPA.Size = new System.Drawing.Size(984, 489);
            this.splitContainer_GPA.SplitterDistance = 328;
            this.splitContainer_GPA.TabIndex = 2;
            // 
            // dataGridViewAll_GPA
            // 
            this.dataGridViewAll_GPA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAll_GPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewAll_GPA.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewAll_GPA.Name = "dataGridViewAll_GPA";
            this.dataGridViewAll_GPA.ReadOnly = true;
            this.dataGridViewAll_GPA.Size = new System.Drawing.Size(328, 489);
            this.dataGridViewAll_GPA.TabIndex = 0;
            // 
            // dataGridViewNegative_GPA
            // 
            this.dataGridViewNegative_GPA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNegative_GPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewNegative_GPA.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewNegative_GPA.Name = "dataGridViewNegative_GPA";
            this.dataGridViewNegative_GPA.ReadOnly = true;
            this.dataGridViewNegative_GPA.Size = new System.Drawing.Size(652, 300);
            this.dataGridViewNegative_GPA.TabIndex = 0;
            // 
            // chart_GPA
            // 
            chartArea1.Name = "ChartArea1";
            this.chart_GPA.ChartAreas.Add(chartArea1);
            this.chart_GPA.Dock = System.Windows.Forms.DockStyle.Bottom;
            legend1.Name = "Legend1";
            this.chart_GPA.Legends.Add(legend1);
            this.chart_GPA.Location = new System.Drawing.Point(0, 300);
            this.chart_GPA.Name = "chart_GPA";
            this.chart_GPA.Size = new System.Drawing.Size(652, 189);
            this.chart_GPA.TabIndex = 1;
            this.chart_GPA.Text = "chart1";
            // 
            // statusStrip_GPA
            // 
            this.statusStrip_GPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel_GPA});
            this.statusStrip_GPA.Location = new System.Drawing.Point(0, 538);
            this.statusStrip_GPA.Name = "statusStrip_GPA";
            this.statusStrip_GPA.Size = new System.Drawing.Size(984, 22);
            this.statusStrip_GPA.TabIndex = 3;
            // 
            // statusLabel_GPA
            // 
            this.statusLabel_GPA.Name = "statusLabel_GPA";
            this.statusLabel_GPA.Size = new System.Drawing.Size(0, 17);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // FormMain_GPA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 560);
            this.Controls.Add(this.splitContainer_GPA);
            this.Controls.Add(this.statusStrip_GPA);
            this.Controls.Add(this.toolStrip_GPA);
            this.Controls.Add(this.menuStrip_GPA);
            this.MainMenuStrip = this.menuStrip_GPA;
            this.Name = "FormMain_GPA";
            this.Text = "Спринт 6 | Задание 5 | Вариант 8 | Гниденко П.А.";
            this.menuStrip_GPA.ResumeLayout(false);
            this.menuStrip_GPA.PerformLayout();
            this.toolStrip_GPA.ResumeLayout(false);
            this.toolStrip_GPA.PerformLayout();
            this.splitContainer_GPA.Panel1.ResumeLayout(false);
            this.splitContainer_GPA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_GPA)).EndInit();
            this.splitContainer_GPA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAll_GPA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNegative_GPA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_GPA)).EndInit();
            this.statusStrip_GPA.ResumeLayout(false);
            this.statusStrip_GPA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip_GPA;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem_GPA;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem_GPA;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem_GPA;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem_GPA;
        private System.Windows.Forms.ToolStrip toolStrip_GPA;
        private System.Windows.Forms.ToolStripButton toolStripButtonLoad_GPA;
        private System.Windows.Forms.ToolStripButton toolStripButtonNegative_GPA;
        private System.Windows.Forms.ToolStripButton toolStripButtonChart_GPA;
        private System.Windows.Forms.SplitContainer splitContainer_GPA;
        private System.Windows.Forms.DataGridView dataGridViewAll_GPA;
        private System.Windows.Forms.DataGridView dataGridViewNegative_GPA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_GPA;
        private System.Windows.Forms.StatusStrip statusStrip_GPA;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel_GPA;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
    }
}
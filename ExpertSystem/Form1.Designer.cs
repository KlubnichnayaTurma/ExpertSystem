namespace ExpertSystem
{
    partial class ExpertSystemForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.открытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьКакToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.утвержденияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.проверкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.стартToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPropositions = new System.Windows.Forms.TabPage();
            this.tabOutcome = new System.Windows.Forms.TabPage();
            this.propositionsGrid = new System.Windows.Forms.DataGridView();
            this.Proposition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Valid = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Outcome2 = new System.Windows.Forms.TextBox();
            this.Outcome1 = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPropositions.SuspendLayout();
            this.tabOutcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.propositionsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.утвержденияToolStripMenuItem,
            this.проверкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.открытьToolStripMenuItem,
            this.сохранитьToolStripMenuItem,
            this.сохранитьКакToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьToolStripMenuItem
            // 
            this.открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            this.открытьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.открытьToolStripMenuItem.Text = "Открыть";
            // 
            // сохранитьToolStripMenuItem
            // 
            this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.сохранитьToolStripMenuItem.Text = "Сохранить";
            // 
            // сохранитьКакToolStripMenuItem
            // 
            this.сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
            this.сохранитьКакToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.сохранитьКакToolStripMenuItem.Text = "Сохранить как";
            // 
            // утвержденияToolStripMenuItem
            // 
            this.утвержденияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавитьToolStripMenuItem});
            this.утвержденияToolStripMenuItem.Name = "утвержденияToolStripMenuItem";
            this.утвержденияToolStripMenuItem.Size = new System.Drawing.Size(91, 20);
            this.утвержденияToolStripMenuItem.Text = "Утверждения";
            // 
            // добавитьToolStripMenuItem
            // 
            this.добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            this.добавитьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.добавитьToolStripMenuItem.Text = "Добавить";
            // 
            // проверкаToolStripMenuItem
            // 
            this.проверкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.стартToolStripMenuItem});
            this.проверкаToolStripMenuItem.Name = "проверкаToolStripMenuItem";
            this.проверкаToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.проверкаToolStripMenuItem.Text = "Проверка";
            // 
            // стартToolStripMenuItem
            // 
            this.стартToolStripMenuItem.Name = "стартToolStripMenuItem";
            this.стартToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.стартToolStripMenuItem.Text = "Старт";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPropositions);
            this.tabControl.Controls.Add(this.tabOutcome);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 24);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(800, 426);
            this.tabControl.TabIndex = 1;
            // 
            // tabPropositions
            // 
            this.tabPropositions.Controls.Add(this.propositionsGrid);
            this.tabPropositions.Location = new System.Drawing.Point(4, 22);
            this.tabPropositions.Name = "tabPropositions";
            this.tabPropositions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPropositions.Size = new System.Drawing.Size(792, 400);
            this.tabPropositions.TabIndex = 0;
            this.tabPropositions.Text = "Утверждения";
            this.tabPropositions.UseVisualStyleBackColor = true;
            // 
            // tabOutcome
            // 
            this.tabOutcome.Controls.Add(this.Outcome1);
            this.tabOutcome.Controls.Add(this.Outcome2);
            this.tabOutcome.Controls.Add(this.label2);
            this.tabOutcome.Controls.Add(this.label1);
            this.tabOutcome.Location = new System.Drawing.Point(4, 22);
            this.tabOutcome.Name = "tabOutcome";
            this.tabOutcome.Padding = new System.Windows.Forms.Padding(3);
            this.tabOutcome.Size = new System.Drawing.Size(792, 400);
            this.tabOutcome.TabIndex = 1;
            this.tabOutcome.Text = "Исходы";
            this.tabOutcome.UseVisualStyleBackColor = true;
            // 
            // propositionsGrid
            // 
            this.propositionsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.propositionsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Proposition,
            this.Valid});
            this.propositionsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propositionsGrid.Location = new System.Drawing.Point(3, 3);
            this.propositionsGrid.Name = "propositionsGrid";
            this.propositionsGrid.Size = new System.Drawing.Size(786, 394);
            this.propositionsGrid.TabIndex = 0;
            // 
            // Proposition
            // 
            this.Proposition.HeaderText = "Утверждение";
            this.Proposition.Name = "Proposition";
            // 
            // Valid
            // 
            this.Valid.HeaderText = "Действительно";
            this.Valid.Name = "Valid";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Исход №1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(158, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Исход №2";
            // 
            // Outcome2
            // 
            this.Outcome2.Location = new System.Drawing.Point(161, 39);
            this.Outcome2.Name = "Outcome2";
            this.Outcome2.Size = new System.Drawing.Size(100, 20);
            this.Outcome2.TabIndex = 2;
            // 
            // Outcome1
            // 
            this.Outcome1.Location = new System.Drawing.Point(27, 39);
            this.Outcome1.Name = "Outcome1";
            this.Outcome1.Size = new System.Drawing.Size(100, 20);
            this.Outcome1.TabIndex = 3;
            // 
            // ExpertSystemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ExpertSystemForm";
            this.Text = "Form1";
            //this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabPropositions.ResumeLayout(false);
            this.tabOutcome.ResumeLayout(false);
            this.tabOutcome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.propositionsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem открытьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьКакToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem утвержденияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem проверкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem стартToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPropositions;
        private System.Windows.Forms.TabPage tabOutcome;
        private System.Windows.Forms.DataGridView propositionsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Proposition;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Valid;
        private System.Windows.Forms.TextBox Outcome1;
        private System.Windows.Forms.TextBox Outcome2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}


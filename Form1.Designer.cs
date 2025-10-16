namespace ToDoList
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.TaskBox = new System.Windows.Forms.TextBox();
            this.DiscriptionBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.changeTaskButton = new System.Windows.Forms.Button();
            this.saveTaskButton = new System.Windows.Forms.Button();
            this.tasksGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tasksGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(914, 37);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Задачи:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // TaskBox
            // 
            this.TaskBox.Location = new System.Drawing.Point(20, 110);
            this.TaskBox.Name = "TaskBox";
            this.TaskBox.Size = new System.Drawing.Size(413, 34);
            this.TaskBox.TabIndex = 1;
            // 
            // DiscriptionBox
            // 
            this.DiscriptionBox.Location = new System.Drawing.Point(20, 183);
            this.DiscriptionBox.Name = "DiscriptionBox";
            this.DiscriptionBox.Size = new System.Drawing.Size(413, 34);
            this.DiscriptionBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1082, 34);
            this.label2.TabIndex = 3;
            this.label2.Text = "Описание задачи:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(23, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1082, 34);
            this.label3.TabIndex = 4;
            this.label3.Text = "Задача:";
            // 
            // changeTaskButton
            // 
            this.changeTaskButton.Location = new System.Drawing.Point(20, 237);
            this.changeTaskButton.Name = "changeTaskButton";
            this.changeTaskButton.Size = new System.Drawing.Size(270, 34);
            this.changeTaskButton.TabIndex = 6;
            this.changeTaskButton.Text = "Изменить";
            this.changeTaskButton.UseVisualStyleBackColor = true;
            this.changeTaskButton.Click += new System.EventHandler(this.changeTaskButton_Click);
            // 
            // saveTaskButton
            // 
            this.saveTaskButton.Location = new System.Drawing.Point(20, 277);
            this.saveTaskButton.Name = "saveTaskButton";
            this.saveTaskButton.Size = new System.Drawing.Size(270, 34);
            this.saveTaskButton.TabIndex = 8;
            this.saveTaskButton.Text = "Сохранить";
            this.saveTaskButton.UseVisualStyleBackColor = true;
            this.saveTaskButton.Click += new System.EventHandler(this.saveTaskButton_Click);
            // 
            // tasksGrid
            // 
            this.tasksGrid.AllowUserToAddRows = false;
            this.tasksGrid.AllowUserToResizeColumns = false;
            this.tasksGrid.AllowUserToResizeRows = false;
            this.tasksGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tasksGrid.BackgroundColor = System.Drawing.Color.White;
            this.tasksGrid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            this.tasksGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tasksGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tasksGrid.Location = new System.Drawing.Point(516, 106);
            this.tasksGrid.Name = "tasksGrid";
            this.tasksGrid.ReadOnly = true;
            this.tasksGrid.RowHeadersWidth = 51;
            this.tasksGrid.RowTemplate.Height = 24;
            this.tasksGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tasksGrid.Size = new System.Drawing.Size(885, 542);
            this.tasksGrid.TabIndex = 9;
            this.tasksGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tasksGrid_CellClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1413, 660);
            this.Controls.Add(this.tasksGrid);
            this.Controls.Add(this.saveTaskButton);
            this.Controls.Add(this.changeTaskButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DiscriptionBox);
            this.Controls.Add(this.TaskBox);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "Form1";
            this.Text = "To do list";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tasksGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.TextBox TaskBox;
        private System.Windows.Forms.TextBox DiscriptionBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button saveTaskButton;
        private System.Windows.Forms.Button changeTaskButton;
        private System.Windows.Forms.DataGridView tasksGrid;
    }
}


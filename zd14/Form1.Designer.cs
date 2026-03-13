namespace zd14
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
            this.lstConsole = new System.Windows.Forms.ListBox();
            this.txtTitleInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.txtPagesInput = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstConsole
            // 
            this.lstConsole.Font = new System.Drawing.Font("Courier New", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstConsole.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lstConsole.FormattingEnabled = true;
            this.lstConsole.ItemHeight = 16;
            this.lstConsole.Location = new System.Drawing.Point(26, 165);
            this.lstConsole.Name = "lstConsole";
            this.lstConsole.Size = new System.Drawing.Size(277, 132);
            this.lstConsole.TabIndex = 27;
            // 
            // txtTitleInput
            // 
            this.txtTitleInput.Location = new System.Drawing.Point(258, 26);
            this.txtTitleInput.Name = "txtTitleInput";
            this.txtTitleInput.Size = new System.Drawing.Size(135, 22);
            this.txtTitleInput.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(23, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 18);
            this.label1.TabIndex = 24;
            this.label1.Text = "Введите название:";
            // 
            // btnAddBook
            // 
            this.btnAddBook.BackColor = System.Drawing.Color.Pink;
            this.btnAddBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddBook.ForeColor = System.Drawing.Color.Crimson;
            this.btnAddBook.Location = new System.Drawing.Point(26, 113);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(135, 32);
            this.btnAddBook.TabIndex = 23;
            this.btnAddBook.Text = "Добавить";
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // txtPagesInput
            // 
            this.txtPagesInput.Location = new System.Drawing.Point(258, 69);
            this.txtPagesInput.Name = "txtPagesInput";
            this.txtPagesInput.Size = new System.Drawing.Size(135, 22);
            this.txtPagesInput.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(23, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(199, 18);
            this.label2.TabIndex = 28;
            this.label2.Text = "Введите кол-во страниц";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::zd14.Properties.Resources._64269e19092f72ee71316d9d916e86a7;
            this.ClientSize = new System.Drawing.Size(460, 339);
            this.Controls.Add(this.txtPagesInput);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lstConsole);
            this.Controls.Add(this.txtTitleInput);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAddBook);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstConsole;
        private System.Windows.Forms.TextBox txtTitleInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.TextBox txtPagesInput;
        private System.Windows.Forms.Label label2;
    }
}


namespace Colloc
{
    partial class Notes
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
            this.заметкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.labelText = new System.Windows.Forms.Label();
            this.textBoxNote = new System.Windows.Forms.TextBox();
            this.checkBoxImportant = new System.Windows.Forms.CheckBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.checkBoxOnlyImportant = new System.Windows.Forms.CheckBox();
            this.buttonSort = new System.Windows.Forms.Button();
            this.buttonFont = new System.Windows.Forms.Button();
            this.buttonColor = new System.Windows.Forms.Button();
            this.listBoxNotes = new System.Windows.Forms.ListBox();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.labelStart = new System.Windows.Forms.Label();
            this.fontDialog = new System.Windows.Forms.FontDialog();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.заметкиToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(638, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // заметкиToolStripMenuItem
            // 
            this.заметкиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ClearToolStripMenuItem});
            this.заметкиToolStripMenuItem.Name = "заметкиToolStripMenuItem";
            this.заметкиToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.заметкиToolStripMenuItem.Text = "Заметки";
            // 
            // ClearToolStripMenuItem
            // 
            this.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem";
            this.ClearToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.ClearToolStripMenuItem.Text = "Очистить";
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AboutПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // AboutПрограммеToolStripMenuItem
            // 
            this.AboutПрограммеToolStripMenuItem.Name = "AboutПрограммеToolStripMenuItem";
            this.AboutПрограммеToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.AboutПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // labelText
            // 
            this.labelText.AutoSize = true;
            this.labelText.Location = new System.Drawing.Point(94, 63);
            this.labelText.Name = "labelText";
            this.labelText.Size = new System.Drawing.Size(83, 13);
            this.labelText.TabIndex = 1;
            this.labelText.Text = "Текст заметки";
            // 
            // textBoxNote
            // 
            this.textBoxNote.Location = new System.Drawing.Point(54, 79);
            this.textBoxNote.Multiline = true;
            this.textBoxNote.Name = "textBoxNote";
            this.textBoxNote.Size = new System.Drawing.Size(370, 202);
            this.textBoxNote.TabIndex = 2;
            // 
            // checkBoxImportant
            // 
            this.checkBoxImportant.AutoSize = true;
            this.checkBoxImportant.Location = new System.Drawing.Point(501, 79);
            this.checkBoxImportant.Name = "checkBoxImportant";
            this.checkBoxImportant.Size = new System.Drawing.Size(65, 17);
            this.checkBoxImportant.TabIndex = 3;
            this.checkBoxImportant.Text = "Важная";
            this.checkBoxImportant.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(501, 112);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd.TabIndex = 4;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            // 
            // checkBoxOnlyImportant
            // 
            this.checkBoxOnlyImportant.AutoSize = true;
            this.checkBoxOnlyImportant.Location = new System.Drawing.Point(75, 288);
            this.checkBoxOnlyImportant.Name = "checkBoxOnlyImportant";
            this.checkBoxOnlyImportant.Size = new System.Drawing.Size(106, 17);
            this.checkBoxOnlyImportant.TabIndex = 5;
            this.checkBoxOnlyImportant.Text = "Только важные";
            this.checkBoxOnlyImportant.UseVisualStyleBackColor = true;
            // 
            // buttonSort
            // 
            this.buttonSort.Location = new System.Drawing.Point(187, 288);
            this.buttonSort.Name = "buttonSort";
            this.buttonSort.Size = new System.Drawing.Size(156, 23);
            this.buttonSort.TabIndex = 6;
            this.buttonSort.Text = "Сортировать по алфавиту";
            this.buttonSort.UseVisualStyleBackColor = true;
            // 
            // buttonFont
            // 
            this.buttonFont.Location = new System.Drawing.Point(349, 288);
            this.buttonFont.Name = "buttonFont";
            this.buttonFont.Size = new System.Drawing.Size(75, 23);
            this.buttonFont.TabIndex = 7;
            this.buttonFont.Text = "Шрифт...";
            this.buttonFont.UseVisualStyleBackColor = true;
            // 
            // buttonColor
            // 
            this.buttonColor.Location = new System.Drawing.Point(430, 288);
            this.buttonColor.Name = "buttonColor";
            this.buttonColor.Size = new System.Drawing.Size(75, 23);
            this.buttonColor.TabIndex = 8;
            this.buttonColor.Text = "Цвет...";
            this.buttonColor.UseVisualStyleBackColor = true;
            // 
            // listBoxNotes
            // 
            this.listBoxNotes.FormattingEnabled = true;
            this.listBoxNotes.Location = new System.Drawing.Point(54, 341);
            this.listBoxNotes.Name = "listBoxNotes";
            this.listBoxNotes.Size = new System.Drawing.Size(383, 212);
            this.listBoxNotes.TabIndex = 9;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(491, 375);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(75, 23);
            this.buttonDelete.TabIndex = 10;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(75, 579);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(154, 13);
            this.labelStart.TabIndex = 11;
            this.labelStart.Text = "Всего заметок 0 Показано 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 682);
            this.Controls.Add(this.labelStart);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.listBoxNotes);
            this.Controls.Add(this.buttonColor);
            this.Controls.Add(this.buttonFont);
            this.Controls.Add(this.buttonSort);
            this.Controls.Add(this.checkBoxOnlyImportant);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.checkBoxImportant);
            this.Controls.Add(this.textBoxNote);
            this.Controls.Add(this.labelText);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Заметки";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem заметкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AboutПрограммеToolStripMenuItem;
        private System.Windows.Forms.Label labelText;
        private System.Windows.Forms.TextBox textBoxNote;
        private System.Windows.Forms.CheckBox checkBoxImportant;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.CheckBox checkBoxOnlyImportant;
        private System.Windows.Forms.Button buttonSort;
        private System.Windows.Forms.Button buttonFont;
        private System.Windows.Forms.Button buttonColor;
        private System.Windows.Forms.ListBox listBoxNotes;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.FontDialog fontDialog;
        private System.Windows.Forms.ColorDialog colorDialog;
    }
}


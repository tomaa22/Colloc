using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Colloc
{
    public partial class Notes : Form
    {
        string[] notes = new string[100];
        bool[] isImportant = new bool[100];
        int count = 0;


        public Notes()
        {
            InitializeComponent();
        }
        bool CheckInput()
        {
            string text = textBoxNote.Text.Trim();

            if (text == "")
            {
                MessageBox.Show("Введите текст заметки!");
                return false;
            }

            if (text.Length > 500)
            {
                MessageBox.Show("Заметка длиннее 500 символов!");
                return false;
            }

            if (count >= 100)
            {
                MessageBox.Show("Закончилось место для заметок!");
                return false;
            }

            return true;
        }

        void UpdateList()
        {
            listBoxNotes.Items.Clear();
            int shown = 0;

            for (int i = 0; i < count; i++)
            {
                if (checkBoxOnlyImportant.Checked && !isImportant[i])
                {
                    continue;
                }

                if (isImportant[i])
                {
                    listBoxNotes.Items.Add("★ " + notes[i]);
                }
                else
                {
                    listBoxNotes.Items.Add("• " + notes[i]);
                }

                shown++;
            }

            labelStart.Text = $"Всего заметок: {count}   Показано: {shown}";
        }

        void SortNotes()
        {
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (string.Compare(notes[j], notes[j + 1]) > 0)
                    {
                        string tempText = notes[j];
                        notes[j] = notes[j + 1];
                        notes[j + 1] = tempText;

                        bool tempImp = isImportant[j];
                        isImportant[j] = isImportant[j + 1];
                        isImportant[j + 1] = tempImp;
                    }
                }
            }
        }

        void DeleteNote(int index)
        {
            for (int i = index; i < count - 1; i++)
            {
                notes[i] = notes[i + 1];
                isImportant[i] = isImportant[i + 1];
            }
            count--;
        }




    }
}

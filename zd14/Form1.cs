using System;
using System.Windows.Forms;
using zd14;

namespace zd14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // создаем новый объект класса Book
            Book myBook = new Book();

            // считываем название
            if (!string.IsNullOrWhiteSpace(txtTitleInput.Text))
            {
                myBook.title = txtTitleInput.Text;
            }

            // ситываем страницы
            if (int.TryParse(txtPagesInput.Text, out int resultPages))
            {
                myBook.pages = resultPages;
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите число в поле страниц!");
                return;
            }

            //  вызываем метод у созданного объекта и добавляем результат в наш список
            // и добавляем результат в наш список на экране
            string info = myBook.GetInfo();
            lstConsole.Items.Add(info);

            // очищаем поля для ввода следующей книги
            txtTitleInput.Clear();
            txtPagesInput.Clear();
            txtTitleInput.Focus(); // возвращаем курсор в поле названия
        }
    }
}
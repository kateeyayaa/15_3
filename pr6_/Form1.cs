using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr6_
{
    public partial class Form1 : Form
    {
        public class IndexItem
        {
            public string Word { get; set; }
            public List<int> Pages { get; set; }

            public override string ToString()
            {
                return $"{Word}: {string.Join(",", Pages)}";
            }
        }

        private List<IndexItem> index = new List<IndexItem>();
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "data.txt";

                var lines = File.ReadAllLines(path);

                index = lines
                    .Select(line => line.Split(':'))
                    .Where(parts => parts.Length == 2)
                    .Select(parts => new IndexItem
                    {
                        Word = parts[0],
                        Pages = parts[1]
                            .Split(',')
                            .Select(p => int.Parse(p.Trim()))
                            .ToList()
                    })
                    .ToList();

                RefreshList();

                MessageBox.Show("Файл загружен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string word = textBox1.Text;

                List<int> pages = textBox2.Text
                    .Split(',')
                    .Select(p => int.Parse(p.Trim()))
                    .ToList();

                index.Add(new IndexItem
                {
                    Word = word,
                    Pages = pages
                });

                RefreshList();
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string word = textBox1.Text;

            var result = index
                .Where(i => i.Word == word)
                .SelectMany(i => i.Pages)
                .ToList();

            if (result.Any())
                MessageBox.Show("Страницы: " + string.Join(", ", result));
            else
                MessageBox.Show("Не найдено");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string word = textBox1.Text;

            index = index
                .Where(i => i.Word != word)
                .ToList();

            RefreshList();
        }
        private void RefreshList()
        {
            listBox1.Items.Clear();
            index.ForEach(i => listBox1.Items.Add(i));
        }
    }
}

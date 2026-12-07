using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace ExpertSystem
{
    public partial class ExpertSystemForm : Form
    {
        private ExpertSystemData data = new ExpertSystemData();
        private string filename = null;

        public ExpertSystemForm()
        {
            InitializeComponent();

            // Привязка событий меню (если имена отличаются, поправьте в конструкторе)
            открытьToolStripMenuItem.Click += openMenu_Click;
            сохранитьToolStripMenuItem.Click += saveMenu_Click;
            сохранитьКакToolStripMenuItem.Click += saveAsMenu_Click;
            добавитьToolStripMenuItem.Click += addMenu_Click;
            стартToolStripMenuItem.Click += startMenu_Click;

            // Инициализация полей исхода (по умолчанию)
            Outcome1.Text = data.Outcome1Text;
            Outcome2.Text = data.Outcome2Text;

            UpdatePropositions();
        }

        // 1. Обновление таблицы
        public void UpdatePropositions()
        {
            propositionsGrid.Rows.Clear();
            var count = data.Propositions.Count;
            if (count > 0)
            {
                propositionsGrid.RowCount = count;
                for (int i = 0; i < count; ++i)
                {
                    var item = data.Propositions[i];
                    propositionsGrid.Rows[i].Cells[0].Value = item.Caption;
                    propositionsGrid.Rows[i].Cells[1].Value = item.Valid;
                }
            }
        }

        // 2. Добавление утверждения
        private void addMenu_Click(object sender, EventArgs e)
        {
            var dialog = new AddForm();
            dialog.ShowDialog(this);

            if (dialog.DialogResult == DialogResult.OK)
            {
                var prop = new Proposition();
                prop.Caption = dialog.InputBox.Text;
                prop.Valid = false;

                data.Propositions.Add(prop);
                data.rules.Add(0); // Вес по умолчанию 0
                UpdatePropositions();
            }
        }

        // 3. Алгоритм проверки (Нейрон)
        private void startMenu_Click(object sender, EventArgs e)
        {
            // Опрос пользователя
            DialogResult result;
            foreach (var prop in data.Propositions)
            {
                result = MessageBox.Show(prop.Caption, "Это утверждение верно?", MessageBoxButtons.YesNo);
                prop.Valid = (result == DialogResult.Yes);
            }
            UpdatePropositions();

            // Вычисление взвешенной суммы
            var decision = 0;
            for (int i = 0; i < data.Propositions.Count; ++i)
            {
                var valid = Convert.ToInt32(data.Propositions[i].Valid);
                decision += valid * data.rules[i];
            }

            // Определение исхода
            var text = decision > 0 ? Outcome1.Text : Outcome2.Text;

            result = MessageBox.Show(text + "\nЭто верно?", "Возможный исход", MessageBoxButtons.YesNo);

            // Обучение (корректировка весов)
            if (result == DialogResult.No)
            {
                if (decision > 0)
                {
                    for (int i = 0; i < data.Propositions.Count; ++i)
                    {
                        var valid = Convert.ToInt32(data.Propositions[i].Valid);
                        data.rules[i] -= valid;
                    }
                }
                else
                {
                    for (int i = 0; i < data.Propositions.Count; ++i)
                    {
                        var valid = Convert.ToInt32(data.Propositions[i].Valid);
                        data.rules[i] += valid;
                    }
                }
            }
        }

        // 4. Сохранение и загрузка
        private void saveMenu_Click(object sender, EventArgs e)
        {
            if (filename == null)
            {
                saveAsMenu_Click(sender, e);
                return;
            }

            // Доп. задание: переносим текст из TextBox в объект данных
            data.Outcome1Text = Outcome1.Text;
            data.Outcome2Text = Outcome2.Text;

            var file = new FileStream(filename, FileMode.OpenOrCreate);
            var formatter = new BinaryFormatter();
            formatter.Serialize(file, data);
            file.Close();
        }

        private void saveAsMenu_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.Title = "Сохранение проекта...";
            dialog.Filter = "Файлы экспертных систем|*.es|Все файлы|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                filename = dialog.FileName;
                saveMenu_Click(sender, e);
            }
        }

        private void openMenu_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Открыть проект...";
            dialog.Filter = "Файлы экспертных систем|*.es|Все файлы|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                filename = dialog.FileName;
                var file = new FileStream(filename, FileMode.Open);
                var formatter = new BinaryFormatter();
                data = (ExpertSystemData)formatter.Deserialize(file);
                file.Close();

                // Доп. задание: восстанавливаем текст в TextBox
                Outcome1.Text = data.Outcome1Text;
                Outcome2.Text = data.Outcome2Text;

                UpdatePropositions();
            }
        }
    }
}
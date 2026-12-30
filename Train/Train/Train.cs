using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Train
{
    public partial class Train : Form
    {
        TrainModel train;
        string filePath = "train.txt";

        public Train()
        {
            InitializeComponent();

            comboBoxType.Items.Add("Пассажирский");
            comboBoxType.Items.Add("Грузовой");
            comboBoxType.Items.Add("Почтовый");
            comboBoxType.SelectedIndex = 0;

            foreach (var c in Enum.GetValues(typeof(ServiceClass)))
            {
                comboBoxClass.Items.Add(c);
            }
            comboBoxClass.SelectedIndex = 0;

            train = FileHelper.LoadTrain(filePath);
            if (train.TrainNumber == 0)
            {
                train = new TrainModel((int)numericUpDownTrainNumber.Value);
            }
            else
            {
                numericUpDownTrainNumber.Value = train.TrainNumber;
            }

            ShowCarriages();
        }

        void ShowCarriages()
        {
            dataGridViewCarriages.Rows.Clear();
            dataGridViewCarriages.Columns.Clear();

            dataGridViewCarriages.Columns.Add("type", "Тип");
            dataGridViewCarriages.Columns.Add("seats", "Мест");
            dataGridViewCarriages.Columns.Add("number", "Номер");
            dataGridViewCarriages.Columns.Add("class", "Класс");

            foreach (var w in train.Carriages)
            {
                dataGridViewCarriages.Rows.Add(w.CarriageType, w.SeatCount, w.CarriageNumber, w.ServiceClass);
            }
        }

        private void Train_Load(object sender, EventArgs e)
        {

        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            train.TrainNumber = (int)numericUpDownNumber.Value;

            Carriage w = new Carriage(
                comboBoxType.SelectedItem.ToString(),
                (int)numericUpDownSeats.Value,
                (int)numericUpDownNumber.Value,
                (ServiceClass)comboBoxClass.SelectedItem
            );

            train.AddCarriage(w);
            ShowCarriages();
            FileHelper.SaveTrain(train, filePath);
        }

        private void buttonUpgrade_Click(object sender, EventArgs e)
        {
            if (dataGridViewCarriages.CurrentRow == null) return;

            int i = dataGridViewCarriages.CurrentRow.Index;
            if (i < 0 || i >= train.Carriages.Count) return;

            train.Carriages[i].Upgrade();
            ShowCarriages();
            FileHelper.SaveTrain(train, filePath);
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (dataGridViewCarriages.CurrentRow == null) return;

            int i = dataGridViewCarriages.CurrentRow.Index;
            if (i < 0 || i >= train.Carriages.Count) return;

            train.Carriages.RemoveAt(i);
            ShowCarriages();
            FileHelper.SaveTrain(train, filePath);
        }

    }
}

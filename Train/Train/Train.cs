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
        private readonly List<Carriage> wagons = new List<Carriage>();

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
        }

        private void Train_Load(object sender, EventArgs e)
        {

        }

        private void FillClasses()
        {
            var classes = Enum.GetValues(typeof(ServiceClass)).Cast<ServiceClass>().ToList();

            comboBoxClass.DataSource = classes;
            comboBoxFilter.DataSource = new List<object> { "Все" }.Concat(classes.Cast<object>()).ToList();
        }

        private void RefreshGrid(IEnumerable<Carriage> source)
        {
            dataGridViewCarriages.DataSource = null;
            dataGridViewCarriages.DataSource = source
                .Select(c => new
                {
                    Тип = c.CarriageType,
                    Мест = c.SeatCount,
                    Номер = c.CarriageNumber,
                    Класс = c.ServiceClass
                })
                .ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var carriage = new Carriage(
                comboBoxType.SelectedItem.ToString(),
                (int)numericUpDownSeats.Value,
                (int)numericUpDownNumber.Value,
                (ServiceClass)comboBoxClass.SelectedItem
            );

            wagons.Add(carriage);
            RefreshGrid(wagons);
        }

        private void buttonUpgrade_Click(object sender, EventArgs e)
        {
            if (dataGridViewCarriages.CurrentRow == null) return;

            int index = dataGridViewCarriages.CurrentRow.Index;
            if (index < 0 || index >= wagons.Count) return;

            wagons[index].Upgrade();
            RefreshGrid(wagons);
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (dataGridViewCarriages.CurrentRow == null) return;

            int index = dataGridViewCarriages.CurrentRow.Index;
            if (index < 0 || index >= wagons.Count) return;

            wagons.RemoveAt(index);
            RefreshGrid(wagons);
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            var selected = comboBoxFilter.SelectedItem;

            if (selected == null || selected.ToString() == "Все")
            {
                RefreshGrid(wagons);
                return;
            }

            var filterClass = (ServiceClass)selected;
            var filtered = wagons
                .Where(c => c.ServiceClass == filterClass)
                .OrderBy(c => c.CarriageNumber)
                .ToList();

            RefreshGrid(filtered);
        }
    }
}

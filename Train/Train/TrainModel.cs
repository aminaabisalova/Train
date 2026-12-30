using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Train
{
    internal class TrainModel
    {
        public int TrainNumber { get; set; }
        public List<Carriage> Carriages { get; set; }

        public TrainModel(int trainNumber)
        {
            TrainNumber = trainNumber;
            Carriages = new List<Carriage>();
        }

        public void AddCarriage(Carriage carriage)
        {
            Carriages.Add(carriage);
        }

        public override string ToString()
        {
            string result = $"Поезд №{TrainNumber}\n";

            int i = 1;
            foreach (var c in Carriages)
            {
                result += $"{i}. Тип: {c.CarriageType}, Мест: {c.SeatCount}, Номер: {c.CarriageNumber}, Класс: {c.ServiceClass}\n";
                i++;
            }

            return result;
        }
    }
}

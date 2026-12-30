using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Train
{
    internal class FileHelper
    {
        public static void SaveTrain(TrainModel train, string path)
        {
            List<string> lines = new List<string>();
            lines.Add(train.TrainNumber.ToString());

            foreach (var c in train.Carriages)
            {
                lines.Add($"{c.CarriageType};{c.SeatCount};{c.CarriageNumber};{c.ServiceClass}");
            }

            File.WriteAllLines(path, lines);
        }

        public static TrainModel LoadTrain(string path)
        {
            if (!File.Exists(path))
                return new TrainModel(0);

            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
                return new TrainModel(0);

            TrainModel train = new TrainModel(int.Parse(lines[0]));

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 4) continue;

                Carriage c = new Carriage(
                    parts[0],
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                    (ServiceClass)Enum.Parse(typeof(ServiceClass), parts[3])
                );

                train.AddCarriage(c);
            }

            return train;
        }
    }
}

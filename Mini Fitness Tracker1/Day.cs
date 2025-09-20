using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Fitness_Tracker1
{
    public class Day
    {
        public double calories;
        public double minutes;
        public DateTime date;
        public static void SaveDays(List<User> users)
        {
            string pathDays = @"C:\Users\emy55\OneDrive\Desktop\Mini Fitness Tracker1\Mini Fitness Tracker1\Day.txt";

            using (StreamWriter sw = new StreamWriter(pathDays, false))
            {
                foreach (var user in users)
                {
                    var daysData = user.days
                        .Select(d => $"{d.date:yyyy-MM-dd};{d.minutes};{d.calories}")
                        .ToList();

                    string line = $"{user.Username}|{string.Join(",", daysData)}";
                    sw.WriteLine(line);
                }
            }
        }
        public static void LoadDays(List<User> users)
        {
            string pathDays = @"C:\Users\emy55\OneDrive\Desktop\Mini Fitness Tracker1\Mini Fitness Tracker1\Day.txt";
            if (!File.Exists(pathDays))
                return;

            foreach (var line in File.ReadAllLines(pathDays))
            {

                var parts = line.Split('|');
                if (parts.Length < 2) continue;

                string username = parts[0];
                User user = users.FirstOrDefault(u => u.Username == username);
                if (user == null) continue;

                user.days.Clear();

                string[] daysParts = parts[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
               
                    foreach (var d in daysParts)
                    {
                        var data = d.Split(';');
                        if (data.Length < 3) continue;

                        if (DateTime.TryParse(data[0], out DateTime date) &&
                            double.TryParse(data[1], out double minutes) &&
                            double.TryParse(data[2], out double calories))
                        {
                            user.days.Add(new Day
                            {
                                date = date,
                                minutes = minutes,
                                calories = calories
                            });
                        }
                    }
                
            }
        }


    }
}

using QueuingModelSimulator.Models;

namespace QueuingModelSimulator.Services
{
    // Reads the CSV file and calculates lambda and mu from it
    public class DataService
    {
        // One row of the CSV (only the columns we need)
        private class Row
        {
            public string Date;
            public string Server;          // empty if customer left without service
            public TimeSpan Arrival;
            public TimeSpan ServiceStart;
            public TimeSpan ServiceEnd;
            public bool WasServed;
        }

        private List<Row> rows = new List<Row>();

        public DataService(IWebHostEnvironment env)
        {
            string path = Path.Combine(env.ContentRootPath, "Data", "zellbury_queue_observations.csv");
            LoadFile(path);
        }

        private void LoadFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            // i = 1 because line 0 is the header
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "") continue;

                // Columns: 0 ID, 1 Date, 2 Day, 3 Arrival, 4 QueueEntry,
                // 5 ServiceStart, 6 Server, 7 ServiceEnd, 8 Departure, 9 Notes
                string[] p = lines[i].Split(',', 10);

                Row r = new Row();
                r.Date = p[1];
                r.Arrival = TimeSpan.Parse(p[3]);
                r.Server = p[6];

                // Customers who left early have empty service columns
                if (p[5] != "" && p[7] != "")
                {
                    r.ServiceStart = TimeSpan.Parse(p[5]);
                    r.ServiceEnd = TimeSpan.Parse(p[7]);
                    r.WasServed = true;
                }

                rows.Add(r);
            }
        }

        // The real customers, day by day in arrival order. Times in minutes.
        public List<(string Date, double Arrival, double? Service, double? Wait)> Records() =>
            rows.OrderBy(r => r.Date).ThenBy(r => r.Arrival).Select(r =>
            {
                bool ok = r.WasServed && r.ServiceEnd > r.ServiceStart;
                return (r.Date, r.Arrival.TotalMinutes,
                    ok ? (double?)(r.ServiceEnd - r.ServiceStart).TotalMinutes : null,
                    r.WasServed ? (double?)(r.ServiceStart - r.Arrival).TotalMinutes : null);
            }).ToList();

        // List of dates for the dropdown
        public List<string> GetDays()
        {
            return rows.Select(r => r.Date).Distinct().OrderBy(d => d).ToList();
        }

        public DataSummary GetSummary(string day, string server)
        {
            DataSummary s = new DataSummary();

            // 1) Keep only the rows of the chosen day
            List<Row> dayRows = new List<Row>();
            foreach (Row r in rows)
            {
                if (day == "All" || r.Date == day)
                    dayRows.Add(r);
            }

            // 2) LAMBDA = arrivals per hour
            s.TotalArrivals = dayRows.Count;

            // Observed hours = (last arrival - first arrival), added for each date
            double totalHours = 0;
            foreach (string d in dayRows.Select(r => r.Date).Distinct())
            {
                var times = dayRows.Where(r => r.Date == d).Select(r => r.Arrival.TotalHours);
                totalHours += times.Max() - times.Min();
            }
            s.ObservedHours = totalHours;

            if (totalHours > 0)
                s.Lambda = s.TotalArrivals / (totalHours * 60);   // per minute

            var gaps = new List<double>();
            foreach (var g in dayRows.GroupBy(r => r.Date))
            {
                var t = g.Select(r => r.Arrival.TotalMinutes).OrderBy(x => x).ToList();
                for (int i = 1; i < t.Count; i++) gaps.Add(t[i] - t[i - 1]);
            }
            if (gaps.Count > 0 && gaps.Average() > 0)
            {
                double m = gaps.Average();
                s.ArrivalCv2 = gaps.Average(x => (x - m) * (x - m)) / (m * m);
            }
            var services = new List<double>();

            // 3) MU = services per hour (from the chosen counter)
            double totalServiceSec = 0;
            double totalWaitSec = 0;
            int count = 0;

            foreach (Row r in dayRows)
            {
                if (r.WasServed == false) continue;
                if (server != "All" && r.Server != server) continue;

                double service = (r.ServiceEnd - r.ServiceStart).TotalSeconds;
                double wait = (r.ServiceStart - r.Arrival).TotalSeconds;

                // Skip bad rows (negative service time = typing mistake in data)
                if (service <= 0) continue;

                totalServiceSec += service;
                services.Add(service);
                if (wait >= 0) totalWaitSec += wait;
                count++;
            }

            s.ServedCount = count;
            if (count > 0)
            {
                s.AvgServiceSeconds = totalServiceSec / count;
                s.Mu = 60 / s.AvgServiceSeconds;
                s.ServiceCv2 = services.Average(x => (x - s.AvgServiceSeconds) * (x - s.AvgServiceSeconds))
                    / (s.AvgServiceSeconds * s.AvgServiceSeconds);
                s.ObservedAvgWaitMinutes = totalWaitSec / count / 60;
            }

            return s;
        }
    }
}
using System.Data;
using MilitaryAirfieldApp.Models;
using Xceed.Words.NET;
using Xceed.Document.NET;

namespace MilitaryAirfieldApp.Services
{
    public class WordReportService
    {
        private const string ReportFont = "Times New Roman";

        //1. Список пилотов
        public void CreatePilotsReport(List<Pilot> pilots, string filePath)
        {
            using var document = DocX.Create(filePath);

            document.InsertParagraph("СПИСОК ПИЛОТОВ").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(16).Bold();
            document.InsertParagraph("Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")).Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12);

            Table table = document.InsertTable(pilots.Count + 1, 5);
            table.Design = TableDesign.TableGrid;

            string[] headers =
            {
                "ФИО",
                "Звание",
                "Адрес",
                "Телефон",
                "Образование"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                table.Rows[0].Cells[i].Paragraphs[0].Append(headers[i]).Bold();
            }

            for (int i = 0; i < pilots.Count; i++)
            {
                Pilot pilot = pilots[i];

                table.Rows[i + 1].Cells[0].Paragraphs[0].Append(pilot.FullName);
                table.Rows[i + 1].Cells[1].Paragraphs[0].Append(pilot.RankName);
                table.Rows[i + 1].Cells[2].Paragraphs[0].Append(pilot.Address);
                table.Rows[i + 1].Cells[3].Paragraphs[0].Append(pilot.Phone);
                table.Rows[i + 1].Cells[4].Paragraphs[0].Append(pilot.Education);
            }

            if (pilots.Count == 0)
            {
                document.InsertParagraph("Список пилотов пуст.");
            }

            foreach (var row in table.Rows)
            {
                foreach (var cell in row.Cells)
                {
                    foreach (var paragraph in cell.Paragraphs)
                    {
                        paragraph.Font(new Xceed.Document.NET.Font(ReportFont));
                        paragraph.FontSize(12);
                    }
                }
            }

            document.Save();
        }

        //2. Вылеты за выбранную дату
        public void CreateFlightsByDateReport(List<FlightView> flights, DateTime date, string filePath)
        {
            using var document = DocX.Create(filePath);

            document.InsertParagraph("ВЫЛЕТЫ ЗА ДАТУ").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(16).Bold();

            document.InsertParagraph("Дата вылетов: " + date.ToString("dd.MM.yyyy")).Font(new Xceed.Document.NET.Font(ReportFont));
            document.InsertParagraph("Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")).Font(new Xceed.Document.NET.Font(ReportFont));

            string[] headers =
            {
                "ID вылета",
                "Номер вылета",
                "Номер самолёта",
                "Дата",
                "ФИО пилота",
                "Время полёта"
            };

            Table table = document.InsertTable(flights.Count + 1, headers.Length);
            table.Design = TableDesign.TableGrid;

            for (int i = 0; i < headers.Length; i++)
            {
                table.Rows[0].Cells[i].Paragraphs[0].Append(headers[i]).Font(new Xceed.Document.NET.Font(ReportFont)).Bold();
            }

            for (int i = 0; i < flights.Count; i++)
            {
                FlightView flight = flights[i];

                table.Rows[i + 1].Cells[0].Paragraphs[0].Append(flight.FlightID.ToString()).Font(new Xceed.Document.NET.Font(ReportFont));
                table.Rows[i + 1].Cells[1].Paragraphs[0].Append(flight.FlightNumber).Font(new Xceed.Document.NET.Font(ReportFont));
                table.Rows[i + 1].Cells[2].Paragraphs[0].Append(flight.AircraftNumber).Font(new Xceed.Document.NET.Font(ReportFont));
                table.Rows[i + 1].Cells[3].Paragraphs[0].Append(flight.FlightDate.ToString("dd.MM.yyyy")).Font(new Xceed.Document.NET.Font(ReportFont));
                table.Rows[i + 1].Cells[4].Paragraphs[0].Append(flight.PilotName).Font(new Xceed.Document.NET.Font(ReportFont));
                table.Rows[i + 1].Cells[5].Paragraphs[0].Append(flight.FlightTime.ToString()).Font(new Xceed.Document.NET.Font(ReportFont));
            }

            if (flights.Count == 0)
            {
                document.InsertParagraph("За выбранную дату вылетов нет.").Font(new Xceed.Document.NET.Font(ReportFont));
            }

            document.InsertParagraph("Всего вылетов: " + flights.Count).Font(new Xceed.Document.NET.Font(ReportFont));
            document.Save();

        }

        //3. Количество вылетов по пилотам
        public void CreatePilotFlightCountReport(DataTable statistics, string filePath)
        {            
            using var document = DocX.Create(filePath);

            document.InsertParagraph("КОЛИЧЕСТВО ВЫЛЕТОВ ПО ПИЛОТАМ").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(16).Bold();            
            document.InsertParagraph("Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")).Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12);

            Table table = document.InsertTable(statistics.Rows.Count + 2, 2);
            table.Design = TableDesign.TableGrid;
            table.Rows[0].Cells[0].Paragraphs[0].Append("ФИО пилота").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12).Bold();
            table.Rows[0].Cells[1].Paragraphs[0].Append("Количество вылетов").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12).Bold();

            int totalFlights = 0;

            for (int i = 0; i < statistics.Rows.Count; i++)
            {
                string fullName = statistics.Rows[i]["FullName"].ToString();

                int flightCount = Convert.ToInt32(statistics.Rows[i]["FlightCount"]);

                totalFlights += flightCount;
                table.Rows[i + 1].Cells[0].Paragraphs[0].Append(fullName).Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12);
                table.Rows[i + 1].Cells[1].Paragraphs[0].Append(flightCount.ToString()).Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12);
            }

            int totalRow = statistics.Rows.Count + 1;

            table.Rows[totalRow].Cells[0].Paragraphs[0].Append("ИТОГО").Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12).Bold();
            table.Rows[totalRow].Cells[1].Paragraphs[0].Append(totalFlights.ToString()).Font(new Xceed.Document.NET.Font(ReportFont)).FontSize(12).Bold();

            document.Save();
        }
    }
}

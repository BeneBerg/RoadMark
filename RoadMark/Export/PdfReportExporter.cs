using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RoadMark.Export
{
    public static class PdfReportExporter
    {
        public static void ExportWorkTasksReport(
            List<WorkTask> tasks,
            string filePath,
            DateTime dateFrom,
            DateTime dateTo,
            string roadObjectName,
            string statusName)
        {
            Document document = new Document();

            document.Info.Title = "Отчёт по заданиям";
            document.Info.Subject = "Отчёт по заданиям по дорожной разметке";
            document.Info.Author = "RoadMark";

            DefineStyles(document);

            Section section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.Orientation = Orientation.Landscape;

            section.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.3);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.3);

            AddHeader(section, dateFrom, dateTo, roadObjectName, statusName, tasks.Count);
            AddTasksTable(section, tasks);
            AddFooter(section);

            PdfDocumentRenderer renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }

        private static void DefineStyles(Document document)
        {
            Style normal = document.Styles["Normal"];
            normal.Font.Name = "Times New Roman";
            normal.Font.Size = 10;

            Style heading1 = document.Styles["Heading1"];
            heading1.Font.Name = "Times New Roman";
            heading1.Font.Size = 18;
            heading1.Font.Bold = true;
            heading1.ParagraphFormat.SpaceAfter = Unit.FromCentimeter(0.3);

            Style heading2 = document.Styles["Heading2"];
            heading2.Font.Name = "Times New Roman";
            heading2.Font.Size = 12;
            heading2.Font.Bold = true;
            heading2.ParagraphFormat.SpaceBefore = Unit.FromCentimeter(0.3);
            heading2.ParagraphFormat.SpaceAfter = Unit.FromCentimeter(0.2);
        }

        private static void AddHeader(
            Section section,
            DateTime dateFrom,
            DateTime dateTo,
            string roadObjectName,
            string statusName,
            int tasksCount)
        {
            Paragraph title = section.AddParagraph("Отчёт по заданиям");
            title.Style = "Heading1";
            title.Format.Alignment = ParagraphAlignment.Center;

            Paragraph subtitle = section.AddParagraph("Система RoadMark");
            subtitle.Format.Alignment = ParagraphAlignment.Center;
            subtitle.Format.Font.Size = 11;
            subtitle.Format.SpaceAfter = Unit.FromCentimeter(0.5);

            Table infoTable = section.AddTable();
            infoTable.Borders.Visible = false;

            infoTable.AddColumn(Unit.FromCentimeter(4));
            infoTable.AddColumn(Unit.FromCentimeter(20));

            AddInfoRow(infoTable, "Период:", dateFrom.ToString("dd.MM.yyyy") + " - " + dateTo.ToString("dd.MM.yyyy"));
            AddInfoRow(infoTable, "Объект:", roadObjectName);
            AddInfoRow(infoTable, "Статус:", statusName);
            AddInfoRow(infoTable, "Количество заданий:", tasksCount.ToString());
            AddInfoRow(infoTable, "Дата формирования:", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

            section.AddParagraph();
        }

        private static void AddInfoRow(Table table, string label, string value)
        {
            Row row = table.AddRow();

            row.Cells[0].AddParagraph(label);
            row.Cells[0].Format.Font.Bold = true;

            row.Cells[1].AddParagraph(string.IsNullOrWhiteSpace(value) ? "-" : value);
        }

        private static void AddTasksTable(Section section, List<WorkTask> tasks)
        {
            Paragraph tableTitle = section.AddParagraph("Список заданий");
            tableTitle.Style = "Heading2";

            Table table = section.AddTable();
            table.Borders.Width = 0.5;
            table.Borders.Color = Colors.Gray;
            table.Rows.LeftIndent = 0;

            table.AddColumn(Unit.FromCentimeter(2.3));  // Дата
            table.AddColumn(Unit.FromCentimeter(2.4));  // Время
            table.AddColumn(Unit.FromCentimeter(5.2));  // Объект
            table.AddColumn(Unit.FromCentimeter(3.0));  // Статус
            table.AddColumn(Unit.FromCentimeter(6.0));  // Специалисты
            table.AddColumn(Unit.FromCentimeter(7.0));  // Описание

            Row header = table.AddRow();
            header.HeadingFormat = true;
            header.Format.Font.Bold = true;
            header.Format.Alignment = ParagraphAlignment.Center;
            header.VerticalAlignment = VerticalAlignment.Center;
            header.Shading.Color = Colors.LightGray;

            header.Cells[0].AddParagraph("Дата");
            header.Cells[1].AddParagraph("Время");
            header.Cells[2].AddParagraph("Объект");
            header.Cells[3].AddParagraph("Статус");
            header.Cells[4].AddParagraph("Специалисты");
            header.Cells[5].AddParagraph("Описание");

            foreach (WorkTask task in tasks)
            {
                Row row = table.AddRow();
                row.VerticalAlignment = VerticalAlignment.Top;

                row.Cells[0].AddParagraph(task.TaskDate.ToString("dd.MM.yyyy"));
                row.Cells[1].AddParagraph(task.StartTime.ToString(@"hh\:mm") + " - " + task.EndTime.ToString(@"hh\:mm"));
                row.Cells[2].AddParagraph(task.RoadObjectName);
                row.Cells[3].AddParagraph(task.StatusName);
                row.Cells[4].AddParagraph(task.SpecialistsText);
                row.Cells[5].AddParagraph(string.IsNullOrWhiteSpace(task.Description) ? "-" : task.Description);

                row.Cells[0].Format.Alignment = ParagraphAlignment.Center;
                row.Cells[1].Format.Alignment = ParagraphAlignment.Center;
                row.Cells[3].Format.Alignment = ParagraphAlignment.Center;
            }

            if (tasks.Count == 0)
            {
                Row row = table.AddRow();
                row.Cells[0].MergeRight = 5;
                row.Cells[0].AddParagraph("За выбранный период задания не найдены.");
                row.Cells[0].Format.Alignment = ParagraphAlignment.Center;
            }
        }

        private static void AddFooter(Section section)
        {
            Paragraph footer = section.Footers.Primary.AddParagraph();
            footer.AddText("RoadMark | Отчёт сформирован автоматически | Страница ");
            footer.AddPageField();
            footer.AddText(" из ");
            footer.AddNumPagesField();

            footer.Format.Font.Size = 9;
            footer.Format.Alignment = ParagraphAlignment.Center;
        }

        public static void OpenPdf(string filePath)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
    }
}
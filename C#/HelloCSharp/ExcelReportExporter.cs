using System.Drawing;
using System.Text;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.Style;

public static class ExcelReportExporter
{
    private const string CompanyName = "Dan and Babycakes Corporation";

    public static void ExportJson(
        string filePath,
        string reportTitle,
        List<string> headers,
        List<string[]> rows,
        string preparedBy)
    {
        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine($"  \"reportTitle\": {EscapeJsonString(reportTitle)},");
        sb.AppendLine($"  \"company\": {EscapeJsonString(CompanyName)},");
        sb.AppendLine($"  \"generatedOn\": {EscapeJsonString(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))},");
        sb.AppendLine($"  \"preparedBy\": {EscapeJsonString(preparedBy)},");
        sb.AppendLine($"  \"totalRecords\": {rows.Count},");
        sb.AppendLine("  \"records\": [");

        for (int i = 0; i < rows.Count; i++)
        {
            sb.AppendLine("    {");
            for (int j = 0; j < headers.Count; j++)
            {
                string comma = (j < headers.Count - 1) ? "," : "";
                sb.AppendLine($"      {EscapeJsonString(headers[j])}: {EscapeJsonString(rows[i][j])}{comma}");
            }
            string rowComma = (i < rows.Count - 1) ? "," : "";
            sb.AppendLine("    }" + rowComma);
        }

        sb.AppendLine("  ]");
        sb.AppendLine("}");

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }

    public static void ExportTxt(
        string filePath,
        string reportTitle,
        List<string> headers,
        List<string[]> rows,
        string preparedBy)
    {
        var sb = new StringBuilder();

        sb.AppendLine(CompanyName);
        sb.AppendLine(reportTitle);
        sb.AppendLine("Generated On: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        sb.AppendLine("Prepared By:  " + preparedBy);
        sb.AppendLine(new string('=', 80));
        sb.AppendLine();

        // Calculate column widths
        var colWidths = headers.Select((h, i) =>
            Math.Max(h.Length, rows.Count > 0 ? rows.Max(r => i < r.Length ? (r[i]?.Length ?? 0) : 0) : 0)
        ).ToList();

        // Header row
        for (int i = 0; i < headers.Count; i++)
            sb.Append(headers[i].PadRight(colWidths[i] + 2));
        sb.AppendLine();
        sb.AppendLine(new string('-', colWidths.Sum() + headers.Count * 2));

        // Data rows
        foreach (var row in rows)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                string val = i < row.Length ? (row[i] ?? "") : "";
                sb.Append(val.PadRight(colWidths[i] + 2));
            }
            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine(new string('=', 80));
        sb.AppendLine($"Total Records: {rows.Count}");
        sb.AppendLine();
        sb.AppendLine("Prepared By:  " + preparedBy);
        sb.AppendLine("Signature:    ____________________________");

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }

    private static string EscapeJsonString(string value)
    {
        value = value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n")
            .Replace("\t", "\\t");
        return "\"" + value + "\"";
    }

    public static void ExportReport(
        string filePath,
        string reportTitle,
        List<string> headers,
        List<string[]> rows,
        string preparedBy)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var reportSheet = package.Workbook.Worksheets.Add("Report");
        var chartSheet = package.Workbook.Worksheets.Add("Graph");

        BuildReportSheet(reportSheet, reportTitle, headers, rows, preparedBy);
        BuildGraphSheet(chartSheet, reportTitle, headers, rows);

        package.SaveAs(new FileInfo(filePath));
    }

    private static void BuildReportSheet(
        ExcelWorksheet sheet,
        string reportTitle,
        List<string> headers,
        List<string[]> rows,
        string preparedBy)
    {
        sheet.Cells["A1:B3"].Merge = true;
        sheet.Cells["A1"].Value = "D&B";
        sheet.Cells["A1"].Style.Font.Bold = true;
        sheet.Cells["A1"].Style.Font.Size = 16;
        sheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        sheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        sheet.Cells["A1:B3"].Style.Fill.PatternType = ExcelFillStyle.Solid;
        sheet.Cells["A1:B3"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(217, 234, 247));
        sheet.Cells["A1:B3"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

        sheet.Cells["C1:H1"].Merge = true;
        sheet.Cells["C1"].Value = CompanyName;
        sheet.Cells["C1"].Style.Font.Bold = true;
        sheet.Cells["C1"].Style.Font.Size = 18;

        sheet.Cells["C2:H2"].Merge = true;
        sheet.Cells["C2"].Value = reportTitle;
        sheet.Cells["C2"].Style.Font.Bold = true;
        sheet.Cells["C2"].Style.Font.Size = 14;

        sheet.Cells["C3:H3"].Merge = true;
        sheet.Cells["C3"].Value = "Generated On: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        int headerRow = 5;
        for (int i = 0; i < headers.Count; i++)
        {
            var cell = sheet.Cells[headerRow, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 121));
            cell.Style.Font.Color.SetColor(Color.White);
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        for (int row = 0; row < rows.Count; row++)
        {
            for (int col = 0; col < headers.Count; col++)
            {
                sheet.Cells[headerRow + 1 + row, col + 1].Value = rows[row][col];
                sheet.Cells[headerRow + 1 + row, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }
        }

        int signatureRow = headerRow + rows.Count + 4;
        sheet.Cells[signatureRow, 1].Value = "Prepared By:";
        sheet.Cells[signatureRow, 2].Value = preparedBy;
        sheet.Cells[signatureRow + 3, 1].Value = "Signature:";
        sheet.Cells[signatureRow + 3, 2].Value = "____________________________";

        sheet.View.FreezePanes(headerRow + 1, 1);
        sheet.Cells[sheet.Dimension.Address].AutoFitColumns();
    }

    private static void BuildGraphSheet(
        ExcelWorksheet sheet,
        string reportTitle,
        List<string> headers,
        List<string[]> rows)
    {
        var graphData = GetGraphData(reportTitle, headers, rows);

        sheet.Cells["A1"].Value = reportTitle + " Graph";
        sheet.Cells["A1"].Style.Font.Bold = true;
        sheet.Cells["A1"].Style.Font.Size = 16;

        sheet.Cells["A3"].Value = "Category";
        sheet.Cells["B3"].Value = "Value";
        sheet.Cells["A3:B3"].Style.Font.Bold = true;

        int rowIndex = 4;
        foreach (var item in graphData)
        {
            sheet.Cells[rowIndex, 1].Value = item.Label;
            sheet.Cells[rowIndex, 2].Value = item.Value;
            rowIndex++;
        }

        if (graphData.Count == 0)
        {
            sheet.Cells["A4"].Value = "No graph data available";
            sheet.Cells["B4"].Value = 0;
            rowIndex = 5;
        }

        var chart = sheet.Drawings.AddChart("ReportGraph", eChartType.ColumnClustered);
        chart.Title.Text = reportTitle;
        chart.SetPosition(2, 0, 3, 0);
        chart.SetSize(760, 420);
        chart.Series.Add(
            sheet.Cells[4, 2, rowIndex - 1, 2],
            sheet.Cells[4, 1, rowIndex - 1, 1]);

        sheet.Cells["A:B"].AutoFitColumns();
    }

    private static List<(string Label, double Value)> GetGraphData(
        string reportTitle,
        List<string> headers,
        List<string[]> rows)
    {
        if (reportTitle == "Inventory Stock Report")
        {
            int productIndex = headers.IndexOf("Product Name");
            int stocksIndex = headers.IndexOf("Current Stocks");
            return SumByColumn(rows, productIndex, stocksIndex);
        }

        if (reportTitle == "Sales Report")
        {
            int productIndex = headers.IndexOf("Product Name");
            int quantityIndex = headers.IndexOf("Quantity Sold");
            return SumByColumn(rows, productIndex, quantityIndex);
        }

        int typeIndex = headers.IndexOf("Transaction Type");
        if (typeIndex < 0)
        {
            return new List<(string Label, double Value)>();
        }

        return rows
            .GroupBy(row => row[typeIndex])
            .Select(group => (Label: group.Key, Value: (double)group.Count()))
            .OrderByDescending(item => item.Value)
            .ToList();
    }

    private static List<(string Label, double Value)> SumByColumn(
        List<string[]> rows,
        int labelIndex,
        int valueIndex)
    {
        if (labelIndex < 0 || valueIndex < 0)
        {
            return new List<(string Label, double Value)>();
        }

        return rows
            .GroupBy(row => row[labelIndex])
            .Select(group => (
                Label: group.Key,
                Value: group.Sum(row => double.TryParse(row[valueIndex], out double value) ? value : 0)
            ))
            .OrderByDescending(item => item.Value)
            .ToList();
    }
}
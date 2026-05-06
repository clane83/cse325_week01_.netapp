using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");
var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");


Directory.CreateDirectory(salesTotalDir);

var salesFiles = FindFiles(storesDirectory);
var salesTotal = CalculateSalesTotal(salesFiles);
string summaryReport = SummaryReport(salesFiles);

// File.WriteAllText(Path.Combine(salesTotalDir, "totals.txt"), String.Empty);

File.AppendAllText(
    Path.Combine(salesTotalDir, "totals.txt"),
    $"{salesTotal}{Environment.NewLine}"
);

// CreateDirectory(Path.Combine(currentDirectory, "newFolder"));

File.WriteAllText(Path.Combine(salesTotalDir, "sales_summary_report.txt"), String.Empty);

File.AppendAllText(
    Path.Combine(salesTotalDir, "sales_summary_report.txt"),
    $"Sales Summary{Environment.NewLine}" +
    $"---------------------------------{Environment.NewLine}" +
    $"Total Sales: {salesTotal:C}{Environment.NewLine}{Environment.NewLine}" +
    $"Details:{Environment.NewLine}" +
    summaryReport

);


//Read and Write to files

string SummaryReport(IEnumerable<string> salesFiles)
{
    string reportDetails = "";

    foreach (var file in salesFiles)
    {
        var directory = Path.GetDirectoryName(file);
        var salesJson = File.ReadAllText(file);
        // Console.WriteLine($"FILE: {file}");
        // Console.WriteLine(salesJson);
        var storeName = Path.GetFileName(directory);
        var salesData = JsonConvert.DeserializeObject<SalesTotal>(salesJson);

        if (salesData != null && salesData.Total > 0)
        {
            string storeText = "";
            if (storeName == "stores")
            {
                storeText = $"Store sales: {salesData.Total}";
            }
            else
            {
                storeText = $"Store {storeName} sales: {salesData.Total}";
            }
            reportDetails += storeText + Environment.NewLine;

        }
        // Console.WriteLine(reportDetails);

    }
    return reportDetails;
}

File.WriteAllText(
    Path.Combine(currentDirectory, "salesTotal.txt"),
    salesTotal.ToString()
);

// Console.WriteLine($"Total sales: {salesTotal}");



double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);

        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);

        salesTotal += data?.Total ?? 0;
    }

    return salesTotal;
}

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);

        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

// void CreateDirectory(string folderName)
// {
//     Directory.CreateDirectory(folderName);
//     // Console.WriteLine("Directory ready.");
// }

class SalesTotal
{
    public double Total { get; set; }
}

record SalesData(double Total);
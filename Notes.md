# CSE 325 W01 Assignment Notes

## Part 1: Web API Evidence

GET /pizza  
Status Code: 200 OK  
Response included default pizzas and my additional record.

![GET Request](screenshots/get.png)

---

POST /pizza  
Status Code: 201 Created  

![POST Request](screenshots/post.png)

---

PUT /pizza/3  
Status Code: 204 No Content  

![PUT Request](screenshots/put.png)
![GET After PUT](screenshots/get_after_put.png)

---

DELETE /pizza/3  
Status Code: 204 No Content  

![DELETE Request](screenshots/delete.png)
![GET After DELETE](screenshots/get_after_delete.png)

---

## Additional Pizza Record

Example added record:
```json
{
  "id": 3,
  "name": "Pepperoni",
  "isGlutenFree": false
}

```


## Part 2: mslearn-dotnet

## Sales Summary coding:
---
string summaryReport = SummaryReport(salesFiles);

File.AppendAllText(
    Path.Combine(salesTotalDir, "sales_summary_report.txt"),
    $"Sales Summary{Environment.NewLine}" +
    $"---------------------------------{Environment.NewLine}" +
    $"Total Sales: {salesTotal:C}{Environment.NewLine}{Environment.NewLine}" +
    $"Details:{Environment.NewLine}" +
    summaryReport

);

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

---

## Sales Summary Output:

Sales Summary
---------------------------------
Total Sales: $2,012.20

Details:
Store sales: 88.88
Store 204 sales: 88.88
Store 203 sales: 99
Store 202 sales: 1234.22
Store 201 sales: 501.22

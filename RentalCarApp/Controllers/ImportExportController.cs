using System.Data;
using System.Text;
using ClosedXML.Excel;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace RentalCarApp.Controllers
{
    // imports customers / vehicles from a csv or xlsx file into the tables
    // exports tables to csv or xlsx files
    public class ImportExportController : BaseController
    {
        public IActionResult Index() // shows the import / export page
        {
            if (!HasPermission("CanRead")) return NoPermission();
            return View();
        }

        // ---------------- IMPORT ----------------

        [HttpPost]
        public IActionResult Import(string target, IFormFile file) // reads the file and inserts each row into the table
        {
            if (!HasPermission("CanInsert")) return NoPermission();

            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please choose a file.";
                return RedirectToAction("Index");
            }

            string ext = Path.GetExtension(file.FileName).ToLower();
            List<string[]> rows;
            if (ext == ".csv" || ext == ".txt")
                rows = ReadCsv(file);
            else if (ext == ".xlsx")
                rows = ReadExcel(file);
            else
            {
                TempData["Error"] = "Only .csv, .txt and .xlsx files are supported.";
                return RedirectToAction("Index");
            }

            int added = 0;
            var errors = new List<string>();

            using (var con = Db.GetConnection())
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    var r = rows[i];
                    try
                    {
                        if (target == "Customers")
                        {
                            // FirstName, LastName, TCNo, Phone, Email, LicenseNo
                            con.Execute(@"INSERT INTO Customers (FirstName, LastName, TCNo, Phone, Email, LicenseNo)
                                          VALUES (@FirstName, @LastName, @TCNo, @Phone, @Email, @LicenseNo)",
                                new { FirstName = r[0], LastName = r[1], TCNo = r[2], Phone = r[3], Email = EmptyToNull(r[4]), LicenseNo = r[5] });
                        }
                        else
                        {
                            // PlateNo, Brand, Model, ModelYear, Color, Km, CategoryName
                            int categoryId = con.QueryFirstOrDefault<int>("SELECT CategoryID FROM Categories WHERE CategoryName = @name", new { name = r[6] });
                            if (categoryId == 0)
                                throw new Exception("Category '" + r[6] + "' not found.");

                            con.Execute(@"INSERT INTO Vehicles (CategoryID, PlateNo, Brand, Model, ModelYear, Color, Km)
                                          VALUES (@CategoryID, @PlateNo, @Brand, @Model, @ModelYear, @Color, @Km)",
                                new { CategoryID = categoryId, PlateNo = r[0], Brand = r[1], Model = r[2], ModelYear = int.Parse(r[3]), Color = r[4], Km = int.Parse(r[5]) });
                        }
                        added++;
                    }
                    catch (Exception ex)
                    {
                        // +2 because of the header row and rows start from 1
                        errors.Add("Row " + (i + 2) + ": " + ex.Message);
                    }
                }
            }

            TempData["Message"] = added + " record(s) imported into " + target + ".";
            if (errors.Count > 0)
                TempData["Error"] = errors.Count + " row(s) could not be imported. " + string.Join(" | ", errors.Take(5));

            return RedirectToAction("Index");
        }

        private string EmptyToNull(string s) // empty text is saved as NULL
        {
            return string.IsNullOrWhiteSpace(s) ? null : s;
        }

        // reads a csv file, the first line is the header so it is skipped
        // works with ; or , as separator (Excel in Turkish saves with ;)
        private List<string[]> ReadCsv(IFormFile file)
        {
            var rows = new List<string[]>();
            using (var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8))
            {
                string header = reader.ReadLine();
                char sep = header.Contains(';') ? ';' : ',';
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim() == "") continue;
                    var parts = line.Split(sep).Select(x => x.Trim().Trim('"')).ToArray();
                    rows.Add(parts);
                }
            }
            return rows;
        }

        // reads the first sheet of an excel file, row 1 is the header
        private List<string[]> ReadExcel(IFormFile file)
        {
            var rows = new List<string[]>();
            using (var stream = file.OpenReadStream())
            using (var workbook = new XLWorkbook(stream))
            {
                var sheet = workbook.Worksheet(1);
                int lastColumn = sheet.LastColumnUsed().ColumnNumber();
                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    var values = new string[lastColumn];
                    for (int c = 1; c <= lastColumn; c++)
                        values[c - 1] = row.Cell(c).GetString().Trim();
                    rows.Add(values);
                }
            }
            return rows;
        }

        // ---------------- EXPORT ----------------

        public IActionResult Export(string table, string format) // downloads the selected table as csv or xlsx
        {
            if (!HasPermission("CanRead")) return NoPermission();

            // only these tables can be exported (the name goes into the sql)
            string sql;
            if (table == "Customers") sql = "SELECT FirstName, LastName, TCNo, Phone, Email, LicenseNo FROM Customers";
            else if (table == "Vehicles") sql = @"SELECT v.PlateNo, v.Brand, v.Model, v.ModelYear, v.Color, v.Km, c.CategoryName, v.Status
                                                  FROM Vehicles v INNER JOIN Categories c ON c.CategoryID = v.CategoryID";
            else if (table == "Rentals") sql = "SELECT RentalID, CustomerName, PlateNo, Vehicle, EmployeeName, StartDate, EndDate, ReturnDate, TotalPrice, RentalStatus FROM vw_RentalDetails";
            else if (table == "Payments") sql = "SELECT PaymentID, RentalID, Amount, PaymentDate, PaymentType FROM Payments";
            else return RedirectToAction("Index");

            DataTable data = Db.GetTable(sql);
            string fileName = table + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

            if (format == "xlsx")
                return File(ExportHelper.ToExcel(data, table), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName + ".xlsx");

            // csv with ; separator
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", data.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
            foreach (DataRow row in data.Rows)
            {
                sb.AppendLine(string.Join(";", data.Columns.Cast<DataColumn>().Select(c => ExportHelper.FormatValue(row[c]))));
            }
            // UTF-8 with BOM so Excel shows the Turkish letters correctly
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", fileName + ".csv");
        }
    }
}

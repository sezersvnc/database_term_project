using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace RentalCarApp.Controllers
{
    // Backup and Restore buttons, only for Admin
    public class BackupController : BaseController
    {
        // the .bak file is saved in the default backup folder of SQL Server
        private string GetBackupPath()
        {
            using (var con = new SqlConnection(Db.MasterConnectionString))
            {
                string folder = con.QueryFirstOrDefault<string>("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(500))");
                return Path.Combine(folder, "RentalCarDB.bak");
            }
        }

        public IActionResult Index() // shows the backup page and the last backup date
        {
            if (!IsAdmin()) return NoPermission();

            ViewBag.Path = GetBackupPath();
            using (var con = new SqlConnection(Db.MasterConnectionString))
            {
                // last backup date from the history of SQL Server
                ViewBag.LastBackup = con.QueryFirstOrDefault<DateTime?>(
                    @"SELECT TOP 1 backup_finish_date FROM msdb.dbo.backupset
                      WHERE database_name = 'RentalCarDB' ORDER BY backup_finish_date DESC");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Backup() // saves the database to a .bak file
        {
            if (!IsAdmin()) return NoPermission();
            try
            {
                string path = GetBackupPath();
                using (var con = new SqlConnection(Db.MasterConnectionString))
                {
                    // WITH INIT = overwrite the old backup file
                    con.Execute("BACKUP DATABASE RentalCarDB TO DISK = @path WITH INIT", new { path }, commandTimeout: 300);
                }
                TempData["Message"] = "Backup completed: " + path;
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "Backup error: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Restore() // loads the database back from the .bak file
        {
            if (!IsAdmin()) return NoPermission();
            try
            {
                string path = GetBackupPath();
                using (var con = new SqlConnection(Db.MasterConnectionString))
                {
                    // close the other connections, restore, then open the database again
                    con.Execute("ALTER DATABASE RentalCarDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    con.Execute("RESTORE DATABASE RentalCarDB FROM DISK = @path WITH REPLACE", new { path }, commandTimeout: 300);
                    con.Execute("ALTER DATABASE RentalCarDB SET MULTI_USER");
                }
                // old connections in the pool are not valid anymore
                SqlConnection.ClearAllPools();
                TempData["Message"] = "Restore completed from: " + path;
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "Restore error: " + ex.Message;
                // try to make the database usable again
                try
                {
                    using (var con = new SqlConnection(Db.MasterConnectionString))
                        con.Execute("ALTER DATABASE RentalCarDB SET MULTI_USER");
                }
                catch { }
            }
            return RedirectToAction("Index");
        }
    }
}

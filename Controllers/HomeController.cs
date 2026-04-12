using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication8.Models;
using System.Data.OleDb;
using System.Collections.Generic;
using static System.Reflection.Metadata.BlobBuilder;

namespace WebApplication8.Controllers
{
    public class HomeController : Controller
    {
        string connection =
             @"Provider=Microsoft.ACE.OLEDB.12.0;
    Data Source=C:\Users\hp\OneDrive\Documents\Library.accdb";
        public IActionResult Index(string search)
        {
            List<Book> list = new List<Book>();

            using (OleDbConnection con = new OleDbConnection(connection))
            {
                con.Open();

                string query = "SELECT * FROM library";

                if (!string.IsNullOrEmpty(search))
                {
                    query = "SELECT * FROM library WHERE BookName LIKE ?";
                }

                OleDbCommand cmd = new OleDbCommand(query, con);

                if (!string.IsNullOrEmpty(search))
                {
                    cmd.Parameters.AddWithValue("?", "%" + search + "%");
                }

                OleDbDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Book
                    {
                        Id = (int)dr["ID"],
                        BookName = dr["BookName"].ToString(),
                        ISBN = dr["ISBN"].ToString(),
                        Author = dr["Author"].ToString(),
                        ShelfNo = dr["ShelfNo"].ToString()
                    });
                }
            }

            return View(list);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

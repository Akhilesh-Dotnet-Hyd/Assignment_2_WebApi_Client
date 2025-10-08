using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_WebApi_Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiBaseUrl = "http://localhost:5099/api/employee";
            List<Employee> employees = new List<Employee>();
            HttpClient client = new HttpClient();
            try
            {
                employees = await client.GetFromJsonAsync<List<Employee>>(apiBaseUrl);
                foreach (var item in employees)
                {
                    Console.WriteLine($"Employee ID:{item.Id}\nName:{item.Name}\nDepartment:{item.Department}\nMobile:{item.MobileNo}\nEmail:{item.Email}\n-------------------");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}

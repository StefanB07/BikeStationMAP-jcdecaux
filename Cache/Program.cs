using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Web;

namespace Cache
{
    class Program
    {
        static void Main(string[] args)
        {
            Uri baseAddress = new Uri("http://localhost:8733/Design_Time_Addresses/Cache/Service1/");

            using (WebServiceHost host = new WebServiceHost(typeof(CacheService1), baseAddress))
            {

                ServiceEndpoint ep = host.AddServiceEndpoint(typeof(ICacheService1), new WebHttpBinding(), "rest");
                try
                {
                    host.Open();

                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("cache started");
                    Console.WriteLine($"URL: {baseAddress}");
                    Console.WriteLine("press any key + enter to stop");
                    Console.WriteLine("--------------------------------------------------");

                    Console.ReadLine();
                    host.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An exception occurred: {0}", ex.Message);
                    Console.WriteLine("try running as admin");
                    Console.ReadLine();
                }
            }
        }
    }
}
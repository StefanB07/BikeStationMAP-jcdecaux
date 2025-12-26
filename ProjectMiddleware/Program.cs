using System;
using System.ServiceModel;
using System.ServiceModel.Description; 
using System.ServiceModel.Web;
using ProjectMiddleware;

namespace ProjectMiddleware
{
    class Program
    {
        static void Main(string[] args)
        {
            Uri baseAddress = new Uri("http://localhost:8733/Design_Time_Addresses/ProjectMiddleware/Service1/");

            using (ServiceHost host = new ServiceHost(typeof(Service1), baseAddress))
            {
                host.AddServiceEndpoint(typeof(IService1), new BasicHttpBinding(), "");

                ServiceMetadataBehavior smb = new ServiceMetadataBehavior();
                smb.HttpGetEnabled = true;
                host.Description.Behaviors.Add(smb);

                ServiceEndpoint ep = host.AddServiceEndpoint(typeof(IService1), new WebHttpBinding(), "rest");

                ep.Behaviors.Add(new WebHttpBehavior
                {
                    HelpEnabled = true,
                    DefaultOutgoingResponseFormat = WebMessageFormat.Json,
                    AutomaticFormatSelectionEnabled = true
                });

                try
                {
                    host.Open();
                    Console.WriteLine("===============================================");
                    Console.WriteLine("MIDDLEWARE (HYBRID) RUNNING ON 8733");
                    Console.WriteLine($"SOAP Address: {baseAddress}");
                    Console.WriteLine($"REST Address: {baseAddress}rest");
                    Console.WriteLine("===============================================");
                    Console.WriteLine("Press Enter to stop...");
                    Console.ReadLine();
                    host.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("CRASH: " + ex.Message);
                    Console.ReadLine();
                }
            }
        }
    }
}
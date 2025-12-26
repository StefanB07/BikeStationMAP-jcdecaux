using System;
using System.Collections.Generic;
using System.Device.Location;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using classes;


// http server start info
// in powershell: py -m http.start 5500
// then weblink: http://localhost:5500/

namespace ProjectMiddleware
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetDataUsingDataContract(CompositeType composite);

        [OperationContract]
        [WebGet(UriTemplate = "stations", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<List<GeneralStation>> GetStations();

        [OperationContract]
        [WebGet(UriTemplate = "closest?latitude={latitude}&longitude={longitude}&contract={contract}", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<Station> ClosestStation(double latitude, double longitude, string contract);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "route", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<string> GetRoute(RouteRequest request);

        [OperationContract]
        [WebInvoke(Method = "OPTIONS", UriTemplate = "route", BodyStyle = WebMessageBodyStyle.Bare)]
        void RouteOptions();

        [OperationContract]
        [WebGet(UriTemplate = "closestPickup?latitude={latitude}&longitude={longitude}&contract={contract}", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<Station> ClosestPickup(double latitude, double longitude, string contract);

        [OperationContract]
        [WebGet(UriTemplate = "closestDropoff?latitude={latitude}&longitude={longitude}&contract={contract}", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<Station> ClosestDropoff(double latitude, double longitude, string contract);
    }

    [DataContract]
    public class RouteRequest
    {
        [DataMember] public string Profile { get; set; }
        [DataMember] public double FromLat { get; set; }
        [DataMember] public double FromLng { get; set; }
        [DataMember] public double ToLat { get; set; }
        [DataMember] public double ToLng { get; set; }
        [DataMember] public string ApiKey { get; set; }
    }

    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";
        [DataMember] public bool BoolValue { get => boolValue; set => boolValue = value; }
        [DataMember] public string StringValue { get => stringValue; set => stringValue = value; }
    }
}

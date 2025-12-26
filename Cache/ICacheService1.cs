using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Threading.Tasks;
using Cache.Models;

namespace Cache
{
    [ServiceContract]
    public interface ICacheService1
    {
        // GET /CacheService1.svc/contracts
        [OperationContract]
        [WebGet(UriTemplate = "contracts", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<List<GeneralStation>> GetContracts();

        // GET /CacheService1.svc/stations?contract={contract}
        [OperationContract]
        [WebGet(UriTemplate = "stations?contract={contract}", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        Task<List<Station>> GetStations(string contract);
    }
}
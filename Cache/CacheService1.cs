using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Threading.Tasks;
using Cache.Models;
using System.Runtime.Caching;

namespace Cache
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, ConcurrencyMode = ConcurrencyMode.Multiple)]
    public class CacheService1 : ICacheService1
    {
        private static readonly GenericProxyCache<ContractsResource> _contractsCache = new GenericProxyCache<ContractsResource>();
        private static readonly GenericProxyCache<StationsResource> _stationsCache = new GenericProxyCache<StationsResource>();

        public async Task<List<GeneralStation>> GetContracts()
        {
            AddCors();

            ContractsResource res = _contractsCache.Get("all", 600.0);

            AddHitMiss("all"); 

            return res?.Items ?? new List<GeneralStation>();
        }

        public async Task<List<Station>> GetStations(string contract)
        {
            AddCors();
            if (string.IsNullOrWhiteSpace(contract)) return new List<Station>();

            StationsResource res = _stationsCache.Get(contract, 60.0);

            AddHitMiss(contract); 

            return res?.Items ?? new List<Station>();
        }

        private void AddCors()
        {
            WebOperationContext.Current?.OutgoingResponse.Headers.Add("Access-Control-Allow-Origin", "*");
        }

        private void AddHitMiss(string key)
        {
            bool exists = MemoryCache.Default.Contains(key);
            WebOperationContext.Current?.OutgoingResponse.Headers.Add("X-Cache", exists ? "HIT" : "MISS");
        }
    }
}
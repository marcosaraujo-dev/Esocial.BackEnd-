using Newtonsoft.Json;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Auditing;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway.Contracts
{


    public abstract class ApiBase
    {
        protected readonly IHttpClientFactory _httpClientFactory;
        private readonly ICallAudit _callAudit;

        protected ApiBase(IHttpClientFactory httpClientFactory, ICallAudit callAudit)
        {
            _httpClientFactory = httpClientFactory;
            _callAudit = callAudit;
        }

        protected abstract string Name { get; }

        public virtual async Task<Result> PutAsync<TEntity>(Guid id, TEntity entity)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(Name);
                var jsonPayload = JsonConvert.SerializeObject(entity);
                var stringContent = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"{id}", stringContent);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<Result>(content);
                }

                return JsonConvert.DeserializeObject<Result>(content);

            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Houve um erro durante a atualização do {Name}. Confira o log para obter mais detalhes.", JsonConvert.SerializeObject(entity));
                return new Result { Errors = new List<ErrorMessage> { new ErrorMessage(ex.Message) } };
            }
        }

        public virtual async Task<Result> PostAsync<TEntity>(TEntity entity)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(Name);
                var jsonPayload = JsonConvert.SerializeObject(entity);
                var stringContent = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync(string.Empty, stringContent);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<Result>(content);
                }

                return JsonConvert.DeserializeObject<Result>(content);

            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Houve um erro durante a gravação do {Name}. Confira o log para obter mais detalhes.", JsonConvert.SerializeObject(entity));
                return new Result { Errors = new List<ErrorMessage> { new ErrorMessage(ex.Message) } };
            }
        }

        public virtual async Task<Result> DeleteAsync(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(Name);

                var response = await client.DeleteAsync($"{id}");
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<Result>(content);
                }

                return JsonConvert.DeserializeObject<Result>(content);

            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Houve um erro durante a remoção do {Name}. Confira o log para mais detalhes.");

                return new Result { Errors = new List<ErrorMessage> { new ErrorMessage(ex.Message) } };
            }
        }

        public virtual async Task<TEntity> GetAsync<TEntity>(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient(Name);

                var response = await client.GetAsync($"{id}");
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<TEntity>(content);
                }

                return default;
            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Houve um erro durante a pesquisa do {Name}. Id={id}");

                return default;
            }
        }


        public virtual async Task<List<TEntity>> GetAllAsync<TEntity>()
        {
            try
            {
                var client = _httpClientFactory.CreateClient(Name);

                var response = await client.GetAsync(string.Empty);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<List<TEntity>>(content);
                }

                return default;
            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Houve um erro durante a pesquisa dos {Name}s.");

                return default;
            }
        }
    }
}

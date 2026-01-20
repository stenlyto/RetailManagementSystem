using System.Net.Http.Json;
using RetailManagementSystem.Api.Contracts.Requests;
using RetailManagementSystem.Api.Contracts.Responses;

namespace RetailManagementSystem.Web.Services;

public class CentralApiService
{
	private readonly HttpClient _httpClient;

	public CentralApiService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	// Stores
	public async Task<IEnumerable<StoreResponse>> GetStoresAsync()
	{
		var response = await _httpClient.GetFromJsonAsync<IEnumerable<StoreResponse>>("api/stores");
		return response ?? [];
	}

	public async Task<StoreResponse?> GetStoreAsync(Guid id)
	{
		return await _httpClient.GetFromJsonAsync<StoreResponse>($"api/stores/{id}");
	}

	public async Task<StoreResponse?> CreateStoreAsync(CreateStoreRequest request)
	{
		var response = await _httpClient.PostAsJsonAsync("api/stores", request);
		if (response.IsSuccessStatusCode)
		{
			return await response.Content.ReadFromJsonAsync<StoreResponse>();
		}
		return null;
	}

	public async Task<bool> DeleteStoreAsync(Guid id)
	{
		var response = await _httpClient.DeleteAsync($"api/stores/{id}");
		return response.IsSuccessStatusCode;
	}

	// Products
	public async Task<IEnumerable<CentralProductResponse>> GetProductsAsync()
	{
		var response = await _httpClient.GetFromJsonAsync<IEnumerable<CentralProductResponse>>("api/products");
		return response ?? [];
	}

	public async Task<CentralProductResponse?> GetProductAsync(Guid id)
	{
		return await _httpClient.GetFromJsonAsync<CentralProductResponse>($"api/products/{id}");
	}

	public async Task<IEnumerable<CentralProductResponse>> GetProductsByStoreAsync(Guid storeId)
	{
		var response = await _httpClient.GetFromJsonAsync<IEnumerable<CentralProductResponse>>($"api/products/by-store/{storeId}");
		return response ?? [];
	}

	public async Task<CentralProductResponse?> CreateProductAsync(CentralCreateProductRequest request)
	{
		var response = await _httpClient.PostAsJsonAsync("api/products", request);
		if (response.IsSuccessStatusCode)
		{
			return await response.Content.ReadFromJsonAsync<CentralProductResponse>();
		}
		return null;
	}

	public async Task<CentralProductResponse?> UpdateProductAsync(Guid id, UpdateProductRequest request)
	{
		var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", request);
		if (response.IsSuccessStatusCode)
		{
			return await response.Content.ReadFromJsonAsync<CentralProductResponse>();
		}
		return null;
	}

	public async Task<bool> DeleteProductAsync(Guid id)
	{
		var response = await _httpClient.DeleteAsync($"api/products/{id}");
		return response.IsSuccessStatusCode;
	}

	public async Task<bool> AddProductToStoreAsync(Guid productId, Guid storeId)
	{
		var response = await _httpClient.PostAsync($"api/products/{productId}/stores/{storeId}", null);
		return response.IsSuccessStatusCode;
	}

	public async Task<bool> RemoveProductFromStoreAsync(Guid productId, Guid storeId)
	{
		var response = await _httpClient.DeleteAsync($"api/products/{productId}/stores/{storeId}");
		return response.IsSuccessStatusCode;
	}
}

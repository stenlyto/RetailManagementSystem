using AutoMapper;
using RetailManagementSystem.Api.Contracts.Responses;
using RetailManagementSystem.Domain.Entities;

namespace RetailManagementSystem.Application.Mappings;

/// <summary>
/// Mapping profile for Domain Entities to API Contracts Responses
/// </summary>
public class ApiContractsMappingProfile : Profile
{
	public ApiContractsMappingProfile()
	{
		// Product (Store) -> ProductResponse
		CreateMap<Product, ProductResponse>()
			.ConstructUsing(src => new ProductResponse(
				src.Id,
				src.Name,
				src.Description,
				src.Price,
				src.MinPrice,
				src.CreatedOn,
				src.UpdatedOn));

		// CentralProduct -> CentralProductResponse
		CreateMap<CentralProduct, CentralProductResponse>()
			.ConstructUsing((src, ctx) => new CentralProductResponse(
				src.Id,
				src.Name,
				src.Description,
				src.Price,
				src.MinPrice,
				src.CreatedOn,
				src.UpdatedOn,
				ctx.Mapper.Map<IEnumerable<ProductStoreAssociationResponse>>(src.StoreProducts)));

		// StoreProduct -> ProductStoreAssociationResponse
		CreateMap<StoreProduct, ProductStoreAssociationResponse>()
			.ConstructUsing(src => new ProductStoreAssociationResponse(
				src.StoreId,
				src.Store != null ? src.Store.Code : string.Empty,
				src.Store != null ? src.Store.Name : "Unknown",
				src.CreatedFromCentral,
				src.CreatedOn));

		// Store -> StoreResponse
		CreateMap<Store, StoreResponse>()
			.ConstructUsing(src => new StoreResponse(
				src.Id,
				src.Code,
				src.Name,
				src.ApiUrl,
				src.IsActive));
	}
}

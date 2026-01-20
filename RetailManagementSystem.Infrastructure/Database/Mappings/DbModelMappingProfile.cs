using AutoMapper;
using RetailManagementSystem.Domain.Entities;
using RetailManagementSystem.Infrastructure.Database.Models;

namespace RetailManagementSystem.Infrastructure.Database.Mappings;

/// <summary>
/// AutoMapper profile for mapping between Domain entities and Database models
/// </summary>
public class DbModelMappingProfile : Profile
{
	public DbModelMappingProfile()
	{
		// Product mappings (Store database)
		CreateMap<Product, ProductDbModel>();
		CreateMap<ProductDbModel, Product>();

		// CentralProduct mappings (Central database)
		CreateMap<CentralProduct, CentralProductDbModel>()
			.ForMember(dest => dest.StoreProducts, opt => opt.Ignore()); // Handle separately

		CreateMap<CentralProductDbModel, CentralProduct>()
			.ForMember(dest => dest.StoreProducts, opt => opt.MapFrom(src => src.StoreProducts));

		// Store mappings
		CreateMap<Store, StoreDbModel>()
			.ForMember(dest => dest.StoreProducts, opt => opt.Ignore());

		CreateMap<StoreDbModel, Store>();

		// StoreProduct mappings
		CreateMap<StoreProduct, StoreProductDbModel>()
			.ForMember(dest => dest.Store, opt => opt.Ignore())
			.ForMember(dest => dest.Product, opt => opt.Ignore());

		CreateMap<StoreProductDbModel, StoreProduct>()
			.ForMember(dest => dest.Store, opt => opt.MapFrom(src => src.Store != null ? new Store
			{
				Id = src.Store.Id,
				Code = src.Store.Code,
				Name = src.Store.Name,
				ApiUrl = src.Store.ApiUrl,
				CreatedOn = src.Store.CreatedOn,
				IsActive = src.Store.IsActive
			} : null));
	}
}

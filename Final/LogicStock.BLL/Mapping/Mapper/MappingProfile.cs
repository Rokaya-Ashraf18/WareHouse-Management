
using AutoMapper;
using LogicStock.BLL.ModelDTOs.ProductDTOs.LogicStock.BLL.ModelDTOs.ProductDTOs;
using LogicStock.BLL.ModelDTOs.WarehouseDTOs;

namespace LogicStock.BLL.Mapping.Mapper
    {
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {

                CreateMap<Product, ProductDTO>().ReverseMap();

                CreateMap<Product, CreateProductDTO>().ReverseMap();

                CreateMap<Product, UpdateProductDTO>().ReverseMap();

                CreateMap<Product, ProductDetailsDTO>()
                    .ForMember(dest => dest.Id,
                        opt => opt.MapFrom(src => src.ProductId))
                    .ForMember(dest => dest.MinimumStock,
                        opt => opt.MapFrom(src => src.MinStockLevel))
                    .ForMember(dest => dest.Category,
                        opt => opt.MapFrom(src => src.Category.Name))
                    .ForMember(dest => dest.SupplierName,
                        opt => opt.MapFrom(src => src.Supplier.Name))
                    .ForMember(dest => dest.WarehouseBalances,
                        opt => opt.MapFrom(src => src.StockLevels));

                CreateMap<StockLevel, ProductBalanceDTO>()
                    .ForMember(dest => dest.WarehouseName,
                        opt => opt.MapFrom(src => src.Warehouse.Name));

            // Warehouse
              CreateMap<Warehouse, WarehouseDTO>().ReverseMap();
              CreateMap<UpdateWarehouseDTO, Warehouse>();
            //Suppliers
            CreateMap<Supplier, SupplierDTO>();
            CreateMap<CreateSupplierDTO, Supplier>();
            CreateMap<UpdateSupplierDTO, Supplier>();


        }
        }
    }

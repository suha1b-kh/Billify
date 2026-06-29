using AutoMapper;
using Billify.Application.Features.CustomerAccounts.Queries.GetCustomerAccounts;
using Billify.Application.Features.Invoices.Queries.GetInvoices;
using Billify.Application.Features.Services.Queries.GetServices;
using Billify.Domain.Entities;

namespace Billify.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CustomerAccount, CustomerAccountDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Balance, o => o.Ignore());

        CreateMap<Service, ServiceDto>()
            .ForMember(d => d.PricingType, o => o.MapFrom(s => s.PricingType.ToString()));

        CreateMap<Invoice, InvoiceDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());

        CreateMap<InvoiceLine, InvoiceLineDto>()
            .ForMember(d => d.ServiceName, o => o.Ignore());
    }
}

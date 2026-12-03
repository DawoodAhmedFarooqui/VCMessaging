using VCMessaging.Application.Models;
using VCMessaging.Application.Exceptions;
using VCMessaging.Application.Contracts;

namespace VCMessaging.Application.Services;

public class CustomerService(ICustomerRepository customerRepository)
{
    public async Task<CustomerResponseDTO> GetByCreditNumberAsync(string creditNumber, 
                                                                  CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByCreditNumberAsync(creditNumber, cancellationToken)
            ?? throw new NotFoundException($"Customer does not exists with this credit number '{creditNumber}'.");

        return new CustomerResponseDTO(customer.Id,
                                    customer.CreditNumber,
                                    customer.Name,
                                    customer.PhoneNumber,
                                    customer.Amount,
                                    customer.DueDate);
    }
}
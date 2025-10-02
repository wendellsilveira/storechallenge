using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Customers.Queries
{
    public class GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerByIdQuery, Customer>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Customer> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.CustomerRepository.GetCustomerById(request.Id);
        }
    }
}
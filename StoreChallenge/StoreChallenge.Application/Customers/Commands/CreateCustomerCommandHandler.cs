using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Customers.Commands
{
    public class CreateCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateCustomerCommand, Customer>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Customer> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var newCustomer = new Customer(request.Name, request.Email, request.Phone);
            await _unitOfWork.CustomerRepository.AddCustomer(newCustomer);
            await _unitOfWork.CommitAsync();
            return newCustomer;
        }
    }
}

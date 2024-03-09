// Namespace declaration for the user-related queries in the application
namespace CarpoolClub.Application.Users.Queries
{
    // Handler class for processing the GetUserByLoginQuery, implementing IRequestHandler interface
    public class GetUserByLoginQueryHandler : IRequestHandler<GetUserByLoginQuery, UserDto>
    {
        // Private fields to store dependencies - Unit of Work and AutoMapper
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor to initialize the handler with required dependencies
        public GetUserByLoginQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Implementation of the Handle method to process the GetUserByLoginQuery
        public async Task<UserDto> Handle(GetUserByLoginQuery request, CancellationToken cancellationToken)
        {
            // Retrieving a user by login credentials (email and password) using Unit of Work
            var user = await _unitOfWork.Users.GetAll().AsNoTracking().Include(x => x.Setting)
                .Where(x => x.EmailAddress == request.EmailAddress && x.Password == request.Password)
                .SingleOrDefaultAsync();

            // Checking if a valid user is found
            if (user is not null)
            {
                // Mapping the user data to UserDto for response
                var loggedInUser = _mapper.Map<UserDto>(user);
                return loggedInUser;
            }

            // Returning null if user is not found
            return null;

            // Throwing an exception for unauthorized access if credentials are invalid
            throw new UnAuthorizedException("Invalid Email or Password.");
        }
    }
}

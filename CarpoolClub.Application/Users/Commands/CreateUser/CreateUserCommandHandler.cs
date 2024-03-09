// Namespace declaration for the CreateUser commands in the application
namespace CarpoolClub.Application.Users.Commands.CreateUser
{
    // Handler class for processing the CreateUserCommand, implementing IRequestHandler interface
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        // Private fields to store dependencies - Unit of Work and AutoMapper
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor to initialize the handler with required dependencies
        public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Implementation of the Handle method to process the CreateUserCommand
        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Mapping the CreateUserCommand to a User entity
            var user = _mapper.Map<User>(request);

            // Creating a new user using the Unit of Work
            await _unitOfWork.Users.CreateAsync(user);

            // Creating default settings for the new user
            var setting = new Setting
            {
                UserId = user.Id,
                PrimaryColor = "#1976d2",
                SecondaryColor = "#9c27b0",
                TextColor = "#000000DE",
                TextSize = 16
            };

            // Creating settings for the user using the Unit of Work
            await _unitOfWork.Settings.CreateAsync(setting);

            // Completing the Unit of Work transaction
            await _unitOfWork.CompleteAsync();

            // Retrieving the user data after creation
            var userData = await _unitOfWork.Users.GetAll()
                .SingleOrDefaultAsync(userData => userData.Id == user.Id);

            // Mapping the user data to UserDto for response
            return _mapper.Map<UserDto>(userData);
        }
    }
}

using CarpoolClub.Application.Common.Security;
﻿namespace CarpoolClub.Application.Users.Commands.CreateUser;
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request);
        user.Password = PasswordHelper.Hash(request.Password);

        await _unitOfWork.Users.CreateAsync(user);

        var setting = new Setting
        {
            UserId = user.Id,
            PrimaryColor = "#1976d2",
            SecondaryColor = "#9c27b0",
            TextColor = "#000000DE",
            TextSize = 16
        };

        await _unitOfWork.Settings.CreateAsync(setting);
        await _unitOfWork.CompleteAsync();

        var userData = await _unitOfWork.Users.GetAll()
            .SingleOrDefaultAsync(userData => userData.Id == user.Id);

        return _mapper.Map<UserDto>(userData);
    }
}

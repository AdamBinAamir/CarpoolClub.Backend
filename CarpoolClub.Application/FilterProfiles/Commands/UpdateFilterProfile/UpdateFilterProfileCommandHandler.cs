namespace CarpoolClub.Application.FilterProfiles.Commands.UpdateFilterProfile;
public class UpdateFilterProfileCommandHandler : IRequestHandler<UpdateFilterProfileCommand, FilterProfileDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateFilterProfileCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<FilterProfileDto> Handle(UpdateFilterProfileCommand request, CancellationToken cancellationToken)
    {
        var filterProfile = await _unitOfWork.FilterProfiles.Find(profile => profile.Id == request.Id);

        if (filterProfile == null)
            throw new NotFoundException($"Filter profile with id {request.Id} not found.");

        var updatedFilterProfile = _mapper.Map(request, filterProfile);

        _unitOfWork.FilterProfiles.Update(updatedFilterProfile);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return _mapper.Map<FilterProfileDto>(updatedFilterProfile);
    }
}

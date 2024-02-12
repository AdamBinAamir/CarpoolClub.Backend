namespace CarpoolClub.Application.Common.Interfaces;
public interface IDistanceMatrixClient
{
    public Task<DistanceMatrix> GetDistanceMatrixAsync(string origin, string destination);
}

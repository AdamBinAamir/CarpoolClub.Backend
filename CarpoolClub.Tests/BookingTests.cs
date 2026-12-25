using CarpoolClub.Application.Common.Exceptions;
using CarpoolClub.Application.Rides.Commands.BookRide;
using CarpoolClub.Application.Rides.Commands.CancelBooking;
using CarpoolClub.Application.Rides.Commands.CreateRide;
using CarpoolClub.Application.Rides.Queries.GetUserRides;
using FluentValidation.TestHelper;
using ValidationException = CarpoolClub.Application.Common.Exceptions.ValidationException;

namespace CarpoolClub.Tests;

public class BookingTests
{
    [Fact]
    public async Task Passenger_can_book_a_seat_and_capacity_goes_down()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 3);

        var passenger = Guid.NewGuid();
        h.CurrentUser.Id = passenger;
        var ride = await new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new BookRideCommand { Id = rideId }, default);

        Assert.Equal(2, ride.PersonCapacity);
    }

    [Fact]
    public async Task Driver_cannot_book_their_own_ride()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 3);

        var handler = new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser);
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.Handle(new BookRideCommand { Id = rideId }, default));
    }

    [Fact]
    public async Task Same_passenger_cannot_book_the_same_ride_twice()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 3);

        h.CurrentUser.Id = Guid.NewGuid();
        var handler = new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser);
        await handler.Handle(new BookRideCommand { Id = rideId }, default);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.Handle(new BookRideCommand { Id = rideId }, default));
    }

    [Fact]
    public async Task Full_ride_rejects_new_bookings()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 1);

        h.CurrentUser.Id = Guid.NewGuid();
        await new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new BookRideCommand { Id = rideId }, default);

        h.CurrentUser.Id = Guid.NewGuid();
        await Assert.ThrowsAsync<ConflictException>(() =>
            new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
                .Handle(new BookRideCommand { Id = rideId }, default));
    }

    [Fact]
    public async Task Departed_ride_cannot_be_booked()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 3, departure: DateTime.UtcNow.AddDays(1));

        // Move the departure into the past directly, the way a ride that has already left looks in the database.
        var ride = h.Db.Rides.Single(r => r.Id == rideId);
        ride.DepartureTime = DateTime.UtcNow.AddHours(-1);
        await h.Db.SaveChangesAsync();

        h.CurrentUser.Id = Guid.NewGuid();
        await Assert.ThrowsAsync<ValidationException>(() =>
            new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
                .Handle(new BookRideCommand { Id = rideId }, default));
    }

    [Fact]
    public async Task Cancelling_a_booking_gives_the_seat_back()
    {
        using var h = new RideTestHarness();
        var rideId = await h.CreateRideAsync(seats: 2);

        h.CurrentUser.Id = Guid.NewGuid();
        await new BookRideCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new BookRideCommand { Id = rideId }, default);

        var ride = await new CancelBookingCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new CancelBookingCommand { RideId = rideId }, default);

        Assert.Equal(2, ride.PersonCapacity);

        var myRides = await new GetUserRidesQueryHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new GetUserRidesQuery(), default);
        Assert.Empty(myRides);
    }

    [Fact]
    public void Ride_with_departure_in_the_past_fails_validation()
    {
        var validator = new CreateRideCommandValidator();
        var result = validator.TestValidate(new CreateRideCommand
        {
            Departure = "Islamabad",
            Arrival = "Lahore",
            PersonCapacity = 3,
            Price = 500,
            DepartureTime = DateTime.UtcNow.AddDays(-1),
        });

        result.ShouldHaveValidationErrorFor(x => x.DepartureTime);
    }
}

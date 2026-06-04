namespace HotelBooking.Api.Models.Dto;

public sealed record UserRegisterResponse(Guid Id, string FirstName, string LastName,string Email);
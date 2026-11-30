namespace CoworkingManagement.Application.Common;

public static class AppErrors
{
    public static class Auth
    {
        public const string EmailAlreadyExists = "User with this email already exists";
        public const string InvalidCredentials = "Invalid email or password";
        public const string UserNotFound = "User not found";
    }

    public static class Zone
    {
        public const string NotFound = "Zone not found";
        public const string NotAvailable = "Zone is not available";
        public const string LocationNotFound = "Location not found for the given zone";
    }

    public static class Booking
    {
        public const string NotFound = "Booking not found";
        public const string TimeOverlap = "The zone is already booked for this time period";
        public const string InvalidTimeRange = "Start time must be before end time";
        public const string PastStartTime = "Start time cannot be in the past";
        public const string AccessDenied = "You do not have access to this booking";
    }

    public static class Tariff
    {
        public const string NotFound = "Tariff not found";
        public const string AlreadyExists = "Tariff for this zone type already exists";
        public const string UnsupportedType = "Unsupported tariff type";
    }

    public static class Location
    {
        public const string NotFound = "Location not found";
    }
}

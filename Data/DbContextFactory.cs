namespace MilitaryAirfieldApp.Data
{
    public static class DbContextFactory
    {
        public static MilitaryAirfieldContext Create() => new MilitaryAirfieldContext();
    }
}
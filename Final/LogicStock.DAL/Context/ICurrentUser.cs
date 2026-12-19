namespace LogicStock.DAL.Context
{
    // Lets the DAL know who is logged in without depending on ASP.NET Core.
    public interface ICurrentUser
    {
        string UserName { get; }
    }
}

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetPagedAsync(int page, int pageSize);
    Task<UserDto?> GetByIdAsync(int id);
}
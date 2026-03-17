using System.Collections.Generic;

namespace CrudReflectionAndSPAndDTOTest
{
    public class UserRepository
    {
        public List<UserDTO> GetAllUsers()
            => SqlHelper.ExecuteQueryAll<UserDTO>("SP_GetAllUsers");

        public UserDTO GetUser(int UserID)
            => SqlHelper.ExecuteQuerySingle<UserDTO>("SP_GetUserByID", new { UserID });

        public bool AddUser(UserDTO user)
            => SqlHelper.ExecuteNonQuery("SP_AddNewUser", user, true) > 0;

        public bool UpdateUser(UserDTO user)
            => SqlHelper.ExecuteNonQuery("SP_UpdateUser", user) > 0;

        public bool DeleteUser(int UserID)
            => SqlHelper.ExecuteNonQuery("SP_DeleteUser", new { UserID }) > 0;
    }
}
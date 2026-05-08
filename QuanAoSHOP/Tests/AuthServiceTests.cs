/* Tests are excluded from the build to avoid missing test framework references in this project.
   To enable these tests, move them to a test project that references MSTest or add the appropriate
   test framework package/references. */

#if false
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuanAoSHOP.Services;
using QuanAoSHOP.Data;

namespace QuanAoSHOP.Tests
{
    [TestClass]
    public class AuthServiceTests
    {
        [TestMethod]
        public void Register_And_Authenticate_Works()
        {
            using (var db = new AppDbContext())
            {
                var auth = new AuthService(db);
                var username = "testuser" + Guid.NewGuid().ToString("N");
                var user = auth.Register(username, "password123");
                Assert.IsNotNull(user);

                var authUser = auth.Authenticate(username, "password123");
                Assert.IsNotNull(authUser);
                Assert.AreEqual(username, authUser.Username);
            }
        }
    }
}
#endif

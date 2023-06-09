using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;

namespace UnitTest
{
    [TestClass]
    public class UnitTestBanController
    {
        private BanController banController = new BanController(new UnitTestBanDAL());
        private UserController userController = new UserController(new UnitTestUserDAL());

        User member = new User("andr", "password123", "andrei@gmail.com", false);
        User admin = new User("admin", "adminpass", "admin@sprh.com", true);
        
        private DateOnly startDate = new DateOnly(2023, 05, 15);
        private DateOnly endDate = new DateOnly(2024, 05, 15);
        private string reason = "Cheating in ranked speedrun id = 5";


        [TestMethod] //SUCCESS
        public void CreateBanTest()
        {
            //Arrange
            userController.Create(member);
            userController.Create(admin);
            member = userController.GetUserFromUsername(member.Username);
            admin = userController.GetUserFromUsername(admin.Username);
            bool result;
            //Act
            Ban ban = new(startDate, endDate, reason, member, admin);
            result = banController.Create(ban);
            //Assert
            Assert.AreEqual(true, result);

        }

        [TestMethod] //EDGE CASE
        public void CreateNullTest()
        {
            //Arrange
            Ban ban = null;
            bool result;
            //Act
            result = banController.Create(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void ReadAllTest()
        {
            //Arrange
            member = userController.GetUserFromUsername(member.Username);
            admin = userController.GetUserFromUsername(admin.Username);
            Ban ban = new(startDate, endDate, reason, member, admin);
            banController.Create(ban);
            //Act
            List<Ban> bans = banController.ReadAll().ToList();
            //Assert
            Assert.AreNotEqual(0, bans.Count);
        }

        [TestMethod] //SUCCESS
        public void ReadAllSearchTest()
        {
            //Arrange
            member = userController.GetUserFromUsername(member.Username);
            admin = userController.GetUserFromUsername(admin.Username);
            Ban ban = new(startDate, endDate, reason, member, admin);
            banController.Create(ban);
            //Act
            List<Ban> bans = banController.ReadAllSearch(member.Username).ToList();
            //Assert
            Assert.AreNotEqual(0, bans.Count);
        }

    }
}
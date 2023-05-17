using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;

namespace UnitTest
{
    [TestClass]
    public class UnitTestBanController
    {
        private DateOnly startDate = new DateOnly(2023, 05, 15);
        private DateOnly endDate = new DateOnly(2024, 05, 15);
        private string reason = "Cheating in ranked speedrun id = 5";
        private User user = new User("andr", "password123", "andrei@gmail.com", false);
        private User admin = new User("admin1", "password123", "admin@sprh.com", true);

        private Ban DefaultBan
        {
            get
            {
                return new Ban(startDate, endDate, reason, user, admin);
            }
        }

        [TestMethod] //SUCCESS
        public void CreateBanTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            bool result;
            //Act
            result = banController.Create(ban);
            //Assert
            Assert.AreEqual(true, result);

        }

        [TestMethod] //EDGE CASE
        public void CreateNullTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = null;
            bool result;
            //Act
            result = banController.Create(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void CreateDuplicateTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            bool result;
            //Act
            banController.Create(ban);
            result = banController.Create(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void ReadAllTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban1 = DefaultBan;
            banController.Create(ban1);
            banController.Create(ban1);
            Ban ban2 = DefaultBan;
            banController.Create(ban2);
            //Act
            Ban[] bans = banController.ReadAll();
            //Assert
            CollectionAssert.AreEquivalent(new Ban[] { ban1, ban2 }, bans);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllIsEmptyTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            //Act
            Ban[] bans = banController.ReadAll();
            //Assert
            CollectionAssert.AreEquivalent(new Ban[] { }, bans);
        }

        [TestMethod] //SUCCESS
        public void ReadAllIdTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban1 = DefaultBan;
            banController.Create(ban1);
            banController.Create(ban1);
            Ban ban2 = DefaultBan;
            banController.Create(ban2);
            User user1 = new User("yesamine", "12345", "yesamine@gmail.com", false);
            Ban ban3 = new Ban(2, startDate, endDate, "Good reason", user1, admin);
            banController.Create(ban3);
            //Act
            Ban[] bans = banController.ReadAll(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Ban[] { ban1, ban2 }, bans);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllIdIsEmptyTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            //Act
            Ban[] bans = banController.ReadAll(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Ban[] { }, bans);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllIdNullTest() 
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            //Act
            Ban[] bans = banController.ReadAll(0);
            //Assert
            CollectionAssert.AreEquivalent(new Ban[] { }, bans);
        }

        [TestMethod] //SUCCESS
        public void UpdateTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            banController.Create(ban);
            ban.EndDate = new DateOnly(2025, 05, 15);
            bool result;
            //Act
            result = banController.Update(ban);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void UpdateNullTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            banController.Create(ban);
            ban = null;
            bool result;
            //Act
            result = banController.Update(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void UpdateNonExistentTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban1 = DefaultBan;
            banController.Create(ban1);
            Ban ban2 = DefaultBan;
            ban2.EndDate = new DateOnly(2025, 05, 15);
            bool result;
            //Act
            result = banController.Update(ban2);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void DeleteTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            banController.Create(ban);
            bool result;
            //Act
            result = banController.Delete(ban);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void DeleteNullTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            banController.Create(ban);
            ban = null;
            bool result;
            //Act
            result = banController.Delete(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void DeleteDuplicateTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban = DefaultBan;
            banController.Create(ban);
            bool result;
            //Act
            banController.Delete(ban);
            result = banController.Delete(ban);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void DeleteAllTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban1 = DefaultBan;
            banController.Create(ban1);
            banController.Create(ban1);
            Ban ban2 = DefaultBan;
            banController.Create(ban2);
            User user1 = new User("yesamine", "12345", "yesamine@gmail.com", false);
            Ban ban3 = new Ban(startDate, endDate, "Good reason", user1, admin);
            banController.Create(ban3);
            bool result;
            //Act
            result = banController.DeleteAll(user.Id);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void DeleteAllNullTest()
        {
            //Arrange
            BanController banController = new BanController(new UnitTestBanDAL());
            Ban ban1 = DefaultBan;
            banController.Create(ban1);
            banController.Create(ban1);
            Ban ban2 = DefaultBan;
            banController.Create(ban2);
            User user1 = new User("yesamine", "12345", "yesamine@gmail.com", false);
            Ban ban3 = new Ban(2, startDate, endDate, "Good reason", user1, admin);
            banController.Create(ban3);
            bool result;
            //Act
            result = banController.DeleteAll(0);
            //Assert
            Assert.AreEqual(false, result);
        }
    }
}
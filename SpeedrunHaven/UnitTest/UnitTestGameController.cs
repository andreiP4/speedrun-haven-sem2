using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class UnitTestGameController
    {
        private GameController gameController = new(new UnitTestGameDAL());

        private string name = "Minecraft";
        private string company = "Mojang";
        private DateOnly date = new DateOnly(2011, 11, 18);
        private string genres = $"{EnumGenre.Adventure.ToString()}, {EnumGenre.Sandbox.ToString()}, {EnumGenre.Survival.ToString()}";
        private string platforms = $"{EnumPlatform.Android}, {EnumPlatform.iOS}, {EnumPlatform.Linux}, {EnumPlatform.Mac}, {EnumPlatform.PC}";
        private string trailer = "https://www.youtube.com/watch?v=MmB9b5njVbA";
        private string picture = "https://upload.wikimedia.org/wikipedia/en/5/51/Minecraft_cover.png";
        private string background = "https://assets-prd.ignimgs.com/2020/08/10/minecraft-1597080527185.jpg";

        [TestMethod] //SUCCESS
        public void CreateTest()
        {
            //Arrange
            bool result;
            //Act
            Game game = new(name, company, date, genres, platforms, trailer, picture, background); ;
            result = gameController.Create(game);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void CreateNullTest()
        {
            //Arrange
            Game game = null;
            bool result;
            //Act
            result = gameController.Create(game);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void ReadByIdTest()
        {
            //Arrange            
            //Act
            Game game = gameController.ReadByID(1);
            //Assert
            Assert.AreEqual(1, game.ID);
        }

        [TestMethod] //EDGE CASE
        public void ReadByIdNonExistentTest()
        {
            //Arrange            
            //Act
            Game game = gameController.ReadByID(0);
            //Assert
            Assert.AreEqual(null, game);
        }

        [TestMethod] //SUCCESS
        public void ReadAllTest()
        {
            //Arrange            
            //Act
            List<Game> games = gameController.ReadAll().ToList();
            //Assert
            Assert.AreNotEqual(0, games.Count);
        }

        [TestMethod] //SUCCESS
        public void ReadOnePageByNameTest()
        {
            //Arrange
            Game game = gameController.ReadByID(1);
            //Act
            List<Game> games = gameController.ReadOnePageByName(0, game.Name).ToList();
            //Assert
            Assert.AreEqual(game.ID, games[0].ID);
        }

        [TestMethod] //SUCCESS
        public void ReadAllByNameTest()
        {
            //Arrange
            Game game = gameController.ReadByID(1);
            //Act
            List<Game> games = gameController.ReadAllByName(game.Name).ToList();
            //Assert
            Assert.AreEqual(game.ID, games[0].ID);
        }

        [TestMethod] //SUCCESS
        public void ReadAllSearchTest()
        {
            //Arrange
            Game game = gameController.ReadByID(1);
            //Act
            List<Game> games = gameController.ReadAllSearch(game.Name, game.Company).ToList();
            //Assert
            Assert.AreEqual(game.ID, games[0].ID);
        }

        [TestMethod] //SUCCESS
        public void UpdateTest()
        {
            //Arrange
            Game game = gameController.ReadByID(1);
            //Act
            game.Name = "Test";
            bool result = gameController.Update(game);
            //Assert
            Assert.AreEqual(result, true);
        }

        [TestMethod] //EDGE CASE
        public void UpdateNothingTest()
        {
            //Arrange
            Game game = gameController.ReadByID(0);
            //Act
            bool result = gameController.Update(game);
            //Assert
            Assert.AreEqual(result, false);
        }

        [TestMethod] //SUCCESS
        public void DeleteTest()
        {
            //Arrange
            Game game = gameController.ReadByID(1);
            //Act
            bool result = gameController.Delete(game);
            //Assert
            Assert.AreEqual(result, true);
        }

        [TestMethod] //EDGE CASES
        public void DeleteNothingTest()
        {
            //Arrange
            Game game = gameController.ReadByID(0);
            //Act
            bool result = gameController.Delete(game);
            //Assert
            Assert.AreEqual(result, false);
        }

        [TestMethod] //SUCCESS
        public void GetTotalPagesTest()
        {
            //Arrange
            int pagesize = 4;
            //Act
            int page = gameController.GetTotalPages(pagesize);
            //Assert
            Assert.AreEqual(page, 0);
        }

    }
}

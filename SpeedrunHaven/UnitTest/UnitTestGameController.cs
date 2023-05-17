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
        private string name = "Minecraft";
        private string company = "Mojang";
        private DateOnly date = new DateOnly(2011, 11, 18);
        private string genres = $"{EnumGenre.Adventure.ToString()}, {EnumGenre.Sandbox.ToString()}, {EnumGenre.Survival.ToString()}";
        private string platforms = $"{EnumPlatform.Android}, {EnumPlatform.iOS}, {EnumPlatform.Linux}, {EnumPlatform.Mac}, {EnumPlatform.PC}";
        private string trailer = "https://www.youtube.com/watch?v=MmB9b5njVbA";
        private string picture = "https://upload.wikimedia.org/wikipedia/en/5/51/Minecraft_cover.png";

        private Game DefaultGame
        {
            get
            {
                return new Game(name, company, date, trailer, genres, platforms, picture);
            }
        }

        [TestMethod] //SUCCESS
        public void CreateTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            bool result;
            //Act
            result = gameController.Create(game);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void CreateNullTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = null;
            bool result;
            //Act
            result = gameController.Create(game);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void CreateDuplicateTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            bool result;
            //Act
            gameController.Create(game);
            result = gameController.Create(game);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void ReadAllTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            //Act
            Game[] games = gameController.ReadAll();
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllIsEmptyTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            //Act
            Game[] games = gameController.ReadAll();
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { }, games);
        }

        [TestMethod] //SUCCESS
        public void ReadOnePageTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            //Act
            Game[] games = gameController.ReadOnePage(0);
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadOnePageIsEmptyTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            //Act
            Game[] games = gameController.ReadOnePage(1);
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { }, games);
        }

        [TestMethod] //SUCCESS
        public void ReadByIdTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            //Act
            Game result = gameController.ReadByID(game1.ID);
            //Assert
            Assert.AreEqual(game1, result);
        }

        [TestMethod] //EDGE CASE
        public void ReadByIdNullTest() 
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            //Act
            Game result = gameController.ReadByID(0);
            //Assert
            Assert.AreEqual(null, result);
        }

        [TestMethod] //SUCCESS
        public void ReadAllByNameTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            Game game3 = DefaultGame;
            game3.Name = "Minecraft 2";
            gameController.Create(game3);
            //Act
            Game[] games = gameController.ReadAllByName(game1.Name);
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllByNameNullTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            Game game3 = DefaultGame;
            game3.Name = "Minecraft 2";
            gameController.Create(game3);
            //Act
            Game[] games = gameController.ReadAllByName("");
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2, game3 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllByNameIsEmptyTest() 
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            //Act
            Game[] games = gameController.ReadAllByName("");
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { }, games);
        }

        [TestMethod] //SUCCESS
        public void ReadAllByCompanyTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            Game game3 = DefaultGame;
            game3.Name = "Minecraft 2";
            gameController.Create(game3);
            //Act
            Game[] games = gameController.ReadAllByCompany(game1.Company);
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllByCompanyNullTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            gameController.Create(game2);
            Game game3 = DefaultGame;
            game3.Name = "Minecraft 2";
            gameController.Create(game3);
            //Act
            Game[] games = gameController.ReadAllByCompany("");
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { game1, game2, game3 }, games);
        }

        [TestMethod] //EDGE CASE
        public void ReadAllByCompanyIsEmptyTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            //Act
            Game[] games = gameController.ReadAllByCompany("");
            //Assert
            CollectionAssert.AreEquivalent(new Game[] { }, games);
        }

        [TestMethod] //SUCCESS
        public void UpdateTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            gameController.Create(game);
            game.Name = "Minecraft 2";
            bool result;
            //Act
            result = gameController.Update(game);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void UpdateNullTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            gameController.Create(game);
            game = null;
            bool result;
            //Act
            result = gameController.Update(game);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void UpdateNonExistent()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game1 = DefaultGame;
            gameController.Create(game1);
            Game game2 = DefaultGame;
            game2.Name = "Minecraft 2";
            bool result;
            //Act
            result = gameController.Update(game2);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
        public void DeleteTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            gameController.Create(game);
            bool result;
            //Act
            result = gameController.Delete(game);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
        public void DeleteNullTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            gameController.Create(game);
            game = null;
            bool result;
            //Act
            result = gameController.Delete(game);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //EDGE CASE
        public void DeleteDuplicateTest()
        {
            //Arrange
            GameController gameController = new GameController(new UnitTestGameDAL());
            Game game = DefaultGame;
            gameController.Create(game);
            bool result;
            //Act
            gameController.Delete(game);
            result = gameController.Delete(game);
            //Assert
            Assert.AreEqual(false, result);
        }
    }
}

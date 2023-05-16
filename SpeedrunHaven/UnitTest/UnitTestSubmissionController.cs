using ClassLibrary.Controllers;
using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest
{
    [TestClass]
    public class UnitTestSubmissionController
    {
        private User user = new User("andr", "password123", "andrei@gmail.com", false);
        private Game game = new Game("Minecraft", "Mojang", new DateOnly(2011, 11, 18), $"{EnumGenre.Adventure.ToString()}, {EnumGenre.Sandbox.ToString()}, {EnumGenre.Survival.ToString()}", $"{EnumPlatform.Android}, {EnumPlatform.iOS}, {EnumPlatform.Linux}, {EnumPlatform.Mac}, {EnumPlatform.PC}", "https://www.youtube.com/watch?v=MmB9b5njVbA", "https://upload.wikimedia.org/wikipedia/en/5/51/Minecraft_cover.png");
        private DateOnly date = new DateOnly(2023, 05, 10);
        private TimeOnly time = new TimeOnly(0, 8, 1);
        private EnumPlatform platform = EnumPlatform.PC;

        private string link1 = "youtube.com/mySpeedrun";
        private string link2 = "youtube.com/mySpeedrunImproved";

        private bool tas = false;
        private bool glitchless = true;
        private bool anyPercent = true;

        private RankedSubmission DefaultRanked1
        {
            get
            {
                return new RankedSubmission(user, game, date, time, platform, link1);
            }
        }

        private RankedSubmission DefaultRanked2
        {
            get
            {
                return new RankedSubmission(user, game, date, time, platform, link2);
            }
        }

        private UnrankedSubmission DefaultUnranked
        {
            get
            {
                return new UnrankedSubmission(user, game, date, time, platform, tas, glitchless, anyPercent);
            }
        }

        [TestMethod]
        public void CreateRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission submission = DefaultRanked1;
            submissionController.CalculateRank(submission);
            bool result;
            //Act
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void CreateRankedNullTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission submission = null;
            bool result;
            //Act
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void CreateRankedDuplicateTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission submission = DefaultRanked1;
            submissionController.CalculateRank(submission);
            bool result;
            //Act
            submissionController.Create(submission);
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void CreateUnrankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            UnrankedSubmission submission = DefaultUnranked;
            bool result;
            //Act
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void CreateUnrankedNullTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            UnrankedSubmission submission = null;
            bool result;
            //Act
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void CreateUnrankedDuplicateTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            UnrankedSubmission submission = DefaultUnranked;
            bool result;
            //Act
            submissionController.Create(submission);
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void ReadAllMemberTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission = DefaultRanked1;
            submissionController.Create(rankedSubmission);
            UnrankedSubmission unrankedSubmission = DefaultUnranked;
            submissionController.Create(unrankedSubmission);
            //Act
            Submission[] submissions = submissionController.ReadAllMember(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission, unrankedSubmission }, submissions);
        }

        [TestMethod]
        public void ReadAllMemberIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            //Act
            Submission[] submissions = submissionController.ReadAllMember(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllMemberNullTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission = DefaultRanked1;
            submissionController.Create(rankedSubmission);
            UnrankedSubmission unrankedSubmission = DefaultUnranked;
            submissionController.Create(unrankedSubmission);
            //Act
            Submission[] submissions = submissionController.ReadAllMember(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission1, rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllRankedIsEmptyTest() 
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            Submission[] submissions = submissionController.ReadAllRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllPendingRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllPendingRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission1 }, submissions);
        }

        [TestMethod]
        public void ReadAllPendingRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission = DefaultRanked1;
            submissionController.Create(rankedSubmission);
            rankedSubmission.Approved = true;
            rankedSubmission.Pending = false;
            submissionController.UpdateRanked(rankedSubmission);
            Submission[] submissions = submissionController.ReadAllPendingRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllRejectedRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = false;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllRejectedRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllRejectedRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            Submission[] submissions = submissionController.ReadAllRejectedRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllPendingMemberRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllPendingMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission1 }, submissions);
        }

        [TestMethod]
        public void ReadAllPendingMemberRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission = DefaultRanked1;
            submissionController.Create(rankedSubmission);
            rankedSubmission.Approved = true;
            rankedSubmission.Pending = false;
            submissionController.UpdateRanked(rankedSubmission);
            Submission[] submissions = submissionController.ReadAllPendingMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllPendingMemberNullRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission = DefaultRanked1;
            submissionController.Create(rankedSubmission);
            Submission[] submissions = submissionController.ReadAllPendingMemberRanked(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedMemberRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedMemberRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedMemberNullRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedMemberRanked(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllRejectedMemberRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = false;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllRejectedMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllRejectedMemberRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            Submission[] submissions = submissionController.ReadAllRejectedMemberRanked(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllRejectedMemberNullTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            Submission[] submissions = submissionController.ReadAllRejectedMemberRanked(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRanked(game.ID);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameRankedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRanked(game.ID);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameNullRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRanked(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameRankedSortedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            rankedSubmission1.Approved = true;
            rankedSubmission1.Pending = false;
            submissionController.UpdateRanked(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            rankedSubmission2.Approved = true;
            rankedSubmission2.Pending = false;
            submissionController.UpdateRanked(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRankedSorted(game.ID);
            //Assert
            CollectionAssert.AreEqual(new Submission[] { rankedSubmission1, rankedSubmission2 }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameRankedSortedIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRankedSorted(game.ID);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllApprovedGameNullRankedSortedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            submissionController.Create(rankedSubmission2);
            Submission[] submissions = submissionController.ReadAllApprovedGameRankedSorted(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod]
        public void ReadAllUnrankedTest()
        {

        }

        [TestMethod]
        public void ReadAllUnrankedIsEmptyTest()
        {

        }

        [TestMethod]
        public void ReadAllMemberUnrankedTest()
        {

        }

        [TestMethod]
        public void ReadAllMemberUnrankedIsEmptyTest()
        {

        }

        [TestMethod]
        public void ReadAllMemberNullUnrankedTest()
        {

        }

        [TestMethod]
        public void ReadAllGameUnrankedTest()
        {

        }

        [TestMethod]
        public void ReadAllGameUnrankedIsEmptyTest()
        {

        }

        [TestMethod]
        public void ReadAllGameNullUnrankedTest()
        {

        }

        [TestMethod]
        public void UpdateRankedTest()
        {

        }

        [TestMethod]
        public void UpdateRankedNullTest() 
        {
            
        }

        [TestMethod]
        public void DeleteTest()
        {

        }

        [TestMethod]
        public void DeleteNullTest()
        {

        }

        [TestMethod]
        public void DeleteDuplicateTest()
        {

        }

        [TestMethod]
        public void DeleteAllMemberTest()
        {

        }

        [TestMethod]
        public void DeleteAllMemberNullTest()
        {

        }

        [TestMethod]
        public void DeleteAllMemberDuplicateTest()
        {

        }

        [TestMethod]
        public void DeleteAllGameTest()
        {

        }

        [TestMethod]
        public void DeleteAllGameNullTest()
        {

        }

        [TestMethod]
        public void DeleteAllGameDuplicateTest()
        {

        }

        [TestMethod]
        public void CalculateRankTest()
        {

        }

        [TestMethod]
        public void CalculateRankNullTest()
        {

        }
    }
}

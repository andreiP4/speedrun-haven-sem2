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
        private TimeOnly time1 = new TimeOnly(0, 8, 1);
        private TimeOnly time2 = new TimeOnly(0, 10, 30);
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
                return new RankedSubmission(user, game, date, time1, platform, link1);
            }
        }

        private RankedSubmission DefaultRanked2
        {
            get
            {
                return new RankedSubmission(user, game, date, time2, platform, link2);
            }
        }

        private UnrankedSubmission DefaultUnranked
        {
            get
            {
                return new UnrankedSubmission(user, game, date, time1, platform, tas, glitchless, anyPercent);
            }
        }

        [TestMethod] //SUCCESS
        public void CreateRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission submission = DefaultRanked1;
            bool result;
            //Act
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(true, result);
        }

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
        public void CreateRankedDuplicateTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission submission = DefaultRanked1;
            bool result;
            //Act
            submissionController.Create(submission);
            result = submissionController.Create(submission);
            //Assert
            Assert.AreEqual(false, result);
        }

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
        public void ReadAllMemberIsEmptyTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            //Act
            Submission[] submissions = submissionController.ReadAllMember(user.Id);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
        public void ReadAllRankedIsEmptyTest() 
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            Submission[] submissions = submissionController.ReadAllRanked();
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
        public void ReadAllRejectedMemberNullRankedTest()
        {
            //Arrange
            SubmissionController submissionController = new(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            Submission[] submissions = submissionController.ReadAllRejectedMemberRanked(0);
            //Assert
            CollectionAssert.AreEquivalent(new Submission[] { }, submissions);
        }

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //EDGE CASE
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

        [TestMethod] //SUCCESS
        public void ReadAllUnrankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void ReadAllUnrankedIsEmptyTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void ReadAllMemberUnrankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void ReadAllMemberUnrankedIsEmptyTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void ReadAllMemberNullUnrankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void ReadAllGameUnrankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void ReadAllGameUnrankedIsEmptyTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void ReadAllGameNullUnrankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void UpdateRankedTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void UpdateRankedNullTest() 
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void UpdateRankedNonExistentTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void DeleteTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteNullTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteDuplicateTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void DeleteAllMemberTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteAllMemberNullTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteAllMemberDuplicateTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void DeleteAllGameTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteAllGameNullTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //EDGE CASE
        public void DeleteAllGameDuplicateTest()
        {
            //Arrange

            //Act

            //Assert

        }

        [TestMethod] //SUCCESS
        public void PredictRankTest()
        {
            //Arrange
            SubmissionController submissionController = new SubmissionController(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            RankedSubmission rankedSubmission2 = DefaultRanked2;
            //Act
            submissionController.PredictRank(rankedSubmission1);
            submissionController.Create(rankedSubmission1);
            submissionController.PredictRank(rankedSubmission2);
            submissionController.Create(rankedSubmission2);
            //Assert
            Assert.AreEqual(1, rankedSubmission1.Rank);
            //Assert.AreEqual(2, rankedSubmission2.Rank);
        }

        [TestMethod] //EDGE CASE
        public void PredictRankNullTest()
        {
            //Arrange
            SubmissionController submissionController = new SubmissionController(new UnitTestSubmissionDAL());
            RankedSubmission rankedSubmission1 = DefaultRanked1;
            submissionController.Create(rankedSubmission1);
            RankedSubmission rankedSubmission2 = null;
            //Act
            int result = submissionController.PredictRank(rankedSubmission2);
            //Assert
            Assert.AreEqual(0, result);
        }
    }
}

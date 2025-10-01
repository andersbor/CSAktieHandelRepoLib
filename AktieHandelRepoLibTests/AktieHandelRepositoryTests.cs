using Microsoft.VisualStudio.TestTools.UnitTesting;
using AktieHandelRepoLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AktieHandelRepoLib.Tests
{
    [TestClass()]
    public class AktieHandelRepositoryTests
    {
        [TestMethod()]
        public void AktieHandelRepositoryTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetTest()
        {
            AktieHandelRepository repo = new AktieHandelRepository();
            List<AktieHandel> all = repo.Get();
            Assert.AreEqual(4, all.Count);
            List<AktieHandel> apple = repo.Get(navnStart: "a");
            Assert.AreEqual(2, apple.Count);
            List<AktieHandel> cheap = repo.Get(maxPrice: 200);
            Assert.AreEqual(3, cheap.Count);
            List<AktieHandel> sortedByName = repo.Get(sortBy: "navn");
            Assert.AreEqual(4, sortedByName.Count);
            Assert.AreEqual("Amazon", sortedByName[0].Navn);
        }

        [TestMethod()]
        public void GetByIdTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void AddTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void DeleteTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void UpdateTest()
        {
            Assert.Fail();
        }
    }
}
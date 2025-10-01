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
            Assert.AreEqual(3, all.Count);
            List<AktieHandel> apple = repo.Get(navnStart: "A");
            Assert.AreEqual(1, apple.Count);
            List<AktieHandel> cheap = repo.Get(maxPrice: 200);
            Assert.AreEqual(2, cheap.Count);
            List<AktieHandel> sortedByName = repo.Get(sort_by: "navn");
            Assert.AreEqual(3, sortedByName.Count);
            Assert.AreEqual("Apple", sortedByName[0].Navn);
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
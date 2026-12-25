using System;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Entity.Enum.Properties;

namespace ACE.Server.Tests.Luminarch
{
    /// <summary>
    /// Property numbers are saved in the database. C# accepts two names for one number without a warning,
    /// so a number that upstream and Luminarch both use would only show as damaged data.
    /// </summary>
    [TestClass]
    public class PropertyNumberTests
    {
        [TestMethod]
        [DataRow(typeof(PropertyInt))]
        [DataRow(typeof(PropertyInt64))]
        [DataRow(typeof(PropertyBool))]
        [DataRow(typeof(PropertyFloat))]
        [DataRow(typeof(PropertyString))]
        [DataRow(typeof(PropertyDataId))]
        [DataRow(typeof(PropertyInstanceId))]
        [DataRow(typeof(PositionType))]
        public void EveryNumberHasOneName(Type propertyType)
        {
            var shared = Enum.GetNames(propertyType)
                .GroupBy(name => Convert.ToUInt16(Enum.Parse(propertyType, name)))
                .Where(names => names.Count() > 1)
                .Select(names => $"{names.Key}: {string.Join(", ", names)}")
                .ToList();

            Assert.AreEqual(0, shared.Count, $"{propertyType.Name} has numbers with more than one name - {string.Join("; ", shared)}");
        }
    }
}

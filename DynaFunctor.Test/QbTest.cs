using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Services;
using DynaFunctor.Infrastructure.Repositories;
using DynaFunctor.Infrastructure.Services;
using Moq;

namespace DynaFunctor.Test
{
    public class QbTest
    {
        [Fact]
        public void CalculateQb_ShouldReturnExpectedResults()
        {
            // Arrange
            var variableRepository = new VariableRepository();
            variableRepository.AddVariable(new Variable("Vo", "Value * 0.6"));
            variableRepository.AddVariable(new Variable("Vw", "Value * 0.4"));
            var mockQueryService = new Mock<IQueryService>();
            var calculatorService = new CalculatorService(variableRepository);

            var dataEntries1 = new List<DataEntry>
            {
                new DataEntry(new DateTime(2024, 1, 1), 1000),
                new DataEntry(new DateTime(2024, 1, 2), 1100),
                new DataEntry(new DateTime(2024, 1, 3), 1200)
            };

            var query1 = new Query("SELECT Date, Value FROM Production1", "your_connection_string_1");
            mockQueryService.Setup(q => q.LoadData(It.IsAny<Query>())).Returns(dataEntries1);

            var rawDataList = new List<RawData>
            {
                new RawData(1, "Production1", "bbl")
            };

            // Load data for each RawData
            foreach (var rawData in rawDataList)
            {
                var data = mockQueryService.Object.LoadData(query1);
                rawData.Load(data);
                rawData.MergeEntries();
            }

            // Act
            var variable = new Variable("Qb", "Vo + Vw");
            var results = calculatorService.CalculateResults(rawDataList, variable);

            // Assert
            Assert.NotNull(results);
            Assert.Equal(3, results.Count);
            Assert.Equal(1000, results[0].Value); // 1000 * 0.6 + 1000 * 0.4
            Assert.Equal(1100, results[1].Value); // 1100 * 0.6 + 1100 * 0.4
            Assert.Equal(1200, results[2].Value); // 1200 * 0.6 + 1200 * 0.4
        }
    }
}

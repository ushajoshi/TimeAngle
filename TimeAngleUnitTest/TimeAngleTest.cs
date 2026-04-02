//using TimeTimeAngle.Controllers;
using Xunit;
using TimeAngle.Controllers;

namespace TimeAngle.Tests
{
    public class TimeAngleTest
    {
        [Fact]
        public void Get_Ok_Test()
        {
            TimeAngleApi timeAngleApi = new TimeAngleApi();
            string response = timeAngleApi.Get(12);
            Assert.Equal("First Angle = 360 degree \nSecond Angle = 0 degree", response);
        }

        [Fact]
        public void Get_Ok_hours_minuts_Test()
        {
            TimeAngleApi timeAngleApi = new TimeAngleApi();
            string response = timeAngleApi.Get(10,01);
            Assert.Equal("First Angle = 305 degree \nSecond Angle = 55 degree", response);
        }

        [Fact]
        public void Get_validation_hours()
        {
            TimeAngleApi timeAngleApi = new TimeAngleApi();
            string response = timeAngleApi.Get(14);
            Assert.Equal("invalid hours", response);
        }

        [Fact]
        public void Get_validation_mintess()
        {
            TimeAngleApi timeAngleApi = new TimeAngleApi();
            string response = timeAngleApi.Get(10,510);
            Assert.Equal("invalid minutes", response);
        }

    }
}
using Microsoft.AspNetCore.Mvc;

namespace TimeAngle.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TimeAngleApi : Controller
    {
        [HttpGet]
        public string Get(int hour, int minutes = 0)
        {
            if (hour < 0 || hour > 12)
            {
                return "invalid hours";
            }

            if (minutes < 0 || minutes > 60)
            {
                return "invalid minutes";
            }

            int totalAngle = 360;
            double oneHourAngle = totalAngle / 12;
            double oneMintueAngle = totalAngle / 60;

            double hourAnglePerMintue = oneHourAngle / oneMintueAngle;

            var angle = oneHourAngle * hour + hourAnglePerMintue * minutes;
            var angle_two = totalAngle - angle;
            return "First Angle = " + angle + " degree \nSecond Angle = " + angle_two +" degree";
        }
    }
}

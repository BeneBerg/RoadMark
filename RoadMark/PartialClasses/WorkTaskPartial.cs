
using System.Linq;

namespace RoadMark.Models
{
    public partial class WorkTask
    {
        public string RoadObjectName
        {
            get
            {
                return RoadObject != null ? RoadObject.ObjectName : "";
            }
        }

        public string StatusName
        {
            get
            {
                return WorkTaskStatus != null ? WorkTaskStatus.StatusName : "";
            }
        }

        public string SpecialistsText
        {
            get
            {
                if (WorkTaskSpecialists == null || !WorkTaskSpecialists.Any())
                    return "Не назначены";

                return string.Join(", ", WorkTaskSpecialists
                    .Where(x => x.Specialist != null)
                    .Select(x => x.Specialist.FullName));
            }
        }

        public string TimeRange
        {
            get
            {
                return StartTime.ToString(@"hh\:mm") + "–" + EndTime.ToString(@"hh\:mm");
            }
        }
    }
}

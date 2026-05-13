
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoadMark.Models
{
    public partial class RoadObject
    {
        public string MarkingTypeName
        {
            get
            {
                return MarkingType != null ? MarkingType.TypeName : "";
            }
        }

        public string StatusName
        {
            get
            {
                return ObjectStatus != null ? ObjectStatus.StatusName : "";
            }
        }
    }
}

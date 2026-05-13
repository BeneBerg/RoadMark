using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoadMark.Models
{
    public partial class Specialist
    {
        public string FullName
        {
            get
            {
                return string.Join(" ", new[]
                {
                    Surname,
                    FirstName,
                    Patronymic
                }.Where(x => !string.IsNullOrWhiteSpace(x)));
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public interface ISchedulable
    {
        DateTime? NextRun { get; }
        void Schedule(DateTime time);
    }

}

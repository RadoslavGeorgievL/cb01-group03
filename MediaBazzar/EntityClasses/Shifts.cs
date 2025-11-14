    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Text.Json.Serialization;
    using System.Threading.Tasks;

    namespace EntityClasses
    {
        [Serializable]
        public class Shift
        {
            public DateOnly shiftdate;
            public ShiftType type;
            private int shiftID;
            private int employeeID;
        
            public TimeSpan Starttime;
            public TimeSpan Endtime;

            public int ShiftID{ get { return shiftID; } set { shiftID = value; } }
            public int EmployeeID { get { return employeeID; } set { employeeID = value; } }
            public Shift(DateOnly ShiftDate, ShiftType Type, int shiftID)
            {
                shiftdate = ShiftDate;
                type = Type;
                this.shiftID = shiftID;

                SetShiftTimes();
            }
            public Shift(DateOnly ShiftDate, ShiftType Type, int shiftID, int employeeID)
            {
                shiftdate = ShiftDate;
                type = Type;
                this.shiftID = shiftID;
                this.employeeID = employeeID;
                
                SetShiftTimes();
            }
            public void SetShiftTimes()
            {
                switch(type)
                {
                    case ShiftType.MORNING:
                        Starttime = TimeSpan.FromHours(8);
                        Endtime = TimeSpan.FromHours(12)+TimeSpan.FromMinutes(30);
                        break;
                    case ShiftType.AFTERNOON:
                        Starttime = TimeSpan.FromHours(12)+TimeSpan.FromMinutes(30);
                        Endtime = TimeSpan.FromHours(17);
                        break;
                    case ShiftType.EVENING:
                        Starttime = TimeSpan.FromHours(17);
                        Endtime = TimeSpan.FromHours(21)+TimeSpan.FromMinutes(30);
                        break;
                    default:
                        throw new ArgumentException("Invalid Shift Type");
                }
            }
       


        }

    }

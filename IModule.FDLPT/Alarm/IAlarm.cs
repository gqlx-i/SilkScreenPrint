using IModule.FDLPT.DBModel;
using System;
using System.Threading;

namespace IModule.FDLPT.Alarm
{
    public interface IAlarm
    {
        void RefreshAllAlarm(CancellationToken token);
        void RefreshCurAlarm(CancellationToken token);
        void ClearAlarm();

        event EventHandler<AlarmInfo> AlarmOccur;
        event EventHandler<AlarmInfo> AlarmHandled;
    }
}

using IModule.FDLPT.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.MotionControl
{
    public interface IMotionController
    {
        Task<bool> EnableAsync(int axisId);
        Task<bool> DisableAsync(int axisId);
        Task<bool> HomeAsync(int axisId);
        Task<bool> StopAsync(int axisId);
        Task<bool> EmergencyStopAsync(int axisId);
        Task<bool> JogPositiveAsync(int axisId, double speed);
        Task<bool> JogNegativeAsync(int axisId, double speed);
        Task<bool> AbsoluteMoveAsync(int axisId, double position, double speed);
        Task<bool> RelativeMoveAsync(int axisId, double distance, double speed);
        Task<double> GetActualPositionAsync(int axisId);
        bool IsInPosition(int axisId, double targetPos, double tolerance = 0.01);
        Task<bool> WaitForMoveAsync(int axisId, int timeout = 10000);
        Task UpdateAxisStatusAsync(Axis axis);
    }
}

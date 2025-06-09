using IModule.FDLPT.DBModel;
using Master.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.MotionControl
{
    public interface IMotionController
    {
        OperateResult Enable(int axisId);
        OperateResult Disable(int axisId);
        OperateResult Home(int axisId);
        OperateResult Reset(int axisId);
        OperateResult Stop(int axisId);

        Task<OperateResult<bool> >GetIsHomedAsync(int axisId);
        Task<OperateResult<bool> >GetIsEnabledAsync(int axisId);
        Task<OperateResult<bool, bool>> GetLimitStatusAsync(int axisId);
        Task<OperateResult<float>> GetCurrentPositionAsync(int axisId);
        Task<OperateResult<float>> GetCururentSpeedAsync(int axisId);

        OperateResult EmergencyStopAsync(int axisId);
        OperateResult SetJogSpeed(int axisId, double speed);
        Task<OperateResult> JogPositiveAsync(int axisId, bool status);
        Task<OperateResult> JogNegativeAsync(int axisId, bool status);
        Task<OperateResult> AbsoluteMoveAsync(int axisId, double position, double speed, short posId = -1, bool wait = true, int timeOut = 1000 * 10);
        Task<OperateResult> RelativeMoveAsync(int axisId, double distance, double speed, bool wait = true, int timeOut = 1000 * 10);
        OperateResult<double> GetActualPositionAsync(int axisId);
        OperateResult<bool> IsInPosition(int axisId, double targetPos, double tolerance = 0.01);
        OperateResult WaitForMoveAsync(int axisId, int timeout = 10000);
        Task UpdateAxisStatusAsync(Axis axis);
    }
}
